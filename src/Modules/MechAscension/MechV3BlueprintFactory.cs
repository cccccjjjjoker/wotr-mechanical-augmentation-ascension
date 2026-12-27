using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.ElementsSystem;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Enums.Damage;
using Kingmaker.RuleSystem;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Components;
using Kingmaker.Visual.Animation.Kingmaker.Actions;
using UnityEngine;
using DCE.Core;
using DCE.Modules.MechAscension.Components;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升 v3.1 全部战斗能力、特性、Buff 与蓝图注册工厂。
    /// 严禁在此文件注册道具、0~V 阶里程碑或旧版占位蓝图（那些由 MechAscensionModule 负责）。
    /// </summary>
    public static class MechV3BlueprintFactory
    {
        // =====================================================================
        // 对外契约成员（供 terminal-and-ui 与同步器直接引用）
        // =====================================================================
        public static BlueprintActivatableAbility NeuralOffenseToggle { get; private set; }
        public static BlueprintActivatableAbility NeuralDefenseToggle { get; private set; }
        public static BlueprintActivatableAbility NeuralComputeToggle { get; private set; }
        public static BlueprintBuff NeuralOffenseModeBuff { get; private set; }
        public static BlueprintBuff NeuralDefenseModeBuff { get; private set; }
        public static BlueprintBuff NeuralComputeModeBuff { get; private set; }
        public static BlueprintBuff NeuralOffenseAllyBuff { get; private set; }
        public static BlueprintBuff NeuralDefenseAllyBuff { get; private set; }
        public static BlueprintBuff NeuralComputeAllyBuff { get; private set; }
        public static BlueprintBuff RejectionFatigueBuff { get; private set; }
        public static BlueprintFeature IronGodhoodFeature { get; private set; }
        public static BlueprintFeature FavoriteMetamagicCompletelyNormalFeature { get; private set; }
        public static BlueprintFeature SupremeEnduringFallbackFeature { get; private set; }
        public static BlueprintFeature LegacyCompCasterFeature { get; private set; }
        public static BlueprintFeature LegacyCompMartialFeature { get; private set; }

        // =====================================================================
        // 组件内部静态缓存引用（热路径零 TryGetBlueprint）
        // =====================================================================
        internal static BlueprintBuff ComputeErosionDebuff { get; private set; }
        internal static BlueprintBuff NoqualDispelSurgeBuff { get; private set; }
        internal static BlueprintBuff AbysiumRadiationDebuff { get; private set; }
        internal static BlueprintBuff AdrenalinePumpBuff { get; private set; }
        internal static BlueprintBuff DivinityMatrixV3AuraBuff { get; private set; }
        internal static BlueprintBuff DivinityMatrixV3PeakBuff { get; private set; }
        internal static BlueprintBuff AbyssEmberKillBuff { get; private set; }
        internal static BlueprintBuff Act4AbyssMadnessBuff { get; private set; }
        internal static BlueprintBuff Act5Round1NoAoOBuff { get; private set; }
        internal static BlueprintBuff SongOfDiscordEnragedBuff { get; private set; }
        internal static BlueprintFeature MemoryCoreFeature { get; private set; }

        private static readonly FieldInfo FieldSpellDescValue = AccessTools.Field(typeof(SpellDescriptorWrapper), "m_IntValue");
        private static readonly FieldInfo FieldRankBaseValueType = AccessTools.Field(typeof(ContextRankConfig), "m_BaseValueType");
        private static readonly FieldInfo FieldRankProgression = AccessTools.Field(typeof(ContextRankConfig), "m_Progression");
        private static readonly FieldInfo FieldRankStat = AccessTools.Field(typeof(ContextRankConfig), "m_Stat");
        private static readonly FieldInfo FieldRankSpecificMod = AccessTools.Field(typeof(ContextRankConfig), "m_SpecificModifier");
        private static readonly FieldInfo FieldRankStepLevel = AccessTools.Field(typeof(ContextRankConfig), "m_StepLevel");
        private static readonly FieldInfo FieldRankType = AccessTools.Field(typeof(ContextRankConfig), "m_Type");
        private static readonly FieldInfo FieldAutoMetaAllowed = AccessTools.Field(typeof(AutoMetamagic), "m_AllowedAbilities");
        private static readonly object AutoMetaAllowedSpellOnly = FieldAutoMetaAllowed != null
            ? Enum.Parse(FieldAutoMetaAllowed.FieldType, "SpellOnly")
            : null;

        internal static AutoMetamagic CreateFreeQuickenAutoMeta()
        {
            var am = new AutoMetamagic
            {
                Metamagic = Kingmaker.UnitLogic.Abilities.Metamagic.Quicken,
                MaxSpellLevel = 10,
                Once = false,
                CheckSpellbook = false,
                School = SpellSchool.None
            };
            if (FieldAutoMetaAllowed != null && AutoMetaAllowedSpellOnly != null)
                FieldAutoMetaAllowed.SetValue(am, AutoMetaAllowedSpellOnly);
            return am;
        }

        private static readonly StatType[] MoraleAmplifiedStats =
        {
            StatType.AC,
            StatType.AdditionalAttackBonus,
            StatType.AdditionalDamage,
            StatType.SaveFortitude,
            StatType.SaveReflex,
            StatType.SaveWill,
            StatType.Strength,
            StatType.Dexterity,
            StatType.Constitution,
            StatType.Intelligence,
            StatType.Wisdom,
            StatType.Charisma
        };

        private static bool _built;

        public static void BuildAllCombatAndFeatureBlueprints()
        {
            if (_built)
                return;

            // 缓存原版参考蓝图
            SongOfDiscordEnragedBuff = BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.VanillaV3.SongOfDiscordEnragedBuff);

            bool complete = true;
            complete &= Main.TryStage(nameof(BuildRejectionFatigueAndIronGodhood), BuildRejectionFatigueAndIronGodhood);
            complete &= Main.TryStage(nameof(BuildNeuralLinkV3), BuildNeuralLinkV3);
            complete &= Main.TryStage(nameof(BuildOperatingSystems), BuildOperatingSystems);
            complete &= Main.TryStage(nameof(BuildSkymetals), BuildSkymetals);
            complete &= Main.TryStage(nameof(BuildImplantsAndSpecialFeatures), BuildImplantsAndSpecialFeatures);
            complete &= Main.TryStage(nameof(BuildCapstonesAndLateGame), BuildCapstonesAndLateGame);
            if (!complete)
                throw new InvalidOperationException("Incomplete combat blueprints.");
            _built = true;
        }

        public static void ClearRuntimeCaches()
        {
            NeuralLinkV3SyncHelper.ClearCaches();
            FreeQuickenCoordinator.ClearCaches();
        }

        /// <summary>
        /// 站街升级、升阶、安装操作系统/天陨铁/植入物/终极核心及重置后即时刷新指定单位的全部静态属性与神经网。
        /// 经由 WotR 原生 EntityFact.CallComponents 自动切入 RequestEventContext，100% 单位级隔离。
        /// </summary>
        public static void RefreshUnitStaticStats(Kingmaker.EntitySystem.Entities.UnitEntityData unit)
        {
            if (unit?.Facts?.List != null)
            {
                var list = unit.Facts.List;
                for (int i = 0; i < list.Count; i++)
                {
                    list[i]?.CallComponents<IMechStatsRefreshable>(c => c.RefreshMechStats());
                }
            }
            NeuralLinkV3SyncHelper.SyncParty();
        }

        // =====================================================================
        // 1. 排异疲劳 Buff + 钢铁神格（全属性 +4 科技加值）
        // =====================================================================
        private static void BuildRejectionFatigueAndIronGodhood()
        {
            var iconFatigue = BlueprintHelper.GetIconFromBlueprint(ModGuids.VanillaV3.Fatigued);
            RejectionFatigueBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Buff_RejectionFatigue,
                "DCE_MechV3_RejectionFatigue_Buff",
                "DCE.MechV3.RejectionFatigue.Name",
                "排异疲劳",
                "Rejection Fatigue",
                "DCE.MechV3.RejectionFatigue.Desc",
                "植入回路与血肉的排异引发了短暂的{g|ConditionFatigued}疲劳{/g}状态。充分休息后即可自然消退，届时可重新尝试校准，或委托营地医师稳妥完成。",
                "Temporary fatigue caused by cybernetic rejection. Clears upon resting.",
                iconFatigue,
                "RemoveOnRest",
                new AddCondition { Condition = UnitCondition.Fatigued });

            var iconGodhood = IconLoader.Load(IconLoader.IconNames.CapCasandalee, ModGuids.VanillaV3.MythicPowersFromDLC1Ability);
            var techDesc = BonusDescriptors.Technology;
            IronGodhoodFeature = BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Feat_IronGodhood,
                "DCE_MechV3_IronGodhood_Feature",
                "DCE.MechV3.IronGodhood.Name",
                "钢铁神格",
                "Iron Godhood",
                "DCE.MechV3.IronGodhood.Desc",
                "当你抵达机械飞升的圆满境地，凡俗血肉的桎梏已然崩解，星铁之力遍布周身每一处关节与思绪。\n\n效果：你的全部六项{g|Encyclopedia:Ability_Scores}属性值{/g}常驻获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}。",
                "At the summit of Mechanical Ascension, mortal frailties fall away and star-iron courses through bone and mind.\n\nBenefit: Permanently grants a +4 tech bonus to all six ability scores.",
                iconGodhood,
                ranks: 1,
                components: new BlueprintComponent[]
                {
                    new AddStatBonus { Stat = StatType.Strength, Value = 4, Descriptor = techDesc },
                    new AddStatBonus { Stat = StatType.Dexterity, Value = 4, Descriptor = techDesc },
                    new AddStatBonus { Stat = StatType.Constitution, Value = 4, Descriptor = techDesc },
                    new AddStatBonus { Stat = StatType.Intelligence, Value = 4, Descriptor = techDesc },
                    new AddStatBonus { Stat = StatType.Wisdom, Value = 4, Descriptor = techDesc },
                    new AddStatBonus { Stat = StatType.Charisma, Value = 4, Descriptor = techDesc }
                });
        }

        // =====================================================================
        // 2. 战术神经网 v3 三态互斥（自由动作，全队不限距离事件同步）
        // =====================================================================
        private static void BuildNeuralLinkV3()
        {
            var iconOff = IconLoader.Load(IconLoader.IconNames.NeuralOffense, ModGuids.Vanilla.FiberMusclesBuff);
            var iconDef = IconLoader.Load(IconLoader.IconNames.NeuralDefense, ModGuids.Vanilla.ForceShieldFeature);
            var iconCom = IconLoader.Load(IconLoader.IconNames.NeuralCompute, ModGuids.Vanilla.UpgradedNeuralSystemBuff);

            NeuralOffenseAllyBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Offense_AllyBuff,
                "DCE_MechV3_Neural_Offense_AllyBuff",
                "DCE.MechV3.Neural.Off.Ally.Name",
                "战术神经网：进攻协议",
                "Tactical Neural Link: Offense",
                "DCE.MechV3.Neural.Off.Ally.Desc",
                "战术神经网正将全队的感官与打击节奏同步为一，其增益随队伍中最高阶广播者的飞升阶段逐步跃升。\n\n效果：全队在{g|Encyclopedia:Initiative}先攻{/g}上依次获得 +2、+4、+7 或 +10 科技{g|Encyclopedia:Bonus}加值{/g}，在{g|Encyclopedia:Attack}攻击{/g}检定与法术穿透上依次获得 +1、+2、+4 或 +6 加值，武器{g|Encyclopedia:Damage}伤害{/g}自一阶起依次获得 +2、+5 或 +8 加值，且自三阶起降低目标 20%（五阶时为 50%）的{g|Encyclopedia:Concealment}隐蔽{/g}失手几率。",
                "The Tactical Neural Link synchronizes the party's strikes, scaling with the highest-tier broadcaster.\n\nBenefit: Grants the party +2, +4, +7, or +10 Initiative, +1, +2, +4, or +6 attack and spell penetration, +0, +2, +5, or +8 weapon damage, and reduces enemy concealment by 20% at Tier III and 50% at Tier V.",
                iconOff,
                "StayOnDeath",
                new NeuralLinkV3AllyOffenseComponent());

            NeuralDefenseAllyBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Defense_AllyBuff,
                "DCE_MechV3_Neural_Defense_AllyBuff",
                "DCE.MechV3.Neural.Def.Ally.Name",
                "战术神经网：防御协议",
                "Tactical Neural Link: Defense",
                "DCE.MechV3.Neural.Def.Ally.Desc",
                "战术神经网在全队周身编织起协同预警与护盾矩阵，其防护随队伍中最高阶广播者的飞升阶段逐步跃升。\n\n效果：全队在{g|Encyclopedia:Armor_Class}防御等级{/g}与全部{g|Encyclopedia:Saving_Throw}豁免检定{/g}上依次获得 +1、+2、+4 或 +6 科技{g|Encyclopedia:Bonus}加值{/g}，自一阶起依次获得 25%、50% 或 75% 护命，且自三阶起获得 15 点（五阶时为 25 点）全元素{g|Encyclopedia:Energy_Resistance}抗性{/g}。",
                "The Tactical Neural Link weaves a predictive ward around the party, scaling with the highest-tier broadcaster.\n\nBenefit: Grants the party +1, +2, +4, or +6 AC and saving throws, 25%, 50%, or 75% Fortification from Tier I onward, and elemental resistance 15 at Tier III (25 at Tier V).",
                iconDef,
                "StayOnDeath",
                new NeuralLinkV3AllyDefenseComponent());

            NeuralComputeAllyBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Compute_AllyBuff,
                "DCE_MechV3_Neural_Compute_AllyBuff",
                "DCE.MechV3.Neural.Com.Ally.Name",
                "战术神经网：算力协议",
                "Tactical Neural Link: Compute",
                "DCE.MechV3.Neural.Com.Ally.Desc",
                "战术神经网共享着星舰级的战术推演与魔力解构算力，其增益随队伍中最高阶广播者的飞升阶段逐步跃升。\n\n效果：全队全部{g|Encyclopedia:Skills}技能{/g}依次获得 +2、+4、+7 或 +10 科技{g|Encyclopedia:Bonus}加值{/g}，{g|SpellsDispelMagic}解除魔法{/g}{g|Encyclopedia:Check}检定{/g}依次获得 +1、+3、+5 或 +8 加值，且自一阶起全部{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}依次提高 1、2 或 3 点。",
                "The Tactical Neural Link pools starship-grade logic across the party, scaling with the highest-tier broadcaster.\n\nBenefit: Grants the party +2, +4, +7, or +10 to all skills, +1, +3, +5, or +8 to Dispel Magic checks, and +1, +2, or +3 to spell DCs from Tier I onward.",
                iconCom,
                "StayOnDeath",
                new NeuralLinkV3AllyComputeComponent());

            NeuralOffenseModeBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Offense_Buff,
                "DCE_MechV3_Neural_Offense_ModeBuff",
                "DCE.MechV3.Neural.Off.Mode.Name",
                "神经网广播：进攻协议",
                "Neural Broadcast: Offense",
                "DCE.MechV3.Neural.Off.Mode.Desc",
                "以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「进攻协议」。",
                "Free action broadcast of Offense Protocol to the entire party.",
                iconOff,
                "HiddenInUi, StayOnDeath",
                new NeuralLinkV3ModeComponent { Mode = NeuralLinkProtocolMode.Offense });

            NeuralDefenseModeBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Defense_Buff,
                "DCE_MechV3_Neural_Defense_ModeBuff",
                "DCE.MechV3.Neural.Def.Mode.Name",
                "神经网广播：防御协议",
                "Neural Broadcast: Defense",
                "DCE.MechV3.Neural.Def.Mode.Desc",
                "以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「防御协议」。",
                "Free action broadcast of Defense Protocol to the entire party.",
                iconDef,
                "HiddenInUi, StayOnDeath",
                new NeuralLinkV3ModeComponent { Mode = NeuralLinkProtocolMode.Defense });

            NeuralComputeModeBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.NeuralV3_Compute_Buff,
                "DCE_MechV3_Neural_Compute_ModeBuff",
                "DCE.MechV3.Neural.Com.Mode.Name",
                "神经网广播：算力协议",
                "Neural Broadcast: Compute",
                "DCE.MechV3.Neural.Com.Mode.Desc",
                "以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「算力协议」。",
                "Free action broadcast of Compute Protocol to the entire party.",
                iconCom,
                "HiddenInUi, StayOnDeath",
                new NeuralLinkV3ModeComponent { Mode = NeuralLinkProtocolMode.Compute });

            NeuralOffenseToggle = BlueprintHelper.CreateActivatableAbility(
                ModGuids.MechV3.NeuralV3_Offense_Toggle,
                "DCE_MechV3_Neural_Offense_Toggle",
                "DCE.MechV3.Neural.Off.Toggle.Name",
                "战术神经网 · 进攻协议",
                "Tactical Neural Link: Offense",
                "DCE.MechV3.Neural.Off.Toggle.Desc",
                "将神经网的算力倾注于攻势同步，引导全队在电光石火间抢占先机。\n\n效果：以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「进攻协议」，提升全队的{g|Encyclopedia:Initiative}先攻{/g}、{g|Encyclopedia:Attack}攻击{/g}、法术穿透与武器{g|Encyclopedia:Damage}伤害{/g}，并随飞升阶层逐步削弱敌人的{g|Encyclopedia:Concealment}隐蔽{/g}。此协议与防御、算力协议互斥；若你已启封「卡桑德莉之境」，三项协议将同时全额生效。",
                "Channel neural bandwidth into offensive coordination.\n\nBenefit: Toggle as a free action to broadcast Offense Protocol across the party, boosting Initiative, attack, spell penetration, and weapon damage while reducing enemy concealment at higher tiers. Mutually exclusive with Defense and Compute unless Aspect of Casandalee is active.",
                iconOff,
                NeuralOffenseModeBuff,
                activateCommand: UnitCommand.CommandType.Free);

            NeuralDefenseToggle = BlueprintHelper.CreateActivatableAbility(
                ModGuids.MechV3.NeuralV3_Defense_Toggle,
                "DCE_MechV3_Neural_Defense_Toggle",
                "DCE.MechV3.Neural.Def.Toggle.Name",
                "战术神经网 · 防御协议",
                "Tactical Neural Link: Defense",
                "DCE.MechV3.Neural.Def.Toggle.Desc",
                "将神经网的算力转入协同护卫，以精密预警替同伴化解致命锋芒。\n\n效果：以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「防御协议」，提升全队的{g|Encyclopedia:Armor_Class}防御等级{/g}与全部{g|Encyclopedia:Saving_Throw}豁免检定{/g}，并随飞升阶层逐步赋予护命与全元素{g|Encyclopedia:Energy_Resistance}抗性{/g}。此协议与进攻、算力协议互斥；若你已启封「卡桑德莉之境」，三项协议将同时全额生效。",
                "Redirect neural bandwidth into predictive defense.\n\nBenefit: Toggle as a free action to broadcast Defense Protocol across the party, boosting AC and saving throws while granting Fortification and elemental resistance at higher tiers. Mutually exclusive with Offense and Compute unless Aspect of Casandalee is active.",
                iconDef,
                NeuralDefenseModeBuff,
                activateCommand: UnitCommand.CommandType.Free);

            NeuralComputeToggle = BlueprintHelper.CreateActivatableAbility(
                ModGuids.MechV3.NeuralV3_Compute_Toggle,
                "DCE_MechV3_Neural_Compute_Toggle",
                "DCE.MechV3.Neural.Com.Toggle.Name",
                "战术神经网 · 算力协议",
                "Tactical Neural Link: Compute",
                "DCE.MechV3.Neural.Com.Toggle.Desc",
                "将神经网的算力汇集为共享智库，令全队在博学、施法与破魔领域皆如臂使指。\n\n效果：以{g|Encyclopedia:Free_Action}自由动作{/g}向全队不限距离广播「算力协议」，提升全队的全部{g|Encyclopedia:Skills}技能{/g}、{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}与{g|SpellsDispelMagic}解除魔法{/g}{g|Encyclopedia:Check}检定{/g}。此协议与进攻、防御协议互斥；若你已启封「卡桑德莉之境」，三项协议将同时全额生效。",
                "Pool starship computation into a shared tactical mind.\n\nBenefit: Toggle as a free action to broadcast Compute Protocol across the party, boosting all skills, spell DCs, and Dispel Magic checks. Mutually exclusive with Offense and Defense unless Aspect of Casandalee is active.",
                iconCom,
                NeuralComputeModeBuff,
                activateCommand: UnitCommand.CommandType.Free);
        }

        // =====================================================================
        // 3. 三大核心操作系统
        // =====================================================================
        private static void BuildOperatingSystems()
        {
            // (1) 时铜神经加速器
            var osH = MechImplantCatalog.FindById("os_horacalcum_accel");
            var iconH = IconLoader.Load(osH.IconName, osH.FallbackVanillaGuid);

            var resH = BlueprintHelper.CreateAbilityResource(
                ModGuids.MechV3.Os_HoracalcumAccel_Resource,
                "DCE_MechV3_OsHoracalcum_Resource",
                "DCE.MechV3.OsHoracalcum.Res",
                "时隙加速充能",
                "Chrono Surge Charges",
                baseValue: 3,
                icon: iconH);

            var buffH = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Os_HoracalcumAccel_Buff,
                "DCE_MechV3_OsHoracalcum_Buff",
                "DCE.MechV3.OsHoracalcum.Buff.Name",
                "时隙加速",
                "Chrono Surge",
                "DCE.MechV3.OsHoracalcum.Buff.Desc",
                "你的主观时间流速被时铜神经大幅拉长，敌人的动作尽显迟缓。\n\n效果：你在全力攻击时额外获得 1 次满{g|Encyclopedia:BAB}基础攻击加值{/g}攻击（可与{g|SpellsHaste}加速术{/g}叠加）；{g|Encyclopedia:Attack}攻击{/g}检定获得 +2 {g|Encyclopedia:Bonus}加值{/g}且每拥有一个机械飞升阶层额外 +1，闪避{g|Encyclopedia:Armor_Class}防御等级{/g}获得 +3 加值且每拥有一个机械飞升阶层额外 +1，武器{g|Encyclopedia:Damage}伤害{/g}每拥有一个机械飞升阶层额外提高 2 点。达到机械飞升三阶及以上时，激活期间每场战斗施放的前 2 个非戏法{g|Encyclopedia:Spell}法术{/g}自动瞬发。",
                "Horacalcum filaments stretch your perception of time.\n\nBenefit: Gain 1 extra full-BAB attack (stacks with Haste), +2 attack (+1 per ascension tier), +3 dodge AC (+1 per tier), and +2 weapon damage per tier. From Tier III onward, your first 2 non-cantrip spells per combat while active are Quickened.",
                iconH,
                "StayOnDeath",
                new HoracalcumChronoSurgeBuffComponent());

            var abilH = CreateSelfCastAbility(
                ModGuids.MechV3.Os_HoracalcumAccel_Ability,
                "DCE_MechV3_OsHoracalcum_Ability",
                "DCE.MechV3.OsHoracalcum.Abil.Name",
                "时隙加速",
                "Chrono Surge",
                "DCE.MechV3.OsHoracalcum.Abil.Desc",
                "短暂超频体内的时铜微丝，将自身推入超越凡俗感官的极速间隙。\n\n效果：以{g|Encyclopedia:Free_Action}自由动作{/g}进入「时隙加速」状态，持续 3 {g|Encyclopedia:Combat_Round}轮{/g}。每日可使用 3 次，且每拥有一个机械飞升阶层额外增加 1 次；若已启封「奇点义体矩阵」，则不再受每日次数限制且持续时间延长至 5 轮。",
                "Briefly overclock your horacalcum conduits into accelerated time.\n\nBenefit: Activate Chrono Surge as a free action for 3 rounds (3 uses per day, plus 1 per ascension tier; unlimited and 5 rounds with Singularity Implant Matrix).",
                iconH,
                UnitCommand.CommandType.Free,
                new GameAction[]
                {
                    new ContextActionActivateOsBurst { Resource = resH, TargetBuff = buffH, BaseRounds = 3 }
                },
                new AbilityCasterOsBurstCheck { Resource = resH });

            BlueprintHelper.CreateFeature(
                osH.Guid,
                "DCE_MechV3_OsHoracalcum_Feature",
                "DCE.MechV3.OsHoracalcum.Name",
                osH.NameZh, osH.NameEn,
                "DCE.MechV3.OsHoracalcum.Desc",
                osH.DescZh, osH.DescEn,
                iconH,
                components: new BlueprintComponent[]
                {
                    new HoracalcumAccelPassiveComponent(),
                    new OsDynamicResourceSyncComponent { Resource = resH },
                    BlueprintHelper.CreateAddAbilityResource(resH, amount: 0, restore: true),
                    BlueprintHelper.CreateAddFacts(abilH)
                });

            // (2) 星舰算力接入仓
            var osC = MechImplantCatalog.FindById("os_starship_cyberdeck");
            var iconC = IconLoader.Load(osC.IconName, osC.FallbackVanillaGuid);

            ComputeErosionDebuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Os_StarshipCyberdeck_ErosionDebuff,
                "DCE_MechV3_ComputeErosion_Debuff",
                "DCE.MechV3.ComputeErosion.Name",
                "算力侵蚀",
                "Compute Erosion",
                "DCE.MechV3.ComputeErosion.Desc",
                "星舰主脑的解构算法正瓦解目标周身的防御规律。\n\n效果：目标的所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}与{g|Encyclopedia:Armor_Class}防御等级{/g}承受 -3 {g|Encyclopedia:Penalty}减值{/g}，且{g|Encyclopedia:Spell_Resistance}法术抗力{/g}降低 6 点。",
                "Hostile starship algorithms unravel the target's defenses.\n\nEffect: Suffers a -3 penalty to all saving throws and AC, and -6 to spell resistance.",
                iconC,
                null,
                new ComputeErosionDebuffComponent());

            BlueprintHelper.CreateFeature(
                osC.Guid,
                "DCE_MechV3_OsCyberdeck_Feature",
                "DCE.MechV3.OsCyberdeck.Name",
                osC.NameZh, osC.NameEn,
                "DCE.MechV3.OsCyberdeck.Desc",
                osC.DescZh, osC.DescEn,
                iconC,
                components: new BlueprintComponent[]
                {
                    new StarshipCyberdeckPassiveComponent()
                });

            // (3) 纳米狂暴核心
            var osB = MechImplantCatalog.FindById("os_nanite_berserk");
            var iconB = IconLoader.Load(osB.IconName, osB.FallbackVanillaGuid);

            var resB = BlueprintHelper.CreateAbilityResource(
                ModGuids.MechV3.Os_NaniteBerserk_Resource,
                "DCE_MechV3_OsBerserk_Resource",
                "DCE.MechV3.OsBerserk.Res",
                "狂暴超载充能",
                "Berserk Overdrive Charges",
                baseValue: 3,
                icon: iconB);

            var buffB = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Os_NaniteBerserk_Buff,
                "DCE_MechV3_OsBerserk_Buff",
                "DCE.MechV3.OsBerserk.Buff.Name",
                "狂暴超载",
                "Berserk Overdrive",
                "DCE.MechV3.OsBerserk.Buff.Desc",
                "体内的维修纳米集群已进入最高限度的狂暴增殖状态，令致命创伤在眨眼间愈合。\n\n效果：你每{g|Encyclopedia:Combat_Round}轮{/g}获得 15 点{g|Encyclopedia:Fast_Healing}快速回复{/g}（每拥有一个机械飞升阶层额外提高 8 点，且不会被伤害打断）；{g|Encyclopedia:MeleeAttack}近战攻击{/g}与{g|Encyclopedia:Critical}重击{/g}确认检定获得 +5 {g|Encyclopedia:Bonus}加值{/g}，近战{g|Encyclopedia:Damage}伤害{/g}每拥有一个机械飞升阶层额外提高 3 点；你同时免疫{g|ConditionFrightened}惊恐{/g}、{g|ConditionStunned}震慑{/g}与失能，且持续期间{g|Encyclopedia:HP}生命值{/g}不会降至 1 点以下。",
                "Repair nanites surge into relentless overdrive, knitting wounds as fast as steel can open them.\n\nBenefit: Gain uninterrupted Fast Healing 15 (+8 per ascension tier), +5 melee attack and critical confirmation, +3 melee damage per tier, immunity to fear, stun, and incapacitation, and your HP cannot drop below 1.",
                iconB,
                "StayOnDeath",
                new NaniteBerserkOverdriveBuffComponent(),
                new AddConditionImmunity { Condition = UnitCondition.Frightened },
                new AddConditionImmunity { Condition = UnitCondition.Stunned },
                new AddConditionImmunity { Condition = UnitCondition.Helpless },
                new AddConditionImmunity { Condition = UnitCondition.Unconscious },
                new UnitHealthGuard { HealthPercent = 1 },
                CreateBuffDescriptorImmunity(SpellDescriptor.Fear | SpellDescriptor.Stun));

            var abilB = CreateSelfCastAbility(
                ModGuids.MechV3.Os_NaniteBerserk_Ability,
                "DCE_MechV3_OsBerserk_Ability",
                "DCE.MechV3.OsBerserk.Abil.Name",
                "狂暴超载",
                "Berserk Overdrive",
                "DCE.MechV3.OsBerserk.Abil.Desc",
                "释放蛰伏于骨髓深处的纳米集群，在剧痛与战火中化作不可阻挡的钢铁狂战士。\n\n效果：以{g|Encyclopedia:Free_Action}自由动作{/g}进入「狂暴超载」状态，持续 5 {g|Encyclopedia:Combat_Round}轮{/g}。每日可使用 3 次，且每拥有一个机械飞升阶层额外增加 1 次；若已启封「奇点义体矩阵」，则不再受每日次数限制。",
                "Unleash dormant repair nanites into an unstoppable battle trance.\n\nBenefit: Activate Berserk Overdrive as a free action for 5 rounds (3 uses per day, plus 1 per ascension tier; unlimited with Singularity Implant Matrix).",
                iconB,
                UnitCommand.CommandType.Free,
                new GameAction[]
                {
                    new ContextActionActivateOsBurst { Resource = resB, TargetBuff = buffB, BaseRounds = 5 }
                },
                new AbilityCasterOsBurstCheck { Resource = resB });

            BlueprintHelper.CreateFeature(
                osB.Guid,
                "DCE_MechV3_OsBerserk_Feature",
                "DCE.MechV3.OsBerserk.Name",
                osB.NameZh, osB.NameEn,
                "DCE.MechV3.OsBerserk.Desc",
                osB.DescZh, osB.DescEn,
                iconB,
                components: new BlueprintComponent[]
                {
                    new NaniteBerserkPassiveComponent(),
                    new MechStackablePhysicalDR { FormulaKind = MechDrFormulaKind.NaniteBerserkOs },
                    new OsDynamicResourceSyncComponent { Resource = resB },
                    BlueprintHelper.CreateAddAbilityResource(resB, amount: 0, restore: true),
                    BlueprintHelper.CreateAddFacts(abilB)
                });
        }

        // =====================================================================
        // 4. 八大常驻天陨铁锻体
        // =====================================================================
        private static void BuildSkymetals()
        {
            RegisterSkymetal("sky_adamantine",
                new AdamantineForgingComponent(),
                new MechStackablePhysicalDR { FormulaKind = MechDrFormulaKind.AdamantineSkymetal });
            RegisterSkymetal("sky_inubrix", new InubrixForgingComponent());
            RegisterSkymetal("sky_siccatite_hot", new SiccatiteForgingComponent { EnergyType = DamageEnergyType.Fire });
            RegisterSkymetal("sky_siccatite_cold", new SiccatiteForgingComponent { EnergyType = DamageEnergyType.Cold });
            RegisterSkymetal("sky_djezet", new DjezetForgingComponent());

            var noqualEntry = MechImplantCatalog.FindById("sky_noqual");
            var noqualIcon = IconLoader.Load(noqualEntry.IconName, noqualEntry.FallbackVanillaGuid);
            NoqualDispelSurgeBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Sky_Noqual_DispelBuff,
                "DCE_MechV3_NoqualDispelSurge_Buff",
                "DCE.MechV3.NoqualSurge.Name",
                "无缺晶破法激涌",
                "Noqual Dispel Surge",
                "DCE.MechV3.NoqualSurge.Desc",
                "被无缺晶吞噬的敌方魔力正回流至你的经脉，转化为炽烈的反击动能。\n\n效果：你造成的所有{g|Encyclopedia:Damage}伤害{/g}提高 20%（若已启封「超限天陨熔炉」则提高 40%）。",
                "Unraveled enemy magic surges back through your noqual lattice.\n\nBenefit: Increases all damage you deal by 20% (40% with Overclocked Skymetal Forge).",
                noqualIcon,
                "StayOnDeath",
                new NoqualDispelSurgeBuffComponent());
            RegisterSkymetal("sky_noqual", new NoqualForgingComponent());

            var abysiumEntry = MechImplantCatalog.FindById("sky_abysium");
            var abysiumIcon = IconLoader.Load(abysiumEntry.IconName, abysiumEntry.FallbackVanillaGuid);
            AbysiumRadiationDebuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Sky_Abysium_RadiationDebuff,
                "DCE_MechV3_AbysiumRadiation_Debuff",
                "DCE.MechV3.AbysiumRad.Name",
                "渊铀辐射",
                "Abysium Radiation",
                "DCE.MechV3.AbysiumRad.Desc",
                "幽蓝的星际射线正在侵蚀目标的血肉与防线。\n\n效果：目标的{g|Encyclopedia:Attack}攻击{/g}检定、{g|Encyclopedia:Armor_Class}防御等级{/g}与{g|Encyclopedia:Saving_Throw}豁免检定{/g}随施加者的飞升阶层承受日益加深的{g|Encyclopedia:Penalty}减值{/g}；在超限态及以上时会同时陷入{g|ConditionSickened}恶心{/g}并每{g|Encyclopedia:Combat_Round}轮{/g}承受酸蚀辐射{g|Encyclopedia:Damage}伤害{/g}；在满载态下全部六项{g|Encyclopedia:Ability_Scores}属性值{/g}亦会下降，且对抗施加者效果的豁免检定须掷两次骰子并取较低值。",
                "Cold blue radiation withers the victim's body and defenses.\n\nEffect: Inflicts escalating penalties to attack, AC, and saving throws; at Overdrive and above, also inflicts Sickened and acid damage each round; at Max state, lowers all ability scores and forces disadvantage on saves against the caster.",
                abysiumIcon,
                null,
                new AbysiumRadiationDebuffComponent());
            RegisterSkymetal("sky_abysium", new AbysiumForgingComponent());

            RegisterSkymetal("sky_horacalcum", new HoracalcumForgingComponent());
        }

        private static void RegisterSkymetal(string catalogId, params BlueprintComponent[] comps)
        {
            var e = MechImplantCatalog.FindById(catalogId);
            var icon = IconLoader.Load(e.IconName, e.FallbackVanillaGuid);
            BlueprintHelper.CreateFeature(
                e.Guid,
                $"DCE_MechV3_{catalogId}_Feature",
                $"DCE.MechV3.{catalogId}.Name",
                e.NameZh, e.NameEn,
                $"DCE.MechV3.{catalogId}.Desc",
                e.DescZh, e.DescEn,
                icon,
                components: comps ?? Array.Empty<BlueprintComponent>());
        }

        // =====================================================================
        // 5. 十七项赛博植入物 + 自研偏好超正常 + 至高持久回退 + 老档可叠加补偿
        // =====================================================================
        private static void BuildImplantsAndSpecialFeatures()
        {
            // 保留已注册蓝图以确保旧存档兼容（新选择列表不再暴露）
            var iconCoproc = IconLoader.Load(IconLoader.IconNames.ImpMetamagicCoproc, ModGuids.VanillaV3.FavoriteMetamagicSelection);
            FavoriteMetamagicCompletelyNormalFeature = BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Feat_FavoriteMetamagicCompletelyNormal,
                "DCE_MechV3_FavMetamagicCompletelyNormal_Feature",
                "DCE.MechV3.FavMM.CN.Name",
                "偏好超魔（超正常）",
                "Favorite Metamagic — Completely Normal",
                "DCE.MechV3.FavMM.CN.Desc",
                "你对超正常法术的解构已臻化境。\n\n效果：当你为{g|Encyclopedia:Spell}法术{/g}应用「超魔（超正常法术）」时，其法术环位额外再降低 1 级（最低降至戏法）。",
                "Your command over Completely Normal Spell reaches uncanny elegance.\n\nBenefit: Reduces the spell level adjustment of Completely Normal Spell by an additional 1 level.",
                iconCoproc,
                components: new BlueprintComponent[]
                {
                    new FavoriteMetamagicCompletelyNormalComponent()
                });

            // 未安装 WorldCrawl 时的至高持久法术回退特性
            var iconMem = IconLoader.Load(IconLoader.IconNames.ImpMemoryCore, ModGuids.VanillaV3.EnduringSpells);
            SupremeEnduringFallbackFeature = BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Feat_SupremeEnduringFallback,
                "DCE_MechV3_SupremeEnduringFallback_Feature",
                "DCE.MechV3.SupremeEnduring.Name",
                "至高持久法术",
                "Supreme Enduring Spells",
                "DCE.MechV3.SupremeEnduring.Desc",
                "记忆核将中程法术的魔力衰减压缩至近乎停滞。\n\n效果：你施放的原定持续 1 至 5 分钟的增益{g|Encyclopedia:Spell}法术{/g}，其持续时间自动延长至 25 分钟。",
                "Your chronal core slows spell decay nearly to a halt.\n\nBenefit: Helpful spells you cast that would last 1 to 5 minutes last 25 minutes instead.",
                iconMem,
                components: new BlueprintComponent[]
                {
                    new SupremeEnduringFallbackComponent()
                });

            // 老档重复已学补偿特性（Ranks = 20）
            var iconCap = IconLoader.Load(IconLoader.IconNames.ImpCapacitor, ModGuids.VanillaV3.AbundantCasting);
            LegacyCompCasterFeature = BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Feat_LegacyComp_Caster,
                "DCE_MechV3_LegacyComp_Caster_Feature",
                "DCE.MechV3.LegacyComp.Caster.Name",
                "奥术冗余补偿",
                "Arcane Redundancy Compensation",
                "DCE.MechV3.LegacyComp.Caster.Desc",
                "当赛博植入物与你早已掌握的神话秘法重合时，多余的算力并未浪费，而是沉淀为更为精纯的魔力增幅。\n\n效果：每层为你常驻提供 +1 {g|Encyclopedia:Caster_Level}施法者等级{/g}、+1 {g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}与 +2 法术穿透。",
                "Overlapping cybernetic and mythic arcanum condense into pure magical potency.\n\nBenefit: Each rank grants +1 caster level, +1 spell DC, and +2 spell penetration.",
                iconCap,
                ranks: 20,
                components: new BlueprintComponent[]
                {
                    new LegacyCompCasterComponent()
                });

            var iconServo = IconLoader.Load(IconLoader.IconNames.ImpServoArm, ModGuids.VanillaV3.PowerAttackMythicFeat);
            LegacyCompMartialFeature = BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Feat_LegacyComp_Martial,
                "DCE_MechV3_LegacyComp_Martial_Feature",
                "DCE.MechV3.LegacyComp.Martial.Name",
                "战备冗余补偿",
                "Martial Redundancy Compensation",
                "DCE.MechV3.LegacyComp.Martial.Desc",
                "当赛博植入物与你早已精通的神话战技重合时，冗余的强化回路便化作更加扎实的力量与体魄。\n\n效果：每层为你常驻提供 +2 {g|Encyclopedia:Attack}攻击{/g}、+3 武器{g|Encyclopedia:Damage}伤害{/g}、+2 {g|Encyclopedia:Armor_Class}防御等级{/g}与 +20 点最大{g|Encyclopedia:HP}生命值{/g}。",
                "Overlapping combat implants and mythic prowess refine themselves into raw martial strength.\n\nBenefit: Each rank grants +2 attack, +3 weapon damage, +2 AC, and +20 maximum HP.",
                iconServo,
                ranks: 20,
                components: new BlueprintComponent[]
                {
                    new LegacyCompMartialComponent()
                });

            // 17 项赛博植入物
            RegisterImplant("imp_capacitor");

            MemoryCoreFeature = RegisterImplant("imp_memory_core", new MemoryCoreResourceBonusComponent());

            RegisterImplant("imp_metamagic_coproc");
            RegisterImplant("imp_servo_arm", new ServoArmPassiveComponent());
            RegisterImplant("imp_visual_cortex", new VisualCortexFirstStrikeMaxComponent());
            RegisterImplant("imp_smart_ballistics", new SmartBallisticsLv13Component());
            RegisterImplant("imp_reflex_synergy", new ReflexSynergyLv13Component());

            RegisterImplant(
                "imp_nanite_heart",
                new NaniteHeartLastStandBonusComponent(),
                CreateBuffDescriptorImmunity(SpellDescriptor.Disease | SpellDescriptor.Poison));

            RegisterImplant("imp_mithral_plating", new MithralPlatingLv11Component());
            RegisterImplant("imp_force_field", new MicroForceFieldComponent());
            RegisterImplant("imp_auto_injector", new AutoInjectorPumpComponent());

            var adrenEntry = MechImplantCatalog.FindById("imp_adrenaline_pump");
            var adrenIcon = IconLoader.Load(adrenEntry.IconName, adrenEntry.FallbackVanillaGuid);
            AdrenalinePumpBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Imp_AdrenalinePump_Buff,
                "DCE_MechV3_AdrenalinePump_Buff",
                "DCE.MechV3.AdrenalineBuff.Name",
                "肾上腺素超频",
                "Adrenaline Overclock",
                "DCE.MechV3.AdrenalineBuff.Desc",
                "奔涌的合成肾上腺素将你的杀意转化为惊人的恢复力与爆发力。\n\n效果：持续期间，你每{g|Encyclopedia:Combat_Round}轮{/g}获得 10 点{g|Encyclopedia:Fast_Healing}快速回复{/g}（每拥有一个机械飞升阶层额外提高 4 点），{g|Encyclopedia:Attack}攻击{/g}检定获得 +3 {g|Encyclopedia:Bonus}加值{/g}，且武器{g|Encyclopedia:Damage}伤害{/g}每拥有一个机械飞升阶层额外提高 2 点。",
                "Synthetic adrenaline floods your bloodstream.\n\nBenefit: Gain Fast Healing 10 (+4 per ascension tier), +3 attack, and +2 weapon damage per tier.",
                adrenIcon,
                "StayOnDeath",
                new AdrenalineOverclockBuffComponent());
            RegisterImplant("imp_adrenaline_pump", new AdrenalinePumpTriggerComponent());

            RegisterImplant(
                "imp_mind_firewall",
                new MindFirewallComponent(),
                new AddConditionImmunity { Condition = UnitCondition.Frightened },
                new AddConditionImmunity { Condition = UnitCondition.Confusion },
                new AddConditionImmunity { Condition = UnitCondition.Sleeping },
                CreateBuffDescriptorImmunity(SpellDescriptor.Fear | SpellDescriptor.Confusion | SpellDescriptor.Sleep | SpellDescriptor.Charm));

            RegisterImplant(
                "imp_pain_editor",
                new PainEditorComponent(),
                new AddConditionImmunity { Condition = UnitCondition.Fatigued },
                new AddConditionImmunity { Condition = UnitCondition.Exhausted },
                new AddConditionImmunity { Condition = UnitCondition.Sickened },
                new AddConditionImmunity { Condition = UnitCondition.Nauseated },
                CreateBuffDescriptorImmunity(SpellDescriptor.Bleed | SpellDescriptor.Fatigue | SpellDescriptor.Exhausted | SpellDescriptor.Sickened | SpellDescriptor.Nauseated));

            RegisterImplant(
                "imp_construct_frame",
                new ConstructFrameComponent(),
                new AddConditionImmunity { Condition = UnitCondition.Paralyzed },
                new AddConditionImmunity { Condition = UnitCondition.Stunned },
                new AddConditionImmunity { Condition = UnitCondition.Petrified },
                CreateBuffDescriptorImmunity(SpellDescriptor.Bleed | SpellDescriptor.Paralysis | SpellDescriptor.Stun | SpellDescriptor.Petrified),
                new AddImmunityToAbilityScoreDamage { Drain = true },
                new AddImmunityToEnergyDrain());

            RegisterImplant(
                "imp_tactical_eye",
                new TacticalEyeComponent(),
                new AddCondition { Condition = UnitCondition.TrueSeeing },
                new IgnoreConcealment());

            // 臂载电浆发射器 + 电浆射线（每日 8 次 + 记忆核 +3）
            var plasmaEntry = MechImplantCatalog.FindById("imp_plasma_emitter");
            var plasmaIcon = IconLoader.Load(plasmaEntry.IconName, plasmaEntry.FallbackVanillaGuid);
            var plasmaRes = BlueprintHelper.CreateAbilityResource(
                ModGuids.MechV3.Imp_PlasmaEmitter_Resource,
                "DCE_MechV3_PlasmaEmitter_Resource",
                "DCE.MechV3.PlasmaEmitter.Res",
                "电浆射线充能",
                "Plasma Ray Charges",
                baseValue: 8,
                icon: plasmaIcon);

            var plasmaRay = CreateTargetedTouchAbility(
                ModGuids.MechV3.Imp_PlasmaEmitter_RayAbility,
                "DCE_MechV3_PlasmaEmitter_RayAbility",
                "DCE.MechV3.PlasmaEmitter.Ray.Name",
                "电浆射线",
                "Plasma Ray",
                "DCE.MechV3.PlasmaEmitter.Ray.Desc",
                "沿前臂导轨瞬间蓄能，向视野内的敌人倾泻一道灼白的电离光束。\n\n效果：以{g|Encyclopedia:Standard_Actions}标准动作{/g}发动一次{g|Encyclopedia:TouchAttack}远程接触攻击{/g}，对目标造成相当于你机械飞升阶层三倍数量 d6 的半火焰半电击{g|Encyclopedia:Damage}伤害{/g}，并额外附加等于你{g|Numeria}纽玫瑞亚{/g}改造协同点数的伤害。每日可使用 8 次（若已植入「时序稳态记忆核」则额外增加 3 次）。",
                "Charge your forearm rails to loose a blinding beam of ionized fire.\n\nBenefit: Standard action ranged touch attack dealing 3d6 plasma damage per ascension tier (split between fire and electricity) plus your Numerian synergy points. Usable 8 times per day (+3 with Chronal Stability Memory Core).",
                plasmaIcon,
                new ContextActionPlasmaRayV3(),
                plasmaRes);

            RegisterImplant(
                "imp_plasma_emitter",
                new PlasmaEmitterPassiveComponent(),
                new PlasmaResourceSyncComponent { Resource = plasmaRes },
                BlueprintHelper.CreateAddAbilityResource(plasmaRes, amount: 0, restore: true),
                BlueprintHelper.CreateAddFacts(plasmaRay));
        }

        private static BlueprintFeature RegisterImplant(string catalogId, params BlueprintComponent[] components)
        {
            var e = MechImplantCatalog.FindById(catalogId);
            var icon = IconLoader.Load(e.IconName, e.FallbackVanillaGuid);
            return BlueprintHelper.CreateFeature(
                e.Guid,
                $"DCE_MechV3_{catalogId}_Feature",
                $"DCE.MechV3.{catalogId}.Name",
                e.NameZh, e.NameEn,
                $"DCE.MechV3.{catalogId}.Desc",
                e.DescZh, e.DescEn,
                icon,
                components: components ?? Array.Empty<BlueprintComponent>());
        }

        // =====================================================================
        // 6. 三终极飞升核心 + 神圣号超载矩阵 + 第 4 章双分支 + 第 5 章合流与烙印
        // =====================================================================
        private static void BuildCapstonesAndLateGame()
        {
            // (1) 卡桑德莉之境 + 神圣号超载矩阵（标准动作，每日 1 次，10 分钟光环 + 前 3 轮峰值）
            var capC = MechImplantCatalog.FindById("cap_casandalee");
            var iconCapC = IconLoader.Load(capC.IconName, capC.FallbackVanillaGuid);

            var matrixRes = BlueprintHelper.CreateAbilityResource(
                ModGuids.MechV3.DivinityMatrixV3_Resource,
                "DCE_MechV3_DivinityMatrix_Resource",
                "DCE.MechV3.DivinityMatrix.Res",
                "神圣号超载矩阵",
                "Divinity Overload Matrix",
                baseValue: 1,
                icon: iconCapC);

            DivinityMatrixV3AuraBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.DivinityMatrixV3_AuraBuff,
                "DCE_MechV3_DivinityMatrix_AuraBuff",
                "DCE.MechV3.DivinityMatrix.Aura.Name",
                "神圣号超载矩阵",
                "Divinity Overload Matrix",
                "DCE.MechV3.DivinityMatrix.Aura.Desc",
                "璀璨的星舰神性光环笼罩着整支队伍，令每个人的技艺与防线都臻于完美。\n\n效果：你在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、全部{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上均获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}，并获得{g|Encyclopedia:Damage_Reduction}伤害减免{/g} 10/- 与全元素{g|Encyclopedia:Energy_Resistance}抗性{/g} 20。",
                "A luminous starship halo wraps the crusade in effortless perfection.\n\nBenefit: Grants +4 to attack, damage, AC, saving throws, spell penetration, and spell DCs, DR 10/-, and elemental resistance 20.",
                iconCapC,
                "StayOnDeath",
                new DivinityMatrixV3AuraBuffComponent(),
                new MechStackablePhysicalDR { FormulaKind = MechDrFormulaKind.Fixed, FixedValue = 10 });

            DivinityMatrixV3PeakBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.DivinityMatrixV3_Peak3RoundBuff,
                "DCE_MechV3_DivinityMatrix_PeakBuff",
                "DCE.MechV3.DivinityMatrix.Peak.Name",
                "神圣号超载矩阵 · 峰值",
                "Divinity Overload Matrix — Peak",
                "DCE.MechV3.DivinityMatrix.Peak.Desc",
                "超载矩阵正处于能量峰值，一切阻挡在前的甲胄与抗性都如同薄纸般脆弱。\n\n效果：持续期间，你的所有武器与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:Damage}伤害{/g}自动最大化，并无视敌人的{g|Encyclopedia:Damage_Reduction}伤害减免{/g}、元素{g|Encyclopedia:Energy_Resistance}抗性{/g}与{g|Encyclopedia:Energy_Immunity}免疫{/g}。",
                "The overload matrix surges at peak output.\n\nBenefit: All weapon and spell damage you deal is maximized and ignores DR, elemental resistances, and immunities.",
                iconCapC,
                "StayOnDeath",
                new DivinityMatrixV3PeakBuffComponent());

            var matrixAbil = CreateSelfCastAbility(
                ModGuids.MechV3.DivinityMatrixV3_Ability,
                "DCE_MechV3_DivinityMatrix_Ability",
                "DCE.MechV3.DivinityMatrix.Abil.Name",
                "神圣号超载矩阵",
                "Divinity Overload Matrix",
                "DCE.MechV3.DivinityMatrix.Abil.Desc",
                "唤醒沉睡在「卡桑德莉之境」深处的远古星舰核心，以神性光环笼罩整支远征队伍。\n\n效果：每日可使用 1 次，以{g|Encyclopedia:Standard_Actions}标准动作{/g}展开持续 10 分钟的超频光环，使全队在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、全部{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}，并获得{g|Encyclopedia:Damage_Reduction}伤害减免{/g} 10/- 与全元素{g|Encyclopedia:Energy_Resistance}抗性{/g} 20。光环展开后的前 3 {g|Encyclopedia:Combat_Round}轮{/g}内，全队所有武器与法术伤害自动最大化且无视伤害减免、抗性与{g|Encyclopedia:Energy_Immunity}免疫{/g}。",
                "Awaken the ancient core within Aspect of Casandalee to bathe the party in starship radiance.\n\nBenefit: Standard action (once per day, 10 minutes): grants the party +4 to attack, damage, AC, saves, spell penetration, and DCs, DR 10/-, and elemental resistance 20. For the first 3 rounds, all party weapon and spell damage is maximized and ignores DR, resistances, and immunities.",
                iconCapC,
                UnitCommand.CommandType.Standard,
                new GameAction[] { new ContextActionApplyDivinityMatrixV3Party() },
                BlueprintHelper.CreateResourceLogic(matrixRes, 1, spend: true));

            BlueprintHelper.CreateFeature(
                capC.Guid,
                "DCE_MechV3_CapCasandalee_Feature",
                "DCE.MechV3.CapCasandalee.Name",
                capC.NameZh, capC.NameEn,
                "DCE.MechV3.CapCasandalee.Desc",
                capC.DescZh, capC.DescEn,
                iconCapC,
                components: new BlueprintComponent[]
                {
                    BlueprintHelper.CreateAddAbilityResource(matrixRes, amount: 0, restore: true),
                    BlueprintHelper.CreateAddFacts(matrixAbil)
                });

            // (2) 超限天陨熔炉
            var capS = MechImplantCatalog.FindById("cap_skymetal_forge");
            var iconCapS = IconLoader.Load(capS.IconName, capS.FallbackVanillaGuid);
            BlueprintHelper.CreateFeature(
                capS.Guid,
                "DCE_MechV3_CapSkymetalForge_Feature",
                "DCE.MechV3.CapSkymetalForge.Name",
                capS.NameZh, capS.NameEn,
                "DCE.MechV3.CapSkymetalForge.Desc",
                capS.DescZh, capS.DescEn,
                iconCapS,
                components: new BlueprintComponent[]
                {
                    new OverclockedSkymetalForgeComponent(),
                    new MechStackablePhysicalDR { FormulaKind = MechDrFormulaKind.Fixed, FixedValue = 15 }
                });

            // (3) 奇点义体矩阵（逻辑由 MechRankHelper.HasSingularityMatrix 统一驱动）
            var capM = MechImplantCatalog.FindById("cap_singularity_matrix");
            var iconCapM = IconLoader.Load(capM.IconName, capM.FallbackVanillaGuid);
            BlueprintHelper.CreateFeature(
                capM.Guid,
                "DCE_MechV3_CapSingularityMatrix_Feature",
                "DCE.MechV3.CapSingularityMatrix.Name",
                capM.NameZh, capM.NameEn,
                "DCE.MechV3.CapSingularityMatrix.Desc",
                capM.DescZh, capM.DescEn,
                iconCapM);

            // 第 4 章分支 A：深渊血肉超频 + 存档安全的 2 轮「深渊过载狂乱」Buff（强制攻击最近目标 + 禁施法 + 脱战自动移除）
            var a4Abyss = MechImplantCatalog.FindById("act4_abyss_overclock");
            var iconA4A = IconLoader.Load(a4Abyss.IconName, a4Abyss.FallbackVanillaGuid);
            Act4AbyssMadnessBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Buff_Act4_Abyss_Madness,
                "DCE_MechV3_Act4AbyssMadness_Buff",
                "DCE.MechV3.Act4AbyssMadness.Name",
                "深渊过载狂乱",
                "Abyssal Overload Frenzy",
                "DCE.MechV3.Act4AbyssMadness.Desc",
                "垂死之际，体内压抑的深渊魔血彻底冲破了星舰回路的束缚。\n\n效果：在接下来 2 {g|Encyclopedia:Combat_Round}轮{/g}内，你将被迫攻击距离最近的目标且暂时无法施放{g|Encyclopedia:Spell}法术{/g}；战斗结束时此状态自动平息。",
                "At the edge of collapse, abyssal blood overwhelms your starship limiters.\n\nEffect: For 2 rounds, you must attack the nearest target and cannot cast spells. Ends when combat ends.",
                iconA4A,
                null,
                new AddCondition { Condition = UnitCondition.AttackNearest },
                new AddCondition { Condition = UnitCondition.SpellcastingForbidden },
                new RemoveWhenCombatEnded());

            BlueprintHelper.CreateFeature(
                a4Abyss.Guid,
                "DCE_MechV3_Act4AbyssOverclock_Feature",
                "DCE.MechV3.Act4Abyss.Name",
                a4Abyss.NameZh, a4Abyss.NameEn,
                "DCE.MechV3.Act4Abyss.Desc",
                a4Abyss.DescZh, a4Abyss.DescEn,
                iconA4A,
                components: new BlueprintComponent[]
                {
                    new Act4AbyssOverclockComponent()
                });

            // 第 4 章分支 B：星舰稳态校准（士气 +25%，拆成 12 个独立隐藏子特性避免 AbilityRankType 冲突）
            var a4Star = MechImplantCatalog.FindById("act4_starship_calib");
            var iconA4S = IconLoader.Load(a4Star.IconName, a4Star.FallbackVanillaGuid);
            var a4MoraleSubFeats = CreateMoraleAmplifierSubFeatures(
                baseGuidPrefix: ModGuids.MechV3.MoraleAmp25_Prefix,
                namePrefix: "DCE_MechV3_MoraleAmp25_",
                stepLevel: 4,
                icon: iconA4S);
            BlueprintHelper.CreateFeature(
                a4Star.Guid,
                "DCE_MechV3_Act4StarshipCalib_Feature",
                "DCE.MechV3.Act4Starship.Name",
                a4Star.NameZh, a4Star.NameEn,
                "DCE.MechV3.Act4Starship.Desc",
                a4Star.DescZh, a4Star.DescEn,
                iconA4S,
                components: new BlueprintComponent[]
                {
                    new Act4StarshipCalibComponent(),
                    new AddConditionImmunity { Condition = UnitCondition.Confusion },
                    CreateBuffDescriptorImmunity(SpellDescriptor.Confusion),
                    BlueprintHelper.CreateAddFacts(a4MoraleSubFeats)
                });

            // 第 5 章合流：星渊同谐（士气 +50%，拆成 12 个独立隐藏子特性避免 AbilityRankType 冲突）+ 存档安全的首轮免借机 Buff
            var a5Harm = MechImplantCatalog.FindById("act5_astral_harmony");
            var iconA5 = IconLoader.Load(a5Harm.IconName, a5Harm.FallbackVanillaGuid);
            Act5Round1NoAoOBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Buff_Act5_Round1NoAoO,
                "DCE_MechV3_Act5Round1NoAoO_Buff",
                "DCE.MechV3.Act5Round1NoAoO.Name",
                "星渊先手",
                "Astral First Strike",
                "DCE.MechV3.Act5Round1NoAoO.Desc",
                "星渊同谐赋予你凌驾于凡俗反应之上的先手姿态。\n\n效果：战斗首{g|Encyclopedia:Combat_Round}轮{/g}内，敌人无法对你发动{g|Encyclopedia:Attack_Of_Opportunity}借机攻击{/g}。",
                "Astral-Abyssal Harmony grants unchallenged opening momentum.\n\nBenefit: Enemies cannot make attacks of opportunity against you during the first round of combat.",
                iconA5,
                "HiddenInUi, StayOnDeath",
                new AddCondition { Condition = UnitCondition.ImmuneToAttackOfOpportunity },
                new RemoveWhenCombatEnded());
            var a5MoraleSubFeats = CreateMoraleAmplifierSubFeatures(
                baseGuidPrefix: ModGuids.MechV3.MoraleAmp50_Prefix,
                namePrefix: "DCE_MechV3_MoraleAmp50_",
                stepLevel: 2,
                icon: iconA5);
            BlueprintHelper.CreateFeature(
                a5Harm.Guid,
                "DCE_MechV3_Act5AstralHarmony_Feature",
                "DCE.MechV3.Act5Harmony.Name",
                a5Harm.NameZh, a5Harm.NameEn,
                "DCE.MechV3.Act5Harmony.Desc",
                a5Harm.DescZh, a5Harm.DescEn,
                iconA5,
                components: new BlueprintComponent[]
                {
                    new Act5AstralHarmonyComponent(),
                    BlueprintHelper.CreateAddFacts(a5MoraleSubFeats)
                });

            // 第 5 章纪念烙印：深渊余烬
            AbyssEmberKillBuff = BlueprintHelper.CreateBuff(
                ModGuids.MechV3.Buff_AbyssEmberKill,
                "DCE_MechV3_AbyssEmberKill_Buff",
                "DCE.MechV3.AbyssEmber.Buff.Name",
                "深渊余烬",
                "Abyssal Ember",
                "DCE.MechV3.AbyssEmber.Buff.Desc",
                "深渊余烬在击杀敌人后微微亮起，令你的武器{g|Encyclopedia:Damage}伤害{/g}在 2 {g|Encyclopedia:Combat_Round}轮{/g}内获得 +2 科技{g|Encyclopedia:Bonus}加值{/g}。",
                "Smoldering embers kindle after a kill, granting a +2 tech bonus to weapon damage for 2 rounds.",
                iconA4A,
                "StayOnDeath",
                new AbyssEmberKillBuffComponent());

            BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Act5_Imprint_Abyss_Feature,
                "DCE_MechV3_Act5ImprintAbyss_Feature",
                "DCE.MechV3.ImprintAbyss.Name",
                "纪念烙印：深渊余烬",
                "Imprint: Abyssal Ember",
                "DCE.MechV3.ImprintAbyss.Desc",
                "尽管深渊的反噬已被彻底净化，曾焚烧过你血脉的余烬仍静静沉睡在回路深处。\n\n效果：每当你击杀一名敌人时，你会立即恢复相当于最大{g|Encyclopedia:HP}生命值{/g} 10% 的生命，并在接下来 2 {g|Encyclopedia:Combat_Round}轮{/g}内使武器{g|Encyclopedia:Damage}伤害{/g}获得 +2 科技{g|Encyclopedia:Bonus}加值{/g}。",
                "Though the Abyss has been purged from your veins, a quiet ember still lingers in your conduits.\n\nBenefit: Whenever you slay an enemy, restore 10% of your maximum HP and gain a +2 tech bonus to weapon damage for 2 rounds.",
                iconA4A,
                components: new BlueprintComponent[] { new Act5ImprintAbyssComponent() });

            // 第 5 章纪念烙印：稳态谐振
            BlueprintHelper.CreateFeature(
                ModGuids.MechV3.Act5_Imprint_Starship_Feature,
                "DCE_MechV3_Act5ImprintStarship_Feature",
                "DCE.MechV3.ImprintStarship.Name",
                "纪念烙印：稳态谐振",
                "Imprint: Steady Resonance",
                "DCE.MechV3.ImprintStarship.Desc",
                "坚守星舰秩序所沉淀下的平稳波纹已永久铭刻在你的中枢之中。\n\n效果：你的全部{g|Encyclopedia:Saving_Throw}豁免检定{/g}常驻获得 +2 科技{g|Encyclopedia:Bonus}加值{/g}，且每{g|Encyclopedia:Combat_Round}轮{/g}自动清除自身 1 项次级负面状态（包括{g|ConditionShaken}战栗{/g}、{g|ConditionSickened}恶心{/g}、{g|ConditionFatigued}疲劳{/g}、流血、眩晕或{g|ConditionNauseated}反胃{/g}）。",
                "The tranquil cadence of starship discipline remains etched permanently within your core.\n\nBenefit: Permanently grants a +2 tech bonus on all saving throws and automatically clears 1 minor negative condition each round (shaken, sickened, fatigued, bleed, dazed, or nauseated).",
                iconA4S,
                components: new BlueprintComponent[] { new Act5ImprintStarshipComponent() });
        }

        // =====================================================================
        // 内部辅助构建器
        // =====================================================================

        /// <summary>
        /// 按原版「高奏凯歌戒指」纯事件驱动三件套，为 12 项属性各自创建独立隐藏子特性，
        /// 使用 AbilityRankType.Default 彻底杜绝 ContextRankConfig 槽位碰撞。
        /// stepLevel = 4 表示 +25%；stepLevel = 2 表示 +50%。
        /// </summary>
        private static BlueprintUnitFact[] CreateMoraleAmplifierSubFeatures(string baseGuidPrefix, string namePrefix, int stepLevel, Sprite icon)
        {
            var result = new BlueprintUnitFact[MoraleAmplifiedStats.Length];
            for (int i = 0; i < MoraleAmplifiedStats.Length; i++)
            {
                var stat = MoraleAmplifiedStats[i];
                string guid = $"{baseGuidPrefix}{i + 1:x2}";
                string statName = stat.ToString();

                var rankCfg = new ContextRankConfig();
                FieldRankBaseValueType?.SetValue(rankCfg, ContextRankBaseValueType.StatBonus);
                FieldRankProgression?.SetValue(rankCfg, ContextRankProgression.DivStep);
                FieldRankStat?.SetValue(rankCfg, stat);
                FieldRankSpecificMod?.SetValue(rankCfg, ModifierDescriptor.Morale);
                FieldRankStepLevel?.SetValue(rankCfg, stepLevel);
                FieldRankType?.SetValue(rankCfg, AbilityRankType.Default);

                var addBonus = new AddContextStatBonus
                {
                    Stat = stat,
                    Descriptor = ModifierDescriptor.None,
                    Multiplier = 1,
                    Value = new ContextValue { ValueType = ContextValueType.Rank, ValueRank = AbilityRankType.Default }
                };

                var recalc = new RecalculateOnStatChange { Stat = stat };

                result[i] = BlueprintHelper.CreateFeature(
                    guid,
                    namePrefix + statName,
                    $"DCE.MechV3.{namePrefix}{statName}.Name",
                    statName, statName,
                    $"DCE.MechV3.{namePrefix}{statName}.Desc",
                    "", "",
                    icon,
                    hideInUI: true,
                    hideInCharacterSheet: true,
                    components: new BlueprintComponent[] { rankCfg, addBonus, recalc });
            }
            return result;
        }

        private static BuffDescriptorImmunity CreateBuffDescriptorImmunity(SpellDescriptor flags)
        {
            var wrapper = new SpellDescriptorWrapper();
            FieldSpellDescValue?.SetValue(wrapper, (long)flags);
            return new BuffDescriptorImmunity { Descriptor = wrapper };
        }

        private static BlueprintAbility CreateSelfCastAbility(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            UnitCommand.CommandType actionType,
            GameAction[] actions,
            params BlueprintComponent[] extraComponents)
        {
            var abil = new BlueprintAbility
            {
                Type = AbilityType.Extraordinary,
                Range = AbilityRange.Personal,
                CanTargetPoint = false,
                CanTargetEnemies = false,
                CanTargetFriends = false,
                CanTargetSelf = true,
                EffectOnAlly = AbilityEffectOnUnit.Helpful,
                EffectOnEnemy = AbilityEffectOnUnit.None,
                Animation = UnitAnimationActionCastSpell.CastAnimationStyle.Self,
                ActionType = actionType,
                AvailableMetamagic = 0,
                LocalizedDuration = new Kingmaker.Localization.LocalizedString(),
                LocalizedSavingThrow = new Kingmaker.Localization.LocalizedString(),
                ResourceAssetIds = Array.Empty<string>()
            };

            BlueprintHelper.SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);

            var runAction = new AbilityEffectRunAction
            {
                Actions = new ActionList { Actions = actions ?? Array.Empty<GameAction>() }
            };

            var comps = new List<BlueprintComponent> { runAction };
            if (extraComponents != null && extraComponents.Length > 0)
                comps.AddRange(extraComponents);

            BlueprintHelper.SetComponents(abil, comps.ToArray());
            return BlueprintHelper.RegisterBlueprint(abil, guid, bpName);
        }

        private static BlueprintAbility CreateTargetedTouchAbility(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            GameAction action,
            BlueprintAbilityResource res)
        {
            var abil = new BlueprintAbility
            {
                Type = AbilityType.Extraordinary,
                Range = AbilityRange.Close,
                CanTargetPoint = false,
                CanTargetEnemies = true,
                CanTargetFriends = false,
                CanTargetSelf = false,
                SpellResistance = false,
                EffectOnAlly = AbilityEffectOnUnit.None,
                EffectOnEnemy = AbilityEffectOnUnit.Harmful,
                Animation = UnitAnimationActionCastSpell.CastAnimationStyle.Directional,
                ActionType = UnitCommand.CommandType.Standard,
                AvailableMetamagic = 0,
                LocalizedDuration = new Kingmaker.Localization.LocalizedString(),
                LocalizedSavingThrow = new Kingmaker.Localization.LocalizedString(),
                ResourceAssetIds = Array.Empty<string>()
            };

            BlueprintHelper.SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);

            var runAction = new AbilityEffectRunAction
            {
                Actions = new ActionList { Actions = new[] { action } }
            };

            BlueprintHelper.SetComponents(
                abil,
                runAction,
                BlueprintHelper.CreateResourceLogic(res, 1, spend: true));

            return BlueprintHelper.RegisterBlueprint(abil, guid, bpName);
        }

        /// <summary>
        /// 电浆射线资源上限加成：持有「时序稳态记忆核」时最大充能额外 +3（IResourceAmountBonusHandler，休息保留且先装后装即时生效）。
        /// </summary>
        private sealed class PlasmaResourceSyncComponent :
            UnitFactComponentDelegate,
            Kingmaker.PubSubSystem.IResourceAmountBonusHandler
        {
            public BlueprintAbilityResource Resource;

            public void CalculateMaxResourceAmount(BlueprintAbilityResource resource, ref int bonus)
            {
                if (resource == null || resource != Resource || Owner == null)
                    return;
                bonus += MemoryCoreResourceBonusComponent.GetBonusUses(Owner);
            }
        }
    }
}
