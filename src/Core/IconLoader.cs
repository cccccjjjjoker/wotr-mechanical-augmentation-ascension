using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DCE.Core
{
    /// <summary>
    /// 静态缓存的 64×64 PNG → Sprite 加载器。
    /// 运行期零重复磁盘 IO：成功加载的 Sprite 写入静态字典；缺失或异常的键记录于静态集合并安全回退至原版蓝图图标。
    /// </summary>
    public static class IconLoader
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> MissingOrFailed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static Sprite Load(string iconName, string fallbackVanillaGuid = null)
        {
            if (string.IsNullOrEmpty(iconName))
                return LoadFallback(fallbackVanillaGuid);

            if (Cache.TryGetValue(iconName, out var cached) && cached != null && cached.texture != null)
                return cached;

            if (MissingOrFailed.Contains(iconName))
                return LoadFallback(fallbackVanillaGuid);

            try
            {
                string basePath = Main.ModEntry?.Path;
                if (string.IsNullOrEmpty(basePath))
                {
                    MissingOrFailed.Add(iconName);
                    return LoadFallback(fallbackVanillaGuid);
                }

                string filePath = Path.Combine(basePath, "Assets", "Icons", iconName + ".png");
                if (!File.Exists(filePath))
                {
                    MissingOrFailed.Add(iconName);
                    Main.Warning($"[IconLoader] 未找到图标文件：{filePath}，将回退至原版图标。");
                    return LoadFallback(fallbackVanillaGuid);
                }

                byte[] bytes = File.ReadAllBytes(filePath);
                if (bytes == null || bytes.Length == 0)
                {
                    MissingOrFailed.Add(iconName);
                    Main.Warning($"[IconLoader] 图标文件为空：{filePath}，将回退至原版图标。");
                    return LoadFallback(fallbackVanillaGuid);
                }

                var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                if (!ImageConversion.LoadImage(tex, bytes, markNonReadable: true))
                {
                    UnityEngine.Object.Destroy(tex);
                    MissingOrFailed.Add(iconName);
                    Main.Warning($"[IconLoader] 图标解码失败：{filePath}，将回退至原版图标。");
                    return LoadFallback(fallbackVanillaGuid);
                }

                tex.name = "DCE_Icon_" + iconName;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

                var sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                sprite.name = "DCE_Sprite_" + iconName;
                sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;

                Cache[iconName] = sprite;
                return sprite;
            }
            catch (Exception ex)
            {
                MissingOrFailed.Add(iconName);
                Main.Warning($"[IconLoader] 加载图标 {iconName} 发生异常：{ex.Message}，将回退至原版图标。");
                return LoadFallback(fallbackVanillaGuid);
            }
        }

        /// <summary>
        /// 清空缓存（仅在显式热重载图标时调用）。
        /// </summary>
        public static void ClearCache()
        {
            Cache.Clear();
            MissingOrFailed.Clear();
        }

        private static Sprite LoadFallback(string fallbackVanillaGuid)
        {
            if (string.IsNullOrEmpty(fallbackVanillaGuid))
                return null;
            return BlueprintHelper.GetIconFromBlueprint(fallbackVanillaGuid);
        }

        /// <summary>
        /// 全部 48 枚固定图标文件名常量（不含 .png 后缀），与 Assets/Icons/ 目录严格对齐。
        /// </summary>
        public static class IconNames
        {
            // 1. 底座与道具（11 枚，含 5 枚独立阶位核心固件）
            public const string ImplantSystem = "implant_system";
            public const string ImplantLogbook = "implant_logbook";
            public const string ImplantCore = "implant_core";
            public const string FirmwareChip = "firmware_chip";
            public const string FirmwareChip1 = "firmware_chip_1";
            public const string FirmwareChip2 = "firmware_chip_2";
            public const string FirmwareChip3 = "firmware_chip_3";
            public const string FirmwareChip4 = "firmware_chip_4";
            public const string FirmwareChip5 = "firmware_chip_5";
            public const string AbyssFurnaceModule = "abyss_furnace_module";
            public const string AstralStabilizer = "astral_stabilizer";

            // 2. 战术神经网三协议（3 枚）
            public const string NeuralOffense = "neural_offense";
            public const string NeuralDefense = "neural_defense";
            public const string NeuralCompute = "neural_compute";

            // 3. 核心操作系统（3 枚）
            public const string OsHoracalcumAccel = "os_horacalcum_accel";
            public const string OsStarshipCyberdeck = "os_starship_cyberdeck";
            public const string OsNaniteBerserk = "os_nanite_berserk";

            // 4. 八大天陨铁锻体（8 枚）
            public const string SkymetalAdamantine = "skymetal_adamantine";
            public const string SkymetalInubrix = "skymetal_inubrix";
            public const string SkymetalSiccatiteHot = "skymetal_siccatite_hot";
            public const string SkymetalSiccatiteCold = "skymetal_siccatite_cold";
            public const string SkymetalDjezet = "skymetal_djezet";
            public const string SkymetalNoqual = "skymetal_noqual";
            public const string SkymetalAbysium = "skymetal_abysium";
            public const string SkymetalHoracalcum = "skymetal_horacalcum";

            // 5. 十七项赛博植入物（17 枚）
            public const string ImpCapacitor = "imp_capacitor";
            public const string ImpMemoryCore = "imp_memory_core";
            public const string ImpMetamagicCoproc = "imp_metamagic_coproc";
            public const string ImpServoArm = "imp_servo_arm";
            public const string ImpVisualCortex = "imp_visual_cortex";
            public const string ImpSmartBallistics = "imp_smart_ballistics";
            public const string ImpReflexSynergy = "imp_reflex_synergy";
            public const string ImpNaniteHeart = "imp_nanite_heart";
            public const string ImpMithralPlating = "imp_mithral_plating";
            public const string ImpForceField = "imp_force_field";
            public const string ImpAutoInjector = "imp_auto_injector";
            public const string ImpAdrenalinePump = "imp_adrenaline_pump";
            public const string ImpMindFirewall = "imp_mind_firewall";
            public const string ImpPainEditor = "imp_pain_editor";
            public const string ImpConstructFrame = "imp_construct_frame";
            public const string ImpTacticalEye = "imp_tactical_eye";
            public const string ImpPlasmaEmitter = "imp_plasma_emitter";

            // 6. 终极核心与第 4/5 章分支合流（6 枚）
            public const string CapCasandalee = "cap_casandalee";
            public const string CapSkymetalForge = "cap_skymetal_forge";
            public const string CapSingularityMatrix = "cap_singularity_matrix";
            public const string Act4AbyssOverclock = "act4_abyss_overclock";
            public const string Act4StarshipCalib = "act4_starship_calib";
            public const string Act5AstralHarmony = "act5_astral_harmony";
        }
    }
}
