using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Controllers.Units;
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
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.UnitLogic.Parts;
using Newtonsoft.Json;
using DCE.Core;

namespace DCE.Modules.MechAscension.Components
{
    public sealed class MicroForceFieldData
    {
        [JsonProperty] public int CurrentShield;
        [JsonProperty] public bool Initialized;
        public bool FortApplied;
    }

    // =========================================================================
    // 1. 微型力场发生器（常驻自动充能能量护盾池）
    // =========================================================================
    public class MicroForceFieldComponent :
        UnitFactComponentDelegate<MicroForceFieldData>,
        ITargetRulebookHandler<RuleCalculateDamage>,
        IUnitNewCombatRoundHandler,
        IUnitCombatHandler
    {
        private int MaxShield
        {
            get
            {
                int l = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
                int syn = MechRankHelper.GetEffectiveSynergyPoints(Owner);
                return 40 + 30 * l + 10 * syn;
            }
        }

        private int RegenPerRound
        {
            get
            {
                int l = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
                int syn = MechRankHelper.GetEffectiveSynergyPoints(Owner);
                return 15 + 10 * l + 4 * syn;
            }
        }

        public int CurrentShield => Data.CurrentShield;

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            if (!Data.Initialized)
            {
                Data.CurrentShield = MaxShield;
                Data.Initialized = true;
            }
            Data.FortApplied = false;
            SyncFortification();
        }

        protected override void OnTurnOff()
        {
            // 存盘 PreSave() 也会触发 TurnOff -> TurnOn：仅卸载瞬态护命，绝不清空护盾值
            if (Data.FortApplied && Owner != null)
            {
                Owner.Get<UnitPartFortification>()?.Remove(100);
                Data.FortApplied = false;
            }
            base.OnTurnOff();
        }

        protected override void OnDeactivate()
        {
            if (Data.FortApplied && Owner != null)
            {
                Owner.Get<UnitPartFortification>()?.Remove(100);
                Data.FortApplied = false;
            }
            Data.CurrentShield = 0;
            Data.Initialized = false;
            base.OnDeactivate();
        }

        private void SyncFortification()
        {
            if (Owner == null) return;
            var part = Owner.Ensure<UnitPartFortification>();
            if (Data.CurrentShield > 0 && !Data.FortApplied)
            {
                part.Add(100);
                Data.FortApplied = true;
            }
            else if (Data.CurrentShield <= 0 && Data.FortApplied)
            {
                part.Remove(100);
                Data.FortApplied = false;
            }
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner && !Data.Initialized)
            {
                Data.CurrentShield = MaxShield;
                Data.Initialized = true;
                SyncFortification();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.CurrentShield = MaxShield;
                SyncFortification();
            }
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit != Owner) return;
            int max = MaxShield;
            if (Data.CurrentShield < max)
            {
                Data.CurrentShield = Math.Min(max, Data.CurrentShield + RegenPerRound);
                SyncFortification();
            }
        }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (Data.CurrentShield <= 0 || evt == null)
                return;

            // 仅当护盾实际 > 0 时免疫重击
            evt.CritImmunity = true;
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt)
        {
            if (Data.CurrentShield <= 0 || evt?.CalculatedDamage == null)
                return;

            // 按真实结算伤害值精准扣减护盾池并修改 ValueWithoutReduction
            var list = evt.CalculatedDamage;
            for (int i = 0; i < list.Count && Data.CurrentShield > 0; i++)
            {
                var dv = list[i];
                int finalVal = dv.FinalValue;
                if (finalVal <= 0)
                    continue;

                int absorb = Math.Min(Data.CurrentShield, finalVal);
                if (absorb > 0)
                {
                    int newWithoutRed = Math.Max(0, dv.ValueWithoutReduction - absorb);
                    list[i] = new DamageValue(dv.Source, dv.RollResult, dv.RollAndBonusValue, newWithoutRed, dv.TacticalCombatDRModifier);
                    Data.CurrentShield -= absorb;
                }
            }

            SyncFortification();
        }
    }

    public sealed class AutoInjectorData
    {
        [JsonProperty] public bool EmergencyUsedThisCombat;
    }

    // =========================================================================
    // 2. 自动纳米注射泵
    // =========================================================================
    public class AutoInjectorPumpComponent :
        UnitFactComponentDelegate<AutoInjectorData>,
        ITickEachRound,
        ITargetRulebookHandler<RuleDealDamage>,
        IUnitCombatHandler
    {
        private static readonly StatType[] SixStats =
        {
            StatType.Strength, StatType.Dexterity, StatType.Constitution,
            StatType.Intelligence, StatType.Wisdom, StatType.Charisma
        };

        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.EmergencyUsedThisCombat = false;
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.EmergencyUsedThisCombat = false;
        }

        void ITickEachRound.OnNewRound()
        {
            if (Owner == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            int regen = 5 * Tier;
            Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), regen));
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (Data.EmergencyUsedThisCombat || Owner?.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            int maxHp = Owner.Descriptor.MaxHP;
            if (maxHp <= 0) return;

            if (Owner.Descriptor.HPLeft * 100 >= maxHp * 45)
                return;

            Data.EmergencyUsedThisCombat = true;

            int healAmount = Math.Max(1, (int)(maxHp * 0.35f));
            Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), healAmount));

            // 清除流血/疲劳/力竭/属性伤
            var toRemove = new System.Collections.Generic.List<Buff>();
            foreach (var b in Owner.Buffs.Enumerable)
            {
                if (b?.Blueprint == null) continue;
                var desc = b.Blueprint.SpellDescriptor;
                if (desc.HasFlag(SpellDescriptor.Bleed) ||
                    desc.HasFlag(SpellDescriptor.Fatigue) ||
                    desc.HasFlag(SpellDescriptor.Exhausted))
                {
                    toRemove.Add(b);
                }
            }
            for (int i = 0; i < toRemove.Count; i++)
            {
                Owner.Buffs.RemoveFact(toRemove[i]);
            }

            if (Owner.Stats != null)
            {
                for (int i = 0; i < SixStats.Length; i++)
                {
                    var stat = Owner.Stats.GetAttribute(SixStats[i]);
                    if (stat != null && stat.Damage > 0)
                        stat.Damage = 0;
                }
            }
        }
    }

    public sealed class AdrenalineTriggerData
    {
        [JsonProperty] public HashSet<string> KilledIds = new HashSet<string>(StringComparer.Ordinal);
    }

    // =========================================================================
    // 3. 肾上腺素超频泵
    // =========================================================================
    public class AdrenalinePumpTriggerComponent :
        UnitFactComponentDelegate<AdrenalineTriggerData>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IUnitCombatHandler
    {
        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.KilledIds.Clear();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.KilledIds.Clear();
        }

        public void OnEventAboutToTrigger(RuleAttackRoll evt) { }

        public void OnEventDidTrigger(RuleAttackRoll evt)
        {
            if (evt != null && evt.IsCriticalConfirmed)
                TriggerAdrenaline();
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (evt?.Target == null || evt.Result <= 0 || Owner == null)
                return;
            if (!evt.Target.IsEnemy(Owner) || evt.Target.Descriptor == null)
                return;
            if (evt.Target.Descriptor.HPLeft <= 0 && Data.KilledIds.Add(evt.Target.UniqueId))
            {
                TriggerAdrenaline();
            }
        }

        private void TriggerAdrenaline()
        {
            var buff = MechV3BlueprintFactory.AdrenalinePumpBuff;
            if (buff == null || Owner == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;
            Owner.Buffs.AddBuff(buff, Owner, TimeSpan.FromSeconds(18)); // 3 轮
        }
    }

    public class AdrenalineOverclockBuffComponent :
        UnitBuffComponentDelegate,
        ITickEachRound,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>
    {
        private int Tier => Math.Max(1, MechRankHelper.GetAscensionTier(Owner));

        void ITickEachRound.OnNewRound()
        {
            if (Owner == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            int heal = 10 + 4 * Tier;
            Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), heal));
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(3, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt == null) return;
            evt.AddDamageModifier(2 * Tier, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }
    }

    public sealed class MindFirewallData
    {
        public int SrEntryId = -1;
        public int AppliedSr = -1;
    }

    // =========================================================================
    // 4. 思维防火墙（SR 14+等级+L、心智/惑控豁免 +6；免疫在蓝图协同挂接）
    // =========================================================================
    public class MindFirewallComponent :
        CachedFactComponent<MindFirewallData>,
        IMechStatsRefreshable,
        ITargetRulebookHandler<RuleSavingThrow>,
        IUnitCombatHandler
    {
        public void RefreshMechStats() => RefreshSr();

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.SrEntryId = -1;
            State.AppliedSr = -1;
            RefreshSr();
        }

        protected override void OnTurnOff()
        {
            if (Owner != null && State.SrEntryId >= 0)
            {
                Owner.Get<UnitPartSpellResistance>()?.Remove(State.SrEntryId);
                State.SrEntryId = -1;
                State.AppliedSr = -1;
            }
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) RefreshSr();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit) { }

        private void RefreshSr()
        {
            if (Owner?.Progression == null) return;
            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
            int desired = 14 + Owner.Progression.CharacterLevel + tier;
            if (desired == State.AppliedSr && State.SrEntryId >= 0) return;

            var part = Owner.Ensure<UnitPartSpellResistance>();
            if (State.SrEntryId >= 0) part.Remove(State.SrEntryId);
            State.SrEntryId = part.AddResistance(desired, Fact.UniqueId, null, null, null);
            State.AppliedSr = desired;
        }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            var desc = evt?.Reason?.Context?.SpellDescriptor;
            if (!desc.HasValue) return;
            if (desc.Value.HasFlag(SpellDescriptor.MindAffecting) ||
                desc.Value.HasFlag(SpellDescriptor.Compulsion))
            {
                evt.AddModifier(6, Fact, BonusDescriptors.Technology);
            }
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }
    }

    // =========================================================================
    // 5. 痛觉阻断回路（最终受伤减免 (15 + 2*L)%；免疫在蓝图协同挂接）
    // =========================================================================
    public class PainEditorComponent :
        UnitFactComponentDelegate,
        ITargetRulebookHandler<RuleCalculateDamage>
    {
        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt?.ParentRule?.DamageBundle == null) return;
            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
            int pct = Math.Min(50, 15 + 2 * tier);

            foreach (var dmg in evt.ParentRule.DamageBundle)
            {
                dmg.BonusPercent -= pct;
            }
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt) { }
    }

    // =========================================================================
    // 6. 构装重塑框架（免疫麻痹/震慑/石化/流血/属性吸取/等级吸取，由蓝图组件实现）
    // =========================================================================
    public class ConstructFrameComponent : UnitFactComponentDelegate { }

    public sealed class TacticalEyeData
    {
        public int AppliedTier = -1;
    }

    // =========================================================================
    // 7. 全光谱战术义眼（真知术 + 无视隐蔽 + 察觉 +(6+2*L)）
    // =========================================================================
    public class TacticalEyeComponent :
        CachedFactComponent<TacticalEyeData>,
        IMechStatsRefreshable,
        IInitiatorRulebookHandler<RuleConcealmentCheck>,
        IUnitCombatHandler
    {
        public void RefreshMechStats() => RefreshPerception();

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedTier = -1;
            RefreshPerception();
        }

        protected override void OnTurnOff()
        {
            Owner?.Stats?.SkillPerception?.RemoveModifiersFrom(Runtime);
            State.AppliedTier = -1;
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) RefreshPerception();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit) { }

        private void RefreshPerception()
        {
            if (Owner?.Stats?.SkillPerception == null) return;
            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
            if (tier == State.AppliedTier) return;

            Owner.Stats.SkillPerception.RemoveModifiersFrom(Runtime);
            Owner.Stats.SkillPerception.AddModifier(6 + 2 * tier, Runtime, BonusDescriptors.Technology);
            State.AppliedTier = tier;
        }

        public void OnEventAboutToTrigger(RuleConcealmentCheck evt)
        {
            if (evt == null) return;
            evt.ModifyMissChance(-100);
        }

        public void OnEventDidTrigger(RuleConcealmentCheck evt) { }
    }

    // =========================================================================
    // 8. 臂载电浆发射器（常驻 2d6 / III 阶起 3d6 半火半电浆伤 + 有效协同增伤）
    // =========================================================================
    public class PlasmaEmitterPassiveComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RulePrepareDamage>
    {
        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.Target == null || !evt.Target.IsEnemy(Owner)) return;
            if (evt.ParentRule?.AttackRoll == null) return;

            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
            int syn = MechRankHelper.GetEffectiveSynergyPoints(Owner);

            int fireDice = tier >= 3 ? 2 : 1;
            int elecDice = 1;
            int fireFlat = (syn + 1) / 2;
            int elecFlat = syn / 2;

            evt.Add(new EnergyDamage(new DiceFormula(fireDice, DiceType.D6), fireFlat, DamageEnergyType.Fire));
            evt.Add(new EnergyDamage(new DiceFormula(elecDice, DiceType.D6), elecFlat, DamageEnergyType.Electricity));
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    /// <summary>
    /// 臂载电浆发射器主动技「电浆射线」（标准动作远程接触）：造成 (3*L)d6 + 有效协同伤（半火半电）。
    /// </summary>
    public class ContextActionPlasmaRayV3 : ContextAction
    {
        public override string GetCaption() => "Deal Plasma Ray v3 damage";

        public override void RunAction()
        {
            var caster = Context?.MaybeCaster;
            var target = Target?.Unit;
            if (caster == null || target == null) return;

            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(caster));
            int totalDice = 3 * tier;
            int fireDice = (totalDice + 1) / 2;
            int elecDice = totalDice / 2;
            int syn = MechRankHelper.GetEffectiveSynergyPoints(caster);

            var bundle = new DamageBundle(
                new EnergyDamage(new DiceFormula(fireDice, DiceType.D6), (syn + 1) / 2, DamageEnergyType.Fire),
                new EnergyDamage(new DiceFormula(elecDice, DiceType.D6), syn / 2, DamageEnergyType.Electricity)
            );
            Rulebook.Trigger(new RuleDealDamage(caster, target, bundle));
        }
    }

    // =========================================================================
    // 9. 配套特化组件
    // =========================================================================

    /// <summary>
    /// 自研「偏好超魔（超正常）」：应用 Metamagic.CompletelyNormal 时法术环位额外再降 1 级。
    /// </summary>
    public class FavoriteMetamagicCompletelyNormalComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleApplyMetamagic>,
        IInitiatorRulebookHandler<RuleCollectMetamagic>
    {
        public void OnEventAboutToTrigger(RuleApplyMetamagic evt)
        {
            if (evt?.AppliedMetamagics == null) return;
            if (evt.AppliedMetamagics.Contains(Metamagic.CompletelyNormal))
            {
                evt.ReduceCost(1);
            }
        }

        public void OnEventDidTrigger(RuleApplyMetamagic evt) { }

        public void OnEventAboutToTrigger(RuleCollectMetamagic evt) { }

        public void OnEventDidTrigger(RuleCollectMetamagic evt) { }
    }

    /// <summary>
    /// 未安装 WorldCrawl 时的至高持久法术回退组件（参考 v3_1_tech_reference.md B.4，零每帧开销）。
    /// 将施法者原本 1–5 分钟的增益法术延长至 25 分钟。
    /// </summary>
    public class SupremeEnduringFallbackComponent :
        UnitFactComponentDelegate,
        IUnitBuffHandler
    {
        private static readonly TimeSpan MinDur = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan MaxDur = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan TargetDur = TimeSpan.FromMinutes(25);

        public void HandleBuffDidAdded(Buff buff)
        {
            if (buff == null || buff.IsPermanent || buff.Owner == null || Owner == null)
                return;
            if (buff.Context?.MaybeCaster != Owner)
                return;
            if (buff.Context.SourceAbility == null || !buff.Context.SourceAbility.IsSpell)
                return;
            if (buff.Blueprint != null && buff.Blueprint.Harmful)
                return;

            var left = buff.TimeLeft;
            if (left >= MinDur && left <= MaxDur)
            {
                buff.SetDuration(TargetDur);
            }
        }

        public void HandleBuffDidRemoved(Buff buff) { }
    }

    public sealed class VisualCortexData
    {
        [JsonProperty] public bool UsedThisCombat;
    }

    /// <summary>
    /// 视觉皮层超算模块 Lv 13+：每场战斗首次武器攻击或远程接触射线伤害自动最大化。
    /// </summary>
    public class VisualCortexFirstStrikeMaxComponent :
        UnitFactComponentDelegate<VisualCortexData>,
        IInitiatorRulebookHandler<RulePrepareDamage>,
        IUnitCombatHandler
    {
        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.UsedThisCombat = false;
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.UsedThisCombat = false;
        }

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (Data.UsedThisCombat || evt?.DamageBundle == null || Owner?.Progression == null)
                return;
            if (Owner.Progression.CharacterLevel < 13)
                return;

            bool isAttackOrRay = evt.ParentRule?.AttackRoll != null;
            if (!isAttackOrRay)
                return;

            Data.UsedThisCombat = true;
            foreach (var dmg in evt.DamageBundle)
            {
                dmg.CalculationType.Set(DamageCalculationType.Maximized, Fact);
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    /// <summary>
    /// 备用纳米心脏：在原版「屹立不倒」触发（施加 LastStandBuffEffect）时额外立即恢复 40% 最大生命。
    /// </summary>
    public class NaniteHeartLastStandBonusComponent :
        UnitFactComponentDelegate,
        IUnitBuffHandler
    {
        private static readonly BlueprintGuid LastStandEffectGuid = BlueprintGuid.Parse("f419534f15255be49a4f0117bc727cad");

        public void HandleBuffDidAdded(Buff buff)
        {
            if (buff?.Owner != Owner || buff?.Blueprint == null || Owner?.Descriptor == null)
                return;
            if (buff.Blueprint.AssetGuid != LastStandEffectGuid)
                return;

            int maxHp = Owner.Descriptor.MaxHP;
            if (maxHp <= 0) return;

            int heal = Math.Max(1, (int)(maxHp * 0.40f));
            Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), heal));
        }

        public void HandleBuffDidRemoved(Buff buff) { }
    }

    /// <summary>
    /// 时序稳态记忆核：使操作系统主动技与电浆射线每日使用次数 +3。
    /// </summary>
    public class MemoryCoreResourceBonusComponent : UnitFactComponentDelegate
    {
        public static int GetBonusUses(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            var feat = MechV3BlueprintFactory.MemoryCoreFeature;
            return (feat != null && unit.HasFact(feat)) ? 3 : 0;
        }
    }

    /// <summary>
    /// 智能弹道链路 Lv 13+：远程攻击无视掩蔽、软掩蔽、友军遮挡与隐蔽（严格限定远程，不影响近战）。
    /// </summary>
    public class SmartBallisticsLv13Component :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleCalculateAttackBonus>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleConcealmentCheck>
    {
        [ThreadStatic]
        private static int _rangedAttackDepth;

        public void OnEventAboutToTrigger(RuleCalculateAttackBonus evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            if (evt.Weapon != null && evt.Weapon.Blueprint.IsRanged)
            {
                evt.IgnoreRangedPenalty = true;
            }
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonus evt) { }

        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt?.Weapon != null && evt.Weapon.Blueprint.IsRanged)
                _rangedAttackDepth++;
        }

        public void OnEventDidTrigger(RuleAttackRoll evt)
        {
            if (evt?.Weapon != null && evt.Weapon.Blueprint.IsRanged && _rangedAttackDepth > 0)
                _rangedAttackDepth--;
        }

        public void OnEventAboutToTrigger(RuleConcealmentCheck evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            if (_rangedAttackDepth <= 0)
                return;
            evt.ModifyMissChance(-100);
        }

        public void OnEventDidTrigger(RuleConcealmentCheck evt) { }
    }

    /// <summary>
    /// 反射神经协同器 Lv 13+：真实免疫措手不及（含先攻未行动与隐身偷袭）与闪避 AC +3。
    /// </summary>
    public class ReflexSynergyLv13Component :
        UnitFactComponentDelegate,
        ITargetRulebookHandler<RuleCalculateAC>,
        ITargetRulebookHandler<RuleAttackRoll>,
        ITargetRulebookHandler<RuleCheckTargetFlatFooted>
    {
        private static readonly Action<RuleCheckTargetFlatFooted, bool> SetIsFlatFooted = BuildFlatFootedSetter();

        private static Action<RuleCheckTargetFlatFooted, bool> BuildFlatFootedSetter()
        {
            var mi = AccessTools.Method(typeof(RuleCheckTargetFlatFooted), "set_IsFlatFooted", new[] { typeof(bool) });
            if (mi == null) return null;
            var pEvt = Expression.Parameter(typeof(RuleCheckTargetFlatFooted), "evt");
            var pVal = Expression.Parameter(typeof(bool), "val");
            return Expression.Lambda<Action<RuleCheckTargetFlatFooted, bool>>(
                Expression.Call(pEvt, mi, pVal), pEvt, pVal).Compile();
        }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            evt.AddModifier(3, Fact, ModifierDescriptor.Dodge);
            evt.ForceFlatFooted = false;
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            evt.ForceFlatFooted = false;
        }

        public void OnEventDidTrigger(RuleAttackRoll evt) { }

        public void OnEventAboutToTrigger(RuleCheckTargetFlatFooted evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            evt.ForceFlatFooted = false;
            evt.IgnoreVisibility = true;
            evt.IgnoreConcealment = true;
        }

        public void OnEventDidTrigger(RuleCheckTargetFlatFooted evt)
        {
            if (evt == null || Owner?.Progression == null || Owner.Progression.CharacterLevel < 13)
                return;
            if (evt.IsFlatFooted && SetIsFlatFooted != null)
                SetIsFlatFooted(evt, false);
        }
    }

    public sealed class MithralPlatingData
    {
        public bool Applied;
    }

    /// <summary>
    /// 青凝钢骨架镀层 Lv 11+：50% 护命与 CMD +6。
    /// </summary>
    public class MithralPlatingLv11Component :
        CachedFactComponent<MithralPlatingData>,
        IMechStatsRefreshable,
        IUnitCombatHandler
    {
        public void RefreshMechStats() => TryApply();

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.Applied = false;
            TryApply();
        }

        protected override void OnTurnOff()
        {
            if (State.Applied && Owner != null)
            {
                Owner.Get<UnitPartFortification>()?.Remove(50);
                Owner.Stats?.AdditionalCMD?.RemoveModifiersFrom(Runtime);
                State.Applied = false;
            }
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) TryApply();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit) { }

        private void TryApply()
        {
            if (State.Applied || Owner?.Progression == null || Owner.Progression.CharacterLevel < 11)
                return;

            Owner.Ensure<UnitPartFortification>().Add(50);
            Owner.Stats?.AdditionalCMD?.AddModifier(6, Runtime, BonusDescriptors.Technology);
            State.Applied = true;
        }
    }

    /// <summary>
    /// 伺服战斗机械臂：常驻力量/敏捷检定 +2。
    /// RulebookEvent.AddModifier(int, EntityFact, ModifierDescriptor) 在 WotR 2.7.0x 中为 Family (protected)，
    /// 此处通过 Expression.Lambda 一次性预编译强类型委托调用，实现零反射开销与零装箱。
    /// </summary>
    public class ServoArmPassiveComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleStatCheck>
    {
        private static readonly Action<Kingmaker.RuleSystem.RulebookEvent, int, Kingmaker.EntitySystem.EntityFact, ModifierDescriptor> CompiledAddModifier =
            BuildAddModifierDelegate();

        private static Action<Kingmaker.RuleSystem.RulebookEvent, int, Kingmaker.EntitySystem.EntityFact, ModifierDescriptor> BuildAddModifierDelegate()
        {
            var mi = AccessTools.Method(
                typeof(Kingmaker.RuleSystem.RulebookEvent),
                "AddModifier",
                new[] { typeof(int), typeof(Kingmaker.EntitySystem.EntityFact), typeof(ModifierDescriptor) });
            if (mi == null)
                return null;

            var pEvt = Expression.Parameter(typeof(Kingmaker.RuleSystem.RulebookEvent), "evt");
            var pVal = Expression.Parameter(typeof(int), "val");
            var pFact = Expression.Parameter(typeof(Kingmaker.EntitySystem.EntityFact), "fact");
            var pDesc = Expression.Parameter(typeof(ModifierDescriptor), "desc");
            var call = Expression.Call(pEvt, mi, pVal, pFact, pDesc);
            return Expression.Lambda<Action<Kingmaker.RuleSystem.RulebookEvent, int, Kingmaker.EntitySystem.EntityFact, ModifierDescriptor>>(
                call, pEvt, pVal, pFact, pDesc).Compile();
        }

        public void OnEventAboutToTrigger(RuleStatCheck evt)
        {
            if (evt == null || CompiledAddModifier == null) return;
            if (evt.StatType == StatType.Strength || evt.StatType == StatType.Dexterity)
            {
                CompiledAddModifier(evt, 2, Fact, BonusDescriptors.Technology);
            }
        }

        public void OnEventDidTrigger(RuleStatCheck evt) { }
    }

    // =========================================================================
    // 10. 老档已学原版神话能力/专长可叠加补偿组件（Ranks = 20）
    // =========================================================================

    /// <summary>
    /// 施法类补偿：每层 CL +1、法术 DC +1、法穿 +2。
    /// </summary>
    public class LegacyCompCasterComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>
    {
        private int Rank => Math.Max(1, Fact.GetRank());

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt)
        {
            if (evt == null) return;
            int r = Rank;
            evt.AddBonusCasterLevel(r, BonusDescriptors.Technology);
            evt.AddBonusDC(r, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(Rank * 2, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }
    }

    public sealed class LegacyMartialData
    {
        public int AppliedHpRank;
    }

    /// <summary>
    /// 物理/防御类补偿：每层 攻击 +2、伤害 +3、AC +2、生命 +20。
    /// </summary>
    public class LegacyCompMartialComponent :
        CachedFactComponent<LegacyMartialData>,
        IMechStatsRefreshable,
        IFeatureRankHandler,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleCalculateAC>
    {
        private int Rank => Math.Max(1, Fact.GetRank());

        public void RefreshMechStats() => SyncHp();

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedHpRank = 0;
            SyncHp();
        }

        protected override void OnTurnOff()
        {
            Owner?.Stats?.HitPoints?.RemoveModifiersFrom(Runtime);
            State.AppliedHpRank = 0;
            base.OnTurnOff();
        }

        public void HandleUnitGainFeatureRank(Feature feature)
        {
            if (feature == Fact)
                SyncHp();
        }

        public void HandleUnitLostFeatureRank(Feature feature)
        {
            if (feature == Fact)
                SyncHp();
        }

        private void SyncHp()
        {
            if (Owner?.Stats?.HitPoints == null) return;
            int r = Rank;
            if (r == State.AppliedHpRank) return;
            Owner.Stats.HitPoints.RemoveModifiersFrom(Runtime);
            Owner.Stats.HitPoints.AddModifier(r * 20, Runtime, BonusDescriptors.Technology);
            State.AppliedHpRank = r;
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(Rank * 2, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt == null) return;
            evt.AddDamageModifier(Rank * 3, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(Rank * 2, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }
    }
}
