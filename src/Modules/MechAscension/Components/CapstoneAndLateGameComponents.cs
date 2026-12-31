using System;
using System.Collections.Generic;
using Kingmaker;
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
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Newtonsoft.Json;
using DCE.Core;

namespace DCE.Modules.MechAscension.Components
{
    internal static class DamageConversionHelper
    {
        [ThreadStatic]
        private static bool _converting;

        /// <summary>
        /// 在 RuleCalculateDamage.OnEventDidTrigger 中按比例实现纯力场穿透转译。
        /// 数学恒等式：不篡改原 DamageValue 的减免基准，而是将实际被 DR/抗性/免疫挡掉的伤害按 percent%
        /// 追加为无视减免的 ForceDamage 穿透份量，确保：
        /// - 无减免时总伤完全守恒（零膨胀）；
        /// - 有减免/抗性/免疫时，与「X% 纯力场 + (1-X)% 原伤害」的最终结算值严格等价；
        /// - 零额外 Rulebook 触发，绝对防递归。
        /// </summary>
        public static void ConvertPercentToForce(RuleCalculateDamage evt, int percent, Kingmaker.EntitySystem.EntityFact fact)
        {
            if (_converting || evt?.CalculatedDamage == null || percent <= 0 || percent > 100)
                return;

            _converting = true;
            try
            {
                var list = evt.CalculatedDamage;
                int count = list.Count;
                int totalBypass = 0;

                for (int i = 0; i < count; i++)
                {
                    var dv = list[i];
                    if (dv.Source == null) continue;
                    if (dv.Source is ForceDamage) continue;
                    if (dv.Source is EnergyDamage ed && ed.EnergyType == DamageEnergyType.Unholy) continue;

                    int reduction = dv.Reduction;
                    if (reduction <= 0) continue;

                    int bypass = (reduction * percent) / 100;
                    if (bypass > 0)
                        totalBypass += bypass;
                }

                if (totalBypass > 0)
                {
                    var forceDmg = new ForceDamage(new ModifiableDiceFormula(new DiceFormula(0, DiceType.Zero)), totalBypass)
                    {
                        IgnoreReduction = true
                    };
                    forceDmg.ResetDecline();
                    list.Add(new DamageValue(forceDmg, 0, totalBypass, totalBypass, 1f));
                }
            }
            finally
            {
                _converting = false;
            }
        }

        public static void ApplyEnergyResist(RuleCalculateDamage evt, int resist, Kingmaker.EntitySystem.EntityFact fact)
        {
            if (evt?.ParentRule?.DamageBundle == null || resist <= 0) return;
            foreach (var dmg in evt.ParentRule.DamageBundle)
            {
                if (dmg is EnergyDamage ed && !ed.IgnoreReduction)
                {
                    if (ed.EnergyType == DamageEnergyType.Fire ||
                        ed.EnergyType == DamageEnergyType.Cold ||
                        ed.EnergyType == DamageEnergyType.Electricity ||
                        ed.EnergyType == DamageEnergyType.Acid ||
                        ed.EnergyType == DamageEnergyType.Sonic)
                    {
                        ed.SetReductionBecauseResistance(resist, fact);
                    }
                }
            }
        }
    }

    // =========================================================================
    // 1. 卡桑德莉「神圣号超载矩阵」（对齐 DLC1 天命所归：标准动作、每日 1 次、10 分钟 + 前 3 轮峰值）
    // =========================================================================

    public class ContextActionApplyDivinityMatrixV3Party : ContextAction
    {
        public override string GetCaption() => "Apply Divinity Overload Matrix v3 to party";

        public override void RunAction()
        {
            var caster = Context?.MaybeCaster;
            var party = Game.Instance?.Player?.Party;
            var auraBuff = MechV3BlueprintFactory.DivinityMatrixV3AuraBuff;
            var peakBuff = MechV3BlueprintFactory.DivinityMatrixV3PeakBuff;
            if (caster == null || party == null || auraBuff == null)
                return;

            var auraDur = TimeSpan.FromMinutes(10);
            var peakDur = TimeSpan.FromSeconds(18); // 3 轮

            for (int i = 0; i < party.Count; i++)
            {
                var ally = party[i];
                if (ally == null || ally.Descriptor?.State == null || ally.Descriptor.State.IsDead)
                    continue;

                ally.Buffs.AddBuff(auraBuff, caster, auraDur);
                if (peakBuff != null)
                    ally.Buffs.AddBuff(peakBuff, caster, peakDur);
            }
        }
    }

    /// <summary>
    /// 10 分钟光环：攻击/伤害/AC/豁免/法穿/DC +4、DR 10/-、全元素抗性 20。
    /// </summary>
    public class DivinityMatrixV3AuraBuffComponent :
        UnitBuffComponentDelegate,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        ITargetRulebookHandler<RuleCalculateDamage>
    {
        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt) => evt?.AddDamageModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt) => evt?.AddSpellPenetration(4, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt) => evt?.AddBonusDC(4, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt?.ParentRule?.DamageBundle == null) return;
            DamageConversionHelper.ApplyEnergyResist(evt, 20, Fact);
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt) { }
    }

    /// <summary>
    /// 前 3 轮峰值：武器与法术伤害全最大化且无视伤害减免与元素抗性/免疫。
    /// </summary>
    public class DivinityMatrixV3PeakBuffComponent :
        UnitBuffComponentDelegate,
        IInitiatorRulebookHandler<RulePrepareDamage>
    {
        public void OnEventAboutToTrigger(RulePrepareDamage evt)
        {
            if (evt?.DamageBundle == null) return;
            foreach (var dmg in evt.DamageBundle)
            {
                dmg.CalculationType.Set(DamageCalculationType.Maximized, Fact);
                dmg.IgnoreReduction = true;
                dmg.ResetDecline();
            }
        }

        public void OnEventDidTrigger(RulePrepareDamage evt) { }
    }

    // =========================================================================
    // 2. 超限天陨熔炉（DR 15/-、全元素抗性 35、所有伤害无视 50% 剩余元素抗性）
    // =========================================================================
    public class OverclockedSkymetalForgeComponent :
        UnitFactComponentDelegate,
        ITargetRulebookHandler<RuleCalculateDamage>,
        IInitiatorRulebookHandler<RuleCalculateDamage>
    {
        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt == null) return;
            if (evt.Target == Owner && evt.ParentRule?.DamageBundle != null)
            {
                DamageConversionHelper.ApplyEnergyResist(evt, 35, Fact);
            }
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt)
        {
            if (evt?.Initiator != Owner || evt.CalculatedDamage == null)
                return;

            // 无视目标 50% 剩余抗性/减免（覆盖物理 DR 与元素抗性，严格排除完全免疫）
            var list = evt.CalculatedDamage;
            int count = list.Count;
            int totalRefund = 0;

            for (int i = 0; i < count; i++)
            {
                var dv = list[i];
                if (dv.Source == null || dv.Source.IgnoreReduction)
                    continue;
                if (dv.Source.Immune || dv.Source.Decline.Value == DamageDeclineType.Total)
                    continue;

                int raw = dv.ValueWithoutReduction;
                int red = dv.Reduction;
                if (raw <= 0 || red <= 0 || red >= raw)
                    continue;

                int refund = red / 2;
                if (refund > 0)
                    totalRefund += refund;
            }

            if (totalRefund > 0)
            {
                var bypassDmg = new ForceDamage(new ModifiableDiceFormula(new DiceFormula(0, DiceType.Zero)), totalRefund)
                {
                    IgnoreReduction = true
                };
                bypassDmg.ResetDecline();
                list.Add(new DamageValue(bypassDmg, 0, totalRefund, totalRefund, 1f));
            }
        }
    }

    public sealed class KillTrackData
    {
        [JsonProperty] public HashSet<string> KilledIds = new HashSet<string>(StringComparer.Ordinal);
    }

    internal static class KillBlastHelper
    {
        public const float BlastRadiusMeters = 3.5f;

        /// <summary>
        /// 共用击杀爆裂（武器与施法击杀均触发，按战斗内 KilledIds 严格去重，防连锁重入与重复结算）。
        /// </summary>
        public static void TryTriggerKillBlast(
            UnitEntityData owner,
            RuleDealDamage evt,
            HashSet<string> killedIds,
            int dmgVal,
            bool useForceDamage)
        {
            if (dmgVal <= 0 || killedIds == null || evt?.Target == null || evt.Result <= 0 || owner == null || !owner.IsInCombat)
                return;
            if (!evt.Target.IsEnemy(owner) || evt.Target.Descriptor == null)
                return;
            if (evt.Target.Descriptor.HPLeft > 0 || !killedIds.Add(evt.Target.UniqueId))
                return;

            var units = Game.Instance?.State?.Units;
            if (units == null) return;

            foreach (var u in units)
            {
                if (u == null || u == evt.Target || !u.IsInGame || u.Descriptor?.State == null || u.Descriptor.State.IsDead)
                    continue;
                if (!u.IsEnemy(owner))
                    continue;
                if (u.DistanceTo(evt.Target) <= BlastRadiusMeters)
                {
                    BaseDamage blast = useForceDamage
                        ? (BaseDamage)new ForceDamage(new ModifiableDiceFormula(new DiceFormula(0, DiceType.Zero)), dmgVal)
                        {
                            IgnoreReduction = true
                        }
                        : new EnergyDamage(new DiceFormula(0, DiceType.Zero), dmgVal, DamageEnergyType.Unholy)
                        {
                            IgnoreReduction = true
                        };
                    Rulebook.Trigger(new RuleDealDamage(owner, u, new DamageBundle(blast)));
                }
            }
        }
    }

    // =========================================================================
    // 3. 第 4 章「深渊血肉超频」（参考恶魔移植：高风险高回报）
    // =========================================================================
    public class Act4AbyssOverclockComponent :
        UnitFactComponentDelegate<KillTrackData>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleCalculateDamage>,
        ITargetRulebookHandler<RuleCalculateDamage>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IUnitNewCombatRoundHandler,
        IUnitCombatHandler
    {
        private const float BlastRadiusMeters = 3.5f;

        private bool IsPurified => MechRankHelper.HasAct5Harmony(Owner);

        protected override void OnDeactivate()
        {
            ClearMadness();
            Data.KilledIds.Clear();
            base.OnDeactivate();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.KilledIds.Clear();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit != Owner) return;
            Data.KilledIds.Clear();
            ClearMadness();
        }

        private void ClearMadness()
        {
            if (Owner == null) return;
            var madness = MechV3BlueprintFactory.Act4AbyssMadnessBuff;
            if (madness != null && Owner.Buffs.HasFact(madness))
                Owner.Buffs.RemoveFact(madness);

            var enraged = MechV3BlueprintFactory.SongOfDiscordEnragedBuff;
            if (enraged != null && Owner.Buffs.HasFact(enraged))
                Owner.Buffs.RemoveFact(enraged);
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit != Owner || Owner?.Descriptor == null)
                return;

            if (IsPurified)
            {
                ClearMadness();
                return;
            }

            if (!Owner.IsInCombat)
                return;

            int maxHp = Owner.Descriptor.MaxHP;
            if (maxHp <= 0) return;

            if (Owner.Descriptor.HPLeft * 100 <= maxHp * 25)
            {
                // 使用引擎原生 2 轮 Buff 管理狂乱 + 禁施法 + 脱战清除，确保跨存读档 100% 安全
                var madness = MechV3BlueprintFactory.Act4AbyssMadnessBuff;
                if (madness != null)
                {
                    Owner.Buffs.AddBuff(madness, Owner, TimeSpan.FromSeconds(12));
                }
            }
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (IsPurified || Owner == null)
                return;

            int dmgVal = 15 + MechRankHelper.GetAscensionTier(Owner) * 5;
            KillBlastHelper.TryTriggerKillBlast(Owner, evt, Data.KilledIds, dmgVal, useForceDamage: false);
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (!IsPurified) evt?.AddModifier(4, Fact, ModifierDescriptor.Profane);
        }
        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (!IsPurified) evt?.AddDamageModifier(4, Fact, ModifierDescriptor.Profane);
        }
        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (!IsPurified) evt?.AddModifier(4, Fact, ModifierDescriptor.Profane);
        }
        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt == null || IsPurified) return;
            evt.AddModifier(4, Fact, ModifierDescriptor.Profane);

            var desc = evt.Reason?.Context?.SpellDescriptor;
            if (desc.HasValue && (desc.Value.HasFlag(SpellDescriptor.Confusion) || desc.Value.HasFlag(SpellDescriptor.Charm)))
            {
                evt.AddModifier(-2, Fact, ModifierDescriptor.Penalty);
            }
        }
        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (!IsPurified) evt?.AddSpellPenetration(4, ModifierDescriptor.Profane);
        }
        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt)
        {
            if (evt == null || IsPurified) return;
            evt.AddBonusDC(4, ModifierDescriptor.Profane);
            evt.AddBonusConcentration(4);
        }
        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        void IRulebookHandler<RuleCalculateDamage>.OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt?.Target == Owner && !IsPurified && evt.ParentRule?.DamageBundle != null)
            {
                // 代价：承受神圣能量伤害 +25%
                foreach (var dmg in evt.ParentRule.DamageBundle)
                {
                    if (dmg is EnergyDamage ed && ed.EnergyType == DamageEnergyType.Holy)
                        ed.BonusPercent += 25;
                }
            }
        }

        void IRulebookHandler<RuleCalculateDamage>.OnEventDidTrigger(RuleCalculateDamage evt)
        {
            if (evt?.Initiator == Owner && !IsPurified)
            {
                DamageConversionHelper.ConvertPercentToForce(evt, 30, Fact);
            }
        }
    }

    // =========================================================================
    // 4. 第 4 章「星舰稳态校准」（稳健无代价；沿用改造体通用特质；击杀触发 50% 力场爆裂）
    // =========================================================================
    public class Act4StarshipCalibComponent :
        UnitFactComponentDelegate<KillTrackData>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        ITargetRulebookHandler<RuleCalculateDamage>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IUnitCombatHandler
    {
        private bool IsUpgraded => MechRankHelper.HasAct5Harmony(Owner);

        protected override void OnDeactivate()
        {
            Data.KilledIds.Clear();
            base.OnDeactivate();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.KilledIds.Clear();
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner) Data.KilledIds.Clear();
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (IsUpgraded || Owner == null)
                return;

            // 稳态线击杀爆裂：增幅为代价线的 50%（五阶基准 20 点纯力场伤害）
            int dmgVal = (15 + MechRankHelper.GetAscensionTier(Owner) * 5) / 2;
            KillBlastHelper.TryTriggerKillBlast(Owner, evt, Data.KilledIds, dmgVal, useForceDamage: true);
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (!IsUpgraded) evt?.AddModifier(2, Fact, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (!IsUpgraded) evt?.AddDamageModifier(2, Fact, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (!IsUpgraded) evt?.AddModifier(2, Fact, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (!IsUpgraded) evt?.AddModifier(2, Fact, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (!IsUpgraded) evt?.AddSpellPenetration(2, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt)
        {
            if (!IsUpgraded) evt?.AddBonusDC(2, BonusDescriptors.Technology);
        }
        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            DamageConversionHelper.ApplyEnergyResist(evt, 20, Fact);
        }
        public void OnEventDidTrigger(RuleCalculateDamage evt) { }
    }

    public sealed class Act5HarmonyData
    {
        [JsonProperty] public int RoundsInCombat;
        [JsonProperty] public HashSet<string> KilledIds = new HashSet<string>(StringComparer.Ordinal);
        public int InAdvantageRollDepth;
    }

    // =========================================================================
    // 5. 第 5 章「星渊同谐」（双分支合流升华；沿用改造体通用特质；击杀触发 50 点纯力场爆裂）
    // =========================================================================
    public class Act5AstralHarmonyComponent :
        UnitFactComponentDelegate<Act5HarmonyData>,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleCalculateDamage>,
        IInitiatorRulebookHandler<RuleDealDamage>,
        IInitiatorRulebookHandler<RuleAttackRoll>,
        IInitiatorRulebookHandler<RuleRollD20>,
        IUnitCombatHandler,
        IUnitNewCombatRoundHandler
    {
        protected override void OnTurnOff()
        {
            // PreSave() 也会触发 TurnOff -> TurnOn：绝不在 OnTurnOff 移除首轮免借机 Buff
            Data.InAdvantageRollDepth = 0;
            base.OnTurnOff();
        }

        protected override void OnDeactivate()
        {
            Data.InAdvantageRollDepth = 0;
            Data.KilledIds?.Clear();
            RemoveNoAoOBuff();
            base.OnDeactivate();
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.RoundsInCombat = 1;
                Data.InAdvantageRollDepth = 0;
                if (Data.KilledIds == null)
                    Data.KilledIds = new HashSet<string>(StringComparer.Ordinal);
                else
                    Data.KilledIds.Clear();

                var noAoo = MechV3BlueprintFactory.Act5Round1NoAoOBuff;
                if (noAoo != null)
                {
                    Owner.Buffs.AddBuff(noAoo, Owner, TimeSpan.FromSeconds(6)); // 1 轮，脱战/读档自动管理
                }
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit == Owner)
            {
                Data.RoundsInCombat = 0;
                Data.InAdvantageRollDepth = 0;
                Data.KilledIds?.Clear();
                RemoveNoAoOBuff();
            }
        }

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (Owner == null)
                return;
            if (Data.KilledIds == null)
                Data.KilledIds = new HashSet<string>(StringComparer.Ordinal);

            // 合流线纯力场击杀爆裂（五阶基准 50 点无视减免纯力场伤害）
            int dmgVal = 25 + MechRankHelper.GetAscensionTier(Owner) * 5;
            KillBlastHelper.TryTriggerKillBlast(Owner, evt, Data.KilledIds, dmgVal, useForceDamage: true);
        }

        public void HandleNewCombatRound(UnitEntityData unit)
        {
            if (unit != Owner) return;
            Data.RoundsInCombat++;
            if (Data.RoundsInCombat > 1)
                RemoveNoAoOBuff();
        }

        private void RemoveNoAoOBuff()
        {
            var noAoo = MechV3BlueprintFactory.Act5Round1NoAoOBuff;
            if (noAoo != null && Owner != null && Owner.Buffs.HasFact(noAoo))
                Owner.Buffs.RemoveFact(noAoo);
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt) => evt?.AddDamageModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleCalculateAC evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt) => evt?.AddModifier(4, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(4, BonusDescriptors.Technology);
            if (Data.RoundsInCombat == 1)
                Data.InAdvantageRollDepth++;
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt)
        {
            if (Data.InAdvantageRollDepth > 0)
                Data.InAdvantageRollDepth--;
        }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt) => evt?.AddBonusDC(4, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt) { }
        public void OnEventDidTrigger(RuleCalculateDamage evt)
        {
            DamageConversionHelper.ConvertPercentToForce(evt, 50, Fact);
        }

        public void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            if (evt == null || Data.RoundsInCombat != 1) return;
            evt.DoNotProvokeAttacksOfOpportunity = true;
            Data.InAdvantageRollDepth++;
        }

        public void OnEventDidTrigger(RuleAttackRoll evt)
        {
            if (Data.InAdvantageRollDepth > 0)
                Data.InAdvantageRollDepth--;
        }

        public void OnEventAboutToTrigger(RuleRollD20 evt)
        {
            if (evt == null || Data.RoundsInCombat != 1 || Data.InAdvantageRollDepth <= 0)
                return;
            // 原生双骰取高：在判定定格前生效并完整写入战斗日志
            evt.AddReroll(1, takeBest: true, Fact);
        }

        public void OnEventDidTrigger(RuleRollD20 evt) { }
    }

    // =========================================================================
    // 6. 第 5 章纪念烙印（深渊余烬 / 稳态谐振）
    // =========================================================================

    public class Act5ImprintAbyssComponent :
        UnitFactComponentDelegate<KillTrackData>,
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

        public void OnEventAboutToTrigger(RuleDealDamage evt) { }

        public void OnEventDidTrigger(RuleDealDamage evt)
        {
            if (evt?.Target == null || evt.Result <= 0 || Owner == null || !Owner.IsInCombat)
                return;
            if (!evt.Target.IsEnemy(Owner) || evt.Target.Descriptor == null)
                return;
            if (evt.Target.Descriptor.HPLeft > 0 || !Data.KilledIds.Add(evt.Target.UniqueId))
                return;

            int maxHp = Owner.Descriptor?.MaxHP ?? 0;
            if (maxHp > 0)
            {
                int heal = Math.Max(1, (int)(maxHp * 0.10f));
                Rulebook.Trigger(new RuleHealDamage(Owner, Owner, new DiceFormula(0, DiceType.Zero), heal));
            }

            var buff = MechV3BlueprintFactory.AbyssEmberKillBuff;
            if (buff != null)
            {
                Owner.Buffs.AddBuff(buff, Owner, TimeSpan.FromSeconds(12)); // 2 轮
            }
        }
    }

    public class AbyssEmberKillBuffComponent :
        UnitBuffComponentDelegate,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>
    {
        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt) => evt?.AddDamageModifier(2, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }
    }

    public class Act5ImprintStarshipComponent :
        UnitFactComponentDelegate,
        ITickEachRound,
        IInitiatorRulebookHandler<RuleSavingThrow>
    {
        public void OnEventAboutToTrigger(RuleSavingThrow evt) => evt?.AddModifier(2, Fact, BonusDescriptors.Technology);
        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        void ITickEachRound.OnNewRound()
        {
            if (Owner?.Buffs == null || Owner.Descriptor?.State == null || Owner.Descriptor.State.IsDead)
                return;

            Buff toClean = null;
            foreach (var b in Owner.Buffs.Enumerable)
            {
                if (b?.Blueprint == null || b.IsNotDispelable) continue;
                var desc = b.Blueprint.SpellDescriptor;
                if (desc.HasFlag(SpellDescriptor.Shaken) ||
                    desc.HasFlag(SpellDescriptor.Sickened) ||
                    desc.HasFlag(SpellDescriptor.Fatigue) ||
                    desc.HasFlag(SpellDescriptor.Bleed) ||
                    desc.HasFlag(SpellDescriptor.Daze) ||
                    desc.HasFlag(SpellDescriptor.Nauseated))
                {
                    toClean = b;
                    break;
                }
            }

            if (toClean != null)
                Owner.Buffs.RemoveFact(toClean);
        }
    }
}
