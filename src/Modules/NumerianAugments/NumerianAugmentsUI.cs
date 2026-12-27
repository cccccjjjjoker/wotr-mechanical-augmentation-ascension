using Kingmaker;
using Kingmaker.Blueprints.Items;
using UnityEngine;

namespace DCE.Modules.NumerianAugments
{
    public static class NumerianAugmentsUI
    {
        private static bool _showLocationGuide;
        private static bool _showRecoveryTools;
        private static string _statusMessage = string.Empty;

        public static void Draw()
        {
            if (NumerianAugmentsModule.Entries.Count == 0)
            {
                GUILayout.Label("（纽玫瑞亚科技改造模块尚未初始化或已在设置中禁用）");
                return;
            }

            _showLocationGuide = GUILayout.Toggle(_showLocationGuide, " 展开：12 本改造书宝箱投放位置速查");
            if (_showLocationGuide)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("【T1 基础改造手册（6 本，分散于第 1~3 章剧情宝箱）】");
                foreach (var entry in NumerianAugmentsModule.Entries)
                {
                    GUILayout.Label($"  • {entry.Def.BookT1NameZh}：{entry.Def.T1LootLocationZh}");
                }
                GUILayout.Space(4);
                GUILayout.Label("【T2 超频卷籍（6 本，数值翻倍，需先学对应 T1）】");
                GUILayout.Label("  • 全部 6 本统一投放于：第 3 章 · 黑水（Blackwater）击败百面后解锁的最终工坊宝箱（与《纽玫瑞亚巨剑》同箱）");
                GUILayout.EndVertical();
            }

            GUILayout.Space(4);
            _showRecoveryTools = GUILayout.Toggle(_showRecoveryTools, " 展开：旧存档补发 / 测试获取书本");
            if (_showRecoveryTools)
            {
                GUILayout.BeginVertical("box");
                bool inGame = Game.Instance?.Player?.Inventory != null;
                if (!inGame)
                {
                    GUILayout.Label("请先进入游戏并加载存档后再使用补发按钮。");
                }
                else
                {
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("一键补发全部 6 本 T1 手册", GUILayout.Width(220)))
                    {
                        foreach (var entry in NumerianAugmentsModule.Entries)
                        {
                            GiveItem(entry.BookT1);
                        }
                        _statusMessage = "已向背包补发全部 6 本 T1 基础改造手册。";
                    }
                    if (GUILayout.Button("一键补发全部 6 本 T2 卷籍", GUILayout.Width(220)))
                    {
                        foreach (var entry in NumerianAugmentsModule.Entries)
                        {
                            GiveItem(entry.BookT2);
                        }
                        _statusMessage = "已向背包补发全部 6 本 T2 超频卷籍。";
                    }
                    GUILayout.EndHorizontal();

                    GUILayout.Space(4);
                    foreach (var entry in NumerianAugmentsModule.Entries)
                    {
                        GUILayout.BeginHorizontal();
                        GUILayout.Label($"{entry.Def.NameZh}", GUILayout.Width(130));
                        if (GUILayout.Button("发 T1 手册", GUILayout.Width(100)))
                        {
                            GiveItem(entry.BookT1);
                            _statusMessage = $"已发放：{entry.Def.BookT1NameZh}";
                        }
                        if (GUILayout.Button("发 T2 卷籍", GUILayout.Width(100)))
                        {
                            GiveItem(entry.BookT2);
                            _statusMessage = $"已发放：{entry.Def.BookT2NameZh}";
                        }
                        GUILayout.EndHorizontal();
                    }

                    if (!string.IsNullOrEmpty(_statusMessage))
                    {
                        GUILayout.Space(4);
                        GUILayout.Label($"状态：{_statusMessage}");
                    }
                }
                GUILayout.EndVertical();
            }
        }

        private static void GiveItem(BlueprintItem item)
        {
            if (item == null || Game.Instance?.Player?.Inventory == null)
                return;

            Game.Instance.Player.Inventory.Add(item, 1);
        }
    }
}
