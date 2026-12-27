using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Enums;
using Newtonsoft.Json;
using UnityModManagerNet;

namespace DCE.Modules.MechAscension
{
    public sealed class WeaponGroupEntry
    {
        public string Id;
        public string NameZh;
        public string NameEn;
        public string ExamplesZh;
        public WeaponCategory Representative;
        public WeaponCategory[] Members;
    }

    /// <summary>
    /// 武器分组服务（兼容 WeaponFocusPlus）：
    /// - 优先只读加载本机 Mods/WeaponFocusPlus/groups.json；未安装或读取失败时使用内置标准 13 武器分组 + 3 特殊组；
    /// - 底层永远只授予分组的 1 个代表 WeaponCategory，彻底杜绝已装/日后加装 WeaponFocusPlus 时的叠层膨胀；
    /// - 检测到 WeaponFocusPlus 已激活或已 Patch FeatureParam.Equals 时自动让权，零重复 Patch；
    /// - 未检测到 WeaponFocusPlus 且 Main.Settings.EnableBuiltInWeaponGroups 为 true 时，启用轻量 FeatureParam.Equals 分组匹配补丁。
    /// </summary>
    public static class WeaponGroupService
    {
        private static readonly WeaponGroupEntry[] DefaultGroups =
        {
            new WeaponGroupEntry
            {
                Id = "HeavyBlades", NameZh = "重刃", NameEn = "Heavy Blades",
                ExamplesZh = "长剑/巨剑/弯刀/刺剑/重剑/镰刀等",
                Representative = WeaponCategory.Longsword,
                Members = new[]
                {
                    WeaponCategory.BastardSword, WeaponCategory.DuelingSword, WeaponCategory.ElvenCurvedBlade,
                    WeaponCategory.Estoc, WeaponCategory.Falcata, WeaponCategory.Falchion,
                    WeaponCategory.Greatsword, WeaponCategory.Longsword, WeaponCategory.Scimitar,
                    WeaponCategory.Scythe, WeaponCategory.SawtoothSabre
                }
            },
            new WeaponGroupEntry
            {
                Id = "LightBlades", NameZh = "轻刃", NameEn = "Light Blades",
                ExamplesZh = "匕首/弯刀/细剑/短剑/镰/星刃",
                Representative = WeaponCategory.Dagger,
                Members = new[]
                {
                    WeaponCategory.Dagger, WeaponCategory.Kukri, WeaponCategory.Rapier,
                    WeaponCategory.Shortsword, WeaponCategory.Sickle, WeaponCategory.Starknife
                }
            },
            new WeaponGroupEntry
            {
                Id = "Axes", NameZh = "斧类", NameEn = "Axes",
                ExamplesZh = "战斧/巨斧/手斧/矮人重斧/战镐等",
                Representative = WeaponCategory.Greataxe,
                Members = new[]
                {
                    WeaponCategory.Battleaxe, WeaponCategory.DwarvenWaraxe, WeaponCategory.Greataxe,
                    WeaponCategory.Handaxe, WeaponCategory.HeavyPick, WeaponCategory.LightPick,
                    WeaponCategory.Tongi
                }
            },
            new WeaponGroupEntry
            {
                Id = "Hammers", NameZh = "锤与链枷", NameEn = "Hammers & Flails",
                ExamplesZh = "战锤/裂地锤/硬头锤/链枷/木棒等",
                Representative = WeaponCategory.Warhammer,
                Members = new[]
                {
                    WeaponCategory.Club, WeaponCategory.EarthBreaker, WeaponCategory.Flail,
                    WeaponCategory.Greatclub, WeaponCategory.HeavyFlail, WeaponCategory.HeavyMace,
                    WeaponCategory.LightHammer, WeaponCategory.LightMace, WeaponCategory.Warhammer
                }
            },
            new WeaponGroupEntry
            {
                Id = "Polearms", NameZh = "长柄武器", NameEn = "Polearms",
                ExamplesZh = "长柄斧/斩矛/大砍刀",
                Representative = WeaponCategory.Glaive,
                Members = new[] { WeaponCategory.Bardiche, WeaponCategory.Fauchard, WeaponCategory.Glaive }
            },
            new WeaponGroupEntry
            {
                Id = "Spears", NameZh = "矛类", NameEn = "Spears",
                ExamplesZh = "长矛/短矛/长枪/三叉戟",
                Representative = WeaponCategory.Longspear,
                Members = new[] { WeaponCategory.Longspear, WeaponCategory.Shortspear, WeaponCategory.Spear, WeaponCategory.Trident }
            },
            new WeaponGroupEntry
            {
                Id = "Bows", NameZh = "弓类", NameEn = "Bows",
                ExamplesZh = "长弓/短弓",
                Representative = WeaponCategory.Longbow,
                Members = new[] { WeaponCategory.Shortbow, WeaponCategory.Longbow }
            },
            new WeaponGroupEntry
            {
                Id = "Crossbows", NameZh = "弩类", NameEn = "Crossbows",
                ExamplesZh = "轻弩/重弩/连弩",
                Representative = WeaponCategory.HeavyCrossbow,
                Members = new[]
                {
                    WeaponCategory.HandCrossbow, WeaponCategory.HeavyCrossbow, WeaponCategory.HeavyRepeatingCrossbow,
                    WeaponCategory.LightCrossbow, WeaponCategory.LightRepeatingCrossbow
                }
            },
            new WeaponGroupEntry
            {
                Id = "Thrown", NameZh = "投掷武器", NameEn = "Thrown",
                ExamplesZh = "飞斧/标枪/飞镖/投石索/炸弹",
                Representative = WeaponCategory.ThrowingAxe,
                Members = new[]
                {
                    WeaponCategory.Bomb, WeaponCategory.Dart, WeaponCategory.Javelin,
                    WeaponCategory.Sling, WeaponCategory.SlingStaff, WeaponCategory.ThrowingAxe
                }
            },
            new WeaponGroupEntry
            {
                Id = "Monk", NameZh = "武僧武器", NameEn = "Monk Weapons",
                ExamplesZh = "木棍/镰刀/双节棍/笔架叉/手里剑",
                Representative = WeaponCategory.Quarterstaff,
                Members = new[]
                {
                    WeaponCategory.Kama, WeaponCategory.Nunchaku, WeaponCategory.Quarterstaff,
                    WeaponCategory.Sai, WeaponCategory.Shuriken, WeaponCategory.Siangham
                }
            },
            new WeaponGroupEntry
            {
                Id = "Double", NameZh = "双头武器", NameEn = "Double Weapons",
                ExamplesZh = "双刃剑/双头斧/钩锤/矮人双头矛",
                Representative = WeaponCategory.DoubleSword,
                Members = new[]
                {
                    WeaponCategory.DoubleAxe, WeaponCategory.DoubleSword,
                    WeaponCategory.HookedHammer, WeaponCategory.Urgrosh
                }
            },
            new WeaponGroupEntry
            {
                Id = "Close", NameZh = "近身与盾击", NameEn = "Close & Shields",
                ExamplesZh = "拳刃/轻重盾牌/尖刺盾",
                Representative = WeaponCategory.WeaponHeavyShield,
                Members = new[]
                {
                    WeaponCategory.PunchingDagger, WeaponCategory.SpikedHeavyShield, WeaponCategory.SpikedLightShield,
                    WeaponCategory.WeaponHeavyShield, WeaponCategory.WeaponLightShield
                }
            },
            new WeaponGroupEntry
            {
                Id = "Natural", NameZh = "天生与徒手", NameEn = "Natural & Unarmed",
                ExamplesZh = "徒手打击/爪击/啃咬/角抵/尾击等",
                Representative = WeaponCategory.UnarmedStrike,
                Members = new[]
                {
                    WeaponCategory.Claw, WeaponCategory.Bite, WeaponCategory.Hoof, WeaponCategory.Gore,
                    WeaponCategory.OtherNaturalWeapons, WeaponCategory.Tail, WeaponCategory.Talon,
                    WeaponCategory.Tentacle, WeaponCategory.Slam, WeaponCategory.Sting,
                    WeaponCategory.Spike, WeaponCategory.Wing, WeaponCategory.UnarmedStrike
                }
            },
            new WeaponGroupEntry
            {
                Id = "Ray", NameZh = "射线法术", NameEn = "Ray",
                ExamplesZh = "各类射线法术攻击",
                Representative = WeaponCategory.Ray,
                Members = new[] { WeaponCategory.Ray }
            },
            new WeaponGroupEntry
            {
                Id = "Touch", NameZh = "接触法术", NameEn = "Touch",
                ExamplesZh = "近战接触法术攻击",
                Representative = WeaponCategory.Touch,
                Members = new[] { WeaponCategory.Touch }
            },
            new WeaponGroupEntry
            {
                Id = "KineticBlast", NameZh = "念力冲击", NameEn = "Kinetic Blast",
                ExamplesZh = "念动力师元素/物理冲击",
                Representative = WeaponCategory.KineticBlast,
                Members = new[] { WeaponCategory.KineticBlast }
            }
        };

        private static readonly Dictionary<string, (string NameZh, string ExamplesZh)> KnownGroupLabels =
            new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
            {
                ["HeavyBlades"] = ("重刃", "长剑/巨剑/弯刀/刺剑/重剑/镰刀等"),
                ["LightBlades"] = ("轻刃", "匕首/弯刀/细剑/短剑/镰/星刃"),
                ["Axes"] = ("斧类", "战斧/巨斧/手斧/矮人重斧/战镐等"),
                ["Hammers"] = ("锤与链枷", "战锤/裂地锤/硬头锤/链枷/木棒等"),
                ["Polearms"] = ("长柄武器", "长柄斧/斩矛/大砍刀"),
                ["Spears"] = ("矛类", "长矛/短矛/长枪/三叉戟"),
                ["Bows"] = ("弓类", "长弓/短弓"),
                ["Crossbows"] = ("弩类", "轻弩/重弩/连弩"),
                ["Thrown"] = ("投掷武器", "飞斧/标枪/飞镖/投石索/炸弹"),
                ["Monk"] = ("武僧武器", "木棍/镰刀/双节棍/笔架叉/手里剑"),
                ["Double"] = ("双头武器", "双刃剑/双头斧/钩锤/矮人双头矛"),
                ["Close"] = ("近身与盾击", "拳刃/轻重盾牌/尖刺盾"),
                ["Natural"] = ("天生与徒手", "徒手打击/爪击/啃咬/角抵/尾击等")
            };

        private static WeaponGroupEntry[] _groups = DefaultGroups;
        private static Dictionary<WeaponCategory, List<int>> _catToGroupIndices;
        private static bool _initialized;
        private static bool _builtInPatchApplied;

        private static bool _hasExternalWfp;

        public static bool HasExternalWeaponFocusPlus =>
            _initialized ? _hasExternalWfp : (UnityModManager.FindMod("WeaponFocusPlus")?.Active == true);
        public static bool IsBuiltInPatchActive => _builtInPatchApplied && Main.Settings != null && Main.Settings.EnableBuiltInWeaponGroups;
        public static WeaponGroupEntry[] Groups
        {
            get
            {
                EnsureLoaded();
                return _groups;
            }
        }

        public static void Initialize()
        {
            if (_initialized)
                return;
            _initialized = true;

            var wfpMod = UnityModManager.FindMod("WeaponFocusPlus");
            _hasExternalWfp = (wfpMod != null && wfpMod.Active) || IsEqualsPatchedByWeaponFocusPlus();

            TryLoadGroupsFromWeaponFocusPlus(wfpMod);
            RebuildIndex();

            // 若未安装/激活 WeaponFocusPlus，且 FeatureParam.Equals 未被 WFP 补丁接管，则挂载本 Mod 轻量分组匹配补丁（运行期受 Settings.EnableBuiltInWeaponGroups 开关控制）
            if (!_hasExternalWfp)
            {
                TryApplyBuiltInEqualsPatch();
            }
            else
            {
                Main.Log($"[WeaponGroupService] 检测到 WeaponFocusPlus 已激活，自动复用其分组表并完全让权（分组数：{_groups.Length}）。");
            }
        }

        private static void EnsureLoaded()
        {
            if (_catToGroupIndices == null)
                RebuildIndex();
        }

        private static void TryLoadGroupsFromWeaponFocusPlus(UnityModManager.ModEntry wfpMod)
        {
            try
            {
                string path = null;
                if (wfpMod != null && !string.IsNullOrEmpty(wfpMod.Path))
                {
                    string candidate = Path.Combine(wfpMod.Path, "groups.json");
                    if (File.Exists(candidate))
                        path = candidate;
                }

                if (path == null && Main.ModEntry != null && !string.IsNullOrEmpty(Main.ModEntry.Path))
                {
                    string modsRoot = Directory.GetParent(Main.ModEntry.Path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))?.FullName;
                    if (!string.IsNullOrEmpty(modsRoot))
                    {
                        string candidate = Path.Combine(modsRoot, "WeaponFocusPlus", "groups.json");
                        if (File.Exists(candidate))
                            path = candidate;
                    }
                }

                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    return;

                string json = File.ReadAllText(path);
                var raw = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(json);
                if (raw == null || raw.Count == 0)
                    return;

                var loaded = new List<WeaponGroupEntry>(raw.Count + 3);
                foreach (var kv in raw)
                {
                    if (kv.Value == null || kv.Value.Count == 0)
                        continue;

                    var members = new List<WeaponCategory>(kv.Value.Count);
                    for (int i = 0; i < kv.Value.Count; i++)
                    {
                        if (Enum.TryParse(kv.Value[i], true, out WeaponCategory cat) && !members.Contains(cat))
                            members.Add(cat);
                    }
                    if (members.Count == 0)
                        continue;

                    string nameZh = kv.Key;
                    string examples = string.Empty;
                    if (KnownGroupLabels.TryGetValue(kv.Key, out var lbl))
                    {
                        nameZh = lbl.NameZh;
                        examples = lbl.ExamplesZh;
                    }

                    // 优先选取默认代表武器，确保跨版本一致
                    WeaponCategory rep = members[0];
                    for (int i = 0; i < DefaultGroups.Length; i++)
                    {
                        if (string.Equals(DefaultGroups[i].Id, kv.Key, StringComparison.OrdinalIgnoreCase) &&
                            members.Contains(DefaultGroups[i].Representative))
                        {
                            rep = DefaultGroups[i].Representative;
                            break;
                        }
                    }

                    loaded.Add(new WeaponGroupEntry
                    {
                        Id = kv.Key,
                        NameZh = nameZh,
                        NameEn = kv.Key,
                        ExamplesZh = examples,
                        Representative = rep,
                        Members = members.ToArray()
                    });
                }

                // 补充射线/接触/念力冲击特殊组（若 groups.json 未包含）
                AppendSpecialIfMissing(loaded, "Ray", "射线法术", "Ray", "各类射线法术攻击", WeaponCategory.Ray);
                AppendSpecialIfMissing(loaded, "Touch", "接触法术", "Touch", "近战接触法术攻击", WeaponCategory.Touch);
                AppendSpecialIfMissing(loaded, "KineticBlast", "念力冲击", "Kinetic Blast", "念动力师元素/物理冲击", WeaponCategory.KineticBlast);

                if (loaded.Count > 0)
                {
                    _groups = loaded.ToArray();
                    Main.Log($"[WeaponGroupService] 已只读同步 WeaponFocusPlus/groups.json 分组定义（共 {_groups.Length} 组）。");
                }
            }
            catch (Exception ex)
            {
                Main.Warning($"[WeaponGroupService] 读取 WeaponFocusPlus groups.json 失败，已回退内置标准分组：{ex.Message}");
            }
        }

        private static void AppendSpecialIfMissing(
            List<WeaponGroupEntry> list,
            string id,
            string nameZh,
            string nameEn,
            string examplesZh,
            WeaponCategory cat)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (Array.IndexOf(list[i].Members, cat) >= 0)
                    return;
            }
            list.Add(new WeaponGroupEntry
            {
                Id = id,
                NameZh = nameZh,
                NameEn = nameEn,
                ExamplesZh = examplesZh,
                Representative = cat,
                Members = new[] { cat }
            });
        }

        private static void RebuildIndex()
        {
            var map = new Dictionary<WeaponCategory, List<int>>();
            for (int g = 0; g < _groups.Length; g++)
            {
                var members = _groups[g].Members;
                if (members == null) continue;
                for (int m = 0; m < members.Length; m++)
                {
                    var cat = members[m];
                    if (!map.TryGetValue(cat, out var idxList))
                    {
                        idxList = new List<int>(2);
                        map[cat] = idxList;
                    }
                    if (!idxList.Contains(g))
                        idxList.Add(g);
                }
            }
            _catToGroupIndices = map;
        }

        public static bool AreInSameGroup(WeaponCategory a, WeaponCategory b)
        {
            if (a == b)
                return true;
            EnsureLoaded();
            if (!_catToGroupIndices.TryGetValue(a, out var la) || !_catToGroupIndices.TryGetValue(b, out var lb))
                return false;

            for (int i = 0; i < la.Count; i++)
            {
                for (int j = 0; j < lb.Count; j++)
                {
                    if (la[i] == lb[j])
                        return true;
                }
            }
            return false;
        }

        public static WeaponGroupEntry FindGroupByCategory(WeaponCategory cat)
        {
            EnsureLoaded();
            if (_catToGroupIndices.TryGetValue(cat, out var list) && list.Count > 0)
                return _groups[list[0]];
            return null;
        }

        public static string GetGroupDisplayNameZh(WeaponCategory cat)
        {
            var g = FindGroupByCategory(cat);
            return g != null ? g.NameZh : cat.ToString();
        }

        private static bool IsEqualsPatchedByWeaponFocusPlus()
        {
            try
            {
                var target = AccessTools.Method(typeof(FeatureParam), nameof(FeatureParam.Equals), new[] { typeof(FeatureParam) });
                if (target == null) return false;
                var info = Harmony.GetPatchInfo(target);
                if (info == null) return false;
                foreach (var owner in info.Owners)
                {
                    if (!string.IsNullOrEmpty(owner) &&
                        owner.IndexOf("WeaponFocusPlus", StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }
            }
            catch { }
            return false;
        }

        private static void TryApplyBuiltInEqualsPatch()
        {
            if (_builtInPatchApplied)
                return;

            string harmonyId = (Main.ModEntry?.Info?.Id ?? "DCE") + ".BuiltInWeaponGroups";
            var h = new Harmony(harmonyId);
            try
            {
                h.CreateClassProcessor(typeof(FeatureParam_Equals_WeaponGroup_Patch)).Patch();
                _builtInPatchApplied = true;
                Main.Log("[WeaponGroupService] 未检测到 WeaponFocusPlus，已启用内置轻量武器分组匹配补丁（可在 UMM 面板开关）。");
            }
            catch (Exception ex)
            {
                Main.Warning($"[WeaponGroupService] 启用内置武器分组补丁失败：{ex.Message}");
                try { h.UnpatchAll(harmonyId); } catch { }
            }
        }

        [HarmonyPatch(typeof(FeatureParam), nameof(FeatureParam.Equals), new[] { typeof(FeatureParam) })]
        private static class FeatureParam_Equals_WeaponGroup_Patch
        {
            [ThreadStatic]
            private static bool _inPatch;

            [HarmonyPostfix]
            private static void Postfix(FeatureParam __instance, FeatureParam other, ref bool __result)
            {
                // 严禁对 FeatureParam 使用 == null，因为 FeatureParam 重载了 operator == 并会递归调用 Equals(FeatureParam) 引发栈溢出
                if (__result || _inPatch || object.ReferenceEquals(__instance, null) || object.ReferenceEquals(other, null))
                    return;

                if (_hasExternalWfp || Main.Settings == null || !Main.Settings.EnableBuiltInWeaponGroups)
                    return;

                if (!__instance.WeaponCategory.HasValue || !other.WeaponCategory.HasValue)
                    return;

                _inPatch = true;
                try
                {
                    if (!object.Equals(__instance.Blueprint, other.Blueprint) ||
                        __instance.SpellSchool != other.SpellSchool ||
                        __instance.StatType != other.StatType)
                        return;

                    if (AreInSameGroup(__instance.WeaponCategory.Value, other.WeaponCategory.Value))
                    {
                        __result = true;
                    }
                }
                finally
                {
                    _inPatch = false;
                }
            }
        }
    }
}
