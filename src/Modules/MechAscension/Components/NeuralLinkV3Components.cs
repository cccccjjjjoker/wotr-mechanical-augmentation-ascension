using System;
using Kingmaker;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Enums.Damage;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.RuleSystem.Rules.Abilities;
using Kingmaker.RuleSystem.Rules.Damage;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Parts;
using DCE.Core;

namespace DCE.Modules.MechAscension.Components
{
    public enum NeuralLinkProtocolMode
    {
        Offense = 0,
        Defense = 1,
        Compute = 2
    }

    internal interface INeuralLinkStaticRefresh
    {
        void RefreshStaticModifiers();
    }

    /// <summary>
    /// 战术神经网 v3.1 全队事件驱动同步器（零 AreaEffect 物理球体）。
    /// 汇总出战队伍中所有广播者（支持任意广播者拥有「卡桑德莉之境」时三协议同时全额生效）。
    /// 所有 Buff 刷新一律经由 EntityFact.CallComponents 自动切入 RequestEventContext，100% 单位级隔离。
    /// </summary>
    public static class NeuralLinkV3SyncHelper
    {
        private static bool _syncing;

        // 静态缓存当前各协议的最高有效阶位（0–3；-1 表示未激活）
        private static int _activeOffenseTier = -1;
        private static int _activeDefenseTier = -1;
        private static int _activeComputeTier = -1;

        public static int GetActiveTier(NeuralLinkProtocolMode mode)
        {
            switch (mode)
            {
                case NeuralLinkProtocolMode.Offense: return _activeOffenseTier;
                case NeuralLinkProtocolMode.Defense: return _activeDefenseTier;
                case NeuralLinkProtocolMode.Compute: return _activeComputeTier;
                default: return -1;
            }
        }

        public static void ClearCaches()
        {
            _activeOffenseTier = -1;
            _activeDefenseTier = -1;
            _activeComputeTier = -1;
            _syncing = false;
        }

        public static void SyncParty()
        {
            if (_syncing || Main.Settings?.EnableMechAscension != true)
                return;

            var party = Game.Instance?.Player?.Party;
            var modeOff = MechV3BlueprintFactory.NeuralOffenseModeBuff;
            var modeDef = MechV3BlueprintFactory.NeuralDefenseModeBuff;
            var modeCom = MechV3BlueprintFactory.NeuralComputeModeBuff;
            var allyOff = MechV3BlueprintFactory.NeuralOffenseAllyBuff;
            var allyDef = MechV3BlueprintFactory.NeuralDefenseAllyBuff;
            var allyCom = MechV3BlueprintFactory.NeuralComputeAllyBuff;

            if (party == null || allyOff == null || allyDef == null || allyCom == null)
                return;

            _syncing = true;
            try
            {
                UnitEntityData offCaster = null;
                UnitEntityData defCaster = null;
                UnitEntityData comCaster = null;
                int bestOff = -1;
                int bestDef = -1;
                int bestCom = -1;

                for (int i = 0; i < party.Count; i++)
                {
                    var member = party[i];
                    if (member == null || member.Descriptor?.State == null || member.Descriptor.State.IsDead)
                        continue;

                    bool hasOff = modeOff != null && member.Buffs.HasFact(modeOff);
                    bool hasDef = modeDef != null && member.Buffs.HasFact(modeDef);
                    bool hasCom = modeCom != null && member.Buffs.HasFact(modeCom);

                    if (!hasOff && !hasDef && !hasCom)
                        continue;

                    int tier = MechRankHelper.GetNeuralLinkTier(member);
                    bool casandalee = MechRankHelper.HasCasandalee(member);

                    if (hasOff || casandalee)
                    {
                        if (tier > bestOff)
                        {
                            bestOff = tier;
                            offCaster = member;
                        }
                    }
                    if (hasDef || casandalee)
                    {
                        if (tier > bestDef)
                        {
                            bestDef = tier;
                            defCaster = member;
                        }
                    }
                    if (hasCom || casandalee)
                    {
                        if (tier > bestCom)
                        {
                            bestCom = tier;
                            comCaster = member;
                        }
                    }
                }

                _activeOffenseTier = bestOff;
                _activeDefenseTier = bestDef;
                _activeComputeTier = bestCom;

                for (int i = 0; i < party.Count; i++)
                {
                    var member = party[i];
                    if (member == null || member.Descriptor?.State == null || member.Descriptor.State.IsDead)
                        continue;

                    SyncSingleAllyBuff(member, allyOff, offCaster);
                    SyncSingleAllyBuff(member, allyDef, defCaster);
                    SyncSingleAllyBuff(member, allyCom, comCaster);
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private static void SyncSingleAllyBuff(UnitEntityData member, BlueprintBuff allyBuff, UnitEntityData caster)
        {
            if (caster != null)
            {
                var existing = member.Buffs.GetBuff(allyBuff);
                if (existing == null)
                {
                    member.Buffs.AddBuff(allyBuff, caster, duration: null);
                }
                else
                {
                    // 原生 CallComponents 自动包裹 RequestEventContext，精确绑定该单位的 Owner/Runtime/Data
                    existing.CallComponents<INeuralLinkStaticRefresh>(c => c.RefreshStaticModifiers());
                }
            }
            else if (member.Buffs.HasFact(allyBuff))
            {
                member.Buffs.RemoveFact(allyBuff);
            }
        }
    }

    /// <summary>
    /// 挂在广播者身上的三态互斥模式监听组件（自由动作切换）。
    /// 无实例可变状态（Mode 为蓝图配置常量）。
    /// </summary>
    public class NeuralLinkV3ModeComponent : UnitBuffComponentDelegate
    {
        public NeuralLinkProtocolMode Mode;

        protected override void OnActivate()
        {
            base.OnActivate();
            if (Owner == null)
                return;

            // 互斥关闭其余两态放在 OnActivate，避免 PreSave() 的 TurnOff/TurnOn 期间跨 Fact/跨单位改 Buff
            if (Mode != NeuralLinkProtocolMode.Offense)
                TurnOffMode(Owner, MechV3BlueprintFactory.NeuralOffenseModeBuff);
            if (Mode != NeuralLinkProtocolMode.Defense)
                TurnOffMode(Owner, MechV3BlueprintFactory.NeuralDefenseModeBuff);
            if (Mode != NeuralLinkProtocolMode.Compute)
                TurnOffMode(Owner, MechV3BlueprintFactory.NeuralComputeModeBuff);
            NeuralLinkV3SyncHelper.SyncParty();
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            NeuralLinkV3SyncHelper.SyncParty();
        }

        private static void TurnOffMode(UnitEntityData unit, BlueprintBuff modeBuff)
        {
            if (modeBuff == null)
                return;

            foreach (var abil in unit.ActivatableAbilities.Enumerable)
            {
                if (abil?.Blueprint?.Buff == modeBuff && abil.IsOn)
                {
                    abil.IsOn = false;
                }
            }

            if (unit.Buffs.HasFact(modeBuff))
            {
                unit.Buffs.RemoveFact(modeBuff);
            }
        }
    }

    public sealed class NeuralLinkTierData
    {
        public int AppliedTier = -1;
    }

    public sealed class NeuralLinkDefenseData
    {
        public int AppliedFortification;
    }

    /// <summary>
    /// 战术神经网 · 进攻协议（全队同步）：
    /// 阶位 0 / 1 (I-II) / 2 (III-IV) / 3 (V)：
    /// 先攻 +2/4/7/10、攻击 +1/2/4/6、法穿 +1/2/4/6、武器伤害 +0/2/5/8、忽视隐蔽 0/0/20%/50%。
    /// </summary>
    public class NeuralLinkV3AllyOffenseComponent :
        CachedBuffComponent<NeuralLinkTierData>,
        INeuralLinkStaticRefresh,
        IInitiatorRulebookHandler<RuleCalculateAttackBonusWithoutTarget>,
        IInitiatorRulebookHandler<RuleSpellResistanceCheck>,
        IInitiatorRulebookHandler<RuleCalculateWeaponStats>,
        IInitiatorRulebookHandler<RuleConcealmentCheck>
    {
        private static readonly int[] InitiativeTable = { 2, 4, 7, 10 };
        private static readonly int[] AttackPenTable = { 1, 2, 4, 6 };
        private static readonly int[] DamageTable = { 0, 2, 5, 8 };
        private static readonly int[] ConcealmentReduceTable = { 0, 0, 20, 50 };

        private static int ClampTier()
        {
            int t = NeuralLinkV3SyncHelper.GetActiveTier(NeuralLinkProtocolMode.Offense);
            if (t < 0) return 0;
            return t > 3 ? 3 : t;
        }

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedTier = -1;
            RefreshStaticModifiers();
        }

        protected override void OnTurnOff()
        {
            Owner?.Stats?.Initiative?.RemoveModifiersFrom(Runtime);
            State.AppliedTier = -1;
            base.OnTurnOff();
        }

        public void RefreshStaticModifiers()
        {
            if (Owner?.Stats?.Initiative == null)
                return;

            int tier = ClampTier();
            if (tier == State.AppliedTier)
                return;

            Owner.Stats.Initiative.RemoveModifiersFrom(Runtime);
            Owner.Stats.Initiative.AddModifier(InitiativeTable[tier], Runtime, BonusDescriptors.Technology);
            State.AppliedTier = tier;
        }

        public void OnEventAboutToTrigger(RuleCalculateAttackBonusWithoutTarget evt)
        {
            if (evt == null) return;
            evt.AddModifier(AttackPenTable[ClampTier()], Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAttackBonusWithoutTarget evt) { }

        public void OnEventAboutToTrigger(RuleSpellResistanceCheck evt)
        {
            if (evt == null) return;
            evt.AddSpellPenetration(AttackPenTable[ClampTier()], BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSpellResistanceCheck evt) { }

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            if (evt == null) return;
            int dmg = DamageTable[ClampTier()];
            if (dmg > 0)
                evt.AddDamageModifier(dmg, Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt) { }

        public void OnEventAboutToTrigger(RuleConcealmentCheck evt)
        {
            if (evt == null) return;
            int reduce = ConcealmentReduceTable[ClampTier()];
            if (reduce > 0)
                evt.ModifyMissChance(-reduce);
        }

        public void OnEventDidTrigger(RuleConcealmentCheck evt) { }
    }

    /// <summary>
    /// 战术神经网 · 防御协议（全队同步）：
    /// 阶位 0 / 1 / 2 / 3：
    /// AC +1/2/4/6、全豁免 +1/2/4/6、护命 0/25%/50%/75%、全元素抗性 0/0/15/25。
    /// </summary>
    public class NeuralLinkV3AllyDefenseComponent :
        CachedBuffComponent<NeuralLinkDefenseData>,
        INeuralLinkStaticRefresh,
        ITargetRulebookHandler<RuleCalculateAC>,
        IInitiatorRulebookHandler<RuleSavingThrow>,
        ITargetRulebookHandler<RuleCalculateDamage>
    {
        private static readonly int[] AcSaveTable = { 1, 2, 4, 6 };
        private static readonly int[] FortificationTable = { 0, 25, 50, 75 };
        private static readonly int[] ResistTable = { 0, 0, 15, 25 };

        private static int ClampTier()
        {
            int t = NeuralLinkV3SyncHelper.GetActiveTier(NeuralLinkProtocolMode.Defense);
            if (t < 0) return 0;
            return t > 3 ? 3 : t;
        }

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedFortification = 0;
            RefreshStaticModifiers();
        }

        protected override void OnTurnOff()
        {
            if (State.AppliedFortification > 0 && Owner != null)
            {
                Owner.Get<UnitPartFortification>()?.Remove(State.AppliedFortification);
                State.AppliedFortification = 0;
            }
            base.OnTurnOff();
        }

        public void RefreshStaticModifiers()
        {
            if (Owner == null)
                return;

            int desired = FortificationTable[ClampTier()];
            if (desired == State.AppliedFortification)
                return;

            var part = Owner.Ensure<UnitPartFortification>();
            if (State.AppliedFortification > 0)
                part.Remove(State.AppliedFortification);

            if (desired > 0)
                part.Add(desired);

            State.AppliedFortification = desired;
        }

        public void OnEventAboutToTrigger(RuleCalculateAC evt)
        {
            if (evt == null) return;
            evt.AddModifier(AcSaveTable[ClampTier()], Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAC evt) { }

        public void OnEventAboutToTrigger(RuleSavingThrow evt)
        {
            if (evt == null) return;
            evt.AddModifier(AcSaveTable[ClampTier()], Fact, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleSavingThrow evt) { }

        public void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (evt?.ParentRule?.DamageBundle == null) return;
            int resist = ResistTable[ClampTier()];
            if (resist <= 0) return;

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
                        ed.SetReductionBecauseResistance(resist, Fact);
                    }
                }
            }
        }

        public void OnEventDidTrigger(RuleCalculateDamage evt) { }
    }

    /// <summary>
    /// 战术神经网 · 算力协议（全队同步）：
    /// 阶位 0 / 1 / 2 / 3：
    /// 全技能 +2/4/7/10、法术 DC +0/1/2/3、解除魔法检定 +1/3/5/8。
    /// </summary>
    public class NeuralLinkV3AllyComputeComponent :
        CachedBuffComponent<NeuralLinkTierData>,
        INeuralLinkStaticRefresh,
        IInitiatorRulebookHandler<RuleCalculateAbilityParams>,
        IInitiatorRulebookHandler<RuleDispelMagic>
    {
        private static readonly int[] SkillTable = { 2, 4, 7, 10 };
        private static readonly int[] DcTable = { 0, 1, 2, 3 };
        private static readonly int[] DispelTable = { 1, 3, 5, 8 };

        private static readonly StatType[] AllSkills =
        {
            StatType.SkillAthletics,
            StatType.SkillKnowledgeArcana,
            StatType.SkillKnowledgeWorld,
            StatType.SkillLoreNature,
            StatType.SkillLoreReligion,
            StatType.SkillMobility,
            StatType.SkillPerception,
            StatType.SkillPersuasion,
            StatType.SkillStealth,
            StatType.SkillThievery,
            StatType.SkillUseMagicDevice
        };

        private static int ClampTier()
        {
            int t = NeuralLinkV3SyncHelper.GetActiveTier(NeuralLinkProtocolMode.Compute);
            if (t < 0) return 0;
            return t > 3 ? 3 : t;
        }

        protected override void OnTurnOn()
        {
            base.OnTurnOn();
            State.AppliedTier = -1;
            RefreshStaticModifiers();
        }

        protected override void OnTurnOff()
        {
            RemoveSkillModifiers();
            State.AppliedTier = -1;
            base.OnTurnOff();
        }

        private void RemoveSkillModifiers()
        {
            var stats = Owner?.Stats;
            if (stats == null) return;
            for (int i = 0; i < AllSkills.Length; i++)
            {
                stats.GetStat(AllSkills[i])?.RemoveModifiersFrom(Runtime);
            }
        }

        public void RefreshStaticModifiers()
        {
            var stats = Owner?.Stats;
            if (stats == null)
                return;

            int tier = ClampTier();
            if (tier == State.AppliedTier)
                return;

            RemoveSkillModifiers();
            int bonus = SkillTable[tier];
            for (int i = 0; i < AllSkills.Length; i++)
            {
                stats.GetStat(AllSkills[i])?.AddModifier(bonus, Runtime, BonusDescriptors.Technology);
            }
            State.AppliedTier = tier;
        }

        public void OnEventAboutToTrigger(RuleCalculateAbilityParams evt)
        {
            if (evt == null) return;
            int dc = DcTable[ClampTier()];
            if (dc > 0)
                evt.AddBonusDC(dc, BonusDescriptors.Technology);
        }

        public void OnEventDidTrigger(RuleCalculateAbilityParams evt) { }

        public void OnEventAboutToTrigger(RuleDispelMagic evt)
        {
            if (evt == null) return;
            evt.Bonus += DispelTable[ClampTier()];
        }

        public void OnEventDidTrigger(RuleDispelMagic evt) { }
    }
}
