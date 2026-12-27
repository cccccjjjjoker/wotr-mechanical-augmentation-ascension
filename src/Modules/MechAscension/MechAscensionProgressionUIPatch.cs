using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UI.MVVM._VM.ServiceWindows.CharacterInfo.Sections.Progression.ChupaChupses;
using Kingmaker.UI.MVVM._VM.ServiceWindows.CharacterInfo.Sections.Progression.Main;
using Kingmaker.UI.MVVM._VM.ServiceWindows.MythicInfo;
using Kingmaker.UI.ServiceWindow.CharacterScreen;
using Kingmaker.UnitLogic;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升神话道途页右侧纵轴动态展示补丁（零污染原版 BlueprintProgression）。
    ///
    /// 1. 启动期通过 [HarmonyPrepare] 幂等初始化顶部服务栏「义体改造」原生 UGUI 页签补丁；
    /// 2. 构造器 Postfix 通过 ConditionalWeakTable 缓存 VM 绑定的单位反应式属性，零反射热开销；
    /// 3. 保留旧版 v0.2.0 Tier1..Tier10 节点抽离逻辑，防止老档残留污染原版列；
    /// 4. 主纵轴（最右侧，1–9 行）：
    ///    - 行 1：0 阶底座「义体植入系统」
    ///    - 行 2：核心操作系统（未选时回退一阶里程碑）
    ///    - 行 3/4/5：动态展示已安装的第 1/2/3 枚赛博植入物本体与专属图标（未装时回退各自独立分色的二/三/四阶里程碑）
    ///    - 行 6：终极飞升核心（未选时回退五阶圆满里程碑）
    ///    - 行 8：第 4 章深渊歧路/稳态分支（合流后显示对应纪念烙印）
    ///    - 行 9：第 5 章星渊同谐合流
    /// 5. 按需展开的精简副纵轴（紧邻主纵轴左侧，仅在开启配置且角色已铸入天陨铁或已装第 4 枚植入物时生成）：
    ///    - 行 2/3/4/5：依次展示角色实际铸入的 4 枚天陨铁锻体本体与专属图标
    ///    - 行 6：展示主角实际安装的第 4 枚赛博植入物本体与专属图标
    /// </summary>
    [HarmonyPatch(typeof(MythicInfoProgressionVM))]
    internal static class MechAscensionProgressionUIPatch
    {
        private static readonly FieldInfo FieldProgressionVms =
            AccessTools.Field(typeof(MythicInfoProgressionVM), "m_ProgressionVms");

        private static readonly FieldInfo FieldBaseUnit =
            AccessTools.Field(typeof(Kingmaker.UI.MVVM._VM.ServiceWindows.CharacterInfo.CharInfoComponentVM), "Unit");

        private static readonly FieldInfo FieldChupaIsActive =
            AccessTools.Field(typeof(FeatureProgressionChupaChupsVM), "IsActive");

        private static readonly FieldInfo FieldUIFeatureIsMythic =
            AccessTools.Field(typeof(UIFeature), "IsMythic");

        private static PropertyInfo _cachedReactiveValueProp;

        private static readonly ConditionalWeakTable<MythicInfoProgressionVM, object> BoundUnits =
            new ConditionalWeakTable<MythicInfoProgressionVM, object>();

        private static readonly ConditionalWeakTable<MythicInfoProgressionVM, List<FeatureProgressionChupaChupsVM>> ExtractedLegacyNodes =
            new ConditionalWeakTable<MythicInfoProgressionVM, List<FeatureProgressionChupaChupsVM>>();

        private static readonly HashSet<BlueprintGuid> LegacyMechTierGuids = new HashSet<BlueprintGuid>
        {
            BlueprintGuid.Parse(ModGuids.Mech.Tier1_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier2_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier3_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier4_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier5_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier6_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier7_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier8_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier9_Feature),
            BlueprintGuid.Parse(ModGuids.Mech.Tier10_Feature)
        };

        [HarmonyPrepare]
        private static bool Prepare()
        {
            // 在 Main.Load 装载本补丁时同步幂等挂载顶部原生服务栏「义体改造」页签补丁。
            MechServiceWindowPatches.EnsurePatched();
            return true;
        }

        [HarmonyPatch(MethodType.Constructor, new Type[] { typeof(UniRx.IReadOnlyReactiveProperty<UnitDescriptor>) })]
        [HarmonyPostfix]
        private static void Ctor_Postfix(MythicInfoProgressionVM __instance, object __0)
        {
            try
            {
                if (__instance == null)
                    return;

                object unitProp = __0 ?? FieldBaseUnit?.GetValue(__instance);
                if (unitProp == null)
                    return;

                BoundUnits.Remove(__instance);
                BoundUnits.Add(__instance, unitProp);
            }
            catch (Exception ex)
            {
                Main.Warning($"MechAscensionProgressionUIPatch.Ctor_Postfix failed: {ex.Message}");
            }
        }

        private static bool IsLegacyMechTierNode(FeatureProgressionChupaChupsVM node)
        {
            var bp = node?.Feature?.Feature;
            return bp != null && LegacyMechTierGuids.Contains(bp.AssetGuid);
        }

        [HarmonyPatch("MergeProgressionStrings")]
        [HarmonyPrefix]
        private static void MergeProgressionStrings_Prefix(MythicInfoProgressionVM __instance)
        {
            try
            {
                ExtractedLegacyNodes.Remove(__instance);

                if (FieldProgressionVms == null)
                    return;

                var progressionVms = FieldProgressionVms.GetValue(__instance) as List<ProgressionVM>;
                if (progressionVms == null || progressionVms.Count == 0)
                    return;

                var extracted = new List<FeatureProgressionChupaChupsVM>();

                foreach (var progVm in progressionVms)
                {
                    if (progVm?.MainChupaChupsLines == null)
                        continue;

                    for (int lineIdx = progVm.MainChupaChupsLines.Count - 1; lineIdx >= 0; lineIdx--)
                    {
                        var line = progVm.MainChupaChupsLines[lineIdx];
                        if (line == null || line.Count == 0)
                            continue;

                        bool hasLegacy = false;
                        for (int i = 0; i < line.Count; i++)
                        {
                            if (IsLegacyMechTierNode(line[i]))
                            {
                                hasLegacy = true;
                                break;
                            }
                        }

                        if (!hasLegacy)
                            continue;

                        var remaining = new List<FeatureProgressionChupaChupsVM>(line.Count);
                        foreach (var node in line)
                        {
                            if (IsLegacyMechTierNode(node))
                                extracted.Add(node);
                            else if (node != null)
                                remaining.Add(node);
                        }

                        if (remaining.Count == 0)
                        {
                            progVm.MainChupaChupsLines.RemoveAt(lineIdx);
                        }
                        else
                        {
                            RepairLineConnections(remaining);
                            progVm.MainChupaChupsLines[lineIdx] = remaining;
                        }
                    }
                }

                if (extracted.Count > 0)
                {
                    ExtractedLegacyNodes.Add(__instance, extracted);
                }
            }
            catch (Exception ex)
            {
                Main.Error($"MechAscensionProgressionUIPatch.MergeProgressionStrings_Prefix failed: {ex}");
            }
        }

        [HarmonyPatch("SortProgressionStrings")]
        [HarmonyPostfix]
        private static void SortProgressionStrings_Postfix(MythicInfoProgressionVM __instance)
        {
            try
            {
                ExtractedLegacyNodes.Remove(__instance);

                if (!Main.Settings.EnableMechAscension || !Main.Settings.EnableMechRightAxisDisplay)
                    return;

                if (__instance?.ProgressionStrings == null)
                    return;

                UnitEntityData unit = ResolveUnit(__instance);
                if (unit == null || unit.IsPet)
                    return;

                var installedImplants = CollectInstalledFeatures(unit, MechImplantCatalog.Implants, 4);
                var installedSkymetals = CollectInstalledFeatures(unit, MechImplantCatalog.Skymetals, 4);

                var mainColumn = BuildMainRightAxisColumn(unit, installedImplants);
                if (mainColumn == null || mainColumn.Count == 0)
                    return;

                // 按需在主纵轴紧邻左侧追加精简副纵轴（天陨铁锻体 1–4 + 主角第 4 枚赛博植入物）
                if (Main.Settings.EnableMechSubAxisDisplay &&
                    (installedSkymetals.Count > 0 || installedImplants.Count >= 4))
                {
                    var subColumn = BuildSubAxisColumn(unit, installedSkymetals, installedImplants);
                    if (subColumn != null && subColumn.Count > 0)
                    {
                        __instance.ProgressionStrings.Add(subColumn);
                    }
                }

                // 主纵轴始终位于最右侧
                __instance.ProgressionStrings.Add(mainColumn);
            }
            catch (Exception ex)
            {
                Main.Error($"MechAscensionProgressionUIPatch.SortProgressionStrings_Postfix failed: {ex}");
            }
        }

        private static UnitEntityData ResolveUnit(MythicInfoProgressionVM vm)
        {
            object unitProp = null;
            if (!BoundUnits.TryGetValue(vm, out unitProp) || unitProp == null)
            {
                unitProp = FieldBaseUnit?.GetValue(vm);
            }
            if (unitProp == null)
                return null;

            if (_cachedReactiveValueProp == null || !_cachedReactiveValueProp.DeclaringType.IsInstanceOfType(unitProp))
            {
                _cachedReactiveValueProp = AccessTools.Property(unitProp.GetType(), "Value");
            }

            var desc = _cachedReactiveValueProp?.GetValue(unitProp) as UnitDescriptor;
            return desc?.Unit;
        }

        private static List<BlueprintFeature> CollectInstalledFeatures(
            UnitEntityData unit,
            MechOptionEntry[] catalog,
            int maxCount)
        {
            var list = new List<BlueprintFeature>(maxCount);
            if (unit == null || catalog == null)
                return list;

            for (int i = 0; i < catalog.Length && list.Count < maxCount; i++)
            {
                var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(catalog[i].Guid);
                if (bp != null && unit.HasFact(bp))
                {
                    list.Add(bp);
                }
            }
            return list;
        }

        private static List<FeatureProgressionChupaChupsVM> BuildSubAxisColumn(
            UnitEntityData unit,
            List<BlueprintFeature> installedSkymetals,
            List<BlueprintFeature> installedImplants)
        {
            var specs = new List<(int DisplayLevel, BlueprintFeature Feature, bool Acquired)>(5);

            // 行 2/3/4/5：已铸入的天陨铁锻体（最多 4 枚）
            for (int i = 0; i < installedSkymetals.Count && i < 4; i++)
            {
                TryAddSpec(specs, 2 + i, installedSkymetals[i], true);
            }

            // 行 6：主角已安装的第 4 枚赛博植入物
            if (installedImplants.Count >= 4)
            {
                TryAddSpec(specs, 6, installedImplants[3], true);
            }

            return BuildColumnNodes(unit, specs);
        }

        private static List<FeatureProgressionChupaChupsVM> BuildMainRightAxisColumn(
            UnitEntityData unit,
            List<BlueprintFeature> installedImplants)
        {
            var specs = new List<(int DisplayLevel, BlueprintFeature Feature, bool Acquired)>(8);

            bool hasBase = MechRankHelper.HasImplantBase(unit);
            int tier = MechRankHelper.GetAscensionTier(unit);
            bool hasAbyss = MechRankHelper.HasAct4Abyss(unit);
            bool hasStarship = MechRankHelper.HasAct4Starship(unit);
            bool hasHarmony = MechRankHelper.HasAct5Harmony(unit);
            bool hasImprintAbyss = HasFeature(unit, ModGuids.MechV3.Act5_Imprint_Abyss_Feature);
            bool hasImprintStarship = HasFeature(unit, ModGuids.MechV3.Act5_Imprint_Starship_Feature);

            // 未开启机械飞升的角色（及升级选道途预览）不追加空列，避免挤窄原版列宽
            if (!hasBase && tier == 0 && !hasAbyss && !hasStarship && !hasHarmony &&
                !hasImprintAbyss && !hasImprintStarship && installedImplants.Count == 0)
            {
                return null;
            }

            // 行 1：0 阶底座
            TryAddSpec(specs, 1, BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_ImplantSystem_Base), hasBase);

            // 行 2：核心操作系统（未选时显示一阶独立里程碑）
            var osGuid = MechSurgeryService.GetInstalledOsGuid(unit);
            var row2Bp = osGuid != null
                ? BlueprintHelper.GetBlueprint<BlueprintFeature>(osGuid)
                : BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_MechTier_1);
            TryAddSpec(specs, 2, row2Bp, osGuid != null || tier >= 1);

            // 行 3/4/5：优先动态展示已安装的第 1/2/3 枚赛博植入物本体特性与专属图标，未装则回退二/三/四阶分色里程碑
            AddImplantOrMilestoneSpec(specs, 3, installedImplants, 0, ModGuids.MechV3.Feat_MechTier_2, tier >= 2);
            AddImplantOrMilestoneSpec(specs, 4, installedImplants, 1, ModGuids.MechV3.Feat_MechTier_3, tier >= 3);
            AddImplantOrMilestoneSpec(specs, 5, installedImplants, 2, ModGuids.MechV3.Feat_MechTier_4, tier >= 4);

            // 行 6：终极飞升核心（未选时显示五阶圆满里程碑）
            var capGuid = MechSurgeryService.GetInstalledCapstoneGuid(unit);
            var row6Bp = capGuid != null
                ? BlueprintHelper.GetBlueprint<BlueprintFeature>(capGuid)
                : BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_MechTier_5);
            TryAddSpec(specs, 6, row6Bp, capGuid != null || tier >= 5);

            // 行 8：第 4 章深渊歧路 / 稳态分支（合流后显示对应纪念烙印）
            BlueprintFeature act4Bp;
            bool act4Acquired;
            if (hasAbyss)
            {
                act4Bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act4_AbyssOverclock_Feature);
                act4Acquired = true;
            }
            else if (hasStarship)
            {
                act4Bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act4_StarshipCalib_Feature);
                act4Acquired = true;
            }
            else if (hasImprintAbyss)
            {
                act4Bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_Imprint_Abyss_Feature);
                act4Acquired = true;
            }
            else if (hasImprintStarship)
            {
                act4Bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_Imprint_Starship_Feature);
                act4Acquired = true;
            }
            else
            {
                act4Bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act4_StarshipCalib_Feature);
                act4Acquired = false;
            }
            TryAddSpec(specs, 8, act4Bp, act4Acquired);

            // 行 9：第 5 章星渊同谐合流
            TryAddSpec(specs, 9, BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_AstralHarmony_Feature), hasHarmony);

            return BuildColumnNodes(unit, specs);
        }

        private static void AddImplantOrMilestoneSpec(
            List<(int DisplayLevel, BlueprintFeature Feature, bool Acquired)> specs,
            int displayLevel,
            List<BlueprintFeature> installedImplants,
            int implantIndex,
            string fallbackTierGuid,
            bool tierAcquired)
        {
            if (installedImplants != null && implantIndex < installedImplants.Count && installedImplants[implantIndex] != null)
            {
                TryAddSpec(specs, displayLevel, installedImplants[implantIndex], true);
            }
            else
            {
                TryAddSpec(specs, displayLevel, BlueprintHelper.GetBlueprint<BlueprintFeature>(fallbackTierGuid), tierAcquired);
            }
        }

        private static List<FeatureProgressionChupaChupsVM> BuildColumnNodes(
            UnitEntityData unit,
            List<(int DisplayLevel, BlueprintFeature Feature, bool Acquired)> specs)
        {
            if (specs == null || specs.Count == 0)
                return null;

            specs.Sort((a, b) => a.DisplayLevel.CompareTo(b.DisplayLevel));

            var nodes = new List<FeatureProgressionChupaChupsVM>(specs.Count);
            int? prevLevel = null;

            for (int i = 0; i < specs.Count; i++)
            {
                var s = specs[i];
                var uiFeat = new UIFeature(s.Feature, null, 0, null, null, unit)
                {
                    Level = s.DisplayLevel
                };
                FieldUIFeatureIsMythic?.SetValue(uiFeat, true);
                var mode = s.Acquired
                    ? BaseProgressionChupaChupsVM.AccessMode.Normal
                    : BaseProgressionChupaChupsVM.AccessMode.Future;

                var node = new FeatureProgressionChupaChupsVM(uiFeat, mode, prevLevel, isMythic: true)
                {
                    Level = s.DisplayLevel,
                    PrevLevel = prevLevel,
                    IsConnected = i > 0
                };
                FieldChupaIsActive?.SetValue(node, s.Acquired);

                nodes.Add(node);
                prevLevel = s.DisplayLevel;
            }

            return nodes;
        }

        private static void TryAddSpec(
            List<(int DisplayLevel, BlueprintFeature Feature, bool Acquired)> list,
            int level,
            BlueprintFeature bp,
            bool acquired)
        {
            if (bp != null)
                list.Add((level, bp, acquired));
        }

        private static bool HasFeature(UnitEntityData unit, string guid)
        {
            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            return bp != null && unit.HasFact(bp);
        }

        private static void RepairLineConnections(List<FeatureProgressionChupaChupsVM> remaining)
        {
            var presentLevels = new HashSet<int>();
            for (int i = 0; i < remaining.Count; i++)
            {
                var node = remaining[i];
                if (i == 0)
                {
                    node.IsConnected = false;
                    node.PrevLevel = null;
                }
                else if (node.IsConnected && (!node.PrevLevel.HasValue || !presentLevels.Contains(node.PrevLevel.Value)))
                {
                    node.IsConnected = false;
                    node.PrevLevel = null;
                }
                presentLevels.Add(node.Level);
            }
        }
    }
}
