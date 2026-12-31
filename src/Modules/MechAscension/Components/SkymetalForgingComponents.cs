using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;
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
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Parts;
using Newtonsoft.Json;
using DCE.Core;

namespace DCE.Modules.MechAscension.Components
{
    internal static class SkymetalHelper
    {
        public static int GetTier(UnitEntityData unit) => Math.Max(1, MechRankHelper.GetSkymetalTier(unit));
        public static int GetMult(UnitEntityData unit) => MechRankHelper.HasOverclockedSkymetalForge(unit) ? 2 : 1;
    }

    // =========================================================================
    // 1. 精金锻体（Adamantine）
    // =========================================================================
    public class AdamantineForgingComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        IInitiatorRulebookHandler<RulePrepareDamage>
    {
        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt == null) return;
            evt.CriticalConfirmationBonus += 4 * SkymetalHelper.GetMult(Owner);
        }

        public void OnEventDidTrigger(RuleAttackRoll evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt == null) return;
            if (SkymetalHelper.GetTier(Owner) >= 2)
            {
                evt.AdditionalCriticalMultiplier.Add(BonusDescriptors.Technology, 1);
            }
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.DamageBundle == null) return;

            int tier = SkymetalHelper.GetTier(Owner);
            int mult = SkymetalHelper.GetMult(Owner);

            foreach (var dmg in evt.DamageBundle)
            {
                if (dmg is PhysicalDamage phys)
                {
                    phys.AddMaterial(PhysicalDamageMaterial.Adamantite);
                    if (tier >= 2)
                        phys.IgnoreReduction = true;
                }
            }

            if (tier >= 3 && evt.Target != null && evt.Target.IsEnemy(Owner) && evt.ParentRule?.AttackRoll != null)
            {
                var piercing = new PhysicalDamage(new ModifiableDiceFormula(new DiceFormula(0, DiceType.Zero)), 12 * mult, PhysicalDamageForm.Piercing)
                {
                    IgnoreReduction = true
                };
                evt.Add(piercing);
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    public sealed class InubrixData
    {
        [JsonProperty] public int RoundsInCombat;
    }

    // =========================================================================
    // 2. 虚铅锻体（Inubrix）：超限/满载改为真正按接触防御等级（Touch AC）结算
    // =========================================================================
    public class InubrixForgingComponent :
        UnitFactComponentDelegate<InubrixData>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleConcealmentCheck>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IUnitCombatHandler,
        IUnitNewCombatRoundHandler
    {
        private static readonly Action<RuleAttackRoll, AttackType> SetAttackType = BuildAttackTypeSetter();

        private static Action<RuleAttackRoll, AttackType> BuildAttackTypeSetter()
        {
            var mi = AccessTools.Method(typeof(RuleAttackRoll), "set_AttackType", new[] { typeof(AttackType) });
            if (mi == null) return null;
            var pEvt = Expression.Parameter(typeof(RuleAttackRoll), "evt");
            var pVal = Expression.Parameter(typeof(AttackType), "val");
            return Expression.Lambda<Action<RuleAttackRoll, AttackType>>(
                Expression.Call(pEvt, mi, pVal), pEvt, pVal).Compile();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.RoundsInCombat = 1;
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.RoundsInCombat = 0;
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit == Owner) Data.RoundsInCombat++;
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(4 * SkymetalHelper.GetMult(Owner), Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleConcealmentCheck evt)
        {
            if (evt == null) return;
            int tier = SkymetalHelper.GetTier(Owner);
            evt.ModifyMissChance(tier >= 2 ? -100 : -20);
        }

        public void OnEventDidTrigger(RuleConcealmentCheck evt) { }

        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt?.Weapon == null || SetAttackType == null) return;
            int tier = SkymetalHelper.GetTier(Owner);
            bool useTouch = tier >= 3 ||
                (tier >= 2 && ((Owner != null && Owner.IsInCombat && Data.RoundsInCombat <= 3) || MechRankHelper.IsOsBurstActive(Owner)));
            if (!useTouch)
                return;

            // 与原版剑圣「次元斩」一致：无视盔甲、盾牌与天生护甲，按接触防御等级结算命中与重击确认
            if (evt.AttackType == AttackType.Melee)
                SetAttackType(evt, AttackType.Touch);
            else if (evt.AttackType == AttackType.Ranged)
                SetAttackType(evt, AttackType.RangedTouch);
        }

        public void OnEventDidTrigger(RuleAttackRoll evt) { }
    }

    // =========================================================================
    // 3. 漠石锻体（炙热/极寒 Siccatite）
    // =========================================================================
    public class SiccatiteForgingComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RulePrepareDamage>,
        ITargetRulebookHandler<RuleCalculateDamage>
    {
        public DamageEnergyType EnergyType = DamageEnergyType.Fire;

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt == null || evt.Target == null || !evt.Target.IsEnemy(Owner))
                return;

            int tier = SkymetalHelper.GetTier(Owner);
            int mult = SkymetalHelper.GetMult(Owner);

            int dice = (tier == 1 ? 2 : (tier == 2 ? 4 : 6)) * mult;
            int flat = tier == 1 ? 4 * mult : 0;

            var bonus = new EnergyDamage(new DiceFormula(dice, DiceType.D6), flat, EnergyType)
            {
                IgnoreReduction = true
            };
            if (tier >= 2)
                bonus.ResetDecline();
            evt.Add(bonus);

            // 同属性武器/法术穿透抗性→免疫，并在满载时每骰 +2×mult 伤害
            if (evt.DamageBundle != null)
            {
                foreach (var dmg in evt.DamageBundle)
                {
                    if (dmg is EnergyDamage ed && ed.EnergyType == EnergyType)
                    {
                        ed.IgnoreReduction = true;
                        if (tier >= 2)
                            ed.ResetDecline();
                        if (tier >= 3)
                        {
                            int rolls = ed.Dice.ModifiedValue.Rolls;
                            if (rolls > 0)
                                ed.AddModifier(rolls * 2 * mult, Fact);
                        }
                    }
                }
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt?.ParentRule?.DamageBundle == null) return;

            int tier = SkymetalHelper.GetTier(Owner);
            int mult = SkymetalHelper.GetMult(Owner);
            int resist = tier >= 2 ? 9999 : 30 * mult;

            foreach (var dmg in evt.ParentRule.DamageBundle)
            {
                if (dmg is EnergyDamage ed && ed.EnergyType == EnergyType)
                {
                    if (tier >= 2)
                        ed.AddDecline(new DamageDecline(DamageDeclineType.Total, Fact));
                    else if (!ed.IgnoreReduction)
                        ed.SetReductionBecauseResistance(resist, Fact);
                }
            }
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt) { }
    }

    public sealed class DjezetData
    {
        [JsonProperty] public int FreeEmpowerUsed;
        [JsonProperty] public int FreeQuickenUsed;
        public int InSrCheckDepth;
        public AutoMetamagic AutoQuicken;
        public bool AutoQuickenRegistered;
    }

    // =========================================================================
    // 4. 血汞锻体（Djezet）
    // =========================================================================
    public class DjezetForgingComponent :
        UnitFactComponentDelegate<DjezetData>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleCastSpell>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleRollD20>,
        IInitiatorRulebookHandler<RulePrepareDamage>,
        IUnitCombatHandler
    {
        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            SyncAutoQuicken();
        }

        protected override void OnTurnOff()
        {
            Data.InSrCheckDepth = 0;
            RemoveAutoQuicken();
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.FreeEmpowerUsed = 0;
                Data.FreeQuickenUsed = 0;
                Data.InSrCheckDepth = 0;
                SyncAutoQuicken();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.FreeEmpowerUsed = 0;
                Data.FreeQuickenUsed = 0;
                Data.InSrCheckDepth = 0;
                SyncAutoQuicken();
            }
        }

        private void SyncAutoQuicken()
        {
            if (Owner == null) return;
            int tier = SkymetalHelper.GetTier(Owner);
            int maxQuicken = tier >= 3 ? 3 : (tier == 2 ? 2 : 0);
            bool shouldActive = Owner.IsInCombat && maxQuicken > 0 && Data.FreeQuickenUsed < maxQuicken;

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
            if (evt == null) return;
            int tier = SkymetalHelper.GetTier(Owner);
            int mult = SkymetalHelper.GetMult(Owner);
            int clDc = (tier == 1 ? 2 : (tier == 2 ? 3 : 4)) * mult;

            evt.AddBonusCasterLevel(clDc, BonusDescriptors.Technology);
            evt.AddBonusDC(clDc, BonusDescriptors.Technology);

            // 仅战斗中挂载免费强效（超限与满载均生效），绝不在此处递增配额
            if (Owner == null || !Owner.IsInCombat)
                return;
            if (evt.Spell == null || !evt.Spell.IsSpell || evt.Spell.IsCantrip)
                return;

            if (tier >= 2 && Data.FreeEmpowerUsed < 2 && !evt.HasMetamagic(Metamagic.Empower))
            {
                evt.AddMetamagic(Metamagic.Empower);
            }
        }

        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleCastSpell evt) { }

        public void OnEventDidTrigger(RuleCastSpell evt)
        {
            var spell = evt?.Spell;
            var bp = spell?.Blueprint;
            if (Owner == null || !Owner.IsInCombat || bp == null || !bp.IsSpell || bp.IsCantrip || spell.SourceItem != null)
                return;

            int tier = SkymetalHelper.GetTier(Owner);
            var ownMeta = spell.MetamagicData;
            if (tier >= 2 && Data.FreeEmpowerUsed < 2 && (ownMeta == null || !ownMeta.Has(Metamagic.Empower)))
            {
                Data.FreeEmpowerUsed++;
            }

            if (Data.AutoQuickenRegistered && FreeQuickenCoordinator.TryConsumeForCast(evt, Owner))
            {
                Data.FreeQuickenUsed++;
                SyncAutoQuicken();
            }
        }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(4 * SkymetalHelper.GetMult(Owner), BonusDescriptors.Technology);
            if (SkymetalHelper.GetTier(Owner) >= 2)
                Data.InSrCheckDepth++;
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt)
        {
            if (Data.InSrCheckDepth > 0)
                Data.InSrCheckDepth--;
        }

        public void OnEventAboutToTrigger(RuleRollD20 evt)
        {
            if (evt == null || Data.InSrCheckDepth <= 0)
                return;
            // 原生双骰取高：真正影响法术穿透判定并记录战斗日志
            evt.AddReroll(1, takeBest: true, Fact);
        }

        public void OnEventDidTrigger(RuleRollD20 evt) { }

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.DamageBundle == null || SkymetalHelper.GetTier(Owner) < 3) return;
            if (evt.ParentRule?.SourceAbility == null || !evt.ParentRule.SourceAbility.IsSpell) return;

            int mult = SkymetalHelper.GetMult(Owner);
            foreach (var dmg in evt.DamageBundle)
            {
                int rolls = dmg.Dice.ModifiedValue.Rolls;
                if (rolls > 0)
                    dmg.AddModifier(rolls * 2 * mult, Fact);
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    public sealed class NoqualData
    {
        [JsonProperty] public HashSet<string> DispelledTargetsThisRound = new HashSet<string>(StringComparer.Ordinal);
        public int SrEntryId = -1;
        public int AppliedSr = -1;
    }

    // =========================================================================
    // 5. 无缺晶锻体（Noqual）
    // =========================================================================
    public class NoqualForgingComponent :
        UnitFactComponentDelegate<NoqualData>,
        IMechStatsRefreshable,
        ITargetRulebookHandler<RuleSavingThrow>,
        IInitiatorRulebookHandler<RulePrepareDamage>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IUnitNewCombatRoundHandler,
        IUnitCombatHandler
    {
        private static readonly FieldInfo FieldDispelCasterLevel = AccessTools.Field(typeof(RuleDispelMagic), "<CasterLevel>k__BackingField");

        public void RefreshMechStats() => RefreshSr();

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            Data.SrEntryId = -1;
            Data.AppliedSr = -1;
            RefreshSr();
        }

        protected override void OnTurnOff()
        {
            if (Owner != null && Data.SrEntryId >= 0)
            {
                Owner.Get<UnitPartSpellResistance>()?.Remove(Data.SrEntryId);
                Data.SrEntryId = -1;
                Data.AppliedSr = -1;
            }
            Data.DispelledTargetsThisRound.Clear();
            base.OnTurnOff();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.DispelledTargetsThisRound.Clear();
                RefreshSr();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
                Data.DispelledTargetsThisRound.Clear();
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit == Owner)
                Data.DispelledTargetsThisRound.Clear();
        }

        private void RefreshSr()
        {
            if (Owner?.Progression == null) return;
            int tier = SkymetalHelper.GetTier(Owner);
            int baseSr = tier >= 3 ? 18 : 14;
            int desired = baseSr * SkymetalHelper.GetMult(Owner) + Owner.Progression.CharacterLevel;
            if (desired == Data.AppliedSr && Data.SrEntryId >= 0) return;

            var part = Owner.Ensure<UnitPartSpellResistance>();
            if (Data.SrEntryId >= 0) part.Remove(Data.SrEntryId);
            Data.SrEntryId = part.AddResistance(desired, Fact.UniqueId, null, null, null);
            Data.AppliedSr = desired;
        }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt?.Reason?.Context?.SourceAbility != null && evt.Reason.Context.SourceAbility.IsSpell)
            {
                evt.AddModifier(4 * SkymetalHelper.GetMult(Owner), Fact, BonusDescriptors.Technology);
            }
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.Target == null || evt.DamageBundle == null || !evt.Target.IsEnemy(Owner))
                return;

            bool isCaster = false;
            foreach (var _ in evt.Target.Spellbooks)
            {
                isCaster = true;
                break;
            }

            if (isCaster || evt.Target.IsSummoned())
            {
                int pct = 25 * SkymetalHelper.GetMult(Owner);
                foreach (var dmg in evt.DamageBundle)
                {
                    dmg.BonusPercent += pct;
                }
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }

        public void OnEventAboutToTrigger(RuleAttackRoll evt) { }

        public void OnEventDidTrigger(RuleAttackRoll evt)
        {
            if (evt == null || !evt.IsHit) return;
            TryAutoDispel(evt.Target);
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (evt == null || evt.Result <= 0 || evt.SourceAbility == null || !evt.SourceAbility.IsSpell) return;
            TryAutoDispel(evt.Target);
        }

        private bool IsEnemyBuffSource(UnitEntityData source, UnitEntityData target)
        {
            // IsAlly also recognises the party's summoned creatures.
            return source != null && !Owner.IsAlly(source) && (source == target || target.IsAlly(source));
        }

        private void TryAutoDispel(UnitEntityData target)
        {
            if (target == null || !target.IsEnemy(Owner) || target.Descriptor?.State == null || target.Descriptor.State.IsDead)
                return;

            int tier = SkymetalHelper.GetTier(Owner);
            if (tier < 2)
                return;

            if (!Data.DispelledTargetsThisRound.Add(target.UniqueId))
                return;

            Buff best = null;
            int bestCl = -1;
            foreach (var b in target.Buffs.Enumerable)
            {
                if (b == null || b.IsNotDispelable || !b.Blueprint.IsFromSpell || b.Blueprint.Harmful)
                    continue;
                // Some control spells (e.g. Overwhelming Presence) lack the Harmful flag.
                // A child effect can name the victim as caster, so check the original cast too.
                var context = b.Context;
                var original = context?.SourceAbilityContext?.MaybeCaster;
                var source = context?.MaybeCaster ?? original;
                if (!IsEnemyBuffSource(source, target) ||
                    (original != null && original != source && !IsEnemyBuffSource(original, target)))
                    continue;

                int buffCl = context?.Params?.CasterLevel ?? 0;
                if (buffCl > bestCl)
                {
                    bestCl = buffCl;
                    best = b;
                }
            }

            if (best == null)
                return;

            int mult = SkymetalHelper.GetMult(Owner);
            int cl = Math.Max(Owner.Progression.CharacterLevel, MechRankHelper.GetAscensionTier(Owner) * 3);
            var dispel = new RuleDispelMagic(Owner, target, best, RuleDispelMagic.CheckType.CasterLevel, StatType.Unknown, null)
            {
                Bonus = (tier >= 3 ? 8 : 4) * mult
            };
            FieldDispelCasterLevel?.SetValue(dispel, cl);
            Rulebook.Trigger(dispel);

            if (tier >= 3 && dispel.Success && MechV3BlueprintFactory.NoqualDispelSurgeBuff != null)
            {
                Owner.Buffs.AddBuff(MechV3BlueprintFactory.NoqualDispelSurgeBuff, Owner, TimeSpan.FromSeconds(12)); // 2 轮
            }
        }
    }

    public class NoqualDispelSurgeBuffComponent :
        UnitBuffComponentDelegate,
        IInitiatorRulebookHandler<RulePrepareDamage>
    {
        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.DamageBundle == null) return;
            int pct = 20 * SkymetalHelper.GetMult(Owner);
            foreach (var dmg in evt.DamageBundle)
            {
                dmg.BonusPercent += pct;
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    // =========================================================================
    // 6. 渊铀锻体（Abysium）
    // =========================================================================
    public class AbysiumForgingComponent :
        UnitFactComponentDelegate,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleDealDamage>
    {
        public void OnEventAboutToTrigger(RuleAttackRoll evt) { }

        public void OnEventDidTrigger(RuleAttackRoll evt)
        {
            if (evt == null || !evt.IsHit) return;
            ApplyRadiation(evt.Target);
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (evt == null || evt.Result <= 0 || evt.IsDot || AbysiumRadiationDebuffComponent.InRadiationDot)
                return;
            // 仅武器攻击或主动法术/能力施加辐射，严防自身辐射 DoT 反向自刷新成无限死循环
            if (evt.AttackRoll == null && evt.SourceAbility == null)
                return;
            ApplyRadiation(evt.Target);
        }

        private void ApplyRadiation(UnitEntityData target)
        {
            var debuff = MechV3BlueprintFactory.AbysiumRadiationDebuff;
            if (debuff == null || target == null || !target.IsEnemy(Owner) || target.Descriptor?.State == null || target.Descriptor.State.IsDead)
                return;
            target.Buffs.AddBuff(debuff, Owner, TimeSpan.FromSeconds(24)); // 4 轮
        }
    }

    public sealed class AbysiumDebuffData
    {
        public int AppliedTier = -1;
        public int AppliedMult = -1;
    }

    public class AbysiumRadiationDebuffComponent :
        CachedBuffComponent<AbysiumDebuffData>,
        ITickEachRound,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>
    {
        private static readonly Action<RuleDealDamage, bool> SetRuleIsDot = BuildIsDotSetter();

        [ThreadStatic]
        internal static bool InRadiationDot;

        private static Action<RuleDealDamage, bool> BuildIsDotSetter()
        {
            var mi = AccessTools.Method(typeof(RuleDealDamage), "set_IsDot", new[] { typeof(bool) });
            if (mi == null) return null;
            var pEvt = Expression.Parameter(typeof(RuleDealDamage), "evt");
            var pVal = Expression.Parameter(typeof(bool), "val");
            return Expression.Lambda<Action<RuleDealDamage, bool>>(
                Expression.Call(pEvt, mi, pVal), pEvt, pVal).Compile();
        }

        private static readonly StatType[] SixStats =
        {
            StatType.Strength, StatType.Dexterity, StatType.Constitution,
            StatType.Intelligence, StatType.Wisdom, StatType.Charisma
        };

        private UnitEntityData SourceUnit => Buff?.Context?.MaybeCaster;

        private int GetTier()
        {
            var c = SourceUnit;
            return c != null ? SkymetalHelper.GetTier(c) : 1;
        }

        private int GetMult()
        {
            var c = SourceUnit;
            return c != null ? SkymetalHelper.GetMult(c) : 1;
        }

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedTier = -1;
            State.AppliedMult = -1;
            SyncConditionalModifiers();
        }

        protected override void OnTurnOff()
        {
            ClearConditionalModifiers();
            base.OnTurnOff();
        }

        private void SyncConditionalModifiers()
        {
            if (Owner?.Stats == null) return;
            int tier = GetTier();
            int mult = GetMult();
            if (tier == State.AppliedTier && mult == State.AppliedMult)
                return;

            ClearConditionalModifiers();
            if (tier >= 2)
                Owner.Descriptor?.State?.AddCondition(UnitCondition.Sickened, Buff, null);
            if (tier >= 3)
            {
                int pen = -4 * mult;
                for (int i = 0; i < SixStats.Length; i++)
                {
                    Owner.Stats.GetStat(SixStats[i])?.AddModifier(pen, Runtime, ModifierDescriptor.Penalty);
                }
            }
            State.AppliedTier = tier;
            State.AppliedMult = mult;
        }

        private void ClearConditionalModifiers()
        {
            if (Owner == null) return;
            if (State.AppliedTier >= 2)
                Owner.Descriptor?.State?.RemoveCondition(UnitCondition.Sickened, null);
            if (State.AppliedTier >= 3 && Owner.Stats != null)
            {
                for (int i = 0; i < SixStats.Length; i++)
                {
                    Owner.Stats.GetStat(SixStats[i])?.RemoveModifiersFrom(Runtime);
                }
            }
            State.AppliedTier = -1;
            State.AppliedMult = -1;
        }

        void ITickEachRound.OnNewRound()
        {
            if (Owner == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            SyncConditionalModifiers();
            int tier = GetTier();
            if (tier < 2)
                return;

            int acidDmg = 12 * GetMult();
            var caster = SourceUnit ?? Owner;
            var dmg = new EnergyDamage(new DiceFormula(0, DiceType.Zero), acidDmg, DamageEnergyType.Acid);
            var rule = new RuleDealDamage(caster, Owner, new DamageBundle(dmg));
            SetRuleIsDot?.Invoke(rule, true);
            InRadiationDot = true;
            try
            {
                Rulebook.Trigger(rule);
            }
            finally
            {
                InRadiationDot = false;
            }
        }

        private int PenaltyValue()
        {
            int tier = GetTier();
            int basePen = tier == 1 ? 2 : (tier == 2 ? 4 : 5);
            return -basePen * GetMult();
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(PenaltyValue(), Fact, ModifierDescriptor.Penalty);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(PenaltyValue(), Fact, ModifierDescriptor.Penalty);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt == null) return;
            evt.AddModifier(PenaltyValue(), Fact, ModifierDescriptor.Penalty);

            // 满载态：对抗施加者豁免掷两次取低
            if (GetTier() >= 3 && SourceUnit != null && evt.Reason?.Caster == SourceUnit)
            {
                evt.SetRollTwiceDisadvantage(Fact);
            }
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }
    }

    internal static class SavingThrowHelper
    {
        public static void SetRollTwiceDisadvantage(this RuleSavingThrow evt, Kingmaker.EntitySystem.EntityFact fact)
        {
            // 利用 WotR 原生 PersistentSpell 属性（同样执行双骰取低）避免外部反射
            // 若外部需要区分，可再配合 RuleRollD20 钩子；此处原生实现零分配且完整记录日志
            evt.PersistentSpell = true;
        }
    }

    public sealed class HoracalcumForgingData
    {
        [JsonProperty] public int RoundsInCombat;
        public int AppliedMult = -1;
        public AutoMetamagic AutoQuicken;
        public bool AutoQuickenRegistered;
    }

    // =========================================================================
    // 7. 时铜锻体（Horacalcum）
    // =========================================================================
    public class HoracalcumForgingComponent :
        UnitFactComponentDelegate<HoracalcumForgingData>,
        IMechStatsRefreshable,
        IInitiatorRulebookHandler<RuleCalculateAttacksCount>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RulePrepareDamage>,
        IUnitCombatHandler,
        IUnitNewCombatRoundHandler
    {
        public void RefreshMechStats()
        {
            RefreshStatic();
            SyncRound1Quicken();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.RoundsInCombat = 1;
                RefreshStatic();
                SyncRound1Quicken();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.RoundsInCombat = 0;
                RemoveAutoQuicken();
            }
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.RoundsInCombat++;
                SyncRound1Quicken();
            }
        }

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            Data.AppliedMult = -1;
            RefreshStatic();
            SyncRound1Quicken();
        }

        protected override void OnTurnOff()
        {
            RemoveAutoQuicken();
            Owner?.Stats?.Initiative?.RemoveModifiersFrom(Runtime);
            Owner?.Stats?.Speed?.RemoveModifiersFrom(Runtime);
            Data.AppliedMult = -1;
            base.OnTurnOff();
        }

        private void SyncRound1Quicken()
        {
            if (Owner == null) return;
            bool shouldActive = Owner.IsInCombat && Data.RoundsInCombat == 1 && SkymetalHelper.GetTier(Owner) >= 3;
            FreeQuickenCoordinator.SetInfinite(Owner, shouldActive);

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
            FreeQuickenCoordinator.SetInfinite(Owner, false);
            if (Data.AutoQuickenRegistered && Owner != null && Data.AutoQuicken != null)
            {
                Owner.Get<UnitPartSpecialMetamagic>()?.Remove(Fact, Data.AutoQuicken);
                Data.AutoQuickenRegistered = false;
            }
        }

        private void RefreshStatic()
        {
            if (Owner?.Stats == null) return;
            int mult = SkymetalHelper.GetMult(Owner);
            if (mult == Data.AppliedMult) return;

            Owner.Stats.Initiative?.RemoveModifiersFrom(Runtime);
            Owner.Stats.Initiative?.AddModifier(4 * mult, Runtime, BonusDescriptors.Technology);
            Owner.Stats.Speed?.RemoveModifiersFrom(Runtime);
            Owner.Stats.Speed?.AddModifier(15 * mult, Runtime, BonusDescriptors.Technology);
            Data.AppliedMult = mult;
        }

        public void OnEventAboutToTrigger(RuleCalculateAttacksCount evt)
        {
            if (evt == null) return;
            // 基础态常驻加速（haste = true）；超限态额外再叠加 1 次独立满 BAB 攻击（haste = false）
            evt.AddExtraAttacks(1, haste: true, penalized: false, weapon: null);
            if (SkymetalHelper.GetTier(Owner) >= 2)
            {
                evt.AddExtraAttacks(1, haste: false, penalized: false, weapon: null);
            }
        }

        public void OnEventDidTrigger(RuleCalculateAttacksCount evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            int mult = SkymetalHelper.GetMult(Owner);
            int bonus = SkymetalHelper.GetTier(Owner) >= 2 ? 3 * mult : 1;
            evt.AddModifier(bonus, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            int mult = SkymetalHelper.GetMult(Owner);
            int bonus = SkymetalHelper.GetTier(Owner) >= 2 ? 3 * mult : 1;
            evt.AddModifier(bonus, Fact, ModifierDescriptor.Dodge);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt == null || Data.RoundsInCombat != 1 || SkymetalHelper.GetTier(Owner) < 3)
                return;
            if (evt.ParentRule?.AttackRoll == null || evt.Target == null || !evt.Target.IsEnemy(Owner))
                return;

            int mult = SkymetalHelper.GetMult(Owner);
            int tier = Math.Max(1, MechRankHelper.GetAscensionTier(Owner));
            // 首轮物理攻击附加额外震荡伤（Force，按阶层与超限熔炉放大）
            var shock = new ForceDamage(new ModifiableDiceFormula(new DiceFormula(2 * tier * mult, DiceType.D6)), 0);
            evt.Add(shock);
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }
}
