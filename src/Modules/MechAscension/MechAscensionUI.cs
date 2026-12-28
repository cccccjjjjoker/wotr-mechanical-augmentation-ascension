using Kingmaker;
using Kingmaker.EntitySystem.Entities;
using UnityEngine;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升 UMM（Ctrl+F10）设置面板与原生服务窗口唤起入口。
    /// 旧版裸 IMGUI 悬浮窗已彻底移除，统一委托游戏原生顶栏「义体改造」UGUI 页签处理。
    /// </summary>
    public static class MechAscensionUI
    {
        private static string _statusMessage = string.Empty;

        public static void OpenTerminal(UnitEntityData initialUnit = null, int initialTab = -1)
        {
            if (!Main.Settings.EnableMechAscension)
                return;

            MechServiceWindowPatches.OpenServiceWindow(initialUnit, initialTab);
        }

        public static void CloseTerminal()
        {
            MechServiceWindowPatches.CloseServiceWindow();
        }

        public static void ToggleTerminal(UnitEntityData initialUnit = null)
        {
            if (!Main.Settings.EnableMechAscension)
                return;

            if (MechServiceWindowPatches.IsWindowOpen)
                MechServiceWindowPatches.CloseServiceWindow();
            else
                MechServiceWindowPatches.OpenServiceWindow(initialUnit);
        }

        public static void Draw()
        {
            GUILayout.Label("【机械飞升副神话道途（原生顶栏「义体改造」页签 · 神话双纵轴）】");

            Main.Settings.EnableMechAscension = GUILayout.Toggle(
                Main.Settings.EnableMechAscension,
                " 启用机械飞升副神话道途（修改后需重启游戏生效）");

            if (!Main.Settings.EnableMechAscension)
                return;

            bool prevServiceTab = Main.Settings.EnableMechServiceTab;
            Main.Settings.EnableMechServiceTab = GUILayout.Toggle(
                prevServiceTab,
                " 显示「义体改造」页签（安装 Service Bar 0.2.0 后自动移到第二行，重新打开菜单生效）");
            if (prevServiceTab && !Main.Settings.EnableMechServiceTab && MechServiceWindowPatches.IsWindowOpen)
            {
                CloseTerminal();
            }

            Main.Settings.EnableMechLootInjection = GUILayout.Toggle(
                Main.Settings.EnableMechLootInjection,
                " 在冒险旅途中投放植入日志、植入网核心、核心固件与高阶遗物（修改后需重启生效）");

            Main.Settings.EnableMechRightAxisDisplay = GUILayout.Toggle(
                Main.Settings.EnableMechRightAxisDisplay,
                " 在神话道途页最右侧独立纵轴动态展示机械飞升进度与赛博植入物");

            if (Main.Settings.EnableMechRightAxisDisplay)
            {
                Main.Settings.EnableMechSubAxisDisplay = GUILayout.Toggle(
                    Main.Settings.EnableMechSubAxisDisplay,
                    " 在神话道途页主纵轴左侧按需展开天陨铁锻体与第 4 枚植入物副纵轴");
            }

            Main.Settings.EnableMechAutoSync = GUILayout.Toggle(
                Main.Settings.EnableMechAutoSync,
                " 老档兼容：切图时自动静默清理旧版残留并为老档补发启程道具");

            if (WeaponGroupService.HasExternalWeaponFocusPlus)
            {
                GUILayout.Label(" 武器分组：已检测到 WeaponFocusPlus，自动复用其分组定义并让权（零叠层冲突）");
            }
            else
            {
                Main.Settings.EnableBuiltInWeaponGroups = GUILayout.Toggle(
                    Main.Settings.EnableBuiltInWeaponGroups,
                    " 武器分组兜底（未装 WeaponFocusPlus 时生效）：所有武器相关专长按武器分组生效");
            }

            Main.Settings.AllowFreeSurgeryCheat = GUILayout.Toggle(
                Main.Settings.AllowFreeSurgeryCheat,
                " 测试/便利开关：在「义体改造」页签中额外显示免检定直装通道");

            var main = Game.Instance?.Player?.MainCharacter.Value;
            if (main == null)
            {
                GUILayout.Label("（进入存档后可通过顶部服务栏「义体改造」页签或背包中的便携式植入网核心开启界面。）");
                return;
            }

            GUILayout.BeginVertical("box");
            int tier = MechRankHelper.GetAscensionTier(main);
            bool hasBase = MechRankHelper.HasImplantBase(main);
            int pending = MechSurgeryService.GetPendingChoiceCount(main);
            int syn = MechRankHelper.GetEffectiveSynergyPoints(main);

            GUILayout.Label(
                $"主角：{main.CharacterName}　底座：{(hasBase ? "已安装" : "未安装")}　阶层：{MechSurgeryService.ToRoman(tier)} / V　" +
                $"植入物：{MechRankHelper.GetInstalledImplantCount(main)}/{MechRankHelper.GetUnlockedImplantSlots(main)}　" +
                $"天陨铁：{MechRankHelper.GetInstalledSkymetalCount(main)}/{MechRankHelper.GetUnlockedSkymetalSlots(main)}　协同：{syn}" +
                (pending > 0 ? $"　（有 {pending} 项自选子项待确认）" : string.Empty));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("打开原生「义体改造」页签", GUILayout.Width(200)))
            {
                OpenTerminal(main);
            }
            if (GUILayout.Button("老档补发日志与核心", GUILayout.Width(155)))
            {
                int added = MechSurgeryService.GrantCoreAndLogbookToParty();
                _statusMessage = added > 0 ? $"已为团队补发 {added} 件启程道具。" : "团队背包中已持有植入日志与植入网核心。";
            }
            if (GUILayout.Button("按进度补发核心固件", GUILayout.Width(155)))
            {
                int added = MechSurgeryService.GrantFirmwareByProgress();
                _statusMessage = added > 0 ? $"已按当前冒险进度补发 {added} 件凭证。" : "当前进度对应的核心固件与遗物已齐全。";
            }
            if (GUILayout.Button("同步全队神经网与成长", GUILayout.Width(165)))
            {
                MechSurgeryService.SyncPartyImplantProgression();
                Components.NeuralLinkV3SyncHelper.SyncParty();
                _statusMessage = "已刷新全队植入物成长与战术神经网状态。";
            }
            GUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                GUILayout.Label($"提示：{_statusMessage}");
            }
            GUILayout.EndVertical();
        }
    }
}
