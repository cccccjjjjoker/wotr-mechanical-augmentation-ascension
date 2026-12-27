using System;
using System.Collections.Generic;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.ElementsSystem;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Localization;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.Visual.Animation.Kingmaker.Actions;
using UnityEngine;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 自定义动作：从背包使用「便携式植入网核心」打开独立改造终端窗口，默认选中施法者。
    /// </summary>
    public sealed class ContextActionOpenMechTerminal : ContextAction
    {
        public override string GetCaption() => "打开纽玫瑞亚义体改造终端";

        public override void RunAction()
        {
            var caster = Context?.MaybeCaster;
            MechAscensionUI.OpenTerminal(caster);
        }
    }

    /// <summary>
    /// 自定义动作：阅读《纽玫瑞亚植入日志》，输出改造指引至战斗日志并打开终端引导。
    /// </summary>
    public sealed class ContextActionReadImplantLogbook : ContextAction
    {
        public override string GetCaption() => "阅读纽玫瑞亚植入日志";

        public override void RunAction()
        {
            MechSurgeryService.PostCombatLog(
                "《纽玫瑞亚植入日志》：借助「便携式植入网核心」，你可随时唤起义体改造终端。待寻得各阶核心固件与星舰奇物后，便可依托学者解算、神术同伴祝祷或营地医师之手，安全完成校准与升阶。",
                new Color(0.55f, 0.88f, 0.98f));
            var caster = Context?.MaybeCaster;
            MechAscensionUI.OpenTerminal(caster, initialTab: 0);
        }
    }

    /// <summary>
    /// 机械飞升副神话道途 v3.1 模块注册器。
    /// 1. 注册旧版 v0.2.0 的兼容占位蓝图，不注入原版神话进度树；
    /// 2. 构建战斗特性、开关与能力；
    /// 3. 注册 0–5 阶里程碑、终端核心、日志与固件和遗物；
    /// 4. 注册幂等记账隐藏蓝图并刷新 MechRankHelper 缓存；
    /// 5. 按设置将道具幂等投放至序章至第 5 章核实的 8 个主宝箱。
    /// </summary>
    public static class MechAscensionModule
    {
        // 兼容旧版组件引用的静态属性（均指向无副作用遗留占位蓝图或空列表）
        public static readonly List<BlueprintFeature> TierFeatures = new List<BlueprintFeature>();

        public static BlueprintBuff NaniteOverclockBuff { get; private set; }
        public static BlueprintBuff DivinityMatrixBuff { get; private set; }
        public static BlueprintBuff AbysiumEnemyDebuff { get; private set; }
        public static BlueprintBuff NeuralLinkOffenseBuff { get; private set; }
        public static BlueprintBuff NeuralLinkDefenseBuff { get; private set; }
        public static BlueprintBuff NeuralLinkAllyOffenseBuff { get; private set; }
        public static BlueprintBuff NeuralLinkAllyDefenseBuff { get; private set; }
        public static BlueprintBuff ForceFieldBuff { get; private set; }

        public static void Configure()
        {
            TierFeatures.Clear();

            bool complete = Main.TryStage("Combat blueprints", MechV3BlueprintFactory.BuildAllCombatAndFeatureBlueprints);
            complete &= Main.TryStage("Milestones", RegisterMilestoneBlueprints);
            complete &= Main.TryStage("Implant items", RegisterItems);
            complete &= Main.TryStage("Ledger", MechSurgeryService.RegisterLedgerBlueprints);
            complete &= Main.TryStage("Rank cache", MechRankHelper.RefreshCachedBlueprints);
            if (!complete)
                throw new InvalidOperationException("Incomplete mechanical ascension blueprints. Automatic migration disabled.");
            Main.Log("MechAscensionModule v3.1 configured.");
        }

        private static void RegisterItems()
        {
            var itemLogbook = RegisterLogbookItem();
            var itemCore = RegisterImplantCoreItem();
            var fw1 = RegisterFirmwareItem(
                1, ModGuids.MechV3.Item_Firmware_1, IconLoader.IconNames.FirmwareChip1,
                "核心固件 · I型", "Core Firmware — Type I",
                "一枚封存着古老星舰基础架构的{g|Numeria}纽玫瑞亚{/g}晶硅固件，其表面纹路仍隐约微温。只要队伍持有此物，即可在改造终端中为成员施行一阶校准，开启核心操作系统与第一处天陨铁锻体。此固件可反复读取，无需消耗。",
                "An ancient Numerian silicon chip housing foundational starship protocols. Holding it unlocks Tier I calibration in the Implant Terminal. Reusable.",
                "“第一道律令，是让迟钝的血肉学会聆听电流的节拍。”",
                "\"The first decree teaches mortal flesh to hear the pulse of current.\"");
            var fw2 = RegisterFirmwareItem(
                2, ModGuids.MechV3.Item_Firmware_2, IconLoader.IconNames.FirmwareChip2,
                "核心固件 · II型", "Core Firmware — Type II",
                "一枚铭刻着次级神经干线图谱的{g|Numeria}纽玫瑞亚{/g}校准固件。只要队伍持有此物，即可在改造终端中为成员施行二阶校准，开启第一处赛博植入物与第二处天陨铁锻体。此固件可反复读取，无需消耗。",
                "A Numerian calibration chip etched with secondary neural pathways. Holding it unlocks Tier II calibration in the Implant Terminal. Reusable.",
                "“脊柱如舰骨，神经似缆索，方能承载星辰之器。”",
                "\"Spine as keel, nerves as conduits—only thus can flesh bear star-forged arms.\"");
            var fw3 = RegisterFirmwareItem(
                3, ModGuids.MechV3.Item_Firmware_3, IconLoader.IconNames.FirmwareChip3,
                "核心固件 · III型", "Core Firmware — Type III",
                "一枚高密度星舰超频协议固件，内部封存着突破常规出力上限的谐振算法。只要队伍持有此物，即可在改造终端中为成员施行三阶校准，令天陨铁锻体与战术神经网跃升至超限态。此固件可反复读取，无需消耗。",
                "A high-density starship protocol chip containing overdrive resonance routines. Holding it unlocks Tier III calibration and Overdrive state. Reusable.",
                "“撤去凡俗的安全阀，真正的星铁之力方才苏醒。”",
                "\"Release mortal limiters, and true star-iron awakens.\"");
            var fw4 = RegisterFirmwareItem(
                4, ModGuids.MechV3.Item_Firmware_4, IconLoader.IconNames.FirmwareChip4,
                "核心固件 · IV型", "Core Firmware — Type IV",
                "一枚极为稀有的高阶同调固件，能使多处异质植入物在血肉之中和谐共存。只要队伍持有此物，即可在改造终端中为成员施行四阶校准，进一步扩展天陨铁与赛博植入物的承载上限。此固件可反复读取，无需消耗。",
                "A rare harmonic protocol module allowing disparate cybernetic implants to coexist seamlessly. Holding it unlocks Tier IV calibration. Reusable.",
                "“血肉与精金并非宿敌，只是尚未寻得共同的乐章。”",
                "\"Flesh and skymetal are not foes; they await only a shared chord.\"");
            var fw5 = RegisterFirmwareItem(
                5, ModGuids.MechV3.Item_Firmware_5, IconLoader.IconNames.FirmwareChip5,
                "核心固件 · V型", "Core Firmware — Type V",
                "一枚流转着银白辉光的终极主控核心，内部回荡着远古星舰最后的逻辑遗产。只要队伍持有此物，即可在改造终端中为成员施行五阶圆满，启封终极飞升核心并获授「钢铁神格」。此核心可反复读取，无需消耗。",
                "A luminous master core echoing the final logic legacy of an ancient starship. Holding it unlocks Tier V ascension, Capstone Cores, and Iron Godhood. Reusable.",
                "“当星火点亮最后一道回路，凡人便已立于神格的门槛之前。”",
                "\"When starfire lights the final circuit, a mortal stands at the threshold of godhood.\"");

            var abyssModule = BlueprintHelper.CreateCollectibleItem(
                ModGuids.MechV3.Item_AbyssFurnaceModule,
                "DCE_MechV3_Item_AbyssFurnaceModule",
                "DCE.MechV3.Item.AbyssFurnace.Name", "深渊熔炉模块", "Abyssal Furnace Module",
                "DCE.MechV3.Item.AbyssFurnace.Desc",
                "一枚在深渊魔气与星舰能量长期对冲中畸变而成的禁忌模块，外壳不断渗出滚烫的暗红微光。只要队伍持有此物，已达五阶圆满的角色便可在改造终端中于「深渊血肉超频」与「星舰稳态校准」之间做出抉择。此物可反复调用，无需消耗。",
                "A forbidden module forged where abyssal corruption met starship power. Allows Tier V characters to choose between Abyssal Flesh Overclock and Starship Steady Calibration. Reusable.",
                "DCE.MechV3.Item.AbyssFurnace.Flavor",
                "外壳同时散发着深渊硫磺的灼热与冷冽星舰电流的低鸣。",
                "Its casing hums with abyssal heat and cold starship current.",
                IconLoader.Load(IconLoader.IconNames.AbyssFurnaceModule, ModGuids.VanillaV3.DemongraftBuff),
                cost: 0, weight: 0.5f, isNotable: true);

            var astralStabilizer = BlueprintHelper.CreateCollectibleItem(
                ModGuids.MechV3.Item_AstralStabilizer,
                "DCE_MechV3_Item_AstralStabilizer",
                "DCE.MechV3.Item.AstralStabilizer.Name", "星渊同谐稳定器", "Astral-Abyssal Stabilizer",
                "DCE.MechV3.Item.AstralStabilizer.Desc",
                "一件造型古朴的星舰谐振器件，环状晶体内部封存着如恒星潮汐般平稳的校准波纹。只要队伍持有此物，即可在改造终端中彻底净化深渊路线的全部反噬代价，并将两条歧路统一升华为「星渊同谐」。此物可反复调用，无需消耗。",
                "An ancient starship resonator pulsing with stellar equilibrium. Purges Abyssal drawbacks and unifies both forks into Astral-Abyssal Harmony. Reusable.",
                "DCE.MechV3.Item.AstralStabilizer.Flavor",
                "内部光环稳如恒星潮汐，足以抚平最狂躁的深渊侵蚀。",
                "Its inner rings pulse steadily enough to soothe abyssal entropy.",
                IconLoader.Load(IconLoader.IconNames.AstralStabilizer, ModGuids.VanillaV3.DLC3_RingOfInstantTriumphItem),
                cost: 0, weight: 0.5f, isNotable: true);

            if (Main.Settings.EnableMechAscension && Main.Settings.EnableMechLootInjection)
                Main.TryStage("Implant item placement", () =>
                    InjectV3Loot(itemLogbook, itemCore, fw1, fw2, fw3, fw4, fw5, abyssModule, astralStabilizer));
        }

        private static void RegisterMilestoneBlueprints()
        {
            var baseMeta = MechImplantCatalog.TierMilestones[0];
            var baseIcon = IconLoader.Load(baseMeta.IconName, ModGuids.MythicVanilla.CyborgizationFeature);

            var toggleList = new List<BlueprintUnitFact>();
            if (MechV3BlueprintFactory.NeuralOffenseToggle != null) toggleList.Add(MechV3BlueprintFactory.NeuralOffenseToggle);
            if (MechV3BlueprintFactory.NeuralDefenseToggle != null) toggleList.Add(MechV3BlueprintFactory.NeuralDefenseToggle);
            if (MechV3BlueprintFactory.NeuralComputeToggle != null) toggleList.Add(MechV3BlueprintFactory.NeuralComputeToggle);

            var baseComponents = new List<BlueprintComponent> { new FeatureSurvivesRespec() };
            if (toggleList.Count > 0)
            {
                baseComponents.Add(BlueprintHelper.CreateAddFacts(toggleList.ToArray()));
            }

            BlueprintHelper.CreateFeature(
                baseMeta.Guid,
                "DCE_MechV3_Feat_ImplantSystem_Base",
                "DCE.MechV3.Tier0.Name", baseMeta.NameZh, baseMeta.NameEn,
                "DCE.MechV3.Tier0.Desc", baseMeta.DescZh, baseMeta.DescEn,
                baseIcon,
                ranks: 1,
                hideInUI: false,
                hideInCharacterSheet: false,
                isClassFeature: false,
                components: baseComponents.ToArray());

            for (int i = 1; i <= 5; i++)
            {
                var meta = MechImplantCatalog.TierMilestones[i];
                string fallback = i == 5
                    ? ModGuids.VanillaV3.MythicPowersFromDLC1Ability
                    : ModGuids.MythicVanilla.CyborgizationFeature;
                var icon = IconLoader.Load(meta.IconName, fallback);

                BlueprintHelper.CreateFeature(
                    meta.Guid,
                    $"DCE_MechV3_Feat_MechTier_{i}",
                    $"DCE.MechV3.Tier{i}.Name", meta.NameZh, meta.NameEn,
                    $"DCE.MechV3.Tier{i}.Desc", meta.DescZh, meta.DescEn,
                    icon,
                    ranks: 1,
                    hideInUI: false,
                    hideInCharacterSheet: false,
                    isClassFeature: false,
                    components: new BlueprintComponent[] { new FeatureSurvivesRespec() });
            }
        }

        private static BlueprintItemEquipmentUsable RegisterLogbookItem()
        {
            var icon = IconLoader.Load(IconLoader.IconNames.ImplantLogbook, ModGuids.Vanilla.BookIconT1Item);

            var abil = CreatePersonalUtilityAbility(
                ModGuids.MechV3.Abil_ImplantLogbook,
                "DCE_MechV3_Abil_ImplantLogbook",
                "DCE.MechV3.Abil.Logbook.Name", "阅读纽玫瑞亚植入日志", "Read Numerian Implant Logbook",
                "DCE.MechV3.Abil.Logbook.Desc", "翻阅星舰工程师留下的改造手札，查看指引并唤起义体改造终端。", "Review the cybernetic field guide and open the terminal.",
                icon,
                new ContextActionReadImplantLogbook());

            var item = new BlueprintItemEquipmentUsable();
            BlueprintHelper.ConfigureUtilityItem(
                item,
                LocalizationHelper.CreateString("DCE.MechV3.Item.Logbook.Name", "纽玫瑞亚植入日志", "Numerian Implant Logbook"),
                LocalizationHelper.CreateString(
                    "DCE.MechV3.Item.Logbook.Desc",
                    "一本由失落星舰工程师留下的操作手札，以冷静工整的笔迹记述了如何借助「便携式植入网核心」与散落各地的核心固件施行义体改造。使用时可查阅指引并唤起改造终端，可反复翻阅而无损。",
                    "A field log detailing cybernetic calibration using the Portable Implant Core and recovered firmware chips. Reusable."),
                LocalizationHelper.CreateString(
                    "DCE.MechV3.Item.Logbook.Flavor",
                    "扉页印着一枚残缺的银白齿轮徽记：“血肉会迟疑，神经却能校准。”",
                    "\"Flesh hesitates; circuits calibrate.\""),
                icon,
                abil,
                cost: 0,
                weight: 0.5f,
                isNotable: true,
                isNonRemovable: false);

            return BlueprintHelper.RegisterBlueprint(item, ModGuids.MechV3.Item_ImplantLogbook, "DCE_MechV3_Item_ImplantLogbook");
        }

        private static BlueprintItemEquipmentUsable RegisterImplantCoreItem()
        {
            var icon = IconLoader.Load(IconLoader.IconNames.ImplantCore, ModGuids.MythicVanilla.StormlordsResolveFeature);

            var abil = CreatePersonalUtilityAbility(
                ModGuids.MechV3.Abil_OpenMechTerminal,
                "DCE_MechV3_Abil_OpenMechTerminal",
                "DCE.MechV3.Abil.Core.Name", "开启义体改造终端", "Open Implant Terminal",
                "DCE.MechV3.Abil.Core.Desc", "唤醒「便携式植入网核心」，打开义体改造终端，为主角或任意同伴施行阶层校准、架构配置与植入物安装。", "Opens the Numerian Cybernetic Terminal to manage upgrades for the party.",
                icon,
                new ContextActionOpenMechTerminal());

            var item = new BlueprintItemEquipmentUsable();
            BlueprintHelper.ConfigureUtilityItem(
                item,
                LocalizationHelper.CreateString("DCE.MechV3.Item.Core.Name", "便携式植入网核心", "Portable Implant Core"),
                LocalizationHelper.CreateString(
                    "DCE.MechV3.Item.Core.Desc",
                    "一件源自{g|Numeria}纽玫瑞亚{/g}的便携式纳米手术核心，掌心大小的银灰匣体内蛰伏着精密的微型机械触须。使用时可随时打开义体改造终端，经由检定或营地医师协助为全队配置义体。此奇物可反复启用，无需消耗。",
                    "A reusable Numerian nano-surgical core. Use at any time to open the Cybernetic Implant Terminal and manage party upgrades."),
                LocalizationHelper.CreateString(
                    "DCE.MechV3.Item.Core.Flavor",
                    "轻触外壳，淡青色光纹便会沿着金属棱角依次点亮，宛如沉睡的星图苏醒。",
                    "Pale cyan circuitry awakens along its edges at a touch."),
                icon,
                abil,
                cost: 0,
                weight: 0.5f,
                isNotable: true,
                isNonRemovable: false);

            return BlueprintHelper.RegisterBlueprint(item, ModGuids.MechV3.Item_ImplantCore, "DCE_MechV3_Item_ImplantCore");
        }

        private static BlueprintItem RegisterFirmwareItem(
            int tier,
            string guid,
            string iconName,
            string nameZh,
            string nameEn,
            string descZh,
            string descEn,
            string flavorZh,
            string flavorEn)
        {
            return BlueprintHelper.CreateCollectibleItem(
                guid,
                $"DCE_MechV3_Item_Firmware_{tier}",
                $"DCE.MechV3.Item.Fw{tier}.Name", nameZh, nameEn,
                $"DCE.MechV3.Item.Fw{tier}.Desc", descZh, descEn,
                $"DCE.MechV3.Item.Fw{tier}.Flavor", flavorZh, flavorEn,
                IconLoader.Load(iconName, ModGuids.MythicVanilla.ClockworkPendantFeature),
                cost: 0, weight: 0.1f, isNotable: true);
        }

        private static BlueprintAbility CreatePersonalUtilityAbility(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            GameAction action)
        {
            var abil = new BlueprintAbility
            {
                Type = AbilityType.Extraordinary,
                Range = AbilityRange.Personal,
                CanTargetSelf = true,
                CanTargetFriends = false,
                CanTargetEnemies = false,
                CanTargetPoint = false,
                ShouldTurnToTarget = false,
                SpellResistance = false,
                NotOffensive = true,
                EffectOnAlly = AbilityEffectOnUnit.None,
                EffectOnEnemy = AbilityEffectOnUnit.None,
                Animation = UnitAnimationActionCastSpell.CastAnimationStyle.Self,
                ActionType = UnitCommand.CommandType.Free,
                LocalizedDuration = new LocalizedString(),
                LocalizedSavingThrow = new LocalizedString(),
                MaterialComponent = new BlueprintAbility.MaterialComponentData { Count = 1 },
                ResourceAssetIds = Array.Empty<string>()
            };

            BlueprintHelper.SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);

            BlueprintHelper.SetComponents(
                abil,
                new AbilityEffectRunAction
                {
                    SavingThrowType = SavingThrowType.Unknown,
                    Actions = new ActionList { Actions = new[] { action } }
                });

            return BlueprintHelper.RegisterBlueprint(abil, guid, bpName);
        }

        private static void InjectV3Loot(
            BlueprintItem logbook,
            BlueprintItem core,
            BlueprintItem fw1,
            BlueprintItem fw2,
            BlueprintItem fw3,
            BlueprintItem fw4,
            BlueprintItem fw5,
            BlueprintItem abyssModule,
            BlueprintItem astralStabilizer)
        {
            int ok = 0;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Prologue_TerendelevScale, logbook)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Prologue_TerendelevScale, core)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act1_SpecialThieflingStash, fw1)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act2_VescavorQueen, fw2)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act2_DrezenLevel2GoodChest1, fw3)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act3_IvorySanctumGoodChest1, fw4)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act3_BlackwaterWorkshop, fw5)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act4_BattleBlissLockpick, abyssModule)) ok++;
            if (BlueprintHelper.AddItemToLoot(ModGuids.VanillaV3.Loot_Act5_IzSecret, astralStabilizer)) ok++;
            Main.Log($"[MechAscensionModule] v3.1 道具投放完成：{ok}/9 条目已注入主宝箱。");
        }

        // =====================================================================
        // 旧版 v0.2.0 遗留占位蓝图（零副作用、隐藏、绝不注入原版神话进度树）
        // =====================================================================
        internal static void RegisterLegacyStubBlueprints()
        {
            // 10 阶旧 Feature
            string[] legacyTierGuids =
            {
                ModGuids.Mech.Tier1_Feature,
                ModGuids.Mech.Tier2_Feature,
                ModGuids.Mech.Tier3_Feature,
                ModGuids.Mech.Tier4_Feature,
                ModGuids.Mech.Tier5_Feature,
                ModGuids.Mech.Tier6_Feature,
                ModGuids.Mech.Tier7_Feature,
                ModGuids.Mech.Tier8_Feature,
                ModGuids.Mech.Tier9_Feature,
                ModGuids.Mech.Tier10_Feature
            };
            for (int i = 0; i < legacyTierGuids.Length; i++)
            {
                RegisterLegacyFeature(legacyTierGuids[i], $"DCE_Legacy_Mech_Tier{i + 1}");
            }

            // 资源（4）
            RegisterLegacyResource(ModGuids.Mech.NaniteOverclock_Resource, "DCE_Legacy_NaniteOverclock_Resource");
            RegisterLegacyResource(ModGuids.Mech.DivinityMatrix_Resource, "DCE_Legacy_DivinityMatrix_Resource");
            RegisterLegacyResource(ModGuids.Mech.Proto_Horacalcum_OverloadResource, "DCE_Legacy_HoracalcumOverload_Resource");
            RegisterLegacyResource(ModGuids.Mech.PlasmaOverload_Resource, "DCE_Legacy_PlasmaOverload_Resource");

            // Buff（18）
            NaniteOverclockBuff = RegisterLegacyBuff(ModGuids.Mech.NaniteOverclock_Buff, "DCE_Legacy_NaniteOverclock_Buff");
            DivinityMatrixBuff = RegisterLegacyBuff(ModGuids.Mech.DivinityMatrix_Buff, "DCE_Legacy_DivinityMatrix_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Adamantine_Buff, "DCE_Legacy_Proto_Adamantine_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Inubrix_Buff, "DCE_Legacy_Proto_Inubrix_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_SiccatiteHot_Buff, "DCE_Legacy_Proto_SiccatiteHot_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_SiccatiteCold_Buff, "DCE_Legacy_Proto_SiccatiteCold_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Djezet_Buff, "DCE_Legacy_Proto_Djezet_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Noqual_Buff, "DCE_Legacy_Proto_Noqual_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Abysium_Buff, "DCE_Legacy_Proto_Abysium_Buff");
            AbysiumEnemyDebuff = RegisterLegacyBuff(ModGuids.Mech.Proto_Abysium_EnemyDebuff, "DCE_Legacy_Proto_Abysium_EnemyDebuff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Horacalcum_Buff, "DCE_Legacy_Proto_Horacalcum_Buff");
            RegisterLegacyBuff(ModGuids.Mech.Proto_Horacalcum_OverloadBuff, "DCE_Legacy_Proto_Horacalcum_OverloadBuff");
            NeuralLinkOffenseBuff = RegisterLegacyBuff(ModGuids.Mech.NeuralLink_Offense_Buff, "DCE_Legacy_NeuralLink_Offense_Buff");
            NeuralLinkDefenseBuff = RegisterLegacyBuff(ModGuids.Mech.NeuralLink_Defense_Buff, "DCE_Legacy_NeuralLink_Defense_Buff");
            NeuralLinkAllyOffenseBuff = RegisterLegacyBuff(ModGuids.Mech.NeuralLink_AllyOffense_Buff, "DCE_Legacy_NeuralLink_AllyOffense_Buff");
            NeuralLinkAllyDefenseBuff = RegisterLegacyBuff(ModGuids.Mech.NeuralLink_AllyDefense_Buff, "DCE_Legacy_NeuralLink_AllyDefense_Buff");
            ForceFieldBuff = RegisterLegacyBuff(ModGuids.Mech.ForceField_Buff, "DCE_Legacy_ForceField_Buff");
            RegisterLegacyBuff(ModGuids.Mech.PlasmaOverload_WeaponBuff, "DCE_Legacy_PlasmaOverload_WeaponBuff");

            // 主动技能（6）
            RegisterLegacyAbility(ModGuids.Mech.NaniteOverclock_Ability, "DCE_Legacy_NaniteOverclock_Ability");
            RegisterLegacyAbility(ModGuids.Mech.DivinityMatrix_Ability, "DCE_Legacy_DivinityMatrix_Ability");
            RegisterLegacyAbility(ModGuids.Mech.Proto_Horacalcum_OverloadAbility, "DCE_Legacy_HoracalcumOverload_Ability");
            RegisterLegacyAbility(ModGuids.Mech.PlasmaOverload_ParentAbility, "DCE_Legacy_PlasmaOverload_ParentAbility");
            RegisterLegacyAbility(ModGuids.Mech.PlasmaOverload_WeaponAbility, "DCE_Legacy_PlasmaOverload_WeaponAbility");
            RegisterLegacyAbility(ModGuids.Mech.PlasmaOverload_RayAbility, "DCE_Legacy_PlasmaOverload_RayAbility");

            // 开关（12）
            RegisterLegacyToggle(ModGuids.Mech.NaniteOverclock_EndlessToggle, "DCE_Legacy_NaniteOverclock_EndlessToggle", NaniteOverclockBuff);
            RegisterLegacyToggle(ModGuids.Mech.Proto_Adamantine_Toggle, "DCE_Legacy_Proto_Adamantine_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Adamantine_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_Inubrix_Toggle, "DCE_Legacy_Proto_Inubrix_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Inubrix_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_SiccatiteHot_Toggle, "DCE_Legacy_Proto_SiccatiteHot_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_SiccatiteHot_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_SiccatiteCold_Toggle, "DCE_Legacy_Proto_SiccatiteCold_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_SiccatiteCold_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_Djezet_Toggle, "DCE_Legacy_Proto_Djezet_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Djezet_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_Noqual_Toggle, "DCE_Legacy_Proto_Noqual_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Noqual_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_Abysium_Toggle, "DCE_Legacy_Proto_Abysium_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Abysium_Buff));
            RegisterLegacyToggle(ModGuids.Mech.Proto_Horacalcum_Toggle, "DCE_Legacy_Proto_Horacalcum_Toggle", BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.Mech.Proto_Horacalcum_Buff));
            RegisterLegacyToggle(ModGuids.Mech.NeuralLink_Offense_Toggle, "DCE_Legacy_NeuralLink_Offense_Toggle", NeuralLinkOffenseBuff);
            RegisterLegacyToggle(ModGuids.Mech.NeuralLink_Defense_Toggle, "DCE_Legacy_NeuralLink_Defense_Toggle", NeuralLinkDefenseBuff);
            RegisterLegacyToggle(ModGuids.Mech.ForceField_Toggle, "DCE_Legacy_ForceField_Toggle", ForceFieldBuff);

            // v3.1 由 MicroForceFieldComponent 管理护盾。保留旧编号只供读档，不授予第二份护盾。
            RegisterLegacyBuff(ModGuids.MechV3.Imp_ForceField_Buff, "DCE_Legacy_Imp_ForceField_Buff");
        }

        private static void RegisterLegacyFeature(string guid, string name)
        {
            if (BlueprintHelper.GetBlueprint<BlueprintFeature>(guid) != null) return;
            BlueprintHelper.CreateFeature(
                guid, name,
                $"DCE.Legacy.{name}.Name", "（旧版占位）", "(Legacy Stub)",
                $"DCE.Legacy.{name}.Desc", "旧版机械飞升兼容性占位蓝图，读档后会自动静默清理。", "Legacy compatibility stub, cleaned up silently on load.",
                null, ranks: 1, hideInUI: true, hideInCharacterSheet: true, isClassFeature: false);
        }

        private static void RegisterLegacyResource(string guid, string name)
        {
            if (BlueprintHelper.GetBlueprint<BlueprintAbilityResource>(guid) != null) return;
            BlueprintHelper.CreateAbilityResource(guid, name, $"DCE.Legacy.{name}", "（旧版占位）", "(Legacy)", 0);
        }

        private static BlueprintBuff RegisterLegacyBuff(string guid, string name)
        {
            var existing = BlueprintHelper.GetBlueprint<BlueprintBuff>(guid);
            if (existing != null) return existing;
            return BlueprintHelper.CreateBuff(
                guid, name,
                $"DCE.Legacy.{name}.Name", "（旧版占位）", "(Legacy Stub)",
                $"DCE.Legacy.{name}.Desc", "旧版兼容占位效果。", "Legacy compatibility stub.",
                null, "HiddenInUi, StayOnDeath");
        }

        private static void RegisterLegacyAbility(string guid, string name)
        {
            if (BlueprintHelper.GetBlueprint<BlueprintAbility>(guid) != null) return;
            var abil = new BlueprintAbility
            {
                Type = AbilityType.Extraordinary,
                Range = AbilityRange.Personal,
                Hidden = true,
                ActionType = UnitCommand.CommandType.Free,
                LocalizedDuration = new LocalizedString(),
                LocalizedSavingThrow = new LocalizedString(),
                MaterialComponent = new BlueprintAbility.MaterialComponentData { Count = 1 },
                ResourceAssetIds = Array.Empty<string>()
            };
            BlueprintHelper.SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString($"DCE.Legacy.{name}.Name", "（旧版占位）", "(Legacy Stub)"),
                LocalizationHelper.CreateString($"DCE.Legacy.{name}.Desc", "旧版兼容占位技能。", "Legacy stub."),
                null);
            BlueprintHelper.SetComponents(abil, Array.Empty<BlueprintComponent>());
            BlueprintHelper.RegisterBlueprint(abil, guid, name);
        }

        private static void RegisterLegacyToggle(string guid, string name, BlueprintBuff buff)
        {
            if (BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(guid) != null) return;
            var abil = BlueprintHelper.CreateActivatableAbility(
                guid, name,
                $"DCE.Legacy.{name}.Name", "（旧版占位）", "(Legacy Stub)",
                $"DCE.Legacy.{name}.Desc", "旧版兼容占位开关。", "Legacy stub.",
                null, buff);
            abil.HiddenInUI = true;
        }
    }
}
