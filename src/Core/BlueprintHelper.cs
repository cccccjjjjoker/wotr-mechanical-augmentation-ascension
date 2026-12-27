using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Blueprints.Loot;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Enums;
using Kingmaker.Localization;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.Abilities.Components.CasterCheckers;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Actions;
using UnityEngine;

namespace DCE.Core
{
    public static class BlueprintHelper
    {
        private static readonly FieldInfo FieldUnitFactDisplayName = AccessTools.Field(typeof(BlueprintUnitFact), "m_DisplayName");
        private static readonly FieldInfo FieldUnitFactDescription = AccessTools.Field(typeof(BlueprintUnitFact), "m_Description");
        private static readonly FieldInfo FieldUnitFactDescriptionShort = AccessTools.Field(typeof(BlueprintUnitFact), "m_DescriptionShort");
        private static readonly FieldInfo FieldUnitFactIcon = AccessTools.Field(typeof(BlueprintUnitFact), "m_Icon");

        private static readonly FieldInfo FieldItemDisplayName = AccessTools.Field(typeof(BlueprintItem), "m_DisplayNameText");
        private static readonly FieldInfo FieldItemDescription = AccessTools.Field(typeof(BlueprintItem), "m_DescriptionText");
        private static readonly FieldInfo FieldItemFlavorText = AccessTools.Field(typeof(BlueprintItem), "m_FlavorText");
        private static readonly FieldInfo FieldItemNonIdName = AccessTools.Field(typeof(BlueprintItem), "m_NonIdentifiedNameText");
        private static readonly FieldInfo FieldItemNonIdDesc = AccessTools.Field(typeof(BlueprintItem), "m_NonIdentifiedDescriptionText");
        private static readonly FieldInfo FieldItemIcon = AccessTools.Field(typeof(BlueprintItem), "m_Icon");
        private static readonly FieldInfo FieldItemCost = AccessTools.Field(typeof(BlueprintItem), "m_Cost");
        private static readonly FieldInfo FieldItemWeight = AccessTools.Field(typeof(BlueprintItem), "m_Weight");
        private static readonly FieldInfo FieldItemIsNotable = AccessTools.Field(typeof(BlueprintItem), "m_IsNotable");
        private static readonly FieldInfo FieldItemIsJunk = AccessTools.Field(typeof(BlueprintItem), "m_IsJunk");
        private static readonly FieldInfo FieldItemForceStackable = AccessTools.Field(typeof(BlueprintItem), "m_ForceStackable");
        private static readonly FieldInfo FieldItemDestructible = AccessTools.Field(typeof(BlueprintItem), "m_Destructible");
        private static readonly FieldInfo FieldItemShardItem = AccessTools.Field(typeof(BlueprintItem), "m_ShardItem");
        private static readonly FieldInfo FieldItemPutSound = AccessTools.Field(typeof(BlueprintItem), "m_InventoryPutSound");
        private static readonly FieldInfo FieldItemTakeSound = AccessTools.Field(typeof(BlueprintItem), "m_InventoryTakeSound");

        private static readonly FieldInfo FieldEquipAbility = AccessTools.Field(typeof(BlueprintItemEquipment), "m_Ability");
        private static readonly FieldInfo FieldEquipEntityAlts = AccessTools.Field(typeof(BlueprintItemEquipment), "m_EquipmentEntityAlternatives");
        private static readonly FieldInfo FieldUsableEquipSound = AccessTools.Field(typeof(BlueprintItemEquipmentUsable), "m_InventoryEquipSound");
        private static readonly FieldInfo FieldUsableEnchantments = AccessTools.Field(typeof(BlueprintItemEquipmentUsable), "m_Enchantments");

        private static readonly FieldInfo FieldAddFeaturePermanent = AccessTools.Field(typeof(ContextActionAddFeature), "m_PermanentFeature");
        private static readonly FieldInfo FieldCasterHasFacts = AccessTools.Field(typeof(AbilityCasterHasFacts), "m_Facts");
        private static readonly FieldInfo FieldCasterHasNoFacts = AccessTools.Field(typeof(AbilityCasterHasNoFacts), "m_Facts");
        private static readonly FieldInfo FieldCasterHasNoFactsPets = AccessTools.Field(typeof(AbilityCasterHasNoFacts), "m_FactsPets");
        private static readonly FieldInfo FieldRefGuid = AccessTools.Field(typeof(BlueprintReferenceBase), "deserializedGuid");

        private static readonly FieldInfo FieldBuffFlags = AccessTools.Field(typeof(BlueprintBuff), "m_Flags");
        private static readonly FieldInfo FieldActivatableBuff = AccessTools.Field(typeof(BlueprintActivatableAbility), "m_Buff");
        private static readonly FieldInfo FieldActivatableCommand = AccessTools.Field(typeof(BlueprintActivatableAbility), "m_ActivateWithUnitCommand");
        private static readonly FieldInfo FieldAddFacts = AccessTools.Field(typeof(AddFacts), "m_Facts");
        private static readonly FieldInfo FieldAddResRef = AccessTools.Field(typeof(AddAbilityResources), "m_Resource");
        private static readonly FieldInfo FieldResLogicRef = AccessTools.Field(typeof(AbilityResourceLogic), "m_RequiredResource");
        private static readonly FieldInfo FieldResLogicSpend = AccessTools.Field(typeof(AbilityResourceLogic), "m_IsSpendResource");
        private static readonly FieldInfo FieldResMaxAmount = AccessTools.Field(typeof(BlueprintAbilityResource), "m_MaxAmount");
        private static readonly FieldInfo FieldResIcon = AccessTools.Field(typeof(BlueprintAbilityResource), "m_Icon");
        private static readonly FieldInfo FieldApplyBuffRef = AccessTools.Field(typeof(ContextActionApplyBuff), "m_Buff");
        private static readonly FieldInfo FieldAbilityVariants = AccessTools.Field(typeof(AbilityVariants), "m_Variants");
        private static readonly FieldInfo FieldLevelEntryFeatures = AccessTools.Field(typeof(LevelEntry), "m_Features");
        private static readonly FieldInfo FieldUIGroupFeatures = AccessTools.Field(typeof(UIGroup), "m_Features");

        public static T GetBlueprint<T>(string guid) where T : BlueprintScriptableObject
        {
            return ResourcesLibrary.TryGetBlueprint<T>(BlueprintGuid.Parse(guid));
        }

        public static Sprite GetIconFromBlueprint(string guid)
        {
            var bp = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(guid));
            if (bp is BlueprintUnitFact fact)
                return fact.Icon;
            if (bp is BlueprintItem item)
                return item.Icon;
            return null;
        }

        public static T RegisterBlueprint<T>(T bp, string guid, string name) where T : SimpleBlueprint
        {
            bp.AssetGuid = BlueprintGuid.Parse(guid);
            bp.name = name;
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(bp.AssetGuid, bp);
            return bp;
        }

        public static TBlueprintReference ToRef<TBlueprintReference>(this SimpleBlueprint bp)
            where TBlueprintReference : BlueprintReferenceBase, new()
        {
            var r = new TBlueprintReference();
            FieldRefGuid.SetValue(r, bp.AssetGuid);
            return r;
        }

        public static TBlueprintReference MakeRef<TBlueprintReference>(string guid)
            where TBlueprintReference : BlueprintReferenceBase, new()
        {
            var r = new TBlueprintReference();
            FieldRefGuid.SetValue(r, BlueprintGuid.Parse(guid));
            return r;
        }

        public static void SetUnitFactTexts(BlueprintUnitFact fact, LocalizedString name, LocalizedString desc, Sprite icon)
        {
            FieldUnitFactDisplayName.SetValue(fact, name);
            FieldUnitFactDescription.SetValue(fact, desc);
            FieldUnitFactDescriptionShort.SetValue(fact, new LocalizedString());
            if (icon != null)
                FieldUnitFactIcon.SetValue(fact, icon);
        }

        public static void SetComponents(BlueprintScriptableObject bp, params BlueprintComponent[] components)
        {
            for (int i = 0; i < components.Length; i++)
            {
                if (string.IsNullOrEmpty(components[i].name))
                {
                    components[i].name = $"${components[i].GetType().Name}${bp.name}_{i}";
                }
            }
            bp.ComponentsArray = components;
        }

        public static BlueprintItemEquipmentUsable ConfigureBookItem(
            BlueprintItemEquipmentUsable item,
            LocalizedString displayName,
            LocalizedString description,
            LocalizedString flavorText,
            Sprite icon,
            BlueprintAbility ability,
            int cost,
            float weight = 1.0f)
        {
            FieldItemDisplayName.SetValue(item, displayName);
            FieldItemDescription.SetValue(item, description);
            FieldItemFlavorText.SetValue(item, flavorText ?? new LocalizedString());
            FieldItemNonIdName.SetValue(item, new LocalizedString());
            FieldItemNonIdDesc.SetValue(item, new LocalizedString());
            if (icon != null)
                FieldItemIcon.SetValue(item, icon);

            FieldItemCost.SetValue(item, cost);
            FieldItemWeight.SetValue(item, weight);
            FieldItemIsNotable.SetValue(item, false);
            FieldItemIsJunk.SetValue(item, false);
            FieldItemForceStackable.SetValue(item, true);
            FieldItemDestructible.SetValue(item, false);
            FieldItemShardItem.SetValue(item, MakeRef<BlueprintItemReference>(ModGuids.Vanilla.ShardItemPaper));
            FieldItemPutSound.SetValue(item, "ScrollPut");
            FieldItemTakeSound.SetValue(item, "ScrollTake");

            FieldEquipAbility.SetValue(item, ability.ToRef<BlueprintAbilityReference>());
            FieldEquipEntityAlts.SetValue(item, Array.Empty<KingmakerEquipmentEntityReference>());
            FieldUsableEquipSound.SetValue(item, "ScrollPut");
            FieldUsableEnchantments.SetValue(item, Array.Empty<BlueprintEquipmentEnchantmentReference>());

            item.TrashLootTypes = Array.Empty<TrashLootType>();

            item.Type = UsableItemType.Other;
            item.SpendCharges = true;
            item.Charges = 1;
            item.RestoreChargesOnRest = false;
            item.CasterLevel = 20;
            item.SpellLevel = 0;
            item.DC = 0;
            item.HideAbilityInfo = true;
            item.IsNonRemovable = false;
            item.CR = 0;

            return item;
        }

        public static ContextActionAddFeature CreateAddFeatureAction(BlueprintFeature feature)
        {
            var action = new ContextActionAddFeature();
            FieldAddFeaturePermanent.SetValue(action, feature.ToRef<BlueprintFeatureReference>());
            return action;
        }

        public static AbilityCasterHasFacts CreateCasterHasFacts(params BlueprintUnitFact[] facts)
        {
            var comp = new AbilityCasterHasFacts { NeedsAll = true };
            FieldCasterHasFacts.SetValue(comp, facts.Select(f => f.ToRef<BlueprintUnitFactReference>()).ToArray());
            return comp;
        }

        public static AbilityCasterHasNoFacts CreateCasterHasNoFacts(params BlueprintUnitFact[] facts)
        {
            var comp = new AbilityCasterHasNoFacts();
            FieldCasterHasNoFacts.SetValue(comp, facts.Select(f => f.ToRef<BlueprintUnitFactReference>()).ToArray());
            FieldCasterHasNoFactsPets.SetValue(comp, Array.Empty<BlueprintUnitFactReference>());
            return comp;
        }

        public static bool AddItemToLoot(string lootGuid, BlueprintItem item, int count = 1)
        {
            var loot = GetBlueprint<BlueprintLoot>(lootGuid);
            if (loot == null)
            {
                Main.Warning($"Loot blueprint not found: {lootGuid}");
                return false;
            }

            var existing = loot.Items ?? Array.Empty<LootEntry>();
            if (existing.Any(e => e?.ItemReference != null && e.ItemReference.Guid == item.AssetGuid))
                return true;

            var entry = new LootEntry
            {
                Item = item,
                Count = count,
                Identify = true
            };

            var list = new List<LootEntry>(existing) { entry };
            loot.Items = list.ToArray();
            return true;
        }

        public static BlueprintBuff CreateBuff(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            string flagsExpr = "StayOnDeath",
            params BlueprintComponent[] components)
        {
            var buff = new BlueprintBuff
            {
                IsClassFeature = false,
                Stacking = StackingType.Replace,
                Ranks = 0,
                TickEachSecond = false,
                Frequency = DurationRate.Rounds,
                ResourceAssetIds = Array.Empty<string>()
            };
            // Flags 是游戏内部私有枚举。未指定标志时保留零值。
            flagsExpr = flagsExpr?.Trim();
            if (FieldBuffFlags != null && !string.IsNullOrEmpty(flagsExpr)
                && flagsExpr != "0" && !string.Equals(flagsExpr, "None", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    FieldBuffFlags.SetValue(buff, Enum.Parse(FieldBuffFlags.FieldType, flagsExpr, true));
                }
                catch (Exception ex) when (ex is ArgumentException || ex is OverflowException)
                {
                    Main.Warning($"Invalid buff flags '{flagsExpr}' on {bpName}. Using zero.");
                }
            }
            SetUnitFactTexts(
                buff,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);
            SetComponents(buff, components ?? Array.Empty<BlueprintComponent>());
            return RegisterBlueprint(buff, guid, bpName);
        }

        public static BlueprintActivatableAbility CreateActivatableAbility(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            BlueprintBuff buff,
            bool onlyInCombat = false,
            bool deactivateIfCombatEnded = false,
            bool doNotTurnOffOnRest = true,
            UnitCommand.CommandType activateCommand = UnitCommand.CommandType.Free,
            params BlueprintComponent[] components)
        {
            var abil = new BlueprintActivatableAbility
            {
                Group = ActivatableAbilityGroup.None,
                WeightInGroup = 1,
                IsOnByDefault = false,
                DeactivateIfCombatEnded = deactivateIfCombatEnded,
                DeactivateAfterFirstRound = false,
                DeactivateImmediately = true,
                IsTargeted = false,
                DeactivateIfOwnerDisabled = false,
                DeactivateIfOwnerUnconscious = false,
                OnlyInCombat = onlyInCombat,
                DoNotTurnOffOnRest = doNotTurnOffOnRest,
                ActionBarAutoFillIgnored = false,
                IsRuntimeOnly = false,
                HiddenInUI = false,
                ActivationType = AbilityActivationType.Immediately,
                ResourceAssetIds = Array.Empty<string>()
            };

            FieldActivatableBuff.SetValue(abil, buff.ToRef<BlueprintBuffReference>());
            FieldActivatableCommand.SetValue(abil, activateCommand);

            SetUnitFactTexts(
                abil,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);
            SetComponents(abil, components ?? Array.Empty<BlueprintComponent>());
            return RegisterBlueprint(abil, guid, bpName);
        }

        public static BlueprintAbilityResource CreateAbilityResource(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            int baseValue,
            bool increasedByMythicRank = false,
            int levelIncrease = 1,
            Sprite icon = null)
        {
            var res = new BlueprintAbilityResource
            {
                LocalizedName = LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizedDescription = new LocalizedString()
            };

            var amtType = FieldResMaxAmount.FieldType;
            var amt = Activator.CreateInstance(amtType);
            AccessTools.Field(amtType, "BaseValue")?.SetValue(amt, baseValue);
            AccessTools.Field(amtType, "IncreasedByLevel")?.SetValue(amt, false);
            AccessTools.Field(amtType, "IncreasedByLevelStartPlusDivStep")?.SetValue(amt, false);
            AccessTools.Field(amtType, "IncreasedByStat")?.SetValue(amt, false);
            AccessTools.Field(amtType, "LevelIncrease")?.SetValue(amt, levelIncrease);

            FieldResMaxAmount.SetValue(res, amt);
            if (icon != null)
                FieldResIcon.SetValue(res, icon);

            return RegisterBlueprint(res, guid, bpName);
        }

        public static AddFacts CreateAddFacts(params BlueprintUnitFact[] facts)
        {
            var comp = new AddFacts();
            FieldAddFacts.SetValue(comp, facts.Select(f => f.ToRef<BlueprintUnitFactReference>()).ToArray());
            return comp;
        }

        public static AddAbilityResources CreateAddAbilityResource(BlueprintAbilityResource res, int amount = 0, bool restore = true)
        {
            var comp = new AddAbilityResources
            {
                UseThisAsResource = false,
                Amount = amount,
                RestoreAmount = restore,
                RestoreOnLevelUp = true
            };
            FieldAddResRef.SetValue(comp, res.ToRef<BlueprintAbilityResourceReference>());
            return comp;
        }

        public static AbilityResourceLogic CreateResourceLogic(BlueprintAbilityResource res, int amount = 1, bool spend = true)
        {
            var comp = new AbilityResourceLogic
            {
                Amount = amount,
                CostIsCustom = false,
                ResourceCostIncreasingFacts = new List<BlueprintUnitFactReference>(),
                ResourceCostDecreasingFacts = new List<BlueprintUnitFactReference>()
            };
            FieldResLogicRef.SetValue(comp, res.ToRef<BlueprintAbilityResourceReference>());
            FieldResLogicSpend.SetValue(comp, spend);
            return comp;
        }

        public static ContextActionApplyBuff CreateApplyBuffAction(
            BlueprintBuff buff,
            ContextDurationValue duration = null,
            bool permanent = false,
            bool toCaster = true,
            bool isNotDispelable = true)
        {
            var act = new ContextActionApplyBuff
            {
                Permanent = permanent,
                UseDurationSeconds = false,
                DurationValue = duration ?? new ContextDurationValue
                {
                    Rate = DurationRate.Minutes,
                    DiceType = Kingmaker.RuleSystem.DiceType.Zero,
                    DiceCountValue = new ContextValue { ValueType = ContextValueType.Simple, Value = 0 },
                    BonusValue = new ContextValue { ValueType = ContextValueType.Simple, Value = 1 }
                },
                IsFromSpell = false,
                IsNotDispelable = isNotDispelable,
                ToCaster = toCaster,
                AsChild = false,
                SameDuration = false
            };
            FieldApplyBuffRef.SetValue(act, buff.ToRef<BlueprintBuffReference>());
            return act;
        }

        public static AbilityVariants CreateAbilityVariants(params BlueprintAbility[] variants)
        {
            var comp = new AbilityVariants();
            FieldAbilityVariants.SetValue(comp, variants.Select(v => v.ToRef<BlueprintAbilityReference>()).ToArray());
            return comp;
        }

        /// <summary>
        /// 方式 B 安全追加：向原版神话进度树的指定 Level 追加特性，绝不覆盖原版或其它 Mod 的已有条目，且幂等去重。
        /// </summary>
        public static bool AppendFeatureToProgression(string progressionGuid, int level, BlueprintFeatureBase feature)
        {
            var prog = GetBlueprint<BlueprintProgression>(progressionGuid);
            if (prog == null || feature == null)
                return false;

            var entries = prog.LevelEntries != null ? new List<LevelEntry>(prog.LevelEntries) : new List<LevelEntry>();
            var targetEntry = entries.FirstOrDefault(e => e != null && e.Level == level);
            if (targetEntry == null)
            {
                targetEntry = new LevelEntry { Level = level };
                FieldLevelEntryFeatures.SetValue(targetEntry, new List<BlueprintFeatureBaseReference>());
                entries.Add(targetEntry);
                prog.LevelEntries = entries.OrderBy(e => e.Level).ToArray();
            }

            var list = FieldLevelEntryFeatures.GetValue(targetEntry) as List<BlueprintFeatureBaseReference>;
            if (list == null)
            {
                list = new List<BlueprintFeatureBaseReference>();
                FieldLevelEntryFeatures.SetValue(targetEntry, list);
            }

            if (list.Any(r => r != null && r.Guid == feature.AssetGuid))
                return true;

            list.Add(feature.ToRef<BlueprintFeatureBaseReference>());
            return true;
        }

        /// <summary>
        /// 向原版进度树的 UIGroups 追加一条独立竖线分组，使该组特性在进度树 UI 中单独成列并带连线，不与原版道途能力混排。
        /// </summary>
        public static bool AppendUIGroupToProgression(string progressionGuid, IEnumerable<BlueprintFeatureBase> features)
        {
            var prog = GetBlueprint<BlueprintProgression>(progressionGuid);
            if (prog == null || features == null)
                return false;

            var refs = features
                .Where(f => f != null)
                .Select(f => f.ToRef<BlueprintFeatureBaseReference>())
                .ToList();

            if (refs.Count == 0)
                return false;

            var existingGroups = prog.UIGroups != null ? new List<UIGroup>(prog.UIGroups) : new List<UIGroup>();

            // 幂等去重：如果已存在包含首项 GUID 的 UIGroup 则跳过
            var firstGuid = refs[0].Guid;
            if (existingGroups.Any(g =>
                g != null &&
                (FieldUIGroupFeatures.GetValue(g) as List<BlueprintFeatureBaseReference>)?.Any(r => r != null && r.Guid == firstGuid) == true))
            {
                return true;
            }

            var group = new UIGroup();
            FieldUIGroupFeatures.SetValue(group, refs);
            existingGroups.Add(group);
            prog.UIGroups = existingGroups.ToArray();
            return true;
        }

        // =====================================================================
        // v3.1 新增辅助：不消耗功能道具、可堆叠收集道具、特性创建与绕过前置授予
        // =====================================================================

        /// <summary>
        /// 配置永不消耗的功能性可用道具（例如「便携式植入网核心」）。
        /// 与 ConfigureBookItem 的关键差异：SpendCharges = false，点击后不会销毁或扣减次数。
        /// </summary>
        public static BlueprintItemEquipmentUsable ConfigureUtilityItem(
            BlueprintItemEquipmentUsable item,
            LocalizedString displayName,
            LocalizedString description,
            LocalizedString flavorText,
            Sprite icon,
            BlueprintAbility ability,
            int cost = 0,
            float weight = 0.5f,
            bool isNotable = true,
            bool isNonRemovable = false)
        {
            ConfigureBookItem(item, displayName, description, flavorText, icon, ability, cost, weight);
            item.Type = UsableItemType.Other;
            item.SpendCharges = false;
            item.Charges = 1;
            item.RestoreChargesOnRest = false;
            item.HideAbilityInfo = true;
            item.IsNonRemovable = isNonRemovable;
            FieldItemIsNotable.SetValue(item, isNotable);
            FieldItemDestructible.SetValue(item, false);
            FieldItemForceStackable.SetValue(item, false);
            return item;
        }

        /// <summary>
        /// 配置可堆叠的重要收集品道具（例如核心固件 I–V、深渊熔炉模块、星渊同谐稳定器）。
        /// </summary>
        public static BlueprintItem ConfigureCollectibleItem(
            BlueprintItem item,
            LocalizedString displayName,
            LocalizedString description,
            LocalizedString flavorText,
            Sprite icon,
            int cost = 0,
            float weight = 0.2f,
            bool isNotable = true)
        {
            FieldItemDisplayName.SetValue(item, displayName);
            FieldItemDescription.SetValue(item, description);
            FieldItemFlavorText.SetValue(item, flavorText ?? new LocalizedString());
            FieldItemNonIdName.SetValue(item, new LocalizedString());
            FieldItemNonIdDesc.SetValue(item, new LocalizedString());
            if (icon != null)
                FieldItemIcon.SetValue(item, icon);

            FieldItemCost.SetValue(item, cost);
            FieldItemWeight.SetValue(item, weight);
            FieldItemIsNotable.SetValue(item, isNotable);
            FieldItemIsJunk.SetValue(item, false);
            FieldItemForceStackable.SetValue(item, true);
            FieldItemDestructible.SetValue(item, false);
            FieldItemShardItem.SetValue(item, MakeRef<BlueprintItemReference>(ModGuids.Vanilla.ShardItemPaper));
            FieldItemPutSound.SetValue(item, "ArtifactPut");
            FieldItemTakeSound.SetValue(item, "ArtifactTake");

            item.TrashLootTypes = Array.Empty<TrashLootType>();
            return item;
        }

        public static BlueprintItem CreateCollectibleItem(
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
            int cost = 0,
            float weight = 0.2f,
            bool isNotable = true)
        {
            var item = new BlueprintItem();
            ConfigureCollectibleItem(
                item,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                string.IsNullOrEmpty(flavorKey) ? new LocalizedString() : LocalizationHelper.CreateString(flavorKey, flavorZh, flavorEn),
                icon,
                cost,
                weight,
                isNotable);
            return RegisterBlueprint(item, guid, bpName);
        }

        /// <summary>
        /// 创建并注册 BlueprintFeature。
        /// </summary>
        public static BlueprintFeature CreateFeature(
            string guid,
            string bpName,
            string nameKey,
            string nameZh,
            string nameEn,
            string descKey,
            string descZh,
            string descEn,
            Sprite icon,
            int ranks = 1,
            bool hideInUI = false,
            bool hideInCharacterSheet = false,
            bool isClassFeature = false,
            bool reapplyOnLevelUp = false,
            FeatureGroup[] groups = null,
            params BlueprintComponent[] components)
        {
            var feat = new BlueprintFeature
            {
                Ranks = Math.Max(1, ranks),
                HideInUI = hideInUI,
                HideInCharacterSheetAndLevelUp = hideInCharacterSheet,
                HideNotAvailibleInUI = false,
                IsClassFeature = isClassFeature,
                ReapplyOnLevelUp = reapplyOnLevelUp,
                Groups = groups ?? Array.Empty<FeatureGroup>()
            };

            SetUnitFactTexts(
                feat,
                LocalizationHelper.CreateString(nameKey, nameZh, nameEn),
                LocalizationHelper.CreateString(descKey, descZh, descEn),
                icon);
            SetComponents(feat, components ?? Array.Empty<BlueprintComponent>());
            return RegisterBlueprint(feat, guid, bpName);
        }

        /// <summary>
        /// 按 WotR 2.7.0x 官方 API 绕过前置条件授予普通或参数化 BlueprintFeature。
        /// 先用 UnitHelper.GetFeature(unit, bp, param) 判重，未拥有则 AddFact 并置 IgnorePrerequisites = true。
        /// </summary>
        public static Feature GrantFeatureBypassPrerequisites(UnitEntityData unit, BlueprintFeature bp, FeatureParam param = null)
        {
            if (unit == null || bp == null)
                return null;

            var existing = unit.GetFeature(bp, param);
            if (existing != null)
            {
                if (!existing.IgnorePrerequisites)
                    existing.IgnorePrerequisites = true;
                return existing;
            }

            var fact = unit.AddFact(bp, null, param) as Feature;
            if (fact != null)
                fact.IgnorePrerequisites = true;
            return fact;
        }

        /// <summary>
        /// 检测单位是否已持有指定 BlueprintFeature（支持 FeatureParam 精确匹配）。
        /// </summary>
        public static bool HasFeatureWithParam(UnitEntityData unit, BlueprintFeature bp, FeatureParam param = null)
        {
            if (unit == null || bp == null)
                return false;
            return unit.GetFeature(bp, param) != null;
        }

        /// <summary>
        /// 检测 UnitDescriptor 是否已持有指定 BlueprintFeature（支持 FeatureParam 精确匹配）。
        /// </summary>
        public static bool HasFeatureWithParam(UnitDescriptor unit, BlueprintFeature bp, FeatureParam param = null)
        {
            if (unit == null || bp == null)
                return false;
            return unit.GetFeature(bp, param) != null;
        }
    }
}
