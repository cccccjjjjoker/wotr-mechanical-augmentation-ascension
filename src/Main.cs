using System;
using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Localization;
using UnityEngine;
using UnityModManagerNet;
using DCE.Core;
using DCE.Modules.MechAscension;
using DCE.Modules.NumerianAugments;

namespace DCE
{
    public static class Main
    {
        public static UnityModManager.ModEntry ModEntry { get; private set; }
        public static Settings Settings { get; private set; }
        public static bool Enabled { get; private set; } = true;
        public static bool HasDarkCodex { get; private set; }
        public static bool HasTabletopTweaksCore { get; private set; }

        private static Harmony _harmony;
        private static bool _blueprintsInitialized;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            ModEntry = modEntry;
            Settings = UnityModManager.ModSettings.Load<Settings>(modEntry) ?? new Settings();

            HasDarkCodex = UnityModManager.FindMod("DarkCodex")?.Active == true;
            HasTabletopTweaksCore = UnityModManager.FindMod("TabletopTweaks-Core")?.Active == true;

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            try
            {
                _harmony = new Harmony(modEntry.Info.Id);
                _harmony.CreateClassProcessor(typeof(BlueprintsCache_Init_Patch)).Patch();
                Log($"DCE v{modEntry.Info.Version} loaded. DarkCodex={HasDarkCodex}, TTT-Core={HasTabletopTweaksCore}");
            }
            catch (Exception ex)
            {
                _harmony?.UnpatchAll(modEntry.Info.Id);
                Error($"Failed to initialize the blueprint hook: {ex}");
                return false;
            }

            PatchOptional(typeof(AugmentationTraits));
            PatchOptional(typeof(BookRewards.ClaimedLoot));
            PatchOptional(typeof(LocalizationManager_OnLocaleChanged_Patch));
            MechServiceWindowPatches.EnsurePatched();
            PatchOptional(typeof(MechAscensionProgressionUIPatch));
            return true;
        }

        private static void PatchOptional(Type patchType)
        {
            // 独立 owner 只回滚当前可选补丁，保留核心蓝图入口。
            var optional = new Harmony(ModEntry.Info.Id + "." + patchType.Name);
            try
            {
                optional.CreateClassProcessor(patchType).Patch();
            }
            catch (Exception ex)
            {
                Warning($"Optional patch {patchType.Name} failed: {ex}");
                TryStage("optional patch cleanup", () => optional.UnpatchAll(optional.Id));
            }
        }

        internal static bool TryStage(string stage, Action action)
        {
            try { action(); return true; }
            catch (Exception ex)
            {
                Error($"{stage} failed: {ex}");
                return false;
            }
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            return true;
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.Save(modEntry);
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.BeginVertical();
            GUILayout.Label($"Mechanical Augmentation Ascension v{modEntry.Info.Version}（机械改造飞升）");
            GUILayout.Label($"检测到已激活组件：DarkCodex = {(HasDarkCodex ? "是" : "否")} | TabletopTweaks-Core = {(HasTabletopTweaksCore ? "是" : "否")}");
            GUILayout.Space(6);

            Settings.EnableNumerianAugments = GUILayout.Toggle(
                Settings.EnableNumerianAugments,
                " 启用纽玫瑞亚科技改造模块（6 项永久被动 + 12 种改造手册/典籍，修改后需重启游戏生效）");

            Settings.InjectBooksIntoChests = GUILayout.Toggle(
                Settings.InjectBooksIntoChests,
                " 投放改造书（宝箱 12 本，精英与挑战怪 24 本）（修改后需重启游戏生效）");

            GUILayout.Space(8);
            if (Settings.EnableNumerianAugments) NumerianAugmentsUI.Draw();
            GUILayout.Space(10);
            MechAscensionUI.Draw();
            GUILayout.EndVertical();
        }

        internal static void OnBlueprintsCacheInit()
        {
            if (_blueprintsInitialized)
                return;

            _blueprintsInitialized = true;
            // 无论模块是否启用，都要能反序列化旧档中的道具、能力和特性。
            bool ok = TryStage("Legacy blueprints", MechAscensionModule.RegisterLegacyStubBlueprints);
            ok &= TryStage("Localization", LocalizationHelper.RegisterAllStrings);
            ok &= TryStage("Numerian augments", NumerianAugmentsModule.Configure);
            bool ready = TryStage("Mechanical ascension", MechAscensionModule.Configure);
            ok &= ready;
            ok &= TryStage("Augmentation traits", AugmentationTraits.Initialize);
            // 延迟到所有 Mod 完成 Load() 后的 BlueprintsCache.Init 阶段再检测 WeaponFocusPlus，避免字母序误判
            TryStage("Weapon group compatibility", WeaponGroupService.Initialize);
            if (ready && Settings.EnableMechAscension)
                ok &= TryStage("Mechanical ascension events", MechAscensionSync.Register);
            ok &= TryStage("Active language", LocalizationHelper.ApplyToCurrentPack);
            if (ok) Log("DCE blueprints initialized successfully.");
            else Error("DCE initialization incomplete. Review the failed stages before saving.");
        }

        public static void Log(string msg)
        {
            ModEntry?.Logger.Log(msg);
        }

        public static void Warning(string msg)
        {
            ModEntry?.Logger.Warning(msg);
        }

        public static void Error(string msg)
        {
            ModEntry?.Logger.Error(msg);
        }
    }

    [HarmonyPatch(typeof(BlueprintsCache), nameof(BlueprintsCache.Init))]
    internal static class BlueprintsCache_Init_Patch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)]
        private static void Postfix()
        {
            Main.OnBlueprintsCacheInit();
        }
    }

    [HarmonyPatch(typeof(LocalizationManager), "OnLocaleChanged")]
    internal static class LocalizationManager_OnLocaleChanged_Patch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            LocalizationHelper.ApplyToCurrentPack();
        }
    }
}
