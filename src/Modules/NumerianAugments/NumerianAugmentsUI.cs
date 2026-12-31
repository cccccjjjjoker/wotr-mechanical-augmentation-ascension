using Kingmaker;
using UnityEngine;
using Entry = DCE.Modules.NumerianAugments.NumerianAugmentsModule.AugmentRuntimeEntry;

namespace DCE.Modules.NumerianAugments
{
    public static class NumerianAugmentsUI
    {
        private static bool _showLocationGuide;
        private static bool _showRecoveryTools;
        private static string _statusMessage = string.Empty;

        public static void Draw()
        {
            var entries = NumerianAugmentsModule.Entries;
            if (entries.Count == 0)
            {
                GUILayout.Label("（纽玫瑞亚科技改造模块尚未初始化或已在设置中禁用）");
                return;
            }

            _showLocationGuide = GUILayout.Toggle(_showLocationGuide, " 展开：改造书获取位置（12 种，每种 3 本）");
            if (_showLocationGuide)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("【T1 基础手册】每项 1 本见下列宝箱，另有 2 本由敌人掉落。");
                foreach (var entry in entries)
                {
                    GUILayout.Label($"  • {entry.Def.BookT1NameZh}：{entry.Def.T1LootLocationZh}");
                    ShowDrops(entry, 1);
                }
                GUILayout.Space(4);
                GUILayout.Label("【T2 超频卷籍】需先研读对应手册。第 3 章黑水核心工坊宝箱每项 1 本，另有 2 本由敌人掉落。");
                foreach (var entry in entries)
                {
                    GUILayout.Label($"  • {entry.Def.BookT2NameZh}");
                    ShowDrops(entry, 2);
                }
                GUILayout.EndVertical();
            }

            GUILayout.Space(4);
            _showRecoveryTools = GUILayout.Toggle(_showRecoveryTools, " 展开：旧存档补领改造书");
            if (!_showRecoveryTools) return;

            GUILayout.BeginVertical("box");
            if (Game.Instance?.Player?.Inventory == null)
                GUILayout.Label("请先加载存档。");
            else
            {
                GUILayout.Label("每种补至 3 本，计入背包、共享仓库及已研读角色。超频角色同时计入 T1 和 T2。");
                GUILayout.Label("补领会用尽该种书本的剩余份额，包括尚未取得的宝箱和敌人掉落。请仅在错过时使用。");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("补齐全部 T1 手册", GUILayout.Width(220))) Recover(1);
                if (GUILayout.Button("补齐全部 T2 卷籍", GUILayout.Width(220))) Recover(2);
                GUILayout.EndHorizontal();
                foreach (var entry in entries)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(entry.Def.NameZh, GUILayout.Width(130));
                    if (GUILayout.Button("补齐 T1", GUILayout.Width(100))) Recover(1, entry);
                    if (GUILayout.Button("补齐 T2", GUILayout.Width(100))) Recover(2, entry);
                    GUILayout.EndHorizontal();
                }
                if (!string.IsNullOrEmpty(_statusMessage)) GUILayout.Label(_statusMessage);
            }
            GUILayout.EndVertical();
        }

        private static void ShowDrops(Entry entry, int tier)
        {
            string locations = "";
            foreach (var drop in BookRewards.Drops)
                if (drop.Id == entry.Def.Id && drop.Tier == tier)
                    locations += $"    第 {drop.Act} 章 · {drop.Name}";
            GUILayout.Label(locations);
        }

        private static void Recover(int tier, Entry selected = null)
        {
            int added = 0;
            foreach (var entry in NumerianAugmentsModule.Entries)
                if (selected == null || entry == selected)
                    added += BookRewards.Recover(entry, tier);
            _statusMessage = $"{selected?.Def.NameZh ?? "全部改造"} T{tier}："
                + (added > 0 ? $"已补领 {added} 本。" : "无可补领份额。");
        }
    }
}
