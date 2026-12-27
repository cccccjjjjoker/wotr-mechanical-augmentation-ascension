using System;
using System.Collections.Generic;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Controllers.Units;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Enums.Damage;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.RuleSystem.Rules.Abilities;
using Kingmaker.RuleSystem.Rules.Damage;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components.Base;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.UnitLogic.Parts;
using Newtonsoft.Json;
using DCE.Core;

namespace DCE.Modules.MechAscension.Components
{
    /// <summary>
    /// 可在站街升级、升阶、安装/重置义体时即时刷新的静态属性组件接口。
    /// 一律经由 EntityFact.CallComponents 调用以保证 RequestEventContext 正确绑定 Owner/Runtime/Data。
    /// </summary>
    public interface IMechStatsRefreshable
    {
        void RefreshMechStats();
    }

    /// <summary>
    /// 多免费瞬发源轻量化协调器：
    /// - 若单位处于「时铜锻体 V 阶首轮无限瞬发」，有限次瞬发源不扣次；
    /// - 同一发 RuleCastSpell 仅由第一个有限次瞬发源消费扣次；
    /// - 统一排除戏法（保留降为 0 环的超正常法术！）、本身迅捷动作法术、自带瞬发超魔与物品卷轴/魔杖。
    /// </summary>
    internal static class FreeQuickenCoordinator
    {
        private static readonly HashSet<string> InfiniteQuickenUnits = new HashSet<string>(StringComparer.Ordinal);

        [ThreadStatic]
        private static RuleCastSpell _lastConsumedCast;

        public static void SetInfinite(UnitEntityData unit, bool active)
        {
            if (unit == null)
                return;
            if (active)
                InfiniteQuickenUnits.Add(unit.UniqueId);
            else
                InfiniteQuickenUnits.Remove(unit.UniqueId);
        }

        public static void ClearCaches()
        {
            InfiniteQuickenUnits.Clear();
            _lastConsumedCast = null;
        }

        public static bool IsEligibleForFreeQuicken(RuleCastSpell evt)
        {
            var spell = evt?.Spell;
            var bp = spell?.Blueprint;
            if (bp == null || !bp.IsSpell || bp.IsCantrip)
                return false;
            if (spell.SourceItem != null)
                return false;
            if (bp.ActionType == Kingmaker.UnitLogic.Commands.Base.UnitCommand.CommandType.Swift)
                return false;
            if (spell.MetamagicData != null && spell.MetamagicData.Has(Metamagic.Quicken))
                return false;
            return true;
        }

        public static bool TryConsumeForCast(RuleCastSpell evt, UnitEntityData caster)
        {
            if (evt == null || caster == null || !caster.IsInCombat)
                return false;
            if (!IsEligibleForFreeQuicken(evt))
                return false;
            if (InfiniteQuickenUnits.Contains(caster.UniqueId))
                return false;
            if (ReferenceEquals(_lastConsumedCast, evt))
                return false;

            _lastConsumedCast = evt;
            return true;
        }
    }

    internal static class OsResourceHelper
    {
        public static int GetMaxUses(UnitEntityData unit, BlueprintAbilityResource res)
        {
            if (unit == null)
                return 0;
            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(unit));
            int bonus = MemoryCoreResourceBonusComponent.GetBonusUses(unit);
            return 3 + tier + bonus;
        }
    }

    /// <summary>
    /// 操作系统爆发技释放条件：若持有「奇点义体矩阵」则无限次释放；否则检查每日 3+L(+记忆核3) 次配额。
    /// </summary>
    public class AbilityCasterOsBurstCheck : BlueprintComponent, IAbilityCasterRestriction
    {
        public BlueprintAbilityResource Resource;

        public bool IsCasterRestrictionPassed(UnitEntityData caster)
        {
            if (caster == null)
                return false;
            if (MechRankHelper.HasSingularityMatrix(caster))
                return true;
            if (Resource == null || caster.Resources == null)
                return false;
            return caster.Resources.GetResourceAmount(Resource) > 0;
        }

        public string GetAbilityCasterRestrictionUIText()
        {
            return "充能次数不足";
        }
    }

    /// <summary>
    /// 操作系统爆发技 Action：奇点义体矩阵下不消耗资源且持续 5 轮；否则扣除 1 次并按默认轮数持续。
    /// </summary>
    public class ContextActionActivateOsBurst : ContextAction
    {
        public BlueprintAbilityResource Resource;
        public BlueprintBuff TargetBuff;
        public int BaseRounds = 3;

        public override string GetCaption() => "Activate OS burst ability";

        public override void RunAction()
        {
            var caster = Context?.MaybeCaster;
            if (caster == null || TargetBuff == null)
                return;

            bool singularity = MechRankHelper.HasSingularityMatrix(caster);
            if (!singularity && Resource != null)
            {
                if (caster.Resources.GetResourceAmount(Resource) <= 0)
                    return;
                caster.Resources.Spend(Resource, 1);
            }

            int rounds = singularity ? 5 : BaseRounds;
            var duration = TimeSpan.FromSeconds(rounds * 6.0);
            caster.Buffs.AddBuff(TargetBuff, caster, duration);
        }
    }

    /// <summary>
    /// 动态提高操作系统主动技资源上限（IResourceAmountBonusHandler）：
    /// BaseValue = 3，追加阶层 L + 记忆核加成（3），休息自动回满且先装后装即时生效。
    /// </summary>
    public class OsDynamicResourceSyncComponent :
        UnitFactComponentDelegate,
        IResourceAmountBonusHandler
    {
        public BlueprintAbilityResource Resource;

        public void CalculateMaxResourceAmount(BlueprintAbilityResource resource, ref int bonus)
        {
            if (resource == null || resource != Resource || Owner == null)
                return;
            int tier = Math.Max(0, MechRankHelper.GetAscensionTier(Owner));
            bonus += tier + MemoryCoreResourceBonusComponent.GetBonusUses(Owner);
        }
    }

    // =========================================================================
    // 1. 时铜神经加速器（Horacalcum Neural Accelerator）
    // =========================================================================

    /// <summary>
    /// 常驻：先攻 +4、闪避 AC +2、移速 +10 尺、反射豁免 +3。
    /// </summary>
    public class HoracalcumAccelPassiveComponent :
        UnitFactComponentDelegate,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>
    {
        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            if (Owner?.Stats == null) return;
            Owner.Stats.Initiative?.RemoveModifiersFrom(Runtime);
            Owner.Stats.Initiative?.AddModifier(4, Runtime, BonusDescriptors.Technology);
            Owner.Stats.Speed?.RemoveModifiersFrom(Runtime);
            Owner.Stats.Speed?.AddModifier(10, Runtime, BonusDescriptors.Technology);
        }

        protected override void OnTurnOff()
        {
            Owner?.Stats?.Initiative?.RemoveModifiersFrom(Runtime);
            Owner?.Stats?.Speed?.RemoveModifiersFrom(Runtime);
            base.OnTurnOff();
        }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(2, Fact, ModifierDescriptor.Dodge);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt == null || evt.Type != SavingThrowType.Reflex) return;
            evt.AddModifier(3, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }
    }

    public sealed class HoracalcumSurgeData
    {
        [JsonProperty] public int FreeQuickenUsed;
        public AutoMetamagic AutoQuicken;
        public bool AutoQuickenRegistered;
    }

    /// <summary>
    /// 自由动作主动技「时隙加速」Buff：
    /// 额外 +1 满 BAB 攻击（haste = false 与加速叠加）、攻击 +(2+L)、闪避 AC +(3+L)、武器伤害 +(2*L)；
    /// III 阶起开启期间每战前 2 发法术免费瞬发。
    /// </summary>
    public class HoracalcumChronoSurgeBuffComponent :
        UnitBuffComponentDelegate<HoracalcumSurgeData>,
        IInitiatorRulebookHandler<RuleCalculateAttacksCount>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        IInitiatorRulebookHandler<RuleCastSpell>,
        IUnitCombatHandler
    {
        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            SyncAutoQuicken();
        }

        protected override void OnTurnOff()
        {
            RemoveAutoQuicken();
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.FreeQuickenUsed = 0;
                SyncAutoQuicken();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.FreeQuickenUsed = 0;
                SyncAutoQuicken();
            }
        }

        private void SyncAutoQuicken()
        {
            if (Owner == null) return;
            bool shouldActive = Owner.IsInCombat && Tier >= 3 && Data.FreeQuickenUsed < 2;
            if (shouldActive && !Data.AutoQuickenRegistered)
            {
                if (Data.AutoQuicken == null)
                    Data.AutoQuicken = MechV3BlueprintFactory.CreateFreeQuickenAutoMeta();
                Owner.Ensure<UnitPartSpecialMetamagic>().Add(Fact, Data.AutoQuicken);
                Data.AutoQuickenRegistered = true;
            }
            else if (!shouldActive && Data.AutoQuickenRegistered)
            {
                RemoveAutoQuicken();
            }
        }

        private void RemoveAutoQuicken()
        {
            if (Data.AutoQuickenRegistered && Owner != null && Data.AutoQuicken != null)
            {
                Owner.Get<UnitPartSpecialMetamagic>()?.Remove(Fact, Data.AutoQuicken);
                Data.AutoQuickenRegistered = false;
            }
        }

        public void OnEventAboutToTrigger(RuleCalculateAttacksCount evt)
        {
            if (evt == null) return;
            evt.AddExtraAttacks(1, haste: false, penalized: false, weapon: null);
        }

        public void OnEventDidTrigger(RuleCalculateAttacksCount evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(2 + Tier, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(3 + Tier, Fact, ModifierDescriptor.Dodge);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt == null) return;
            evt.AddDamageModifier(2 * Tier, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCastSpell evt) { }

        public void OnEventDidTrigger(RuleCastSpell evt)
        {
            if (!Data.AutoQuickenRegistered)
                return;
            if (FreeQuickenCoordinator.TryConsumeForCast(evt, Owner))
            {
                Data.FreeQuickenUsed++;
                SyncAutoQuicken();
            }
        }
    }

    // =========================================================================
    // 2. 星舰算力接入仓（Starship Compute Cyberdeck）
    // =========================================================================

    public sealed class CyberdeckData
    {
        [JsonProperty] public int EmpowerUsed;
        [JsonProperty] public bool Tier5MaxUsed;
        [JsonProperty] public bool Tier5QuickenUsed;
        public AutoMetamagic AutoQuicken;
        public bool AutoQuickenRegistered;
    }

    /// <summary>
    /// 常驻 CL +2（III 阶起 +3）、法穿 +(2+L)、全法术与能力 DC +(1+L/2)；
    /// 每战前 2 发（III 阶起 3 发，奇点义体矩阵翻倍）法术免费强效，V 阶起每战首法术自动极效+瞬发；
    /// 法术命中施加 4 轮无豁免「算力侵蚀」。
    /// </summary>
    public class StarshipCyberdeckPassiveComponent :
        UnitFactComponentDelegate<CyberdeckData>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleCastSpell>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IUnitCombatHandler
    {
        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            SyncAutoQuicken();
        }

        protected override void OnTurnOff()
        {
            RemoveAutoQuicken();
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.EmpowerUsed = 0;
                Data.Tier5MaxUsed = false;
                Data.Tier5QuickenUsed = false;
                SyncAutoQuicken();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.EmpowerUsed = 0;
                Data.Tier5MaxUsed = false;
                Data.Tier5QuickenUsed = false;
                SyncAutoQuicken();
            }
        }

        private void SyncAutoQuicken()
        {
            if (Owner == null) return;
            bool shouldActive = Owner.IsInCombat && Tier >= 5 && !Data.Tier5QuickenUsed;
            if (shouldActive && !Data.AutoQuickenRegistered)
            {
                if (Data.AutoQuicken == null)
                    Data.AutoQuicken = MechV3BlueprintFactory.CreateFreeQuickenAutoMeta();
                Owner.Ensure<UnitPartSpecialMetamagic>().Add(Fact, Data.AutoQuicken);
                Data.AutoQuickenRegistered = true;
            }
            else if (!shouldActive && Data.AutoQuickenRegistered)
            {
                RemoveAutoQuicken();
            }
        }

        private void RemoveAutoQuicken()
        {
            if (Data.AutoQuickenRegistered && Owner != null && Data.AutoQuicken != null)
            {
                Owner.Get<UnitPartSpecialMetamagic>()?.Remove(Fact, Data.AutoQuicken);
                Data.AutoQuickenRegistered = false;
            }
        }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt)
        {
            if (evt == null)
                return;

            int tier = Tier;
            evt.AddBonusCasterLevel(tier >= 3 ? 3 : 2, BonusDescriptors.Technology);
            evt.AddBonusDC(1 + tier / 2, BonusDescriptors.Technology);

            // 仅战斗中预览/施法时挂载免费超魔，绝不在此处递增配额（避免 UI 悬停/刷新耗光次数）
            if (Owner == null || !Owner.IsInCombat)
                return;
            if (evt.Spell == null || !evt.Spell.IsSpell || evt.Spell.IsCantrip)
                return;

            int maxEmpower = tier >= 3 ? 3 : 2;
            if (MechRankHelper.HasSingularityMatrix(Owner))
                maxEmpower *= 2;

            if (Data.EmpowerUsed < maxEmpower && !evt.HasMetamagic(Metamagic.Empower))
            {
                evt.AddMetamagic(Metamagic.Empower);
            }

            if (tier >= 5 && !Data.Tier5MaxUsed && !evt.HasMetamagic(Metamagic.Maximize))
            {
                evt.AddMetamagic(Metamagic.Maximize);
            }
        }

        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleCastSpell evt) { }

        public void OnEventDidTrigger(RuleCastSpell evt)
        {
            var spell = evt?.Spell;
            var bp = spell?.Blueprint;
            if (bp == null || !bp.IsSpell || spell.SourceItem != null)
                return;

            // 覆盖无伤且不检定法抗的控制法术
            var mainTarget = evt.Context?.MainTarget?.Unit;
            if (mainTarget != null && mainTarget.IsEnemy(Owner))
            {
                ApplyErosion(mainTarget);
            }

            if (Owner == null || !Owner.IsInCombat || bp.IsCantrip)
                return;

            int tier = Tier;
            int maxEmpower = tier >= 3 ? 3 : 2;
            if (MechRankHelper.HasSingularityMatrix(Owner))
                maxEmpower *= 2;

            var ownMeta = spell.MetamagicData;
            if (Data.EmpowerUsed < maxEmpower && (ownMeta == null || !ownMeta.Has(Metamagic.Empower)))
            {
                Data.EmpowerUsed++;
            }

            if (tier >= 5 && !Data.Tier5MaxUsed && (ownMeta == null || !ownMeta.Has(Metamagic.Maximize)))
            {
                Data.Tier5MaxUsed = true;
            }

            if (Data.AutoQuickenRegistered && FreeQuickenCoordinator.TryConsumeForCast(evt, Owner))
            {
                Data.Tier5QuickenUsed = true;
                SyncAutoQuicken();
            }
        }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(2 + Tier, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt?.Target == null || !evt.Target.IsEnemy(Owner))
                return;
            if (!evt.IsSpellResisted)
            {
                ApplyErosion(evt.Target);
            }
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (evt?.Target == null || evt.Result <= 0 || !evt.Target.IsEnemy(Owner))
                return;
            if (evt.SourceAbility != null && evt.SourceAbility.IsSpell)
            {
                ApplyErosion(evt.Target);
            }
        }

        private void ApplyErosion(UnitEntityData target)
        {
            var debuff = MechV3BlueprintFactory.ComputeErosionDebuff;
            if (debuff == null || target == null || target.Descriptor?.State == null || target.Descriptor.State.IsDead)
                return;
            target.Buffs.AddBuff(debuff, Owner, TimeSpan.FromSeconds(24)); // 4 轮
        }
    }

    /// <summary>
    /// 算力侵蚀减益：持续 4 轮，无豁免，全豁免 -3、法术抗力 -6、防御等级 -3。
    /// </summary>
    public class ComputeErosionDebuffComponent :
        UnitBuffComponentDelegate,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        ITargetRulebookHandler<RuleCalculateAC>,
        ITargetRulebookHandler<RuleSpellResistanceCheck>
    {
        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt == null) return;
            evt.AddModifier(-3, Fact, ModifierDescriptor.Penalty);
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(-3, Fact, ModifierDescriptor.Penalty);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(6, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }
    }

    // =========================================================================
    // 3. 纳米狂暴核心（Nanite Berserk Core）
    // =========================================================================

    public sealed class NaniteBerserkData
    {
        public int AppliedHpBonus;
    }

    /// <summary>
    /// 常驻近战伤害 +(3+2*L)、每角色等级 +3 最大生命、原生可叠加 DR (5+2*L)/-（由 MechStackablePhysicalDR 协同提供）。
    /// </summary>
    public class NaniteBerserkPassiveComponent :
        CachedFactComponent<NaniteBerserkData>,
        IMechStatsRefreshable,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        IUnitCombatHandler
    {
        public void RefreshMechStats() => RefreshHpBonus();

        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedHpBonus = 0;
            RefreshHpBonus();
        }

        protected override void OnTurnOff()
        {
            Owner?.Stats?.HitPoints?.RemoveModifiersFrom(Runtime);
            State.AppliedHpBonus = 0;
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
                RefreshHpBonus();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit) { }

        private void RefreshHpBonus()
        {
            if (Owner?.Stats?.HitPoints == null || Owner.Progression == null)
                return;

            int desired = Owner.Progression.CharacterLevel * 3;
            if (desired == State.AppliedHpBonus)
                return;

            Owner.Stats.HitPoints.RemoveModifiersFrom(Runtime);
            Owner.Stats.HitPoints.AddModifier(desired, Runtime, BonusDescriptors.Technology);
            State.AppliedHpBonus = desired;
        }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt?.Weapon == null || evt.Weapon.Blueprint.IsRanged)
                return;
            evt.AddDamageModifier(3 + 2 * Tier, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }
    }

    /// <summary>
    /// 自由动作主动技「狂暴超载」Buff（持续 5 轮）：
    /// - 每轮高额快速回复 (15 + 8 * L)，不被伤害中断（ITickEachRound）；
    /// - 近战攻击与重击确认 +5、近战伤害 +(3 * L)；
    /// - 免疫惊恐/震慑/失能（由蓝图 AddConditionImmunity 协同）；
    /// - 持续期间生命不会降至 1 点以下（防致死钩子 MinHPAfterDamage = 1）。
    /// </summary>
    public class NaniteBerserkOverdriveBuffComponent :
        UnitBuffComponentDelegate,
        ITickEachRound,
        IInitiatorRulebookHandler<RuleCalculateAttackBonus>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleDealDamage>
    {
        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        void ITickEachRound.OnNewRound()
        {
            if (Owner == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            int heal = 15 + 8 * Tier;
            Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), heal));
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonus evt)
        {
            if (evt?.Weapon == null || evt.Weapon.Blueprint.IsRanged)
                return;
            evt.AddModifier(5, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonus evt) { }

        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt?.Weapon == null || evt.Weapon.Blueprint.IsRanged)
                return;
            evt.CriticalConfirmationBonus += 5;
        }

        public void OnEventDidTrigger(RuleAttackRoll evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt?.Weapon == null || evt.Weapon.Blueprint.IsRanged)
                return;
            evt.AddDamageModifier(3 * Tier, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleDealDamage evt)
        {
            if (evt?.Target?.Descriptor == null)
                return;
            // WotR 2.7.0x RuleDealDamage.OnTrigger 使用 HitPoints + TempHP - MinHPAfterDamage（未减已受伤害 Damage）
            // 因此必须设为 Target.Descriptor.Damage + 1 才能确保任意血量下精确锁住至少 1 HP
            int reqMin = Math.Max(1, evt.Target.Descriptor.Damage + 1);
            if (!evt.MinHPAfterDamage.HasValue || evt.MinHPAfterDamage.Value < reqMin)
                evt.MinHPAfterDamage = reqMin;
        }

        public void OnEventDidTrigger(RuleDealDamage evt) { }
    }
}
