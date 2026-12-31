using System;
using System.Collections.Generic;
using HarmonyLib;
using Kingmaker;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Items;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Items;
using Kingmaker.PubSubSystem;
using Kingmaker.UnitLogic;
using Kingmaker.View.MapObjects;
using Entry = DCE.Modules.NumerianAugments.NumerianAugmentsModule.AugmentRuntimeEntry;

namespace DCE.Modules.NumerianAugments
{
    internal sealed class BookRewards : IUnitHandler, IItemsCollectionHandler
    {
        internal const int Limit = 3;
        private const string Prefix = "DCE.Numerian.";
        internal sealed class Drop
        {
            internal readonly int Act, Tier;
            internal readonly string Name, Id;
            internal readonly BlueprintGuid Unit;
            internal BlueprintItem Book;

            internal Drop(int act, string name, string guid, string id, int tier)
            {
                Act = act;
                Name = name;
                Unit = BlueprintGuid.Parse(guid);
                Id = id;
                Tier = tier;
            }
        }

        internal static readonly Drop[] Drops =
        {
            new Drop(1, "邪教徒死灵师", "d6301782519486e4aacdca6fa3140452", "UpgradedNeural", 1),
            new Drop(1, "法雄", "973973a64d64bc645941f134ab39e478", "EyeImplant", 1),
            new Drop(1, "欧席鲁伯", "79cf46ea255f8294a9a599b10ff86ffd", "StainlessSkin", 1),
            new Drop(1, "杰斯琳", "ddada83b9a60a8e4fbc3bb73ac36f66e", "ForceShield", 1),
            new Drop(2, "努金尼斯", "54d59e06943b6ee46b7586644813c7d9", "AugmentedHeart", 1),
            new Drop(2, "灾劫巨口", "7a5501ce11c3a2f4d8a99e2c71476eee", "FiberMuscles", 1),
            new Drop(2, "乔兰·卫恒", "2d1db3b8106aa974ca0cc998a1e39172", "StainlessSkin", 1),
            new Drop(2, "幽妥利亚斯", "2c91c5f6c86b7e949b102aa0cdc01298", "UpgradedNeural", 1),
            new Drop(3, "莫维格", "9b6e3c07712b06346b50a65e6ece7532", "FiberMuscles", 1),
            new Drop(3, "衰悲野鬼", "91e65b4320ecd7a4eb4d06e63bfb846a", "EyeImplant", 1),
            new Drop(3, "卡菈酋长", "4b7ba40dd891acf4bbb0582d65b6f506", "AugmentedHeart", 1),
            new Drop(3, "增强火蜥蜴监督者", "1d41c13cb3ac51648b689d3a86d35b92", "ForceShield", 1),
            new Drop(3, "巴弗灭高阶祭司", "9b5c7222d72560544b7c18ff9f6c2595", "ForceShield", 2),
            new Drop(3, "德斯卡瑞高阶女祭司", "958f59750bcbd314a860dcaf6ad37829", "FiberMuscles", 2),
            new Drop(3, "诺缇库拉女祭司歌蕊丝乐", "2d6fe3abc0ed7364ba48e604ae2471bd", "UpgradedNeural", 2),
            new Drop(3, "取乐的黑暗", "a1b06220efb4f0545a870ce52fadd678", "EyeImplant", 2),
            new Drop(4, "米勒兹梅拉", "85c7a3fd80f93db43a3e588ba5f5f9bc", "AugmentedHeart", 2),
            new Drop(4, "残暴歼灭魔机", "8b9a89943f3c1d144b8ce038587d8d79", "StainlessSkin", 2),
            new Drop(4, "阿勒什尼拉傲慢望族", "6c06f8b57f2c4924e9d4323acc007d9e", "EyeImplant", 2),
            new Drop(4, "拉特沃克", "6e7e12e60bfe9d4419aa908c945933d0", "ForceShield", 2),
            new Drop(5, "安尼莫拉", "de4180f17c9f0a64687707cd6af1865a", "UpgradedNeural", 2),
            new Drop(5, "剔骨人", "df09eefd7ede4f11a6426ea20e12e496", "AugmentedHeart", 2),
            new Drop(5, "刀匠", "96b1f7d9dc8e2a9408c45c835632d178", "FiberMuscles", 2),
            new Drop(5, "厄德帕希", "72bc5adfe506b6f4ba419963b036a553", "StainlessSkin", 2),
        };

        private static readonly Dictionary<BlueprintGuid, Drop> ByUnit = new Dictionary<BlueprintGuid, Drop>();
        private static readonly Dictionary<BlueprintItem, Entry> Books = new Dictionary<BlueprintItem, Entry>();

        internal static void Register(bool inject)
        {
            foreach (var entry in NumerianAugmentsModule.Entries)
            {
                Books.Add(entry.BookT1, entry);
                Books.Add(entry.BookT2, entry);
                if (!inject) continue;
                foreach (var drop in Drops)
                {
                    if (drop.Id != entry.Def.Id) continue;
                    drop.Book = drop.Tier == 1 ? entry.BookT1 : entry.BookT2;
                    ByUnit.Add(drop.Unit, drop);
                }
            }
            EventBus.Subscribe(new BookRewards());
            Main.Log($"Numerian elite drops registered: {ByUnit.Count}.");
        }

        public void HandleUnitSpawned(UnitEntityData unit) { }
        public void HandleUnitDestroyed(UnitEntityData unit) { }

        // 每个蓝图在当前战役只结算一次，记录物品 ID 以识别转移到地面的战利品。
        public void HandleUnitDeath(UnitEntityData unit)
        {
            if (!Main.Enabled || unit?.Blueprint == null || !ByUnit.TryGetValue(unit.Blueprint.AssetGuid, out var drop)
                || unit.IsPlayerFaction || unit.IsSummoned() || unit.Inventory == null) return;
            var player = Game.Instance?.Player;
            if (player?.SettingsList == null || unit.Inventory == player.Inventory) return;
            string key = Prefix + "Drop." + drop.Unit;
            if (player.SettingsList.ContainsKey(key) || Claimed(player, drop.Book)) return;
            if (unit.Inventory.Count(drop.Book) > 0) return;
            var destination = unit.State.HasCondition(UnitCondition.Unlootable) ? player.Inventory : unit.Inventory;
            var item = destination.Add(drop.Book);
            if (item != null) player.SettingsList[key] = item.UniqueId;
        }

        private static bool Claimed(Player player, BlueprintItem book) =>
            player.SettingsList.ContainsKey(Prefix + "Claim." + book.AssetGuid);

        private static int Seen(Player player, BlueprintItem book) =>
            player.SettingsList.TryGetValue(Prefix + "Count." + book.AssetGuid, out var value)
                ? Convert.ToInt32(value) : 0;

        private static int Accounted(Player player, BlueprintItem book, Entry entry)
        {
            int count = player.Inventory.Count(book) + (player.SharedStash?.Count(book) ?? 0)
                + (player.SecondSharedStash?.Count(book) ?? 0) + (player.ThirdSharedStash?.Count(book) ?? 0);
            foreach (var unit in player.AllCharacters)
            {
                if (unit == null) continue;
                // 超频会移除 T1，但仍消耗过一本基础书。
                if (unit.HasFact(entry.FeatureT2) || (book == entry.BookT1 && unit.HasFact(entry.FeatureT1)))
                    count++;
            }
            return count;
        }

        // 存档只使用原生 SettingsList 中的标量，不序列化任何 DCE 类型。
        public void HandleItemsAdded(ItemsCollection collection, ItemEntity item, int count)
        {
            if (item?.Blueprint == null || !Books.TryGetValue(item.Blueprint, out var entry)) return;
            var player = Game.Instance?.Player;
            if (player?.SettingsList == null || collection != player.Inventory) return;
            player.SettingsList[Prefix + "Owned." + item.UniqueId] = true;
            player.SettingsList[Prefix + "Count." + item.Blueprint.AssetGuid] =
                Math.Max(Seen(player, item.Blueprint), Accounted(player, item.Blueprint, entry));
        }

        public void HandleItemsRemoved(ItemsCollection collection, ItemEntity item, int count) { }

        internal static int Missing(int seen, int accounted) => Math.Max(0, Limit - Math.Max(seen, accounted));

        internal static int Recover(Entry entry, int tier)
        {
            var player = Game.Instance?.Player;
            var book = tier == 1 ? entry.BookT1 : entry.BookT2;
            if (player?.Inventory == null || player.SettingsList == null || Claimed(player, book)) return 0;
            int missing = Missing(Seen(player, book), Accounted(player, book, entry));
            if (missing > 0)
            {
                player.Inventory.Add(book, missing);
                player.SettingsList[Prefix + "Claim." + book.AssetGuid] = true;
            }
            return missing;
        }

        // 补领后，已生成但尚未取走的原始宝箱或尸体份额也不能再取。玩家放回的书仍可取回。
        [HarmonyPatch(typeof(ItemEntity), nameof(ItemEntity.IsLootable), MethodType.Getter)]
        internal static class ClaimedLoot
        {
            private static void Postfix(ItemEntity __instance, ref bool __result)
            {
                if (!__result || __instance.Blueprint == null || !Books.ContainsKey(__instance.Blueprint)) return;
                var player = Game.Instance?.Player;
                if (player?.SettingsList == null || !Claimed(player, __instance.Blueprint)
                    || player.SettingsList.ContainsKey(Prefix + "Owned." + __instance.UniqueId)) return;
                foreach (var drop in Drops)
                    if (drop.Book == __instance.Blueprint && player.SettingsList.TryGetValue(Prefix + "Drop." + drop.Unit, out var id)
                        && Equals(id, __instance.UniqueId)) { __result = false; return; }
                if (!(__instance.Collection?.OwnerRef.Entity is MapObjectEntityData obj)) return;
                var settings = obj.Get<InteractionLootPart>()?.Settings;
                if (settings == null) return;
                // LootTables 是值类型代理，底层数组为空时 Length 为 0。直接索引可跳过空引用。
                var tables = settings.LootTables;
                for (int i = 0; i < tables.Length; i++)
                {
                    var entries = tables[i]?.Items;
                    if (entries == null) continue;
                    foreach (var entry in entries)
                        if (entry?.Item == __instance.Blueprint) { __result = false; return; }
                }
            }
        }
    }
}
