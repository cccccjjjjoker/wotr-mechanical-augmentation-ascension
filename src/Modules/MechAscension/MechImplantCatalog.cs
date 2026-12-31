using System;
using System.Collections.Generic;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Enums;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    public enum MechOptionCategory
    {
        OperatingSystem,
        Skymetal,
        Implant,
        Capstone,
        Act4Branch,
        Act5Harmony
    }

    public enum ImplantRole
    {
        None,
        Caster,
        Melee,
        Ranged,
        Frontline,
        Tank,
        Tech
    }

    public sealed class MechOptionEntry
    {
        public string Id { get; }
        public string Guid { get; }
        public string IconName { get; }
        public string FallbackVanillaGuid { get; }
        public string NameZh { get; }
        public string NameEn { get; }
        public string DescZh { get; }
        public string DescEn { get; }
        public MechOptionCategory Category { get; }
        public ImplantRole Role { get; }
        public int RequiredTier { get; }
        public string SlotLabelZh { get; }
        public string SlotLabelEn { get; }

        public MechOptionEntry(
            string id,
            string guid,
            string iconName,
            string fallbackVanillaGuid,
            string nameZh,
            string nameEn,
            string descZh,
            string descEn,
            MechOptionCategory category,
            ImplantRole role = ImplantRole.None,
            int requiredTier = 1,
            string slotLabelZh = "",
            string slotLabelEn = "")
        {
            Id = id;
            Guid = guid;
            IconName = iconName;
            FallbackVanillaGuid = fallbackVanillaGuid;
            NameZh = nameZh;
            NameEn = nameEn;
            DescZh = descZh;
            DescEn = descEn;
            Category = category;
            Role = role;
            RequiredTier = requiredTier;
            SlotLabelZh = slotLabelZh;
            SlotLabelEn = slotLabelEn;
        }
    }

    public sealed class VanillaChoiceEntry
    {
        public string Id { get; }
        public string Guid { get; }
        public string NameZh { get; }
        public string NameEn { get; }
        public string Group { get; }

        public VanillaChoiceEntry(string id, string guid, string nameZh, string nameEn, string group)
        {
            Id = id;
            Guid = guid;
            NameZh = nameZh;
            NameEn = nameEn;
            Group = group;
        }
    }

    public sealed class SpellSchoolChoiceEntry
    {
        public SpellSchool School { get; }
        public string NameZh { get; }
        public string NameEn { get; }

        public SpellSchoolChoiceEntry(SpellSchool school, string nameZh, string nameEn)
        {
            School = school;
            NameZh = nameZh;
            NameEn = nameEn;
        }
    }

    public sealed class WeaponCategoryChoiceEntry
    {
        public WeaponCategory Category { get; }
        public string NameZh { get; }
        public string NameEn { get; }

        public WeaponCategoryChoiceEntry(WeaponCategory category, string nameZh, string nameEn)
        {
            Category = category;
            NameZh = nameZh;
            NameEn = nameEn;
        }
    }

    public sealed class TierMilestoneMeta
    {
        public int Tier { get; }
        public string Guid { get; }
        public string IconName { get; }
        public string NameZh { get; }
        public string NameEn { get; }
        public string DescZh { get; }
        public string DescEn { get; }
        public int CheckDc { get; }
        public int ClinicCost { get; }
        public string LocationZh { get; }

        public TierMilestoneMeta(
            int tier,
            string guid,
            string iconName,
            string nameZh,
            string nameEn,
            string descZh,
            string descEn,
            int checkDc,
            int clinicCost,
            string locationZh)
        {
            Tier = tier;
            Guid = guid;
            IconName = iconName;
            NameZh = nameZh;
            NameEn = nameEn;
            DescZh = descZh;
            DescEn = descEn;
            CheckDc = checkDc;
            ClinicCost = clinicCost;
            LocationZh = locationZh;
        }
    }

    /// <summary>
    /// 机械飞升 v3.1 全量静态元数据目录。
    /// 供战斗组件与改造终端界面统一引用，避免硬编码重复与术语漂移。
    /// </summary>
    public static class MechImplantCatalog
    {
        // =====================================================================
        // 0–5 阶里程碑元数据
        // =====================================================================
        public static readonly TierMilestoneMeta[] TierMilestones =
        {
            new TierMilestoneMeta(
                0, ModGuids.MechV3.Feat_ImplantSystem_Base, IconLoader.IconNames.ImplantSystem,
                "义体植入系统", "Cybernetic Implant System",
                "来自{g|Numeria}纽玫瑞亚{/g}的微型星舰神经骨架已与你的经脉合而为一，淡青色的微流在皮下无声脉动。\n\n效果：你解锁了「战术神经网」的初始协议，并能随时借由便携式植入网核心校准自身与同伴的义体配置。后续各阶飞升均以此底座为依托展开。" + AugmentationTraits.DescriptionZh,
                "A miniature Numerian neural chassis merges with your meridians, pulsing softly beneath the skin.\n\nBenefit: Unlocks the Tactical Neural Link and allows calibrating cybernetic configurations via the Portable Implant Core." + AugmentationTraits.DescriptionEn,
                12, 1500, ""),

            new TierMilestoneMeta(
                1, ModGuids.MechV3.Feat_MechTier_1, IconLoader.IconNames.FirmwareChip1,
                "机械飞升 · 一阶校准", "Mechanical Ascension — Tier I",
                "第一重星舰协议已铭刻入你的中枢回路，凡俗血肉的迟滞开始被冰冷而精密的星辰律动所取代。\n\n效果：你解锁了核心操作系统槽位（可自三项核心架构中择一安装）与第一处天陨铁锻体槽位，同时将「战术神经网」推进至进阶形态。",
                "The first starship protocol etches itself into your neural core, replacing mortal hesitation with cold precision.\n\nBenefit: Unlocks your Core Operating System (choose 1 of 3) and first Skymetal Forging slot, while advancing the Tactical Neural Link.",
                16, 2500, ""),

            new TierMilestoneMeta(
                2, ModGuids.MechV3.Feat_MechTier_2, IconLoader.IconNames.FirmwareChip2,
                "机械飞升 · 二阶校准", "Mechanical Ascension — Tier II",
                "次级神经干线已沿脊柱与颅骨铺设完毕，深层躯壳如今足以承载远古星舰的赛博组件。\n\n效果：你解锁了第一处赛博植入物槽位与第二处天陨铁锻体槽位。部分赛博植入物还会随你的{g|Encyclopedia:Character_Level}角色等级{/g}增长而逐步唤醒更深层的神话潜能。",
                "Secondary neural conduits now span your spine and cranium, preparing your frame for ancient cybernetic components.\n\nBenefit: Unlocks your first Cybernetic Implant slot and second Skymetal Forging slot. Several implants awaken deeper mythic powers as your character level increases.",
                20, 4000, ""),

            new TierMilestoneMeta(
                3, ModGuids.MechV3.Feat_MechTier_3, IconLoader.IconNames.FirmwareChip3,
                "机械飞升 · 三阶校准", "Mechanical Ascension — Tier III",
                "第三重固件解开了骨架中沉睡的限制阀，超频能量如水银般奔涌于你周身每一寸金属脉络。\n\n效果：你解锁了第三处天陨铁锻体槽位；若为主角，额外解锁第二处赛博植入物槽位。所有已铸入的天陨铁锻体同步晋升至超限态，「战术神经网」亦跃升至超限形态。",
                "The third protocol releases dormant limiters within your frame, flooding every conduit with overdrive current.\n\nBenefit: Unlocks your third Skymetal Forging slot (and a second implant slot for the commander). All Skymetal Forgings and the Tactical Neural Link advance to Overdrive state.",
                24, 5500, ""),

            new TierMilestoneMeta(
                4, ModGuids.MechV3.Feat_MechTier_4, IconLoader.IconNames.FirmwareChip4,
                "机械飞升 · 四阶校准", "Mechanical Ascension — Tier IV",
                "高密度星舰回路已与你的骨骼与神经系统深度同调，你的躯体正逐渐超越凡人血肉的极限。\n\n效果：你解锁了第四处天陨铁锻体槽位；主角解锁第三处赛博植入物槽位，同伴解锁第二处赛博植入物槽位。",
                "High-density starship circuitry harmonizes deeply with bone and nerve, carrying your body beyond mortal bounds.\n\nBenefit: Unlocks your fourth Skymetal Forging slot, a third Cybernetic Implant slot for the commander, and a second implant slot for companions.",
                28, 7500, ""),

            new TierMilestoneMeta(
                5, ModGuids.MechV3.Feat_MechTier_5, IconLoader.IconNames.FirmwareChip5,
                "机械飞升 · 五阶圆满", "Mechanical Ascension — Tier V",
                "终极主控协议唤醒了沉眠于金属深处的古老神性火种，血肉与星铁的界限至此彻底消融。\n\n效果：主角解锁第四处赛博植入物槽位，所有角色均可择一启封终极飞升核心，并获授「钢铁神格」，使你的全部六项{g|Encyclopedia:Ability_Scores}属性值{/g}获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}。",
                "The master protocol kindles an ancient spark of divinity within living metal, dissolving the boundary between flesh and star-iron.\n\nBenefit: Unlocks the fourth Cybernetic Implant slot for the commander, grants a choice of Capstone Ascension Core, and bestows Iron Godhood (+4 tech bonus to all ability scores).",
                32, 10000, "")
        };

        // =====================================================================
        // 核心操作系统（3 选 1）
        // =====================================================================
        public static readonly MechOptionEntry[] OperatingSystems =
        {
            new MechOptionEntry(
                "os_horacalcum_accel",
                ModGuids.MechV3.Os_HoracalcumAccel_Feature,
                IconLoader.IconNames.OsHoracalcumAccel,
                ModGuids.MythicVanilla.ClockworkPendantFeature,
                "时铜神经加速器", "Horacalcum Neural Accelerator",
                "流淌于你脊髓与视神经间的时铜微丝扭曲了主观时间的流速，敌人的刀锋在你眼中宛如陷入琥珀的飞虫。\n\n效果：你常驻获得 +4 {g|Encyclopedia:Initiative}先攻{/g}、+2 闪避{g|Encyclopedia:Armor_Class}防御等级{/g}、+10 尺{g|Encyclopedia:Speed}移动速度{/g}与 +3 反射{g|Encyclopedia:Saving_Throw}豁免检定{/g}{g|Encyclopedia:Bonus}加值{/g}。你获得主动能力「时隙加速」，可以{g|Encyclopedia:Free_Action}自由动作{/g}激活，每日可使用 3 次且每拥有一个机械飞升阶层额外增加 1 次，每次持续 3 {g|Encyclopedia:Combat_Round}轮{/g}。持续期间，你在全力攻击时额外获得 1 次以最高{g|Encyclopedia:BAB}基础攻击加值{/g}进行的{g|Encyclopedia:Attack}攻击{/g}（可与{g|SpellsHaste}加速术{/g}叠加）；攻击检定获得 +2 加值且每拥有一个机械飞升阶层额外 +1，闪避防御等级获得 +3 加值且每拥有一个机械飞升阶层额外 +1，武器{g|Encyclopedia:Damage}伤害{/g}每拥有一个机械飞升阶层额外提高 2 点。当你达到机械飞升三阶及以上时，在「时隙加速」持续期间，你每场战斗施放的前 2 个非戏法{g|Encyclopedia:Spell}法术{/g}无需提高环位即可自动瞬发。",
                "Filaments of horacalcum warp your perception of time until enemy blades seem trapped in amber.\n\nBenefit: Permanently grants +4 Initiative, +2 dodge AC, +10 ft. speed, and +3 Reflex saves. Grants the free-action ability Chrono Surge (3 uses per day, plus 1 per ascension tier, lasting 3 rounds): +1 extra full-BAB attack (stacks with Haste), +2 attack (+1 per tier), +3 dodge AC (+1 per tier), and +2 weapon damage per tier. From Tier III onward, your first 2 non-cantrip spells per combat while active are Quickened for free.",
                MechOptionCategory.OperatingSystem, ImplantRole.Melee, 1, "核心系统", "Core OS"),

            new MechOptionEntry(
                "os_starship_cyberdeck",
                ModGuids.MechV3.Os_StarshipCyberdeck_Feature,
                IconLoader.IconNames.OsStarshipCyberdeck,
                ModGuids.MythicVanilla.StormlordsResolveFeature,
                "星舰算力接入仓", "Starship Compute Cyberdeck",
                "古老星舰残存的逻辑阵列通过颅内接口向你敞开，繁复的奥术与神术模型在眨眼之间便已完成推演。\n\n效果：你常驻获得 +2 {g|Encyclopedia:Caster_Level}施法者等级{/g}（达到机械飞升三阶及以上时提升为 +3），法术穿透获得 +2 {g|Encyclopedia:Bonus}加值{/g}且每拥有一个机械飞升阶层额外 +1，全部{g|Encyclopedia:Spell}法术{/g}与能力的{g|Encyclopedia:DC}难度等级{/g}获得 +1 加值且每拥有两个机械飞升阶层额外 +1。每场战斗中，你施放的前 2 个非戏法法术免费附加强效效果（三阶及以上时增加至前 3 个）；达到五阶时，每场战斗施放的首个非戏法法术还会同时自动极效并瞬发。此外，每当你的法术命中或作用于敌人时，会对目标施加持续 4 {g|Encyclopedia:Combat_Round}轮{/g}的「算力侵蚀」，使其所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}与{g|Encyclopedia:Armor_Class}防御等级{/g}承受 -3 {g|Encyclopedia:Penalty}减值{/g}，{g|Encyclopedia:Spell_Resistance}法术抗力{/g}降低 6 点，此效果不提供豁免。",
                "Residual logic arrays of a fallen starship open directly to your mind, resolving intricate magical matrices in a heartbeat.\n\nBenefit: Permanently grants +2 caster level (+3 at Tier III+), +2 spell penetration (+1 per tier), and +1 to all spell and ability DCs (+1 per two tiers). Your first 2 non-cantrip spells each combat (3 at Tier III+) are Empowered for free; at Tier V, your first spell is also Maximized and Quickened. Spells that affect enemies inflict 4 rounds of Compute Erosion (-3 saves, -3 AC, -6 spell resistance, no save).",
                MechOptionCategory.OperatingSystem, ImplantRole.Caster, 1, "核心系统", "Core OS"),

            new MechOptionEntry(
                "os_nanite_berserk",
                ModGuids.MechV3.Os_NaniteBerserk_Feature,
                IconLoader.IconNames.OsNaniteBerserk,
                ModGuids.Vanilla.AugmentedHeartBuff,
                "纳米狂暴核心", "Nanite Berserk Core",
                "数以亿计的星舰维修纳米集群蛰伏在你的骨髓与心室之中，一旦战火燃起，它们便会以近乎疯狂的效率重塑断裂的肌腱与骸骨。\n\n效果：你常驻获得 +3 {g|Encyclopedia:MeleeAttack}近战攻击{/g}{g|Encyclopedia:Damage}伤害{/g}（每拥有一个机械飞升阶层额外提高 2 点），每拥有一个{g|Encyclopedia:Character_Level}角色等级{/g}便额外获得 3 点最大{g|Encyclopedia:HP}生命值{/g}，并获得 5/- 的{g|Encyclopedia:Damage_Reduction}伤害减免{/g}（每拥有一个机械飞升阶层额外提高 2 点）。你获得主动能力「狂暴超载」，可以{g|Encyclopedia:Free_Action}自由动作{/g}激活，每日可使用 3 次且每拥有一个机械飞升阶层额外增加 1 次，每次持续 5 {g|Encyclopedia:Combat_Round}轮{/g}。持续期间，你每轮获得 15 点{g|Encyclopedia:Fast_Healing}快速回复{/g}（每拥有一个机械飞升阶层额外提高 8 点，且不会被伤害打断），近战{g|Encyclopedia:Attack}攻击{/g}与{g|Encyclopedia:Critical}重击{/g}确认检定获得 +5 {g|Encyclopedia:Bonus}加值{/g}，近战伤害每拥有一个机械飞升阶层额外提高 3 点；你同时免疫{g|ConditionFrightened}惊恐{/g}、{g|ConditionStunned}震慑{/g}与失能状态，且生命值不会降至 1 点以下。",
                "Countless repair nanites lie coiled within your marrow and heart, knitting shattered bone and sinew the instant battle is joined.\n\nBenefit: Permanently grants +3 melee damage (+2 per tier), +3 maximum HP per character level, and DR 5/- (+2 per tier). Grants the free-action ability Berserk Overdrive (3 uses per day, plus 1 per tier, lasting 5 rounds): uninterrupted Fast Healing of 15 (+8 per tier), +5 melee attack and critical confirmation, +3 melee damage per tier, immunity to fear, stun, and incapacitation, and your HP cannot drop below 1.",
                MechOptionCategory.OperatingSystem, ImplantRole.Frontline, 1, "核心系统", "Core OS")
        };

        // =====================================================================
        // 八大常驻天陨铁锻体（8 选 4）
        // =====================================================================
        public static readonly MechOptionEntry[] Skymetals =
        {
            new MechOptionEntry(
                "sky_adamantine",
                ModGuids.MechV3.Sky_Adamantine_Feature,
                IconLoader.IconNames.SkymetalAdamantine,
                ModGuids.Vanilla.StainlessSkinBuff,
                "精金锻体", "Adamantine Forging",
                "漆黑而沉重的精金微粒被熔铸入你的骨膜与肌理，使你的躯体如同星舰装甲般难以撼动。\n\n效果：在一至二阶的基础态下，你的物理攻击视为精金材质以穿透相应{g|Encyclopedia:Damage_Reduction}伤害减免{/g}，{g|Encyclopedia:Critical}重击{/g}确认检定获得 +4 {g|Encyclopedia:Bonus}加值{/g}，并获得伤害减免 8/-。进入三至四阶的超限态后，你的武器重击倍率提高 1 点，物理攻击无视全部物理伤害减免，自身伤害减免提升至 15/-。达到五阶的满载态后，你的伤害减免进一步提升至 25/-，且每次武器命中都会额外造成 12 点无视减免的穿刺{g|Encyclopedia:Damage}伤害{/g}。",
                "Dense adamantine filaments reinforce your bones and tissue until your frame rivals starship hull plating.\n\nBenefit: At Tiers I–II, attacks bypass adamantine DR, gain +4 critical confirmation, and grant DR 8/-. At Tiers III–IV, weapon critical multiplier increases by 1, attacks ignore all physical DR, and DR rises to 15/-. At Tier V, DR reaches 25/- and weapon hits deal 12 additional piercing damage ignoring reduction.",
                MechOptionCategory.Skymetal, ImplantRole.Frontline, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_inubrix",
                ModGuids.MechV3.Sky_Inubrix_Feature,
                IconLoader.IconNames.SkymetalInubrix,
                ModGuids.Vanilla.EyeImplantFeature,
                "虚铅锻体", "Inubrix Forging",
                "泛着苍白幽光的虚铅合金重塑了你的打击向量，使锋刃得以如幽魂般径直穿透厚重的甲胄与盾牌。\n\n效果：在一至二阶的基础态下，你的{g|Encyclopedia:Attack}攻击{/g}检定获得 +4 {g|Encyclopedia:Bonus}加值{/g}，并降低目标 20% {g|Encyclopedia:Concealment}隐蔽{/g}失手几率。进入三至四阶的超限态后，你无视全部隐蔽；且在每场战斗的前 3 {g|Encyclopedia:Combat_Round}轮{/g}或核心操作系统爆发激活期间，你的武器攻击改为对抗目标的{g|Encyclopedia:Touch_AC}接触防御等级{/g}。达到五阶的满载态后，你的所有武器攻击常驻改为对抗目标的接触防御等级。",
                "Pale inubrix alloys phase your strikes through solid steel and shield as though striking mere mist.\n\nBenefit: At Tiers I–II, gain +4 to attack rolls and reduce target concealment by 20%. At Tiers III–IV, ignore all concealment, and your weapon attacks target Touch AC during the first 3 rounds of combat or while your core OS burst is active. At Tier V, all weapon attacks permanently target Touch AC.",
                MechOptionCategory.Skymetal, ImplantRole.Melee, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_siccatite_hot",
                ModGuids.MechV3.Sky_SiccatiteHot_Feature,
                IconLoader.IconNames.SkymetalSiccatiteHot,
                ModGuids.MythicVanilla.PlasmaBlastAbility,
                "炙热漠石锻体", "Siccatite (Hot) Forging",
                "炽烈如恒星日珥的炙热漠石被封入你的循环导热管，令每一次挥击与施法都裹挟着熔融星铁的高温。\n\n效果：在一至二阶的基础态下，你的武器攻击与{g|Encyclopedia:Spell}法术{/g}额外造成 2d6+4 点火焰{g|Encyclopedia:Damage}伤害{/g}，你的火焰伤害穿透敌人的火焰{g|Encyclopedia:Energy_Resistance}抗性{/g}，同时你获得 30 点火焰抗性。进入三至四阶的超限态后，附加火焰伤害提升至 4d6 点，你的火焰伤害同时无视敌人的火焰{g|Encyclopedia:Energy_Immunity}免疫{/g}，且你自身完全免疫火焰伤害。达到五阶的满载态后，附加火焰伤害提升至 6d6 点，并且你造成火焰伤害的武器与法术每掷出一枚伤害骰便额外增加 2 点伤害。",
                "Incandescent hot siccatite channels solar heat through your conduits, searing every strike and spell.\n\nBenefit: At Tiers I–II, weapons and spells deal +2d6+4 fire damage, your fire damage bypasses fire resistance, and you gain fire resistance 30. At Tiers III–IV, bonus fire damage becomes 4d6, bypasses fire immunity, and you gain immunity to fire. At Tier V, bonus fire damage reaches 6d6 and your fire attacks and spells deal +2 damage per die rolled.",
                MechOptionCategory.Skymetal, ImplantRole.Tech, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_siccatite_cold",
                ModGuids.MechV3.Sky_SiccatiteCold_Feature,
                IconLoader.IconNames.SkymetalSiccatiteCold,
                ModGuids.Vanilla.ForceShieldFeature,
                "极寒漠石锻体", "Siccatite (Cold) Forging",
                "幽蓝如深空真空的极寒漠石潜伏在你的冷却脉络深处，所过之处连空气与血液都会瞬间凝霜。\n\n效果：在一至二阶的基础态下，你的武器攻击与{g|Encyclopedia:Spell}法术{/g}额外造成 2d6+4 点寒冷{g|Encyclopedia:Damage}伤害{/g}，你的寒冷伤害穿透敌人的寒冷{g|Encyclopedia:Energy_Resistance}抗性{/g}，同时你获得 30 点寒冷抗性。进入三至四阶的超限态后，附加寒冷伤害提升至 4d6 点，你的寒冷伤害同时无视敌人的寒冷{g|Encyclopedia:Energy_Immunity}免疫{/g}，且你自身完全免疫寒冷伤害。达到五阶的满载态后，附加寒冷伤害提升至 6d6 点，并且你造成寒冷伤害的武器与法术每掷出一枚伤害骰便额外增加 2 点伤害。",
                "Void-chilled cold siccatite courses through your thermal veins, frosting air and blood alike.\n\nBenefit: At Tiers I–II, weapons and spells deal +2d6+4 cold damage, your cold damage bypasses cold resistance, and you gain cold resistance 30. At Tiers III–IV, bonus cold damage becomes 4d6, bypasses cold immunity, and you gain immunity to cold. At Tier V, bonus cold damage reaches 6d6 and your cold attacks and spells deal +2 damage per die rolled.",
                MechOptionCategory.Skymetal, ImplantRole.Tech, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_djezet",
                ModGuids.MechV3.Sky_Djezet_Feature,
                IconLoader.IconNames.SkymetalDjezet,
                ModGuids.Vanilla.UpgradedNeuralSystemBuff,
                "血汞锻体", "Djezet Forging",
                "如液态红宝石般的星陨血汞流淌在你的魔力回路中，将每一缕奥术与神术的能量增幅至近乎沸腾的境地。\n\n效果：在一至二阶的基础态下，你获得 +2 {g|Encyclopedia:Caster_Level}施法者等级{/g}、+4 法术穿透与 +2 {g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}{g|Encyclopedia:Bonus}加值{/g}。进入三至四阶的超限态后，施法者等级与法术难度等级加值提升至 +3，你的法术穿透检定掷两次骰子并取较高值，且每场战斗施放的前 2 个非戏法法术免费获得强效并自动瞬发。达到五阶的满载态后，施法者等级与法术难度等级加值进一步提升至 +4，你的伤害类法术每掷出一枚伤害骰便额外造成 2 点{g|Encyclopedia:Damage}伤害{/g}，且每场战斗自动瞬发的法术次数增至前 3 个。",
                "Liquid crimson djezet pulses along your arcane channels, amplifying every incantation to a fever pitch.\n\nBenefit: At Tiers I–II, gain +2 caster level, +4 spell penetration, and +2 spell DC. At Tiers III–IV, CL and DC rise to +3, roll spell penetration twice taking the higher result, and your first 2 non-cantrip spells each combat are Empowered and Quickened for free. At Tier V, CL and DC reach +4, damaging spells deal +2 damage per die, and your first 3 non-cantrip spells are Quickened.",
                MechOptionCategory.Skymetal, ImplantRole.Caster, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_noqual",
                ModGuids.MechV3.Sky_Noqual_Feature,
                IconLoader.IconNames.SkymetalNoqual,
                ModGuids.MythicVanilla.CyborgizationFeature,
                "无缺晶锻体", "Noqual Forging",
                "泛着淡绿微光的无缺晶薄片嵌合在你的皮下护层之间，贪婪地吞噬并瓦解一切触及你躯体的外来魔力。\n\n效果：在一至二阶的基础态下，你获得数值等于 14 加上你{g|Encyclopedia:Character_Level}角色等级{/g}的{g|Encyclopedia:Spell_Resistance}法术抗力{/g}，对抗{g|Encyclopedia:Spell}法术{/g}的{g|Encyclopedia:Saving_Throw}豁免检定{/g}获得 +4 {g|Encyclopedia:Bonus}加值{/g}，并且你对施法者与召唤生物造成的{g|Encyclopedia:Damage}伤害{/g}提高 25%。进入三至四阶的超限态后，攻击命中敌人或以法术对其造成伤害时，你会自动施放{g|SpellsDispelMagic}解除魔法{/g}，优先驱散由目标或其盟友施加的施法者等级最高的法术增益（驱散检定获得 +4 加值，每名目标每{g|Encyclopedia:Combat_Round}轮{/g}至多触发一次）。达到五阶的满载态后，你的法术抗力提升至 18 加上你的角色等级，驱散检定加值提升至 +8，且每次成功驱散敌方增益后，你在接下来 2 轮内造成的伤害提高 20%。",
                "Pale green plates of noqual line your subdermal armor, drinking in and unraveling hostile magic on contact.\n\nBenefit: At Tiers I–II, gain spell resistance equal to 14 plus your character level, +4 saves against spells, and +25% damage against casters and summoned creatures. At Tiers III–IV, hitting an enemy with an attack or dealing spell damage triggers Dispel Magic against the highest-caster-level spell buff applied by the target or its allies (+4 check bonus, once per target per round). At Tier V, spell resistance rises to 18 plus character level, dispel checks gain +8, and successful dispels increase your damage by 20% for 2 rounds.",
                MechOptionCategory.Skymetal, ImplantRole.Tank, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_abysium",
                ModGuids.MechV3.Sky_Abysium_Feature,
                IconLoader.IconNames.SkymetalAbysium,
                ModGuids.Vanilla.FiberMusclesBuff,
                "渊铀锻体", "Abysium Forging",
                "被严密封隔在铅晶微囊内的渊铀释放着幽蓝而致命的星际辉光，令任何被你触及的敌人都陷入迅速衰败的畸变之中。\n\n效果：在一至二阶的基础态下，你的武器攻击与主动{g|Encyclopedia:Spell}法术{/g}命中敌人时，会对目标施加持续 4 {g|Encyclopedia:Combat_Round}轮{/g}的「渊铀辐射」，使其{g|Encyclopedia:Attack}攻击{/g}检定、{g|Encyclopedia:Armor_Class}防御等级{/g}与{g|Encyclopedia:Saving_Throw}豁免检定{/g}承受 -2 {g|Encyclopedia:Penalty}减值{/g}。进入三至四阶的超限态后，上述减值加深至 -4，并同时使目标陷入{g|ConditionSickened}恶心{/g}状态且每轮承受 12 点酸蚀{g|Encyclopedia:Damage}伤害{/g}。达到五阶的满载态后，攻击、防御等级与豁免减值进一步加深至 -5，目标的全部六项{g|Encyclopedia:Ability_Scores}属性值{/g}承受 -4 减值，且其对抗你施放效果的豁免检定必须掷两次骰子并取较低值。",
                "Shielded capsules of abysium bleed a pale blue radiance that withers every foe you strike.\n\nBenefit: At Tiers I–II, weapon attacks and active spells inflict 4 rounds of Abysium Radiation (-2 attack, AC, and saves). At Tiers III–IV, penalties deepen to -4 while also inflicting Sickened and 12 acid damage per round. At Tier V, combat penalties reach -5, all six ability scores suffer a -4 penalty, and affected foes must roll saving throws against your effects twice and take the lower result.",
                MechOptionCategory.Skymetal, ImplantRole.Tech, 1, "天陨铁", "Skymetal"),

            new MechOptionEntry(
                "sky_horacalcum",
                ModGuids.MechV3.Sky_Horacalcum_Feature,
                IconLoader.IconNames.SkymetalHoracalcum,
                ModGuids.MythicVanilla.ClockworkPendantFeature,
                "时铜锻体", "Horacalcum Forging",
                "稀世的时铜被锻入你的关节与神经节点，为你构筑起一座微小而恒定的时间加速场。\n\n效果：在一至二阶的基础态下，你获得 +4 {g|Encyclopedia:Initiative}先攻{/g}与 +15 尺{g|Encyclopedia:Speed}移动速度{/g}，并常驻享有{g|SpellsHaste}加速术{/g}的战斗增益。进入三至四阶的超限态后，你获得 +3 闪避{g|Encyclopedia:Armor_Class}防御等级{/g}与 +3 {g|Encyclopedia:Attack}攻击{/g}{g|Encyclopedia:Bonus}加值{/g}，且在全力攻击时额外获得 1 次以最高{g|Encyclopedia:BAB}基础攻击加值{/g}进行的攻击（可与加速术叠加）。达到五阶的满载态后，在每场战斗的首{g|Encyclopedia:Combat_Round}轮{/g}内，你施放的非戏法{g|Encyclopedia:Spell}法术{/g}均会自动免费瞬发，且你的物理攻击命中时会额外造成相当于你机械飞升阶层两倍数量 d6 的力场震荡{g|Encyclopedia:Damage}伤害{/g}。",
                "Rare horacalcum forged into your joints sustains a constant personal field of accelerated time.\n\nBenefit: At Tiers I–II, gain +4 Initiative, +15 ft. speed, and permanent Haste benefits. At Tiers III–IV, gain +3 dodge AC, +3 attack, and 1 extra full-BAB attack (stacks with Haste). At Tier V, all non-cantrip spells are Quickened on round 1 of combat, and physical hits in round 1 deal additional force shockwave damage equal to twice your ascension tier in d6s.",
                MechOptionCategory.Skymetal, ImplantRole.Melee, 1, "天陨铁", "Skymetal")
        };

        // =====================================================================
        // 十七项赛博植入物（主角 4 槽 / 队友 2 槽）
        // =====================================================================
        public static readonly MechOptionEntry[] Implants =
        {
            // 施法定位（3 项）
            new MechOptionEntry(
                "imp_capacitor",
                ModGuids.MechV3.Imp_Capacitor_Feature,
                IconLoader.IconNames.ImpCapacitor,
                ModGuids.VanillaV3.AbundantCasting,
                "星舰奥能电容器", "Starship Arcane Capacitor",
                "一枚精密的星舰魔能电容阵列嵌入了你的额叶皮层，为你的法术书开辟出远超凡俗容量的额外储能节点。\n\n效果：植入后，你无视前置条件立即获得神话能力「充裕施法」。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 9 级时，自动追加「精通充裕施法」；达到 13 级时，自动追加「高等充裕施法」。若你此前已习得其中任意能力，每有一项重复，均会自动转化为一层常驻的「奥术冗余补偿」，为你提供 +1 {g|Encyclopedia:Caster_Level}施法者等级{/g}、+1 {g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}与 +2 法术穿透。",
                "An arcane capacitor lattice embeds within your frontal cortex, carving out vast reserves of magical energy.\n\nBenefit: Immediately grants Abundant Casting, Improved Abundant Casting at character level 9, and Greater Abundant Casting at level 13. Any ability already known converts into Arcane Redundancy Compensation (+1 CL, +1 spell DC, +2 spell penetration each).",
                MechOptionCategory.Implant, ImplantRole.Caster, 2, "额皮质", "Frontal Cortex"),

            new MechOptionEntry(
                "imp_memory_core",
                ModGuids.MechV3.Imp_MemoryCore_Feature,
                IconLoader.IconNames.ImpMemoryCore,
                ModGuids.VanillaV3.EnduringSpells,
                "时序稳态记忆核", "Chronal Stability Memory Core",
                "这枚晶体记忆核将你的法术维持模型锁定在恒定相态，使转瞬即逝的增益魔力得以长久驻留。\n\n效果：植入后，你无视前置条件立即获得神话能力「持久法术」，并使核心操作系统主动技与「电浆射线」的每日使用次数额外增加 3 次。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 10 级时，自动追加「高等持久法术」；达到 13 级时，你施放的原定持续 1 至 5 分钟的增益{g|Encyclopedia:Spell}法术{/g}将自动延长至 25 分钟。若此前已习得其中重复能力，每项重复均会自动转化为一层「奥术冗余补偿」。",
                "A crystalline memory core locks your spell matrices in stasis, holding fleeting enchantments intact far beyond their normal span.\n\nBenefit: Immediately grants Enduring Spells and +3 daily uses to Core OS abilities and Plasma Ray. Grants Greater Enduring Spells at character level 10, and at level 13 extends helpful spells lasting 1 to 5 minutes to 25 minutes. Duplicates convert into Arcane Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Caster, 2, "额皮质", "Frontal Cortex"),

            new MechOptionEntry(
                "imp_metamagic_coproc",
                ModGuids.MechV3.Imp_MetamagicCoproc_Feature,
                IconLoader.IconNames.ImpMetamagicCoproc,
                ModGuids.VanillaV3.FavoriteMetamagicSelection,
                "奥术超魔协处理器", "Arcane Metamagic Coprocessor",
                "这台专为施法者打造的协处理器能够瞬时重构法术矩阵的几何结构，令原本难以逾越的超魔门槛不复存在。\n\n效果：植入后，你无视前置与道途限制，自选获得 1 项超魔专长（含「超魔（超正常法术）」在内的全部十二项超魔）与 1 项「偏好超魔」（可选十项原版偏好超魔之一）。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 9 级时，可再自选获得 1 项「法术专攻（神话）」；达到 13 级时，可再自选获得第 2 项「偏好超魔」与第 2 项「法术专攻（神话）」。若所选项目你此前已经习得，将自动转化为一层「奥术冗余补偿」。",
                "A dedicated arcane coprocessor reshapes spell geometry in real time, bypassing traditional metamagic barriers.\n\nBenefit: Choose 1 metamagic feat (including Completely Normal Spell) and 1 Favorite Metamagic (from the 10 standard options) upon installation. At character level 9, choose 1 Mythic Spell Focus; at level 13, choose a second Favorite Metamagic and a second Mythic Spell Focus. Duplicates convert into Arcane Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Caster, 2, "额皮质", "Frontal Cortex"),

            // 近战 / 通用 / 远程 / 前排 / 坦克定位（6 项）
            new MechOptionEntry(
                "imp_servo_arm",
                ModGuids.MechV3.Imp_ServoArm_Feature,
                IconLoader.IconNames.ImpServoArm,
                ModGuids.VanillaV3.PowerAttackMythicFeat,
                "伺服战斗机械臂", "Servo Combat Arm",
                "高扭矩液压肌束与精密伺服连杆顺着你的肩胛与小臂延伸，为每一次挥砍与突刺赋予钢铁般的爆发力。\n\n效果：你的{g|Encyclopedia:Strength}力量{/g}与{g|Encyclopedia:Dexterity}敏捷{/g}属性{g|Encyclopedia:Check}检定{/g}常驻获得 +2 科技{g|Encyclopedia:Bonus}加值{/g}。植入后，你无视前置条件自「双武器战斗（神话）」「猛力攻击（神话）」与「武器娴熟（神话）」中择一习得；当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 11 级时，可自同池中再择一习得第二项。若所选专长你此前已经习得，将自动转化为一层常驻的「战备冗余补偿」。",
                "High-torque actuators reinforce your shoulders and forearms, infusing every strike with mechanical force.\n\nBenefit: Permanently grants a +2 tech bonus on Strength and Dexterity checks. Choose 1 of Mythic Two-Weapon Fighting, Mythic Power Attack, or Mythic Weapon Finesse upon installation, and a second at character level 11. Duplicates convert into Martial Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Melee, 2, "臂部", "Arms"),

            new MechOptionEntry(
                "imp_visual_cortex",
                ModGuids.MechV3.Imp_VisualCortex_Feature,
                IconLoader.IconNames.ImpVisualCortex,
                ModGuids.VanillaV3.WeaponFocusMythicFeat,
                "视觉皮层超算模块", "Visual Cortex Overcompute",
                "植入后脑的弹道与弱点解算阵列将你的双眼转化为冷酷的猎手仪器，敌人护甲上的每一丝缝隙都无所遁形。\n\n效果：植入后，你无视前置条件自选一种武器分类获得「武器专攻（神话）」。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 11 级时，可再无视前置自选一种武器分类获得「精通重击（神话）」。达到 13 级时，你每场战斗的首次武器{g|Encyclopedia:Attack}攻击{/g}或射线{g|Encyclopedia:Spell}法术{/g}所造成的{g|Encyclopedia:Damage}伤害{/g}自动最大化。",
                "An occipital targeting array turns your sight into an unforgiving predator's instrument, exposing every seam in enemy armor.\n\nBenefit: Choose 1 Mythic Weapon Focus upon installation and 1 Mythic Improved Critical at character level 11, ignoring prerequisites. At level 13, your first weapon attack or ray spell each combat deals maximized damage.",
                MechOptionCategory.Implant, ImplantRole.Melee, 2, "感官", "Ocular"),

            new MechOptionEntry(
                "imp_smart_ballistics",
                ModGuids.MechV3.Imp_SmartBallistics_Feature,
                IconLoader.IconNames.ImpSmartBallistics,
                ModGuids.VanillaV3.RapidShotMythicFeat,
                "智能弹道链路", "Smart Ballistics Link",
                "光束测距器与微调神经链路将你的双眼与拉弓击发的手臂直接相连，令箭矢与弹丸在风阻与人群间精准穿行。\n\n效果：植入后，你无视前置条件立即获得「快速射击（神话）」。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 9 级时，自动追加「分裂射击」；达到 13 级时，自动追加「致命瞄准（神话）」，并使你的{g|Encyclopedia:RangedAttack}远程攻击{/g}无视掩蔽、友军遮挡与{g|Encyclopedia:Concealment}隐蔽{/g}。若此前已习得其中重复能力，每项重复均会自动转化为一层「战备冗余补偿」。",
                "Rangefinders and micro-servo linkages bind eye directly to bowhand, guiding projectiles cleanly past cover and chaos.\n\nBenefit: Immediately grants Mythic Rapid Shot, Cleaving Shot at character level 9, and Mythic Deadly Aim at level 13 while allowing your ranged attacks to ignore cover, soft cover, and concealment. Duplicates convert into Martial Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Ranged, 2, "眼臂", "Ocular / Arms"),

            new MechOptionEntry(
                "imp_reflex_synergy",
                ModGuids.MechV3.Imp_ReflexSynergy_Feature,
                IconLoader.IconNames.ImpReflexSynergy,
                ModGuids.VanillaV3.ImprovedInitiativeMythicFeat,
                "反射神经协同器", "Reflex Neural Synergy",
                "绕过大脑皮层的直连神经旁路大幅缩短了你的应激延迟，在敌人尚未拔剑之前，你的躯体便已先一步做出反应。\n\n效果：植入后，你无视前置条件立即获得「精通先攻（神话）」。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 10 级时，自动追加「常备不怠」；达到 13 级时，你永久免疫{g|Encyclopedia:Flat_Footed}措手不及{/g}状态，并常驻获得 +3 闪避{g|Encyclopedia:Armor_Class}防御等级{/g}。若此前已习得其中重复能力，每项重复均会自动转化为一层「战备冗余补偿」。",
                "Direct spinal bypasses shave precious instants off your reaction time, moving your limbs before conscious thought forms.\n\nBenefit: Immediately grants Mythic Improved Initiative, Ever Ready at character level 10, and immunity to Flat-footed along with +3 dodge AC at level 13. Duplicates convert into Martial Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Frontline, 2, "神经", "Nervous System"),

            new MechOptionEntry(
                "imp_nanite_heart",
                ModGuids.MechV3.Imp_NaniteHeart_Feature,
                IconLoader.IconNames.ImpNaniteHeart,
                ModGuids.VanillaV3.LastStand,
                "备用纳米心脏", "Backup Nanite Heart",
                "一颗由星舰合金与生物膜构成的副心室静静搏动在你的胸腔深处，只在主心脏濒临停搏时轰然接管生命循环。\n\n效果：植入后，你永久免疫{g|Disease_condition}疾病{/g}与{g|Poison_condition}毒素{/g}。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 8 级时，自动获得神话能力「屹立不倒」；并且每当「屹立不倒」被触发时，备用纳米心脏还会立即为你恢复相当于最大{g|Encyclopedia:HP}生命值{/g} 40% 的生命。若此前已习得「屹立不倒」，将自动转化为一层「战备冗余补偿」。",
                "A secondary biomechanical chamber beats silently beside your heart, ready to seize control the instant death draws near.\n\nBenefit: Grants permanent immunity to disease and poison. At character level 8, grants Last Stand, and whenever Last Stand triggers you immediately recover 40% of your maximum HP. Duplicates convert into Martial Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Frontline, 2, "循环", "Circulatory"),

            new MechOptionEntry(
                "imp_mithral_plating",
                ModGuids.MechV3.Imp_MithralPlating_Feature,
                IconLoader.IconNames.ImpMithralPlating,
                ModGuids.VanillaV3.ArchmageArmor,
                "青凝钢骨架镀层", "Mithral Frame Plating",
                "轻盈而强韧的青凝钢镀层严密覆裹在你的肋骨与四肢长骨之上，既能承托重甲，亦能在无甲之身间导引护体立场。\n\n效果：植入后，你无视前置条件自全部九项「神话盔甲专攻」分支与「大法师护甲」中任选其一习得。当你的{g|Encyclopedia:Character_Level}角色等级{/g}达到 11 级时，你额外获得 50% 护命效果与 +6 {g|Encyclopedia:CMD}战技防御{/g}{g|Encyclopedia:Bonus}加值{/g}。若所选能力你此前已经习得，将自动转化为一层「战备冗余补偿」。",
                "Feather-light mithral plating sheathes your skeleton, supporting heavy plate and arcane wards with equal grace.\n\nBenefit: Choose 1 of the 9 Mythic Armor Focus variants or Archmage Armor upon installation, ignoring prerequisites. At character level 11, also gain 50% Fortification and a +6 tech bonus to CMD. Duplicates convert into Martial Redundancy Compensation.",
                MechOptionCategory.Implant, ImplantRole.Tank, 2, "骨骼", "Skeleton"),

            // 特色纯科技植入物（8 项）
            new MechOptionEntry(
                "imp_force_field",
                ModGuids.MechV3.Imp_ForceField_Feature,
                IconLoader.IconNames.ImpForceField,
                ModGuids.Vanilla.ForceShieldFeature,
                "微型力场发生器", "Micro Force Field Generator",
                "藏于锁骨下方的微型星舰力场核心在你体表织出一层几近透明的折射护膜，悄无声息地拦下致命锋刃。\n\n效果：你常驻拥有一层自动充能的能量护盾，脱离战斗后自动恢复至满值。护盾基础上限为 40 点，每拥有一个机械飞升阶层提高 30 点，每拥有一点{g|Numeria}纽玫瑞亚{/g}改造协同点数额外提高 10 点；战斗中每{g|Encyclopedia:Combat_Round}轮{/g}自动回充 15 点，每拥有一个机械飞升阶层多回充 10 点，每拥有一点改造协同点数额外多回充 4 点。只要护盾尚未耗尽，它会优先吸收你承受的{g|Encyclopedia:Damage}伤害{/g}，并使你免疫{g|Encyclopedia:Critical}重击{/g}。",
                "A subclavicular projector weaves a shimmering refractive barrier around your body, turning lethal blows aside.\n\nBenefit: Projects an automatic rechargeable energy shield that refills out of combat. Its capacity is 40, plus 30 per ascension tier and 10 per Numerian synergy point; it recharges 15 per round, plus 10 per tier and 4 per synergy point. While active, it absorbs incoming damage and negates critical hits.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "神经", "Nervous System"),

            new MechOptionEntry(
                "imp_auto_injector",
                ModGuids.MechV3.Imp_AutoInjector_Feature,
                IconLoader.IconNames.ImpAutoInjector,
                ModGuids.Vanilla.AugmentedHeartBuff,
                "自动纳米注射泵", "Auto-Injector Nanite Pump",
                "这台植入大动脉旁的微型泵组实时监测着你的血压与创伤指数，一旦生命垂危便会立即注入高纯度修复纳米液。\n\n效果：每{g|Encyclopedia:Combat_Round}轮{/g}你自动恢复相当于你机械飞升阶层五倍点数的{g|Encyclopedia:HP}生命值{/g}。此外，每场战斗中当你首次受击且剩余生命值跌破最大值的 45% 时，注射泵会自动启动急救程序：立即为你恢复最大生命值的 35%，并清除流血、{g|ConditionFatigued}疲劳{/g}、{g|ConditionExhausted}力竭{/g}以及全部{g|Encyclopedia:AbilityDamage}属性伤害{/g}。",
                "A vascular micro-pump monitors your vitals nonstop, flooding your bloodstream with restorative nanites at the brink of collapse.\n\nBenefit: Regenerates HP equal to five times your ascension tier each round. Once per combat, when struck below 45% maximum HP, immediately restores 35% of your maximum HP and clears bleed, fatigue, exhaustion, and all ability damage.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "循环", "Circulatory"),

            new MechOptionEntry(
                "imp_adrenaline_pump",
                ModGuids.MechV3.Imp_AdrenalinePump_Feature,
                IconLoader.IconNames.ImpAdrenalinePump,
                ModGuids.Vanilla.FiberMusclesBuff,
                "肾上腺素超频泵", "Adrenaline Overclock Pump",
                "在战斗杀意攀升至顶点的刹那，这台腺体增压器将滚烫的合成肾上腺素泵入你的血脉，令杀戮化作源源不绝的动能。\n\n效果：每当你击杀一名敌人或确认一次{g|Encyclopedia:Critical}重击{/g}时，你将自动进入持续 3 {g|Encyclopedia:Combat_Round}轮{/g}的「肾上腺素超频」状态。持续期间，你每轮获得 10 点{g|Encyclopedia:Fast_Healing}快速回复{/g}（每拥有一个机械飞升阶层额外提高 4 点），{g|Encyclopedia:Attack}攻击{/g}检定获得 +3 {g|Encyclopedia:Bonus}加值{/g}，且武器{g|Encyclopedia:Damage}伤害{/g}每拥有一个机械飞升阶层额外提高 2 点。",
                "At the height of slaughter, synthetic adrenaline floods your veins and turns every kill into relentless momentum.\n\nBenefit: Upon slaying an enemy or confirming a critical hit, enter Adrenaline Overclock for 3 rounds: gain Fast Healing 10 (+4 per ascension tier), +3 to attack rolls, and +2 weapon damage per ascension tier.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "循环", "Circulatory"),

            new MechOptionEntry(
                "imp_mind_firewall",
                ModGuids.MechV3.Imp_MindFirewall_Feature,
                IconLoader.IconNames.ImpMindFirewall,
                ModGuids.Vanilla.UpgradedNeuralSystemBuff,
                "思维防火墙", "Mind Firewall",
                "一道由冰冷逻辑构筑的精神屏障常驻在你的意识表层，任何试图扭曲心智的低语都会在其外侧被无情过滤。\n\n效果：你获得数值等于 14 加上你的{g|Encyclopedia:Character_Level}角色等级{/g}与机械飞升阶层之和的{g|Encyclopedia:Spell_Resistance}法术抗力{/g}；对抗影响心智与惑控效果的{g|Encyclopedia:Saving_Throw}豁免检定{/g}获得 +6 科技{g|Encyclopedia:Bonus}加值{/g}；并且永久免疫{g|ConditionFrightened}惊恐{/g}、{g|ConditionConfusion}困惑{/g}、{g|Sleeping_condition}睡眠{/g}、魅惑与支配效果，同时完整保留友方士气加值的正常生效。",
                "A crystalline bastion of cold logic guards your mind, filtering out every whisper of madness or domination.\n\nBenefit: Grants spell resistance equal to 14 plus your character level and ascension tier, +6 on saving throws against mind-affecting and compulsion effects, and permanent immunity to fear, confusion, sleep, charm, and domination while preserving friendly morale bonuses.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "额皮质", "Frontal Cortex"),

            new MechOptionEntry(
                "imp_pain_editor",
                ModGuids.MechV3.Imp_PainEditor_Feature,
                IconLoader.IconNames.ImpPainEditor,
                ModGuids.Vanilla.StainlessSkinBuff,
                "痛觉阻断回路", "Pain Editor Circuit",
                "神经突触间的精密滤波器精准截断了过载的痛觉信号与创伤休克，使你在枪林弹雨中仍能保持绝对冷静。\n\n效果：你最终承受的所有{g|Encyclopedia:Damage}伤害{/g}降低 15%，且每拥有一个机械飞升阶层额外多降低 2%（五阶满载时总计降低 25%）。你同时永久免疫流血、{g|ConditionFatigued}疲劳{/g}、{g|ConditionExhausted}力竭{/g}、{g|ConditionSickened}恶心{/g}与{g|ConditionNauseated}反胃{/g}状态。",
                "Synaptic dampeners intercept shock and agony before they reach your mind, preserving calm under devastating fire.\n\nBenefit: Reduces all final damage taken by 15%, plus 2% per ascension tier (25% at Tier V), and grants permanent immunity to bleed, fatigue, exhaustion, sickened, and nauseated.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "骨骼", "Skeleton"),

            new MechOptionEntry(
                "imp_construct_frame",
                ModGuids.MechV3.Imp_ConstructFrame_Feature,
                IconLoader.IconNames.ImpConstructFrame,
                ModGuids.MythicVanilla.CyborgizationFeature,
                "构装重塑框架", "Construct Remodeling Frame",
                "你的关节、韧带与关键脏器已被星舰构装技术深度重塑，兼具机械之躯的坚不可摧与血肉生灵的治愈亲和。\n\n效果：你永久免疫{g|ConditionParalyzed}麻痹{/g}、{g|ConditionStunned}震慑{/g}、石化、流血、属性吸取与等级吸取，同时不会妨碍友方治疗法术与士气加值对你正常生效。",
                "Construct-grade alloys reinforce your joints and vital organs without severing your living affinity for healing.\n\nBenefit: Grants permanent immunity to paralysis, stun, petrification, bleed, ability drain, and energy drain while retaining normal healing and morale bonuses.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "骨骼", "Skeleton"),

            new MechOptionEntry(
                "imp_tactical_eye",
                ModGuids.MechV3.Imp_TacticalEye_Feature,
                IconLoader.IconNames.ImpTacticalEye,
                ModGuids.Vanilla.EyeImplantFeature,
                "全光谱战术义眼", "Full-Spectrum Tactical Eye",
                "经过星舰光学晶体改造的双眸能同时捕捉红外热痕、以太涟漪与隐匿微光，世间绝大多数幻象与伪装都在你面前失去意义。\n\n效果：你常驻享有{g|SpellsTrueSeeing}真知术{/g}的效果，你的{g|Encyclopedia:Attack}攻击{/g}与{g|Encyclopedia:Spell}法术{/g}完全无视{g|Encyclopedia:Concealment}隐蔽{/g}，且你的{g|Encyclopedia:Perception}察觉{/g}{g|Encyclopedia:Check}检定{/g}获得 +6 {g|Encyclopedia:Bonus}加值{/g}（每拥有一个机械飞升阶层额外提高 2 点）。",
                "Starship optical lenses reveal heat signatures, ethereal ripples, and hidden contours behind every veil.\n\nBenefit: Grants permanent True Seeing, your attacks and spells completely ignore concealment, and you gain a +6 tech bonus to Perception (+2 per ascension tier).",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "眼部", "Ocular"),

            new MechOptionEntry(
                "imp_plasma_emitter",
                ModGuids.MechV3.Imp_PlasmaEmitter_Feature,
                IconLoader.IconNames.ImpPlasmaEmitter,
                ModGuids.MythicVanilla.PlasmaBlastAbility,
                "臂载电浆发射器", "Arm-Mounted Plasma Emitter",
                "一套折叠式高能电浆导轨沿着你的前臂铺设，既能将灼热的电离弧光附着于兵刃，亦可直接凝聚成束射向远敌。\n\n效果：你的所有武器攻击常驻额外造成 2d6 点半火焰半电击的电浆{g|Encyclopedia:Damage}伤害{/g}（达到机械飞升三阶及以上时提升至 3d6 点），并额外附加等于你{g|Numeria}纽玫瑞亚{/g}改造协同点数的伤害。你同时获得主动能力「电浆射线」，可以{g|Encyclopedia:Standard_Actions}标准动作{/g}发动一次{g|Encyclopedia:TouchAttack}远程接触攻击{/g}，造成相当于你机械飞升阶层三倍数量 d6 的半火焰半电击伤害并附加改造协同增伤，每日可使用 8 次。",
                "Retractable plasma rails run along your forearm, wreathing weapons in ionized fire and unleashing searing beams at range.\n\nBenefit: Weapon attacks deal +2d6 plasma damage (3d6 at Tier III+, split between fire and electricity) plus your Numerian synergy points. Also grants the standard-action ranged touch attack Plasma Ray (8 uses per day), dealing 3d6 plasma damage per ascension tier plus synergy damage.",
                MechOptionCategory.Implant, ImplantRole.Tech, 2, "臂部", "Arms")
        };

        // =====================================================================
        // 终极飞升核心（五阶 · 3 选 1）
        // =====================================================================
        public static readonly MechOptionEntry[] Capstones =
        {
            new MechOptionEntry(
                "cap_casandalee",
                ModGuids.MechV3.Cap_Casandalee_Feature,
                IconLoader.IconNames.CapCasandalee,
                ModGuids.VanillaV3.MythicPowersFromDLC1Ability,
                "卡桑德莉之境", "Aspect of Casandalee",
                "曾升格为星铁女神的古老智慧在你意识深处留下了一道澄澈的投影，你的神经网不再受限于单一战术维度，而是化作照耀全队的璀璨星矩。\n\n效果：每当你激活「战术神经网」中的任意一项协议时，进攻、防御与算力三项协议将全部同时向全队生效。你同时解锁决战能力「神圣号超载矩阵」，每日可使用 1 次，以{g|Encyclopedia:Standard_Actions}标准动作{/g}展开持续 10 分钟的超频光环：全队在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上均获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}，并获得{g|Encyclopedia:Damage_Reduction}伤害减免{/g} 10/- 与全元素{g|Encyclopedia:Energy_Resistance}抗性{/g} 20。光环展开后的前 3 {g|Encyclopedia:Combat_Round}轮{/g}内，全队所有武器与法术伤害自动最大化，并无视伤害减免、元素抗性与{g|Encyclopedia:Energy_Immunity}免疫{/g}。",
                "A luminous echo of the ascended iron goddess settles within your mind, turning your neural web into a beacon for the entire crusade.\n\nBenefit: Activating any Tactical Neural Link protocol activates Offense, Defense, and Compute simultaneously. Unlocks Divinity Overload Matrix (standard action, once per day, 10 minutes): the party gains +4 to attack, damage, AC, saves, spell penetration, and DCs, DR 10/-, and elemental resistance 20; for the first 3 rounds, all weapon and spell damage is maximized and ignores DR, resistances, and immunities.",
                MechOptionCategory.Capstone, ImplantRole.None, 5, "终极核心", "Capstone"),

            new MechOptionEntry(
                "cap_skymetal_forge",
                ModGuids.MechV3.Cap_SkymetalForge_Feature,
                IconLoader.IconNames.CapSkymetalForge,
                ModGuids.MythicVanilla.NumerianGreatswordItem,
                "超限天陨熔炉", "Overclocked Skymetal Forge",
                "你体内的天陨铁经脉完成了最终的共振闭环，宛如一座行走人间的星铁高炉，将每一克异界金属的潜能都推升至双倍极境。\n\n效果：你已铸入的所有天陨铁锻体所提供的数值{g|Encyclopedia:Bonus}加值{/g}、{g|Encyclopedia:Damage_Reduction}伤害减免{/g}与附加{g|Encyclopedia:Damage}伤害{/g}全部额外增幅 100%。此外，你常驻获得伤害减免 15/- 与全元素{g|Encyclopedia:Energy_Resistance}抗性{/g} 35，且你造成的所有伤害无视目标剩余物理减免与元素抗性的 50%。",
                "Your forged skymetal conduits close into a living star-furnace, driving every ounce of alien metal to twice its peak resonance.\n\nBenefit: Doubles all numeric bonuses, DR, and bonus damage from your forged Skymetal cores. Permanently grants DR 15/-, elemental resistance 35, and causes all damage you deal to ignore 50% of remaining physical reduction and elemental resistances.",
                MechOptionCategory.Capstone, ImplantRole.None, 5, "终极核心", "Capstone"),

            new MechOptionEntry(
                "cap_singularity_matrix",
                ModGuids.MechV3.Cap_SingularityMatrix_Feature,
                IconLoader.IconNames.CapSingularityMatrix,
                ModGuids.MythicVanilla.StormlordsResolveFeature,
                "奇点义体矩阵", "Singularity Implant Matrix",
                "体内所有植入物与核心系统跨越了临界算力门槛，进入了无需冷却、永不枯竭的奇点自循环。\n\n效果：「时隙加速」与「狂暴超载」不再受每日使用次数限制，且持续时间统一延长至 5 {g|Encyclopedia:Combat_Round}轮{/g}；「星舰算力接入仓」每场战斗的免费强效施法次数翻倍；所有来自{g|Numeria}纽玫瑞亚{/g}改造手册的协同收益全部翻倍。",
                "Every implant and core system crosses the singularity threshold into an endless, self-sustaining cycle.\n\nBenefit: Chrono Surge and Berserk Overdrive gain unlimited daily uses and last 5 rounds. Starship Compute Cyberdeck doubles its free Empowered spells per combat, and all Numerian Augment synergy bonuses are doubled.",
                MechOptionCategory.Capstone, ImplantRole.None, 5, "终极核心", "Capstone")
        };

        // =====================================================================
        // 第 4 章双分支与第 5 章星渊同谐合流
        // =====================================================================
        public static readonly MechOptionEntry[] Act4Branches =
        {
            new MechOptionEntry(
                "act4_abyss_overclock",
                ModGuids.MechV3.Act4_AbyssOverclock_Feature,
                IconLoader.IconNames.Act4AbyssOverclock,
                ModGuids.VanillaV3.DemongraftBuff,
                "深渊血肉超频", "Abyssal Flesh Overclock",
                "你纵容深渊狂躁的魔血与星舰熔炉的电流在经脉中强行合流，换来了足以撕裂高阶恶魔的禁忌伟力，却也令理智始终游走于失控的边缘。\n\n效果：你在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透、专注检定与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上均获得 +4 亵渎{g|Encyclopedia:Bonus}加值{/g}。你造成的武器与法术伤害中有 30% 会穿透常规减免与抗性转化为纯力场伤害；每当你击杀一名敌人时，目标周围会引发深渊爆裂，对邻近敌人造成无视减免的污邪伤害。\n\n代价：战斗中每当你回合开始时{g|Encyclopedia:HP}生命值{/g}不高于最大值的 25%，你将陷入持续 2 {g|Encyclopedia:Combat_Round}轮{/g}的「深渊过载狂乱」，强制攻击最近的目标且暂时无法施法；此外，你承受的神圣能量伤害提高 25%，对抗{g|ConditionConfusion}困惑{/g}与魅惑效果的豁免检定承受 -2 {g|Encyclopedia:Penalty}减值{/g}。",
                "You let volatile abyssal ichor surge alongside starship current, seizing forbidden power at the knife-edge of madness.\n\nBenefit: Grants a +4 profane bonus to attack, damage, AC, saves, spell penetration, concentration, and spell DCs. 30% of your weapon and spell damage bypasses reductions as pure Force damage, and slaying a foe triggers an unholy abyssal blast against nearby enemies.\n\nDrawback: Starting a combat round at or below 25% HP triggers 2 rounds of Abyssal Overload Frenzy, forcing you to attack the nearest target and forbidding spellcasting. You also take 25% more holy damage and suffer a -2 penalty on saves against confusion and charm.",
                MechOptionCategory.Act4Branch, ImplantRole.None, 5, "深渊歧路", "Abyssal Fork"),

            new MechOptionEntry(
                "act4_starship_calib",
                ModGuids.MechV3.Act4_StarshipCalib_Feature,
                IconLoader.IconNames.Act4StarshipCalib,
                ModGuids.Vanilla.ForceShieldFeature,
                "星舰稳态校准", "Starship Steady Calibration",
                "面对深渊的低语与诱惑，你选择了冷峻而克制的星舰秩序，将每一处过载节点校准回绝对平稳的黄金频率。\n\n效果：你在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上均获得 +2 科技{g|Encyclopedia:Bonus}加值{/g}；你常驻获得全元素{g|Encyclopedia:Energy_Resistance}抗性{/g} 20，永久免疫{g|ConditionConfusion}困惑{/g}，且活物获得的士气加值翻倍（与其他改造不叠加）。每当你以武器或法术击杀一名敌人时，目标周围还会触发受控的稳态力场爆裂，对邻近敌人造成无视减免的纯力场伤害（增幅为深渊路线的一半）。此路线无任何负面代价。",
                "Turning away from abyssal corruption, you lock every conduit into the serene discipline of starship order.\n\nBenefit: Grants a +2 tech bonus to attack, damage, AC, saves, spell penetration, and spell DCs; elemental resistance 20; immunity to confusion; and doubles morale bonuses for living creatures (does not stack with other augmentations). Slaying an enemy with a weapon or spell also triggers a controlled Force blast against nearby foes (at half the abyssal path's intensity). This path carries no drawbacks.",
                MechOptionCategory.Act4Branch, ImplantRole.None, 5, "深渊歧路", "Abyssal Fork")
        };

        public static readonly MechOptionEntry[] Act5Harmony =
        {
            new MechOptionEntry(
                "act5_astral_harmony",
                ModGuids.MechV3.Act5_AstralHarmony_Feature,
                IconLoader.IconNames.Act5AstralHarmony,
                ModGuids.VanillaV3.DLC3_RingOfInstantTriumphItem,
                "星渊同谐", "Astral-Abyssal Harmony",
                "星海的永恒潮汐最终抚平了深渊的焦躁与金属的寒意，两种截然相反的法则在你体内奏响了完美无瑕的和声。\n\n效果：载入星渊同谐稳定器后，先前深渊路线的全部负面代价将被彻底净化，两条歧路最终统一升华为终局形态。你在{g|Encyclopedia:Attack}攻击{/g}、{g|Encyclopedia:Damage}伤害{/g}、{g|Encyclopedia:Armor_Class}防御等级{/g}、所有{g|Encyclopedia:Saving_Throw}豁免检定{/g}、法术穿透与{g|Encyclopedia:Spell}法术{/g}{g|Encyclopedia:DC}难度等级{/g}上均获得 +4 科技{g|Encyclopedia:Bonus}加值{/g}；活物获得的士气加值翻倍（与其他改造不叠加）；你造成的所有武器与法术伤害中有 50% 穿透减免与抗性转化为纯力场伤害；每当你以武器或法术击杀一名敌人时，目标周围会引发星渊力场爆裂，对邻近敌人造成 50 点无视减免的纯力场伤害；每场战斗的首{g|Encyclopedia:Combat_Round}轮{/g}中，你的所有攻击与法术穿透检定均自动掷两次骰子并取较高值，且敌人无法对你发动{g|Encyclopedia:Attack_Of_Opportunity}借机攻击{/g}。你还将依据先前抉择永久保留一道无害的纪念烙印。",
                "The steady tide of the stars quiets both abyssal fury and cold iron, weaving opposing laws into seamless harmony.\n\nBenefit: Purges all drawbacks from the Abyssal path and unifies both forks into their perfected form. Grants a +4 tech bonus to attack, damage, AC, saves, spell penetration, and spell DCs; doubles morale bonuses for living creatures (does not stack with other augmentations); converts 50% of weapon and spell damage to pure Force; slaying an enemy with a weapon or spell unleashes an Astral Force blast dealing 50 unreduced Force damage to nearby foes; and during the first round of combat grants advantage on all attack and spell penetration rolls while preventing enemies from making attacks of opportunity against you. Retains a harmless imprint of your earlier choice.",
                MechOptionCategory.Act5Harmony, ImplantRole.None, 5, "终局合流", "Final Harmony")
        };

        // =====================================================================
        // 复用原版子选单清单
        // =====================================================================

        /// <summary>全部 12 项原版玩家超魔专长。</summary>
        public static readonly VanillaChoiceEntry[] MetamagicFeats =
        {
            new VanillaChoiceEntry("mm_bolstered", ModGuids.VanillaV3.BolsteredSpellFeat, "超魔（法术增效）", "Metamagic (Bolstered Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_completely_normal", ModGuids.VanillaV3.CompletelyNormalSpellFeat, "超魔（超正常法术）", "Metamagic (Completely Normal Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_empower", ModGuids.VanillaV3.EmpowerSpellFeat, "超魔（法术强效）", "Metamagic (Empower Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_extend", ModGuids.VanillaV3.ExtendSpellFeat, "超魔（法术延时）", "Metamagic (Extend Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_heighten", ModGuids.VanillaV3.HeightenSpellFeat, "超魔（法术升阶）", "Metamagic (Heighten Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_intensified", ModGuids.VanillaV3.IntensifiedSpell, "超魔（法术加剧）", "Metamagic (Intensified Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_maximize", ModGuids.VanillaV3.MaximizeSpellFeat, "超魔（法术极效）", "Metamagic (Maximize Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_persistent", ModGuids.VanillaV3.PersistentSpellFeat, "超魔（法术顽强）", "Metamagic (Persistent Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_piercing", ModGuids.VanillaV3.PiercingSpell, "超魔（法术洞穿）", "Metamagic (Piercing Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_quicken", ModGuids.VanillaV3.QuickenSpellFeat, "超魔（法术瞬发）", "Metamagic (Quicken Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_reach", ModGuids.VanillaV3.ReachSpellFeat, "超魔（法术及远）", "Metamagic (Reach Spell)", "Metamagic"),
            new VanillaChoiceEntry("mm_selective", ModGuids.VanillaV3.SelectiveSpellFeat, "超魔（法术甄选）", "Metamagic (Selective Spell)", "Metamagic")
        };

        /// <summary>全部 10 项原版偏好超魔。</summary>
        public static readonly VanillaChoiceEntry[] FavoriteMetamagics =
        {
            new VanillaChoiceEntry("fmm_bolstered", ModGuids.VanillaV3.FavoriteMetamagicBolstered, "偏好超魔（增效）", "Favorite Metamagic — Bolstered", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_empower", ModGuids.VanillaV3.FavoriteMetamagicEmpower, "偏好超魔（强效）", "Favorite Metamagic — Empower", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_extend", ModGuids.VanillaV3.FavoriteMetamagicExtend, "偏好超魔（延时）", "Favorite Metamagic — Extend", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_intensified", ModGuids.VanillaV3.FavoriteMetamagicIntensified, "偏好超魔（加剧）", "Favorite Metamagic — Intensified", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_maximize", ModGuids.VanillaV3.FavoriteMetamagicMaximize, "偏好超魔（极效）", "Favorite Metamagic — Maximize", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_persistent", ModGuids.VanillaV3.FavoriteMetamagicPersistent, "偏好超魔（顽强）", "Favorite Metamagic — Persistent", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_piercing", ModGuids.VanillaV3.FavoriteMetamagicPiercing, "偏好超魔（洞穿）", "Favorite Metamagic — Piercing", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_quicken", ModGuids.VanillaV3.FavoriteMetamagicQuicken, "偏好超魔（瞬发）", "Favorite Metamagic — Quicken", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_reach", ModGuids.VanillaV3.FavoriteMetamagicReach, "偏好超魔（及远）", "Favorite Metamagic — Reach", "FavoriteMetamagic"),
            new VanillaChoiceEntry("fmm_selective", ModGuids.VanillaV3.FavoriteMetamagicSelective, "偏好超魔（甄选）", "Favorite Metamagic — Selective", "FavoriteMetamagic")
        };

        /// <summary>ArmorFocusMythicSelection 全部 9 项子蓝图。</summary>
        public static readonly VanillaChoiceEntry[] ArmorFocusMythicChoices =
        {
            new VanillaChoiceEntry("af_light_avoid", ModGuids.VanillaV3.ArmorFocusLightMythicFeature, "神话盔甲专攻：轻甲（回避）", "Mythic Armor Focus (Light) — Avoidance", "ArmorFocus"),
            new VanillaChoiceEntry("af_light_endur", ModGuids.VanillaV3.ArmorFocusLightMythicFeatureVar2, "神话盔甲专攻：轻甲（耐受）", "Mythic Armor Focus (Light) — Endurance", "ArmorFocus"),
            new VanillaChoiceEntry("af_light_assault", ModGuids.VanillaV3.ArmorFocusLightMythicOffenceFeature, "神话盔甲专攻：轻甲（强攻）", "Mythic Armor Focus (Light) — Assault", "ArmorFocus"),
            new VanillaChoiceEntry("af_med_avoid", ModGuids.VanillaV3.ArmorFocusMediumMythicFeatureVar1, "神话盔甲专攻：中甲（回避）", "Mythic Armor Focus (Medium) — Avoidance", "ArmorFocus"),
            new VanillaChoiceEntry("af_med_endur", ModGuids.VanillaV3.ArmorFocusMediumMythicFeatureVar2, "神话盔甲专攻：中甲（耐受）", "Mythic Armor Focus (Medium) — Endurance", "ArmorFocus"),
            new VanillaChoiceEntry("af_med_assault", ModGuids.VanillaV3.ArmorFocusMediumMythicFeatureOffence, "神话盔甲专攻：中甲（强攻）", "Mythic Armor Focus (Medium) — Assault", "ArmorFocus"),
            new VanillaChoiceEntry("af_heavy_avoid", ModGuids.VanillaV3.ArmorFocusHeavyMythicFeatureVar2, "神话盔甲专攻：重甲（回避）", "Mythic Armor Focus (Heavy) — Avoidance", "ArmorFocus"),
            new VanillaChoiceEntry("af_heavy_endur", ModGuids.VanillaV3.ArmorFocusHeavyMythicFeatureVar1, "神话盔甲专攻：重甲（耐受）", "Mythic Armor Focus (Heavy) — Endurance", "ArmorFocus"),
            new VanillaChoiceEntry("af_heavy_assault", ModGuids.VanillaV3.ArmorFocusHeavyMythicFeatureOffence, "神话盔甲专攻：重甲（强攻）", "Mythic Armor Focus (Heavy) — Assault", "ArmorFocus")
        };

        /// <summary>青凝钢骨架镀层可选池：9 项神话盔甲专攻 + 大法师护甲。</summary>
        public static readonly VanillaChoiceEntry[] MithralPlatingChoices = BuildMithralChoices();

        /// <summary>伺服战斗机械臂可选池：3 项原版近战神话专长。</summary>
        public static readonly VanillaChoiceEntry[] ServoArmChoices =
        {
            new VanillaChoiceEntry("servo_twf", ModGuids.VanillaV3.TwoWeaponFightingMythicFeat, "双武器战斗（神话）", "Two-Weapon Fighting (Mythic)", "ServoArm"),
            new VanillaChoiceEntry("servo_pa", ModGuids.VanillaV3.PowerAttackMythicFeat, "猛力攻击（神话）", "Power Attack (Mythic)", "ServoArm"),
            new VanillaChoiceEntry("servo_wf", ModGuids.VanillaV3.WeaponFinesseMythicFeat, "武器娴熟（神话）", "Weapon Finesse (Mythic)", "ServoArm")
        };

        /// <summary>8 大原版法术学派。</summary>
        public static readonly SpellSchoolChoiceEntry[] SpellSchools =
        {
            new SpellSchoolChoiceEntry(SpellSchool.Abjuration, "防护", "Abjuration"),
            new SpellSchoolChoiceEntry(SpellSchool.Conjuration, "咒法", "Conjuration"),
            new SpellSchoolChoiceEntry(SpellSchool.Divination, "预言", "Divination"),
            new SpellSchoolChoiceEntry(SpellSchool.Enchantment, "惑控", "Enchantment"),
            new SpellSchoolChoiceEntry(SpellSchool.Evocation, "塑能", "Evocation"),
            new SpellSchoolChoiceEntry(SpellSchool.Illusion, "幻术", "Illusion"),
            new SpellSchoolChoiceEntry(SpellSchool.Necromancy, "死灵", "Necromancy"),
            new SpellSchoolChoiceEntry(SpellSchool.Transmutation, "变化", "Transmutation")
        };

        /// <summary>常见武器分类清单（供视觉皮层超算模块的武器专攻/精通重击神话选择）。</summary>
        public static readonly WeaponCategoryChoiceEntry[] WeaponCategories =
        {
            new WeaponCategoryChoiceEntry(WeaponCategory.Longsword, "长剑", "Longsword"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Greatsword, "巨剑", "Greatsword"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Scimitar, "弯刀", "Scimitar"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Falchion, "弯刃大刀", "Falchion"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Rapier, "细剑", "Rapier"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Estoc, "刺剑", "Estoc"),
            new WeaponCategoryChoiceEntry(WeaponCategory.DuelingSword, "决斗剑", "Dueling Sword"),
            new WeaponCategoryChoiceEntry(WeaponCategory.ElvenCurvedBlade, "精灵曲刃", "Elven Curved Blade"),
            new WeaponCategoryChoiceEntry(WeaponCategory.BastardSword, "重剑", "Bastard Sword"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Shortsword, "短剑", "Shortsword"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Dagger, "匕首", "Dagger"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Kukri, "廓尔喀弯刀", "Kukri"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Starknife, "星刃", "Starknife"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Greataxe, "巨斧", "Greataxe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Battleaxe, "战斧", "Battleaxe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Handaxe, "手斧", "Handaxe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.DwarvenWaraxe, "矮人重斧", "Dwarven Waraxe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.EarthBreaker, "裂地锤", "Earth Breaker"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Warhammer, "战锤", "Warhammer"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Glaive, "大砍刀", "Glaive"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Fauchard, "斩矛", "Fauchard"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Bardiche, "长柄斧", "Bardiche"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Scythe, "巨镰", "Scythe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Longspear, "长矛", "Longspear"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Quarterstaff, "木棍", "Quarterstaff"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Longbow, "长弓", "Longbow"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Shortbow, "短弓", "Shortbow"),
            new WeaponCategoryChoiceEntry(WeaponCategory.LightCrossbow, "轻弩", "Light Crossbow"),
            new WeaponCategoryChoiceEntry(WeaponCategory.HeavyCrossbow, "重弩", "Heavy Crossbow"),
            new WeaponCategoryChoiceEntry(WeaponCategory.ThrowingAxe, "飞斧", "Throwing Axe"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Javelin, "标枪", "Javelin"),
            new WeaponCategoryChoiceEntry(WeaponCategory.SlingStaff, "投石索杖", "Sling Staff"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Ray, "射线", "Ray"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Touch, "接触攻击", "Touch"),
            new WeaponCategoryChoiceEntry(WeaponCategory.UnarmedStrike, "徒手打击", "Unarmed Strike"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Bite, "啃咬", "Bite"),
            new WeaponCategoryChoiceEntry(WeaponCategory.Claw, "爪击", "Claw"),
            new WeaponCategoryChoiceEntry(WeaponCategory.KineticBlast, "念力冲击", "Kinetic Blast")
        };

        // 静态 O(1) 查找索引
        private static readonly Dictionary<string, MechOptionEntry> ById;
        private static readonly Dictionary<string, MechOptionEntry> ByGuid;

        static MechImplantCatalog()
        {
            ById = new Dictionary<string, MechOptionEntry>(StringComparer.OrdinalIgnoreCase);
            ByGuid = new Dictionary<string, MechOptionEntry>(StringComparer.OrdinalIgnoreCase);

            RegisterAll(OperatingSystems);
            RegisterAll(Skymetals);
            RegisterAll(Implants);
            RegisterAll(Capstones);
            RegisterAll(Act4Branches);
            RegisterAll(Act5Harmony);
        }

        private static void RegisterAll(MechOptionEntry[] entries)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                var e = entries[i];
                ById[e.Id] = e;
                ByGuid[e.Guid] = e;
            }
        }

        private static VanillaChoiceEntry[] BuildMithralChoices()
        {
            var list = new VanillaChoiceEntry[ArmorFocusMythicChoices.Length + 1];
            Array.Copy(ArmorFocusMythicChoices, list, ArmorFocusMythicChoices.Length);
            list[ArmorFocusMythicChoices.Length] = new VanillaChoiceEntry(
                "archmage_armor",
                ModGuids.VanillaV3.ArchmageArmor,
                "大法师护甲",
                "Archmage Armor",
                "ArmorOrMage");
            return list;
        }

        public static MechOptionEntry FindById(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            ById.TryGetValue(id, out var entry);
            return entry;
        }

        public static MechOptionEntry FindByGuid(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return null;
            ByGuid.TryGetValue(guid, out var entry);
            return entry;
        }
    }
}
