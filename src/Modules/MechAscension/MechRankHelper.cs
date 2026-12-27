using System;
using System.Collections.Generic;
using Kingmaker;
using Kingmaker.Blueprints.Classes;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升零开销静态缓存查询层。
    /// 所有常用蓝图引用在 RefreshCachedBlueprints() 中一次性解析并静态缓存，热路径零 TryGetBlueprint、零 GUID 解析、零 LINQ 分配。
    /// </summary>
    public static class MechRankHelper
    {
        private static readonly string[] AugmentT1Guids =
        {
            ModGuids.Feat_FiberMuscles_T1,
            ModGuids.Feat_AugmentedHeart_T1,
            ModGuids.Feat_ForceShield_T1,
            ModGuids.Feat_StainlessSkin_T1,
            ModGuids.Feat_UpgradedNeural_T1,
            ModGuids.Feat_EyeImplant_T1
        };

        private static readonly string[] AugmentT2Guids =
        {
            ModGuids.Feat_FiberMuscles_T2,
            ModGuids.Feat_AugmentedHeart_T2,
            ModGuids.Feat_ForceShield_T2,
            ModGuids.Feat_StainlessSkin_T2,
            ModGuids.Feat_UpgradedNeural_T2,
            ModGuids.Feat_EyeImplant_T2
        };

        private static readonly string[] LegacyTierGuids =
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

        private static readonly string[] V3TierGuids =
        {
            ModGuids.MechV3.Feat_MechTier_1,
            ModGuids.MechV3.Feat_MechTier_2,
            ModGuids.MechV3.Feat_MechTier_3,
            ModGuids.MechV3.Feat_MechTier_4,
            ModGuids.MechV3.Feat_MechTier_5
        };

        private static readonly string[] V3SkymetalGuids =
        {
            ModGuids.MechV3.Sky_Adamantine_Feature,
            ModGuids.MechV3.Sky_Inubrix_Feature,
            ModGuids.MechV3.Sky_SiccatiteHot_Feature,
            ModGuids.MechV3.Sky_SiccatiteCold_Feature,
            ModGuids.MechV3.Sky_Djezet_Feature,
            ModGuids.MechV3.Sky_Noqual_Feature,
            ModGuids.MechV3.Sky_Abysium_Feature,
            ModGuids.MechV3.Sky_Horacalcum_Feature
        };

        private static readonly string[] V3ImplantGuids =
        {
            ModGuids.MechV3.Imp_Capacitor_Feature,
            ModGuids.MechV3.Imp_MemoryCore_Feature,
            ModGuids.MechV3.Imp_MetamagicCoproc_Feature,
            ModGuids.MechV3.Imp_ServoArm_Feature,
            ModGuids.MechV3.Imp_VisualCortex_Feature,
            ModGuids.MechV3.Imp_SmartBallistics_Feature,
            ModGuids.MechV3.Imp_ReflexSynergy_Feature,
            ModGuids.MechV3.Imp_NaniteHeart_Feature,
            ModGuids.MechV3.Imp_MithralPlating_Feature,
            ModGuids.MechV3.Imp_ForceField_Feature,
            ModGuids.MechV3.Imp_AutoInjector_Feature,
            ModGuids.MechV3.Imp_AdrenalinePump_Feature,
            ModGuids.MechV3.Imp_MindFirewall_Feature,
            ModGuids.MechV3.Imp_PainEditor_Feature,
            ModGuids.MechV3.Imp_ConstructFrame_Feature,
            ModGuids.MechV3.Imp_TacticalEye_Feature,
            ModGuids.MechV3.Imp_PlasmaEmitter_Feature
        };

        // 静态缓存引用
        private static bool _cacheReady;
        private static BlueprintProgression _legendProg;
        private static BlueprintFeature _implantBase;
        private static BlueprintFeature[] _v3Tiers = Array.Empty<BlueprintFeature>();
        private static BlueprintFeature[] _v3Skymetals = Array.Empty<BlueprintFeature>();
        private static BlueprintFeature[] _v3Implants = Array.Empty<BlueprintFeature>();
        private static BlueprintFeature[] _legacyTiers = Array.Empty<BlueprintFeature>();
        private static BlueprintFeature[] _augmentT1 = Array.Empty<BlueprintFeature>();
        private static BlueprintFeature[] _augmentT2 = Array.Empty<BlueprintFeature>();

        private static BlueprintFeature _capCasandalee;
        private static BlueprintFeature _capSkymetalForge;
        private static BlueprintFeature _capSingularityMatrix;
        private static BlueprintFeature _act4Abyss;
        private static BlueprintFeature _act4Starship;
        private static BlueprintFeature _act5Harmony;

        private static BlueprintBuff _osHoracalcumBuff;
        private static BlueprintBuff _osNaniteBerserkBuff;

        /// <summary>
        /// 一次性解析并静态缓存全部机械飞升与协同蓝图引用。
        /// 建议在蓝图初始化完毕后调用一次。
        /// </summary>
        public static void RefreshCachedBlueprints()
        {
            _legendProg = BlueprintHelper.GetBlueprint<BlueprintProgression>(ModGuids.MythicVanilla.LegendProgression);
            _implantBase = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_ImplantSystem_Base);

            _v3Tiers = LoadFeatureArray(V3TierGuids);
            _v3Skymetals = LoadFeatureArray(V3SkymetalGuids);
            _v3Implants = LoadFeatureArray(V3ImplantGuids);
            _legacyTiers = LoadFeatureArray(LegacyTierGuids);
            _augmentT1 = LoadFeatureArray(AugmentT1Guids);
            _augmentT2 = LoadFeatureArray(AugmentT2Guids);

            _capCasandalee = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Cap_Casandalee_Feature);
            _capSkymetalForge = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Cap_SkymetalForge_Feature);
            _capSingularityMatrix = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Cap_SingularityMatrix_Feature);
            _act4Abyss = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act4_AbyssOverclock_Feature);
            _act4Starship = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act4_StarshipCalib_Feature);
            _act5Harmony = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_AstralHarmony_Feature);

            _osHoracalcumBuff = BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.MechV3.Os_HoracalcumAccel_Buff);
            _osNaniteBerserkBuff = BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.MechV3.Os_NaniteBerserk_Buff);

            _cacheReady = true;
        }

        private static void EnsureCache()
        {
            if (!_cacheReady)
                RefreshCachedBlueprints();
        }

        private static BlueprintFeature[] LoadFeatureArray(string[] guids)
        {
            var arr = new BlueprintFeature[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                arr[i] = BlueprintHelper.GetBlueprint<BlueprintFeature>(guids[i]);
            }
            return arr;
        }

        // =====================================================================
        // v3.1 零开销查询 API
        // =====================================================================

        /// <summary>
        /// 角色是否已安装 0 阶底座「义体植入系统」。
        /// </summary>
        public static bool HasImplantBase(UnitEntityData unit)
        {
            if (unit == null)
                return false;
            EnsureCache();
            return _implantBase != null && unit.HasFact(_implantBase);
        }

        /// <summary>
        /// 获取角色当前机械飞升 v3.1 阶层（0–5）。
        /// </summary>
        public static int GetAscensionTier(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            EnsureCache();

            int highest = 0;
            for (int i = _v3Tiers.Length - 1; i >= 0; i--)
            {
                var feat = _v3Tiers[i];
                if (feat != null && unit.HasFact(feat))
                {
                    highest = i + 1;
                    break;
                }
            }
            return highest;
        }

        /// <summary>
        /// 获取角色当前有效机械飞升阶层（0–5），与 GetAscensionTier 一致。
        /// </summary>
        public static int GetEffectiveRank(UnitEntityData unit)
        {
            return GetAscensionTier(unit);
        }

        /// <summary>
        /// 战术神经网当前阶位（0–3）：0 阶为 0，I–II 阶为 1（进阶），III–IV 阶为 2（超限），V 阶为 3（满载）。
        /// </summary>
        public static int GetNeuralLinkTier(UnitEntityData unit)
        {
            int tier = GetAscensionTier(unit);
            if (tier >= 5) return 3;
            if (tier >= 3) return 2;
            if (tier >= 1) return 1;
            return 0;
        }

        /// <summary>
        /// 天陨铁锻体当前阶位（0–3）：I–II 阶为 1（基础），III–IV 阶为 2（超限），V 阶为 3（满载）。
        /// </summary>
        public static int GetSkymetalTier(UnitEntityData unit)
        {
            int tier = GetAscensionTier(unit);
            if (tier >= 5) return 3;
            if (tier >= 3) return 2;
            if (tier >= 1) return 1;
            return 0;
        }

        public static bool HasCasandalee(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _capCasandalee != null && unit.HasFact(_capCasandalee);
        }

        public static bool HasOverclockedSkymetalForge(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _capSkymetalForge != null && unit.HasFact(_capSkymetalForge);
        }

        public static bool HasSingularityMatrix(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _capSingularityMatrix != null && unit.HasFact(_capSingularityMatrix);
        }

        public static bool HasAct4Abyss(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _act4Abyss != null && unit.HasFact(_act4Abyss);
        }

        public static bool HasAct4Starship(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _act4Starship != null && unit.HasFact(_act4Starship);
        }

        public static bool HasAct5Harmony(UnitEntityData unit)
        {
            if (unit == null) return false;
            EnsureCache();
            return _act5Harmony != null && unit.HasFact(_act5Harmony);
        }

        /// <summary>
        /// 判断指定单位是否为主角。
        /// </summary>
        public static bool IsMainCharacter(UnitEntityData unit)
        {
            if (unit == null)
                return false;
            var main = Game.Instance?.Player?.MainCharacter.Value;
            return main != null && ReferenceEquals(main, unit);
        }

        /// <summary>
        /// 最大赛博植入物槽位上限：主角 4 槽，队友 2 槽。
        /// </summary>
        public static int GetMaxImplantSlots(UnitEntityData unit)
        {
            return IsMainCharacter(unit) ? 4 : 2;
        }

        /// <summary>
        /// 当前阶层已解锁的赛博植入物槽位：主角 II/III/IV/V 解锁 1/2/3/4；队友 II/IV 解锁 1/2。
        /// </summary>
        public static int GetUnlockedImplantSlots(UnitEntityData unit)
        {
            int tier = GetAscensionTier(unit);
            if (IsMainCharacter(unit))
            {
                if (tier >= 5) return 4;
                if (tier >= 4) return 3;
                if (tier >= 3) return 2;
                if (tier >= 2) return 1;
                return 0;
            }

            if (tier >= 4) return 2;
            if (tier >= 2) return 1;
            return 0;
        }

        /// <summary>
        /// 统计角色已安装的 v3.1 赛博植入物数量。
        /// </summary>
        public static int GetInstalledImplantCount(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            EnsureCache();

            int count = 0;
            for (int i = 0; i < _v3Implants.Length; i++)
            {
                var feat = _v3Implants[i];
                if (feat != null && unit.HasFact(feat))
                    count++;
            }
            return count;
        }

        /// <summary>
        /// 当前阶层已解锁的天陨铁锻体槽位：I/II/III/IV 阶分别解锁 1/2/3/4。
        /// </summary>
        public static int GetUnlockedSkymetalSlots(UnitEntityData unit)
        {
            int tier = GetAscensionTier(unit);
            if (tier >= 4) return 4;
            if (tier >= 3) return 3;
            if (tier >= 2) return 2;
            if (tier >= 1) return 1;
            return 0;
        }

        /// <summary>
        /// 统计角色已铸入的 v3.1 天陨铁锻体数量。
        /// </summary>
        public static int GetInstalledSkymetalCount(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            EnsureCache();

            int count = 0;
            for (int i = 0; i < _v3Skymetals.Length; i++)
            {
                var feat = _v3Skymetals[i];
                if (feat != null && unit.HasFact(feat))
                    count++;
            }
            return count;
        }

        /// <summary>
        /// 只读统计角色掌握的纽玫瑞亚改造书协同点数（一阶计 1 点，二阶计 2 点，基础满分 12 点）。
        /// </summary>
        public static int GetAugmentSynergyPoints(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            EnsureCache();

            int points = 0;
            for (int i = 0; i < _augmentT1.Length; i++)
            {
                var f2 = _augmentT2[i];
                if (f2 != null && unit.HasFact(f2))
                {
                    points += 2;
                    continue;
                }

                var f1 = _augmentT1[i];
                if (f1 != null && unit.HasFact(f1))
                {
                    points += 1;
                }
            }
            return points;
        }

        /// <summary>
        /// 有效改造协同点数：持有「奇点义体矩阵」时翻倍。
        /// </summary>
        public static int GetEffectiveSynergyPoints(UnitEntityData unit)
        {
            int basePoints = GetAugmentSynergyPoints(unit);
            return HasSingularityMatrix(unit) ? basePoints * 2 : basePoints;
        }

        /// <summary>
        /// 判断角色当前是否处于操作系统爆发态（「时隙加速」或「纳米狂暴超载」激活中）。
        /// </summary>
        public static bool IsOsBurstActive(UnitEntityData unit)
        {
            if (unit?.Buffs == null)
                return false;
            EnsureCache();

            if (_osHoracalcumBuff != null && unit.Buffs.HasFact(_osHoracalcumBuff))
                return true;
            if (_osNaniteBerserkBuff != null && unit.Buffs.HasFact(_osNaniteBerserkBuff))
                return true;
            return false;
        }

        /// <summary>
        /// 返回缓存的旧版 v0.2.0 机械飞升 Tier1..Tier10 特性数组，供老档迁移或清理使用。
        /// </summary>
        public static IReadOnlyList<BlueprintFeature> GetLegacyTierFeatures()
        {
            EnsureCache();
            return _legacyTiers;
        }

        /// <summary>
        /// 检测角色是否仍持有任意旧版 v0.2.0 机械飞升 Tier1..Tier10 特性。
        /// </summary>
        public static bool HasLegacyMechFacts(UnitEntityData unit)
        {
            if (unit == null)
                return false;
            EnsureCache();

            for (int i = 0; i < _legacyTiers.Length; i++)
            {
                var feat = _legacyTiers[i];
                if (feat != null && unit.HasFact(feat))
                    return true;
            }
            return false;
        }

        // =====================================================================
        // 旧版兼容方法（过渡期保留，待旧模块整体切换后一并清理）
        // =====================================================================

        public static int GetEffectiveMechRank(UnitEntityData unit)
        {
            if (unit?.Progression == null)
                return 0;
            EnsureCache();

            int mythic = Math.Max(0, unit.Progression.MythicLevel);
            bool isLegend = _legendProg != null && unit.HasFact(_legendProg);
            if (isLegend)
            {
                int legendRank = Math.Max(mythic, unit.Progression.CharacterLevel / 4);
                return Math.Min(10, Math.Max(legendRank, GetHighestOwnedTier(unit)));
            }

            return Math.Min(10, Math.Max(mythic, GetHighestOwnedTier(unit)));
        }

        public static int GetHighestOwnedTier(UnitEntityData unit)
        {
            if (unit == null)
                return 0;
            EnsureCache();

            int highest = 0;
            for (int i = _legacyTiers.Length - 1; i >= 0; i--)
            {
                var feat = _legacyTiers[i];
                if (feat != null && unit.HasFact(feat))
                {
                    highest = i + 1;
                    break;
                }
            }
            return highest;
        }

        public static int GetSkymetalMaxSlots(UnitEntityData unit)
        {
            int tier = GetAscensionTier(unit);
            if (tier > 0)
                return GetUnlockedSkymetalSlots(unit);

            int rank = GetEffectiveMechRank(unit);
            if (rank >= 10) return 3;
            if (rank >= 6) return 2;
            if (rank >= 2) return 1;
            return 0;
        }

        public static bool IsNaniteOverclockActive(UnitEntityData unit)
        {
            if (unit?.Buffs == null)
                return false;
            EnsureCache();

            if (_osNaniteBerserkBuff != null && unit.Buffs.HasFact(_osNaniteBerserkBuff))
                return true;
            if (MechAscensionModule.NaniteOverclockBuff != null && unit.Buffs.HasFact(MechAscensionModule.NaniteOverclockBuff))
                return true;
            return false;
        }
    }
}
