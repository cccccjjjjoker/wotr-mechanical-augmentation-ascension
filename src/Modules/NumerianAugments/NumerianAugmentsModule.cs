using System;
using System.Collections.Generic;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.ElementsSystem;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Localization;
using Kingmaker.RuleSystem;
using Kingmaker.UnitLogic.Abilities;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.Visual.Animation.Kingmaker.Actions;
using UnityEngine;
using DCE.Core;

namespace DCE.Modules.NumerianAugments
{
    public static class NumerianAugmentsModule
    {
        public static readonly List<AugmentRuntimeEntry> Entries = new List<AugmentRuntimeEntry>();

        public sealed class AugmentRuntimeEntry
        {
            public AugmentDefinition Def { get; set; }
            public BlueprintFeature FeatureT1 { get; set; }
            public BlueprintFeature FeatureT2 { get; set; }
            public BlueprintItemEquipmentUsable BookT1 { get; set; }
            public BlueprintItemEquipmentUsable BookT2 { get; set; }
        }

        private static ContextValue SimpleValue(int v)
        {
            return new ContextValue
            {
                ValueType = ContextValueType.Simple,
                Value = v,
                ValueRank = AbilityRankType.Default,
                ValueShared = AbilitySharedValue.Damage
            };
        }

        private static List<AugmentDefinition> CreateDefinitions()
        {
            return new List<AugmentDefinition>
            {
                new AugmentDefinition
                {
                    Id = "FiberMuscles",
                    NameZh = "纤维肌肉",
                    NameEn = "Fiber Muscles",
                    BookT1NameZh = "纤维肌肉改造手册",
                    BookT1NameEn = "Manual of Fiber Muscles",
                    BookT2NameZh = "纤维肌肉超频卷籍",
                    BookT2NameEn = "Tome of Overclocked Fiber Muscles",
                    BookT1DescZh = "这本由青凝钢薄片装订的厚实手册详细绘制了高密度合成肌束的编织图谱，字里行间仍萦绕着休眠中的{g|Numeria}纽玫瑞亚{/g}纳米回路。如果有人研读了这本书，便能永久获得【纤维肌肉】改造：在{g|Encyclopedia:Strength}力量{/g}与{g|Encyclopedia:Dexterity}敏捷{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并在{g|Encyclopedia:Mobility}灵巧{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上获得+4加值。一旦被研读，书页中潜藏的纳米微粒就会全部融入体内，手册也会变成一本普通的旧书。",
                    BookT1DescEn = "Bound in thin plates of glaucite, this dense manual maps out the weaving of high-density synthetic muscle fibers, with dormant Numerian nanite circuits lingering between the lines. Anyone who reads this manual permanently gains the Fiber Muscles augmentation (+4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Strength}Strength{/g}, {g|Encyclopedia:Dexterity}Dexterity{/g}, and {g|Encyclopedia:Mobility}Mobility{/g} {g|Encyclopedia:Skills}skill{/g} {g|Encyclopedia:Check}checks{/g}). Once read, the nanites dissipate from the pages and it becomes an ordinary book.",
                    BookT2DescZh = "这本封存于黑水核心工坊的厚重卷籍记载着远超凡人极限的肌束超频协议，微弱的星舰电弧在金属书页间静静流转。唯有体内已完成基础【纤维肌肉】改造的人方能承受其中的能量并研读此卷，从而将其永久晋升为超频态：在{g|Encyclopedia:Strength}力量{/g}、{g|Encyclopedia:Dexterity}敏捷{/g}与{g|Encyclopedia:Mobility}灵巧{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上的无类型可叠加{g|Encyclopedia:Bonus}加值{/g}翻倍至+8。一旦被研读，卷籍中蕴含的超频能量就会耗尽，化作一册沉寂的废卷。",
                    BookT2DescEn = "Sealed within Blackwater's inner workshop, this heavy tome holds muscle-overclocking protocols far beyond mortal limits, faint arcs of starship static humming across its metallic pages. Only one who already possesses the base Fiber Muscles augmentation can endure its study, permanently upgrading the untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Strength}Strength{/g}, {g|Encyclopedia:Dexterity}Dexterity{/g}, and {g|Encyclopedia:Mobility}Mobility{/g} to +8. Once read, its charge is spent and it becomes an inert volume.",
                    DescT1Zh = "高密度合成纤维编织于体表筋骨之间，令你在{g|Encyclopedia:Strength}力量{/g}与{g|Encyclopedia:Dexterity}敏捷{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并在{g|Encyclopedia:Mobility}灵巧{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上获得+4加值。",
                    DescT1En = "Synthetic muscle fibers reinforce your frame, granting a permanent +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Strength}Strength{/g}, {g|Encyclopedia:Dexterity}Dexterity{/g}, and {g|Encyclopedia:Mobility}Mobility{/g} checks.",
                    DescT2Zh = "经黑水超频协议强化的纤维肌肉全速运转，令你在{g|Encyclopedia:Strength}力量{/g}与{g|Encyclopedia:Dexterity}敏捷{/g}上永久获得+8无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并在{g|Encyclopedia:Mobility}灵巧{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上获得+8加值。",
                    DescT2En = "Overclocked synthetic fibers surge through your frame, granting a permanent +8 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Strength}Strength{/g}, {g|Encyclopedia:Dexterity}Dexterity{/g}, and {g|Encyclopedia:Mobility}Mobility{/g} checks.",
                    BookFlavorZh = "页脚印着半枚模糊的银山徽记，抚摸纸面时能感到细微的电流沿着指尖窜入臂膀。",
                    BookFlavorEn = "A faded Silver Mount emblem marks the margin; a faint current tingles up your fingers as you turn each page.",
                    IconSourceGuid = ModGuids.Vanilla.FiberMusclesBuff,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act1_EstrodBasement01,
                    T1LootLocationZh = "第 1 章 · 艾斯特罗德塔地下室宝箱（卡兰德拉链甲衫）",
                    FeatT1Guid = ModGuids.Feat_FiberMuscles_T1,
                    FeatT2Guid = ModGuids.Feat_FiberMuscles_T2,
                    AbilT1Guid = ModGuids.Abil_FiberMuscles_T1,
                    AbilT2Guid = ModGuids.Abil_FiberMuscles_T2,
                    BookT1Guid = ModGuids.Book_FiberMuscles_T1,
                    BookT2Guid = ModGuids.Book_FiberMuscles_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.Strength, Value = 4 * mult, Descriptor = BonusDescriptors.Technology },
                        new AddStatBonus { Stat = StatType.Dexterity, Value = 4 * mult, Descriptor = BonusDescriptors.Technology },
                        new AddStatBonus { Stat = StatType.SkillMobility, Value = 4 * mult, Descriptor = BonusDescriptors.Technology }
                    }
                },
                new AugmentDefinition
                {
                    Id = "AugmentedHeart",
                    NameZh = "增强心脏",
                    NameEn = "Augmented Heart",
                    BookT1NameZh = "增强心脏改造手册",
                    BookT1NameEn = "Manual of the Augmented Heart",
                    BookT2NameZh = "增强心脏超频卷籍",
                    BookT2NameEn = "Tome of the Overclocked Heart",
                    BookT1DescZh = "这本厚实的{g|Numeria}纽玫瑞亚{/g}解剖手册详述了人工循环泵与胸廓生命维持腔的构造，字里行间封存着一股温热而沉稳的纳米脉冲。如果有人研读了这本书，便能永久获得【增强心脏】改造：在{g|Encyclopedia:Constitution}体质{/g}上永久获得+6无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并获得25%护命（免疫重击与偷袭额外伤害的几率）。一旦被研读，书页中的纳米微粒就会彻底消散，手册也会变成一本普通的书籍。",
                    BookT1DescEn = "This thick Numerian anatomical manual details artificial circulatory pumps and thoracic life-support chambers, pulsing with a steady nanite resonance. Anyone who reads it permanently gains the Augmented Heart augmentation (+6 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Constitution}Constitution{/g} and 25% Fortification). Once read, the nanites vanish from the pages and it becomes an ordinary book.",
                    BookT2DescZh = "这本出自黑水核心工坊的厚重卷籍记录着双回路心脏超频方案，捧在手中时甚至能听见近似心跳的低沉蜂鸣。唯有体内已完成基础【增强心脏】改造的人方能研读此卷，从而将其永久晋升为超频态：{g|Encyclopedia:Constitution}体质{/g}上的无类型可叠加{g|Encyclopedia:Bonus}加值{/g}翻倍至+12，护命几率提升至50%。一旦被研读，卷籍中蕴含的脉冲能量便会归于沉寂，化作一册普通的旧卷。",
                    BookT2DescEn = "Recovered from Blackwater's inner workshop, this heavy tome hums with a rhythmic pulse like an iron heartbeat. Only one who already possesses the base Augmented Heart augmentation can read it, permanently doubling its {g|Encyclopedia:Constitution}Constitution{/g} {g|Encyclopedia:Bonus}bonus{/g} to +12 and raising Fortification to 50%. Once read, the pulse dies away and it becomes an ordinary book.",
                    DescT1Zh = "强化的循环器官与胸廓纳米腔不知疲倦地泵动生命力，令你在{g|Encyclopedia:Constitution}体质{/g}上永久获得+6无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并获得25%护命。",
                    DescT1En = "An augmented circulatory core grants a permanent +6 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Constitution}Constitution{/g} and 25% Fortification.",
                    DescT2Zh = "超频运转的双回路核心将你的生命韧性推向巅峰，令你在{g|Encyclopedia:Constitution}体质{/g}上永久获得+12无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，并获得50%护命。",
                    DescT2En = "An overclocked circulatory core grants a permanent +12 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Constitution}Constitution{/g} and 50% Fortification.",
                    BookFlavorZh = "书脊内嵌着一枚早已停止跳动的微型水晶电容，却在贴近胸口时再度泛起微光。",
                    BookFlavorEn = "A tiny crystal capacitor embedded in the spine flickers softly whenever held close to the chest.",
                    IconSourceGuid = ModGuids.Vanilla.AugmentedHeartBuff,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act1_GrayGarrison03,
                    T1LootLocationZh = "第 1 章 · 灰兵营宝箱（耀光链枷）",
                    FeatT1Guid = ModGuids.Feat_AugmentedHeart_T1,
                    FeatT2Guid = ModGuids.Feat_AugmentedHeart_T2,
                    AbilT1Guid = ModGuids.Abil_AugmentedHeart_T1,
                    AbilT2Guid = ModGuids.Abil_AugmentedHeart_T2,
                    BookT1Guid = ModGuids.Book_AugmentedHeart_T1,
                    BookT2Guid = ModGuids.Book_AugmentedHeart_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.Constitution, Value = 6 * mult, Descriptor = BonusDescriptors.Technology },
                        new AddFortification
                        {
                            UseContextValue = false,
                            Bonus = 25 * mult,
                            Value = SimpleValue(0)
                        }
                    }
                },
                new AugmentDefinition
                {
                    Id = "ForceShield",
                    NameZh = "力场盾牌",
                    NameEn = "Force Shield",
                    BookT1NameZh = "力场盾牌校准手册",
                    BookT1NameEn = "Manual of the Force Shield",
                    BookT2NameZh = "力场盾牌超频卷籍",
                    BookT2NameEn = "Tome of the Overclocked Force Shield",
                    BookT1DescZh = "这本厚实的技术手册绘满了便携式偏转力场发生器的几何阵列与校准公式，书页周围隐约浮现出一层透明的微光薄膜。如果有人研读了这本书，便能永久获得【力场盾牌】改造：微型发生器在体周织就无形护幕，为{g|Encyclopedia:Armor_Class}AC{/g}永久提供+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}。一旦被研读，书页间残存的力场印记就会消散，手册也会变成一本普通的书籍。",
                    BookT1DescEn = "Filled with geometric emitter arrays and calibration equations, this heavy manual shimmers with a faint translucent sheen. Anyone who reads it permanently gains the Force Shield augmentation, granting a +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g}. Once read, the latent field fades from the pages and it becomes an ordinary book.",
                    BookT2DescZh = "这本封存于黑水核心工坊的厚重卷籍记载着多重偏转力场的过载谐振算法，翻动书页时空气会发出细微的臭氧爆响。唯有体内已完成基础【力场盾牌】改造的人方能研读此卷，从而将其永久晋升为超频态：{g|Encyclopedia:Armor_Class}AC{/g}上的无类型可叠加{g|Encyclopedia:Bonus}加值{/g}翻倍至+8。一旦被研读，卷籍中的谐振核心就会耗尽，化作一册普通的旧卷。",
                    BookT2DescEn = "Sealed in Blackwater's inner workshop, this heavy tome crackles with ozone as its pages turn. Only one who already possesses the base Force Shield augmentation can read it, permanently doubling its untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g} to +8. Once read, its harmonic charge dissipates and it becomes an ordinary book.",
                    DescT1Zh = "内置微型力场发生器持续在你身周投射无形护幕，为{g|Encyclopedia:Armor_Class}AC{/g}永久提供+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}。",
                    DescT1En = "A miniature force emitter projects an invisible barrier around you, granting a permanent +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g}.",
                    DescT2Zh = "过载谐振的力场阵列将偏转屏障推至极限，为{g|Encyclopedia:Armor_Class}AC{/g}永久提供+8无类型可叠加{g|Encyclopedia:Bonus}加值{/g}。",
                    DescT2En = "An overclocked force array surrounds you in a dense deflection barrier, granting a permanent +8 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g}.",
                    BookFlavorZh = "尘埃与水滴在距离封面半寸处便会被无形之力滑开，令这本书历经百年仍洁净如新。",
                    BookFlavorEn = "Dust and raindrops slide off half an inch above the cover, keeping the binding spotless after centuries.",
                    IconSourceGuid = ModGuids.Vanilla.ForceShieldFeature,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act3_WintersunMarhevok,
                    T1LootLocationZh = "第 3 章 · 冬阳村马赫沃克房间宝箱（统御护腕）",
                    FeatT1Guid = ModGuids.Feat_ForceShield_T1,
                    FeatT2Guid = ModGuids.Feat_ForceShield_T2,
                    AbilT1Guid = ModGuids.Abil_ForceShield_T1,
                    AbilT2Guid = ModGuids.Abil_ForceShield_T2,
                    BookT1Guid = ModGuids.Book_ForceShield_T1,
                    BookT2Guid = ModGuids.Book_ForceShield_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.AC, Value = 4 * mult, Descriptor = BonusDescriptors.Technology }
                    }
                },
                new AugmentDefinition
                {
                    Id = "StainlessSkin",
                    NameZh = "不锈皮肤",
                    NameEn = "Stainless Skin",
                    BookT1NameZh = "不锈皮肤镀层手册",
                    BookT1NameEn = "Manual of Stainless Skin",
                    BookT2NameZh = "不锈皮肤超频卷籍",
                    BookT2NameEn = "Tome of Overclocked Stainless Skin",
                    BookT1DescZh = "这本厚实的{g|Numeria}纽玫瑞亚{/g}工艺手册记录了皮下天陨铁微晶镀层与折射表皮的沉积流程，纸页表面泛着冷冽的哑光金属光泽。如果有人研读了这本书，便能永久获得【不锈皮肤】改造：在{g|Encyclopedia:Armor_Class}AC{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，且对抗{g|Encyclopedia:TouchAttack}接触攻击{/g}的AC额外获得+4无类型可叠加加值。一旦被研读，附着在书页上的微晶粉末就会彻底渗入肌肤，手册也会变成一本普通的书籍。",
                    BookT1DescEn = "This heavy Numerian metallurgical manual records subdermal skymetal micro-plating procedures, its pages gleaming with a matte metallic sheen. Anyone who reads it permanently gains the Stainless Skin augmentation (+4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g}, plus an additional +4 against {g|Encyclopedia:TouchAttack}touch attacks{/g}). Once read, the micro-crystalline sheen vanishes and it becomes an ordinary book.",
                    BookT2DescZh = "这本封存于黑水核心工坊的厚重卷籍记载着多层天陨铁晶格的深度强化工艺，触碰封面时凉意直透骨髓。唯有体内已完成基础【不锈皮肤】改造的人方能研读此卷，从而将其永久晋升为超频态：{g|Encyclopedia:Armor_Class}AC{/g}上的无类型可叠加{g|Encyclopedia:Bonus}加值{/g}翻倍至+8，对抗{g|Encyclopedia:TouchAttack}接触攻击{/g}的额外AC加值同样翻倍至+8。一旦被研读，卷籍表面冷冽的金属微光就会褪去，化作一册寻常旧卷。",
                    BookT2DescEn = "Sealed in Blackwater's inner workshop, this cold, heavy tome outlines deep skymetal lattice reinforcement. Only one who already possesses the base Stainless Skin augmentation can read it, permanently doubling its {g|Encyclopedia:Armor_Class}AC{/g} {g|Encyclopedia:Bonus}bonus{/g} to +8 and its additional bonus against {g|Encyclopedia:TouchAttack}touch attacks{/g} to +8. Once read, its metallic luster fades and it becomes an ordinary book.",
                    DescT1Zh = "皮下沉积的天陨铁微晶层赋予你柔韧而坚固的防护，令{g|Encyclopedia:Armor_Class}AC{/g}永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，且对抗{g|Encyclopedia:TouchAttack}接触攻击{/g}的AC额外获得+4加值。",
                    DescT1En = "Subdermal skymetal micro-plating grants a permanent +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g} and an additional +4 against {g|Encyclopedia:TouchAttack}touch attacks{/g}.",
                    DescT2Zh = "超频重构的多层天陨铁晶格能够偏折实体利刃与能量射线，令{g|Encyclopedia:Armor_Class}AC{/g}永久获得+8无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，且对抗{g|Encyclopedia:TouchAttack}接触攻击{/g}的AC额外获得+8加值。",
                    DescT2En = "Overclocked skymetal plating deflects steel and energy alike, granting a permanent +8 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Armor_Class}AC{/g} and an additional +8 against {g|Encyclopedia:TouchAttack}touch attacks{/g}.",
                    BookFlavorZh = "书页边缘锋利得几乎能划开羊皮手套，在火光下呈现出无缺晶与青凝钢交织的细密纹理。",
                    BookFlavorEn = "Its razor-crisp pages shimmer in firelight with a fine weave of glaucite and noqual.",
                    IconSourceGuid = ModGuids.Vanilla.StainlessSkinBuff,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act2_DrezenLevel2Chest3,
                    T1LootLocationZh = "第 2 章 · 眷泽城要塞二层宝箱（以攻为守）",
                    FeatT1Guid = ModGuids.Feat_StainlessSkin_T1,
                    FeatT2Guid = ModGuids.Feat_StainlessSkin_T2,
                    AbilT1Guid = ModGuids.Abil_StainlessSkin_T1,
                    AbilT2Guid = ModGuids.Abil_StainlessSkin_T2,
                    BookT1Guid = ModGuids.Book_StainlessSkin_T1,
                    BookT2Guid = ModGuids.Book_StainlessSkin_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.AC, Value = 4 * mult, Descriptor = BonusDescriptors.Technology },
                        new ACBonusAgainstAttacks
                        {
                            IsTouch = true,
                            ArmorClassBonus = 4 * mult,
                            Value = SimpleValue(0),
                            Descriptor = BonusDescriptors.Technology,
                            NotArmorCategory = Array.Empty<Kingmaker.Blueprints.Items.Armors.ArmorProficiencyGroup>()
                        }
                    }
                },
                new AugmentDefinition
                {
                    Id = "UpgradedNeural",
                    NameZh = "升级版神经系统",
                    NameEn = "Upgraded Neural System",
                    BookT1NameZh = "神经系统升级手册",
                    BookT1NameEn = "Manual of Neural Upgrades",
                    BookT2NameZh = "神经系统超频卷籍",
                    BookT2NameEn = "Tome of Overclocked Neural Systems",
                    BookT1DescZh = "这本厚实的巨著写满了关于突触加速、思维分流与施法回路建模的深奥论述，字里行间隐藏着精密的{g|Numeria}纽玫瑞亚{/g}神经编码。如果有人研读了这本书，便能永久获得【升级版神经系统】改造：在{g|Encyclopedia:Intelligence}智力{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，所施展{g|Encyclopedia:Spell}法术{/g}和能力的{g|Encyclopedia:Saving_Throw}豁免检定{/g}{g|Encyclopedia:DC}难度等级{/g}永久提高2点。一旦被研读，书页中的编码微光便会熄灭，手册也会变成一本普通的书籍。",
                    BookT1DescEn = "This heavy book is filled with dense treatises on synaptic acceleration and arcane modeling, interlaced with dormant Numerian neural code. Anyone who reads it permanently gains the Upgraded Neural System augmentation (+4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Intelligence}Intelligence{/g} and +2 to the {g|Encyclopedia:DC}DC{/g} of all {g|Encyclopedia:Spell}spells{/g} and abilities). Once read, the glowing ciphers extinguish and it becomes an ordinary book.",
                    BookT2DescZh = "这本封存于黑水核心工坊的厚重卷籍收录了百面梦寐以求的并行思维超频协议，凝视书页片刻便仿佛有无数道清晰的算式在脑海同时展开。唯有体内已完成基础【升级版神经系统】改造的人方能承受如此庞大的信息洪流并研读此卷，将其永久晋升为超频态：{g|Encyclopedia:Intelligence}智力{/g}上的无类型可叠加{g|Encyclopedia:Bonus}加值{/g}翻倍至+8，所有{g|Encyclopedia:Spell}法术{/g}与能力的{g|Encyclopedia:Saving_Throw}豁免检定{/g}{g|Encyclopedia:DC}难度等级{/g}提高至4点。一旦被研读，卷籍中的微光便会彻底散去，沦为一册普通的旧书。",
                    BookT2DescEn = "Sealed in Blackwater's inner workshop, this heavy tome contains parallel-thought overclocking protocols once coveted by Hundred-Face. Only one who already possesses the base Upgraded Neural System augmentation can withstand its torrent of data, permanently doubling its {g|Encyclopedia:Intelligence}Intelligence{/g} {g|Encyclopedia:Bonus}bonus{/g} to +8 and its {g|Encyclopedia:DC}DC{/g} bonus to +4. Once read, its luminance fades and it becomes an ordinary book.",
                    DescT1Zh = "经过重构的神经突触令你的思维与施法运算远超常人，在{g|Encyclopedia:Intelligence}智力{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，所施展{g|Encyclopedia:Spell}法术{/g}和能力的{g|Encyclopedia:Saving_Throw}豁免检定{/g}{g|Encyclopedia:DC}难度等级{/g}提高2点。",
                    DescT1En = "Accelerated neural pathways grant a permanent +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Intelligence}Intelligence{/g} and increase the {g|Encyclopedia:DC}DC{/g} of all {g|Encyclopedia:Spell}spells{/g} and abilities by +2.",
                    DescT2Zh = "超频并行运转的神经协处理器令每一次施法都精密如星舰计算，在{g|Encyclopedia:Intelligence}智力{/g}上永久获得+8无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，所施展{g|Encyclopedia:Spell}法术{/g}和能力的{g|Encyclopedia:Saving_Throw}豁免检定{/g}{g|Encyclopedia:DC}难度等级{/g}提高4点。",
                    DescT2En = "Overclocked neural coprocessors grant a permanent +8 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Intelligence}Intelligence{/g} and increase the {g|Encyclopedia:DC}DC{/g} of all {g|Encyclopedia:Spell}spells{/g} and abilities by +4.",
                    BookFlavorZh = "文字并非由墨水写成，而是由无数发丝般细密的发光回路蚀刻而成，合上书本后仍在视网膜上留下短暂残影。",
                    BookFlavorEn = "Its script is etched in hair-thin luminous circuits rather than ink, leaving crisp geometric afterimages behind your eyes.",
                    IconSourceGuid = ModGuids.Vanilla.UpgradedNeuralSystemBuff,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act3_AreeluLabLockpick,
                    T1LootLocationZh = "第 3 章 · 阿瑞露的实验室宝箱（+4 足智头带）",
                    FeatT1Guid = ModGuids.Feat_UpgradedNeural_T1,
                    FeatT2Guid = ModGuids.Feat_UpgradedNeural_T2,
                    AbilT1Guid = ModGuids.Abil_UpgradedNeural_T1,
                    AbilT2Guid = ModGuids.Abil_UpgradedNeural_T2,
                    BookT1Guid = ModGuids.Book_UpgradedNeural_T1,
                    BookT2Guid = ModGuids.Book_UpgradedNeural_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.Intelligence, Value = 4 * mult, Descriptor = BonusDescriptors.Technology },
                        new IncreaseAllSpellsDC
                        {
                            Value = SimpleValue(2 * mult),
                            Descriptor = BonusDescriptors.Technology,
                            SpellsOnly = false
                        }
                    }
                },
                new AugmentDefinition
                {
                    Id = "EyeImplant",
                    NameZh = "植入眼",
                    NameEn = "Eye Implant",
                    BookT1NameZh = "植入眼校准手册",
                    BookT1NameEn = "Manual of the Eye Implant",
                    BookT2NameZh = "植入眼超频卷籍",
                    BookT2NameEn = "Tome of the Overclocked Eye Implant",
                    BookT1DescZh = "这本厚实的光学手册绘有精密的多光谱义眼结构与弹道测距刻度，镜片状的微光在插图间微微折射。如果有人研读了这本书，便能永久获得【植入眼】改造：在{g|Encyclopedia:Perception}察觉{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，在{g|Encyclopedia:RangedAttack}远程攻击{/g}检定上获得+2加值，在远程武器{g|Encyclopedia:Damage}伤害检定{/g}上获得+4加值。一旦被研读，书页间的光学纳米模块便会尽数融入双眸，手册也会变成一本普通的书籍。",
                    BookT1DescEn = "This detailed optical manual illustrates multispectral ocular arrays and ballistic rangefinders, its diagrams glinting like crystal lenses. Anyone who reads it permanently gains the Eye Implant augmentation (+4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Perception}Perception{/g}, +2 to {g|Encyclopedia:RangedAttack}ranged attack{/g} rolls, and +4 to ranged weapon {g|Encyclopedia:Damage}damage{/g} rolls). Once read, the optical nanites fade from the pages and it becomes an ordinary book.",
                    BookT2DescZh = "这本封存于黑水核心工坊的厚重卷籍记录着高精度火控瞄准与全光谱超频视觉方案，凝视其中的星图准星时，百步之外的微尘仿佛纤毫毕现。唯有体内已完成基础【植入眼】改造的人方能研读此卷，将其永久晋升为超频态：{g|Encyclopedia:Perception}察觉{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}加值翻倍至+8，{g|Encyclopedia:RangedAttack}远程攻击{/g}检定加值翻倍至+4，远程武器{g|Encyclopedia:Damage}伤害检定{/g}加值翻倍至+8。一旦被研读，卷籍中的精密刻度便会黯淡熄灭，化作一册普通的旧卷。",
                    BookT2DescEn = "Sealed in Blackwater's inner workshop, this heavy tome encodes fire-control optics and full-spectrum targeting overlays. Only one who already possesses the base Eye Implant augmentation can read it, permanently doubling its {g|Encyclopedia:Perception}Perception{/g} bonus to +8, {g|Encyclopedia:RangedAttack}ranged attack{/g} bonus to +4, and ranged weapon {g|Encyclopedia:Damage}damage{/g} bonus to +8. Once read, its luminous reticles dim and it becomes an ordinary book.",
                    DescT1Zh = "多光谱义眼与弹道测距模块精密联动，令你在{g|Encyclopedia:Perception}察觉{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上永久获得+4无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，在{g|Encyclopedia:RangedAttack}远程攻击{/g}检定上获得+2加值，在远程武器{g|Encyclopedia:Damage}伤害检定{/g}上获得+4加值。",
                    DescT1En = "Multispectral optics and ballistic rangefinders grant a permanent +4 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Perception}Perception{/g}, +2 to {g|Encyclopedia:RangedAttack}ranged attacks{/g}, and +4 to ranged weapon {g|Encyclopedia:Damage}damage{/g}.",
                    DescT2Zh = "超频火控视觉让你能洞悉风速、心跳与护甲缝隙，令你在{g|Encyclopedia:Perception}察觉{/g}{g|Encyclopedia:Skills}技能{/g}{g|Encyclopedia:Check}检定{/g}上永久获得+8无类型可叠加{g|Encyclopedia:Bonus}加值{/g}，在{g|Encyclopedia:RangedAttack}远程攻击{/g}检定上获得+4加值，在远程武器{g|Encyclopedia:Damage}伤害检定{/g}上获得+8加值。",
                    DescT2En = "Overclocked targeting optics grant a permanent +8 untyped stackable {g|Encyclopedia:Bonus}bonus{/g} to {g|Encyclopedia:Perception}Perception{/g}, +4 to {g|Encyclopedia:RangedAttack}ranged attacks{/g}, and +8 to ranged weapon {g|Encyclopedia:Damage}damage{/g}.",
                    BookFlavorZh = "在黑暗中翻开这本手册时，插页上的测距准星会自动亮起柔和的青蓝微光。",
                    BookFlavorEn = "Opened in the dark, the rangefinder reticles sketched across its plates glow with a soft cyan hue.",
                    IconSourceGuid = ModGuids.Vanilla.EyeImplantFeature,
                    T1LootGuid = ModGuids.Vanilla.Loot_Act2_LostChapel04,
                    T1LootLocationZh = "第 2 章 · 失落教堂宝箱（低等极效超魔权杖）",
                    FeatT1Guid = ModGuids.Feat_EyeImplant_T1,
                    FeatT2Guid = ModGuids.Feat_EyeImplant_T2,
                    AbilT1Guid = ModGuids.Abil_EyeImplant_T1,
                    AbilT2Guid = ModGuids.Abil_EyeImplant_T2,
                    BookT1Guid = ModGuids.Book_EyeImplant_T1,
                    BookT2Guid = ModGuids.Book_EyeImplant_T2,
                    BuildComponents = mult => new BlueprintComponent[]
                    {
                        new AddStatBonus { Stat = StatType.SkillPerception, Value = 4 * mult, Descriptor = BonusDescriptors.Technology },
                        new AttackTypeAttackBonus
                        {
                            Type = WeaponRangeType.Ranged,
                            AllTypesExcept = false,
                            AttackBonus = 2 * mult,
                            Descriptor = BonusDescriptors.Technology,
                            Value = SimpleValue(0),
                            CheckFact = false
                        },
                        new WeaponAttackTypeDamageBonus
                        {
                            Type = WeaponRangeType.Ranged,
                            AttackBonus = 4 * mult,
                            Descriptor = BonusDescriptors.Technology,
                            Value = SimpleValue(0)
                        }
                    }
                }
            };
        }

        public static void Configure()
        {
            Entries.Clear();

            var manualIcon = BlueprintHelper.GetIconFromBlueprint(ModGuids.Vanilla.BookIconT1Item);
            var tomeIcon = BlueprintHelper.GetIconFromBlueprint(ModGuids.Vanilla.TomeOfPerfectionItem);
            var defs = CreateDefinitions();

            bool complete = true;
            foreach (var def in defs)
            {
                complete &= Main.TryStage($"Numerian augment {def.Id}", () =>
                {
                    var featIcon = BlueprintHelper.GetIconFromBlueprint(def.IconSourceGuid) ?? tomeIcon;

                    // 1. 创建 T1 & T2 永久特性
                    var featT1 = CreateAugmentFeature(
                        def.FeatT1Guid,
                        $"DCE_Numerian_{def.Id}_T1_Feature",
                        $"DCE.Augment.{def.Id}.T1.Name",
                        $"纽玫瑞亚改造：{def.NameZh}",
                        $"Numerian Augment: {def.NameEn}",
                        $"DCE.Augment.{def.Id}.T1.Desc",
                        def.DescT1Zh,
                        def.DescT1En,
                        featIcon,
                        def.BuildComponents(1));

                    var featT2 = CreateAugmentFeature(
                        def.FeatT2Guid,
                        $"DCE_Numerian_{def.Id}_T2_Feature",
                        $"DCE.Augment.{def.Id}.T2.Name",
                        $"纽玫瑞亚改造：{def.NameZh}（超频）",
                        $"Numerian Augment: {def.NameEn} (Overclocked)",
                        $"DCE.Augment.{def.Id}.T2.Desc",
                        def.DescT2Zh,
                        def.DescT2En,
                        featIcon,
                        def.BuildComponents(2));

                    // 2. 创建 T1 & T2 读本技能（挂载前置/防重复检查）
                    var abilT1 = CreateBookAbility(
                        def.AbilT1Guid,
                        $"DCE_Numerian_{def.Id}_T1_Ability",
                        $"DCE.Book.{def.Id}.T1.AbilName",
                        $"研读{def.BookT1NameZh}",
                        $"Study {def.BookT1NameEn}",
                        $"DCE.Book.{def.Id}.T1.AbilDesc",
                        $"研读这本手册，永久获得【纽玫瑞亚改造：{def.NameZh}】。\n{def.DescT1Zh}\n（已掌握此改造的角色无法重复研读）",
                        $"Study this manual to permanently gain Numerian Augment: {def.NameEn}.\n{def.DescT1En}\n(Cannot be read by a character who already possesses this augmentation.)",
                        featIcon,
                        new GameAction[]
                        {
                            BlueprintHelper.CreateAddFeatureAction(featT1)
                        },
                        BlueprintHelper.CreateCasterHasNoFacts(featT1, featT2));

                    var abilT2 = CreateBookAbility(
                        def.AbilT2Guid,
                        $"DCE_Numerian_{def.Id}_T2_Ability",
                        $"DCE.Book.{def.Id}.T2.AbilName",
                        $"研读{def.BookT2NameZh}",
                        $"Study {def.BookT2NameEn}",
                        $"DCE.Book.{def.Id}.T2.AbilDesc",
                        $"研读这本超频卷籍，将【纽玫瑞亚改造：{def.NameZh}】永久晋升为超频态（数值翻倍）。\n{def.DescT2Zh}\n（前置要求：必须已掌握基础版【{def.NameZh}】，且尚未完成超频升级）",
                        $"Study this tome to permanently upgrade Numerian Augment: {def.NameEn} to its Overclocked state (doubled bonuses).\n{def.DescT2En}\n(Requires the base {def.NameEn} augmentation.)",
                        tomeIcon ?? featIcon,
                        new GameAction[]
                        {
                            new ContextActionRemoveUnitFact
                            {
                                name = $"$ContextActionRemoveUnitFact$DCE_{def.Id}_T1",
                                FeatureToRemove = featT1.ToRef<BlueprintFeatureReference>()
                            },
                            BlueprintHelper.CreateAddFeatureAction(featT2)
                        },
                        BlueprintHelper.CreateCasterHasFacts(featT1),
                        BlueprintHelper.CreateCasterHasNoFacts(featT2));

                    // 3. 创建 T1 & T2 可用书本物品
                    var bookT1 = CreateBookItem(
                        def.BookT1Guid,
                        $"DCE_Numerian_{def.Id}_T1_Book",
                        $"DCE.Book.{def.Id}.T1.Name",
                        def.BookT1NameZh,
                        def.BookT1NameEn,
                        $"DCE.Book.{def.Id}.T1.Desc",
                        def.BookT1DescZh,
                        def.BookT1DescEn,
                        $"DCE.Book.{def.Id}.T1.Flavor",
                        def.BookFlavorZh,
                        def.BookFlavorEn,
                        manualIcon ?? tomeIcon ?? featIcon,
                        abilT1,
                        cost: 12000);

                    var bookT2 = CreateBookItem(
                        def.BookT2Guid,
                        $"DCE_Numerian_{def.Id}_T2_Book",
                        $"DCE.Book.{def.Id}.T2.Name",
                        def.BookT2NameZh,
                        def.BookT2NameEn,
                        $"DCE.Book.{def.Id}.T2.Desc",
                        def.BookT2DescZh,
                        def.BookT2DescEn,
                        $"DCE.Book.{def.Id}.T2.Flavor",
                        "百面封存于黑水核心工坊的最高机密超频协议，字里行间闪烁着微弱的天陨铁电弧。",
                        "A top-secret overclocking protocol locked away in Hundred-Face's Blackwater workshop, faint arcs of skymetal static dancing across its pages.",
                        tomeIcon ?? featIcon,
                        abilT2,
                        cost: 45000);

                    Entries.Add(new AugmentRuntimeEntry
                    {
                        Def = def,
                        FeatureT1 = featT1,
                        FeatureT2 = featT2,
                        BookT1 = bookT1,
                        BookT2 = bookT2
                    });
                });
            }
            if (!complete)
                throw new InvalidOperationException("Not all Numerian augments were registered.");

            if (Main.Settings.EnableNumerianAugments && Main.Settings.InjectBooksIntoChests)
                Main.TryStage("Numerian book placement", InjectBooksIntoWorldChests);

            BookRewards.Register(Main.Settings.EnableNumerianAugments && Main.Settings.InjectBooksIntoChests);
            Main.Log($"NumerianAugmentsModule configured: {Entries.Count} augments (12 features, 12 books).");
        }

        private static BlueprintFeature CreateAugmentFeature(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            BlueprintComponent[] components)
        {
            var feat = new BlueprintFeature
            {
                HideInUI = false,
                HideInCharacterSheetAndLevelUp = false,
                HideNotAvailibleInUI = false,
                Groups = Array.Empty<FeatureGroup>(),
                Ranks = 1,
                ReapplyOnLevelUp = false,
                IsClassFeature = false,
                IsPrerequisiteFor = new List<BlueprintFeatureReference>()
            };

            BlueprintHelper.SetUnitFactTexts(
                feat,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh + AugmentationTraits.DescriptionZh, descEn + AugmentationTraits.DescriptionEn),
                icon);

            BlueprintHelper.SetComponents(feat, components);
            return BlueprintHelper.RegisterBlueprint(feat, guid, bpName);
        }

        private static BlueprintAbility CreateBookAbility(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            GameAction[] actions,
            params BlueprintComponent[] restrictions)
        {
            var abil = new BlueprintAbility
            {
                Type = AbilityType.Special,
                Range = AbilityRange.Personal,
                CanTargetSelf = true,
                CanTargetFriends = false,
                CanTargetEnemies = false,
                CanTargetPoint = false,
                ShouldTurnToTarget = false,
                SpellResistance = false,
                ActionBarAutoFillIgnored = true,
                Hidden = false,
                NeedEquipWeapons = false,
                NotOffensive = true,
                EffectOnAlly = AbilityEffectOnUnit.Helpful,
                EffectOnEnemy = AbilityEffectOnUnit.None,
                Animation = UnitAnimationActionCastSpell.CastAnimationStyle.Potion,
                ActionType = UnitCommand.CommandType.Standard,
                LocalizedDuration = new LocalizedString(),
                LocalizedSavingThrow = new LocalizedString(),
                MaterialComponent = new BlueprintAbility.MaterialComponentData { Count = 1 },
                ResourceAssetIds = Array.Empty<string>()
            };

            BlueprintHelper.SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh + AugmentationTraits.DescriptionZh, descEn + AugmentationTraits.DescriptionEn),
                icon);

            var runAction = new AbilityEffectRunAction
            {
                SavingThrowType = SavingThrowType.Unknown,
                Actions = new ActionList { Actions = actions }
            };

            var compList = new List<BlueprintComponent> { runAction };
            if (restrictions != null && restrictions.Length > 0)
            {
                compList.AddRange(restrictions);
            }

            BlueprintHelper.SetComponents(abil, compList.ToArray());
            return BlueprintHelper.RegisterBlueprint(abil, guid, bpName);
        }

        private static BlueprintItemEquipmentUsable CreateBookItem(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            string flavorKey,
            string flavorZh,
            string flavorEn,
            Sprite icon,
            BlueprintAbility ability,
            int cost)
        {
            var item = new BlueprintItemEquipmentUsable();
            BlueprintHelper.ConfigureBookItem(
                item,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh + AugmentationTraits.DescriptionZh, descEn + AugmentationTraits.DescriptionEn),
                LocalizationHelper.CreateString(flavorKey, flavorZh, flavorEn),
                icon,
                ability,
                cost);

            BlueprintHelper.SetComponents(item);
            return BlueprintHelper.RegisterBlueprint(item, guid, bpName);
        }

        private static void InjectBooksIntoWorldChests()
        {
            int okT1 = 0;
            int okT2 = 0;

            foreach (var entry in Entries)
            {
                if (BlueprintHelper.AddItemToLoot(entry.Def.T1LootGuid, entry.BookT1, 1))
                {
                    okT1++;
                }

                if (BlueprintHelper.AddItemToLoot(ModGuids.Vanilla.Loot_Act3_BlackwaterWorkshop, entry.BookT2, 1))
                {
                    okT2++;
                }
            }

            Main.Log($"Injected Numerian Augment books into chests: T1={okT1}/{Entries.Count}, T2(Blackwater Workshop)={okT2}/{Entries.Count}.");
        }
    }
}
