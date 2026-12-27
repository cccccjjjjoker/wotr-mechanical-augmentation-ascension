using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Kingmaker;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Blueprints.Items;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UI.Models.Log;
using Kingmaker.UI.Models.Log.CombatLog_ThreadSystem;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Newtonsoft.Json;
using UnityEngine;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    public enum SurgeryChannel
    {
        ScholarCheck,
        ClericCheck,
        ClinicPaid,
        FreeCheat
    }

    /// <summary>
    /// 持久化账本条目：记录每个机飞记账槽位实际授予的蓝图、参数、是否为老档原生已学转补偿。
    /// </summary>
    public sealed class MechLedgerEntry
    {
        [JsonProperty] public string LedgerGuid;
        [JsonProperty] public string GrantedGuid;
        [JsonProperty] public bool HasSchool;
        [JsonProperty] public SpellSchool School;
        [JsonProperty] public bool HasWeaponCat;
        [JsonProperty] public WeaponCategory WeaponCat;
        [JsonProperty] public bool WasCompensated;
        [JsonProperty] public bool IsCaster;
        [JsonProperty] public string LabelZh;

        public FeatureParam BuildParam()
        {
            if (HasSchool) return new FeatureParam(School);
            if (HasWeaponCat) return new FeatureParam(WeaponCat);
            return null;
        }

        public bool Matches(string guid, SpellSchool? school, WeaponCategory? weaponCat)
        {
            if (!string.Equals(GrantedGuid, guid, StringComparison.OrdinalIgnoreCase))
                return false;
            if (HasSchool != school.HasValue)
                return false;
            if (HasSchool && School != school.Value)
                return false;
            if (HasWeaponCat != weaponCat.HasValue)
                return false;
            if (HasWeaponCat && WeaponCat != weaponCat.Value)
                return false;
            return true;
        }

        public MechLedgerEntry Clone()
        {
            return new MechLedgerEntry
            {
                LedgerGuid = LedgerGuid,
                GrantedGuid = GrantedGuid,
                HasSchool = HasSchool,
                School = School,
                HasWeaponCat = HasWeaponCat,
                WeaponCat = WeaponCat,
                WasCompensated = WasCompensated,
                IsCaster = IsCaster,
                LabelZh = LabelZh
            };
        }
    }

    /// <summary>
    /// 持久化且跨洗点幸存的机械飞升授予账本。
    /// 防止局部重置白嫖全部原版神话/超魔专长或无限刷补偿，并在洗点提交后无损重同步。
    /// </summary>
    // 旧存档按完整类型名还原此账本及 MechLedgerEntry，不可改名或迁移命名空间。
    public sealed class UnitPartMechAscensionLedger : OldStyleUnitPart, IUnitPartSurviveRespec
    {
        [JsonProperty]
        public List<MechLedgerEntry> Entries = new List<MechLedgerEntry>();

        public bool ShouldSurviveRespec => true;

        public void CopyAfterRespec(UnitEntityData newUnit)
        {
            if (newUnit == null)
                return;

            var target = newUnit.Ensure<UnitPartMechAscensionLedger>();
            if (ReferenceEquals(target, this))
                return;

            target.Entries.Clear();
            if (Entries != null)
            {
                for (int i = 0; i < Entries.Count; i++)
                {
                    if (Entries[i] != null)
                        target.Entries.Add(Entries[i].Clone());
                }
            }
        }

        public MechLedgerEntry FindByLedger(string ledgerGuid)
        {
            if (Entries == null || string.IsNullOrEmpty(ledgerGuid))
                return null;
            for (int i = 0; i < Entries.Count; i++)
            {
                var e = Entries[i];
                if (e != null && string.Equals(e.LedgerGuid, ledgerGuid, StringComparison.OrdinalIgnoreCase))
                    return e;
            }
            return null;
        }

        public bool HasNonCompensatedGrant(string guid, SpellSchool? school, WeaponCategory? weaponCat)
        {
            if (Entries == null || string.IsNullOrEmpty(guid))
                return false;
            for (int i = 0; i < Entries.Count; i++)
            {
                var e = Entries[i];
                if (e != null && !e.WasCompensated && e.Matches(guid, school, weaponCat))
                    return true;
            }
            return false;
        }

        public void Upsert(MechLedgerEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.LedgerGuid))
                return;
            if (Entries == null)
                Entries = new List<MechLedgerEntry>();

            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i] != null && string.Equals(Entries[i].LedgerGuid, entry.LedgerGuid, StringComparison.OrdinalIgnoreCase))
                {
                    Entries[i] = entry;
                    return;
                }
            }
            Entries.Add(entry);
        }

        public void ClearAll()
        {
            Entries?.Clear();
        }
    }

    /// <summary>
    /// 机械飞升 v3.1 核心手术检定、槽位安装、原版蓝图直接授予/等级成长、
    /// 持久化账本幂等补偿（防重/防白嫖/洗点无损恢复）、老档静默迁移与局部重置服务。
    /// </summary>
    public static class MechSurgeryService
    {
        // =====================================================================
        // 固定 DC 与营地诊所耗材费用表
        // =====================================================================
        public const int DcTier0 = 12;
        public const int DcTier1 = 16;
        public const int DcTier2 = 20;
        public const int DcTier3 = 24;
        public const int DcTier4 = 28;
        public const int DcTier5 = 32;
        public const int DcAct4 = 34;
        public const int DcAct5 = 36;

        public const int CostTier0 = 1500;
        public const int CostTier1 = 2500;
        public const int CostTier2 = 4000;
        public const int CostTier3 = 5500;
        public const int CostTier4 = 7500;
        public const int CostTier5 = 10000;
        public const int CostAct4 = 12000;
        public const int CostAct5 = 15000;

        // 单件付费卸载耗材费用（脱战、免检定）
        public const int CostUninstallMinor = 2000;  // 天陨铁锻体 / 赛博植入物
        public const int CostUninstallMajor = 5000;  // 核心操作系统 / 终极飞升核心 / 第 4 章分支（合流前）

        // =====================================================================
        // 幂等记账隐藏 Feature GUID 段（dc03a3014b6a4e9193a30000000009xx）
        // 严禁修改已发布的记账 GUID，防止老档重复触发补偿叠加。
        // =====================================================================
        public static class LedgerGuids
        {
            public const string Capacitor_Lv1 = "dc03a3014b6a4e9193a3000000000901";
            public const string Capacitor_Lv9 = "dc03a3014b6a4e9193a3000000000902";
            public const string Capacitor_Lv13 = "dc03a3014b6a4e9193a3000000000903";
            public const string MemoryCore_Lv1 = "dc03a3014b6a4e9193a3000000000904";
            public const string MemoryCore_Lv10 = "dc03a3014b6a4e9193a3000000000905";
            public const string MemoryCore_Lv13 = "dc03a3014b6a4e9193a3000000000906";
            public const string SmartBallistics_Lv1 = "dc03a3014b6a4e9193a3000000000907";
            public const string SmartBallistics_Lv9 = "dc03a3014b6a4e9193a3000000000908";
            public const string SmartBallistics_Lv13 = "dc03a3014b6a4e9193a3000000000909";
            public const string ReflexSynergy_Lv1 = "dc03a3014b6a4e9193a3000000000910";
            public const string ReflexSynergy_Lv10 = "dc03a3014b6a4e9193a3000000000911";
            public const string NaniteHeart_Lv8 = "dc03a3014b6a4e9193a3000000000912";

            public const string Metamagic_Slot1 = "dc03a3014b6a4e9193a3000000000913";
            public const string Metamagic_Slot2 = "dc03a3014b6a4e9193a3000000000914";
            public const string Metamagic_Slot3 = "dc03a3014b6a4e9193a3000000000915";
            public const string Metamagic_Slot4 = "dc03a3014b6a4e9193a3000000000916";
            public const string Metamagic_Slot5 = "dc03a3014b6a4e9193a3000000000917";

            public const string ServoArm_Slot1 = "dc03a3014b6a4e9193a3000000000918";
            public const string ServoArm_Slot2 = "dc03a3014b6a4e9193a3000000000919";

            public const string VisualCortex_Slot1 = "dc03a3014b6a4e9193a3000000000920";
            public const string VisualCortex_Slot2 = "dc03a3014b6a4e9193a3000000000921";

            public const string MithralPlating_Slot1 = "dc03a3014b6a4e9193a3000000000922";

            public static readonly string[] All =
            {
                Capacitor_Lv1, Capacitor_Lv9, Capacitor_Lv13,
                MemoryCore_Lv1, MemoryCore_Lv10, MemoryCore_Lv13,
                SmartBallistics_Lv1, SmartBallistics_Lv9, SmartBallistics_Lv13,
                ReflexSynergy_Lv1, ReflexSynergy_Lv10, NaniteHeart_Lv8,
                Metamagic_Slot1, Metamagic_Slot2, Metamagic_Slot3, Metamagic_Slot4, Metamagic_Slot5,
                ServoArm_Slot1, ServoArm_Slot2,
                VisualCortex_Slot1, VisualCortex_Slot2,
                MithralPlating_Slot1
            };
        }

        // 原版神术辅助职业 GUID（牧师 / 先知 / 审判官 / 萨满 / 德鲁伊）
        private static readonly HashSet<string> DivineHelperClassGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "67819271767a9dd4fbfd4ae700befea0", // ClericClass
            "20ce9bf8af32bee4c8557a045ab499b1", // OracleClass
            "f1a70d9e1b0b41e49874e1fa9052a1ce", // InquisitorClass
            "145f1d3d360a7ad48bd95d392c81b38e", // ShamanClass
            "610d836f3a3a9ed42a4349b62f002e96"  // DruidClass
        };

        private static readonly Dictionary<string, BlueprintFeature> LedgerBlueprints =
            new Dictionary<string, BlueprintFeature>(StringComparer.OrdinalIgnoreCase);

        private static readonly MethodInfo MethodAddLogMessage =
            AccessTools.Method(typeof(LogThreadBase), "AddMessage", new[] { typeof(CombatLogMessage) });

        private static bool _ledgersRegistered;

        public static void RefreshUnitStaticStatsSafe(UnitEntityData unit)
        {
            if (unit != null)
            {
                MechV3BlueprintFactory.RefreshUnitStaticStats(unit);
            }
        }

        public static void RefreshPartyStaticStats()
        {
            var all = Game.Instance?.Player?.AllCharacters;
            if (all == null) return;
            foreach (var u in all)
            {
                if (u == null || u.IsPet || u.IsSummoned())
                    continue;
                RefreshUnitStaticStatsSafe(u);
            }
        }

        private static bool CheckNotInCombat(out string msg)
        {
            if (Game.Instance?.Player?.IsInCombat == true)
            {
                msg = "当前正处于战斗之中，无法施行义体校准、调整配置或重置回路。";
                return false;
            }
            msg = null;
            return true;
        }

        private static bool CheckUnitAlive(UnitEntityData unit, out string msg)
        {
            if (unit == null)
            {
                msg = "未选择角色。";
                return false;
            }
            if (unit.Descriptor?.State?.IsDead == true)
            {
                msg = $"{unit.CharacterName} 当前已阵亡，须先复活后再施行义体改造或调整配置。";
                return false;
            }
            msg = null;
            return true;
        }

        // =====================================================================
        // 记账隐藏蓝图注册
        // =====================================================================
        public static void RegisterLedgerBlueprints()
        {
            if (_ledgersRegistered)
                return;

            RegisterLedger(LedgerGuids.Capacitor_Lv1, "DCE_Ledger_Capacitor_Lv1");
            RegisterLedger(LedgerGuids.Capacitor_Lv9, "DCE_Ledger_Capacitor_Lv9");
            RegisterLedger(LedgerGuids.Capacitor_Lv13, "DCE_Ledger_Capacitor_Lv13");
            RegisterLedger(LedgerGuids.MemoryCore_Lv1, "DCE_Ledger_MemoryCore_Lv1");
            RegisterLedger(LedgerGuids.MemoryCore_Lv10, "DCE_Ledger_MemoryCore_Lv10");
            RegisterLedger(LedgerGuids.MemoryCore_Lv13, "DCE_Ledger_MemoryCore_Lv13");
            RegisterLedger(LedgerGuids.SmartBallistics_Lv1, "DCE_Ledger_SmartBallistics_Lv1");
            RegisterLedger(LedgerGuids.SmartBallistics_Lv9, "DCE_Ledger_SmartBallistics_Lv9");
            RegisterLedger(LedgerGuids.SmartBallistics_Lv13, "DCE_Ledger_SmartBallistics_Lv13");
            RegisterLedger(LedgerGuids.ReflexSynergy_Lv1, "DCE_Ledger_ReflexSynergy_Lv1");
            RegisterLedger(LedgerGuids.ReflexSynergy_Lv10, "DCE_Ledger_ReflexSynergy_Lv10");
            RegisterLedger(LedgerGuids.NaniteHeart_Lv8, "DCE_Ledger_NaniteHeart_Lv8");

            RegisterLedger(LedgerGuids.Metamagic_Slot1, "DCE_Ledger_Metamagic_Slot1");
            RegisterLedger(LedgerGuids.Metamagic_Slot2, "DCE_Ledger_Metamagic_Slot2");
            RegisterLedger(LedgerGuids.Metamagic_Slot3, "DCE_Ledger_Metamagic_Slot3");
            RegisterLedger(LedgerGuids.Metamagic_Slot4, "DCE_Ledger_Metamagic_Slot4");
            RegisterLedger(LedgerGuids.Metamagic_Slot5, "DCE_Ledger_Metamagic_Slot5");

            RegisterLedger(LedgerGuids.ServoArm_Slot1, "DCE_Ledger_ServoArm_Slot1");
            RegisterLedger(LedgerGuids.ServoArm_Slot2, "DCE_Ledger_ServoArm_Slot2");

            RegisterLedger(LedgerGuids.VisualCortex_Slot1, "DCE_Ledger_VisualCortex_Slot1");
            RegisterLedger(LedgerGuids.VisualCortex_Slot2, "DCE_Ledger_VisualCortex_Slot2");

            RegisterLedger(LedgerGuids.MithralPlating_Slot1, "DCE_Ledger_MithralPlating_Slot1");

            _ledgersRegistered = true;
        }

        private static void RegisterLedger(string guid, string name)
        {
            var existing = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            if (existing != null)
            {
                LedgerBlueprints[guid] = existing;
                return;
            }

            var feat = BlueprintHelper.CreateFeature(
                guid,
                name,
                $"DCE.Ledger.{name}.Name", name, name,
                $"DCE.Ledger.{name}.Desc", "内部校准记录标记。", "Internal calibration ledger marker.",
                null,
                ranks: 1,
                hideInUI: true,
                hideInCharacterSheet: true,
                isClassFeature: false);
            LedgerBlueprints[guid] = feat;
        }

        private static BlueprintFeature GetLedger(string guid)
        {
            if (LedgerBlueprints.TryGetValue(guid, out var bp) && bp != null)
                return bp;
            bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            if (bp != null)
                LedgerBlueprints[guid] = bp;
            return bp;
        }

        public static bool HasLedger(UnitEntityData unit, string ledgerGuid)
        {
            if (unit == null) return false;
            var bp = GetLedger(ledgerGuid);
            return bp != null && unit.HasFact(bp);
        }

        private static void MarkLedger(UnitEntityData unit, string ledgerGuid)
        {
            var bp = GetLedger(ledgerGuid);
            if (unit != null && bp != null && !unit.HasFact(bp))
            {
                BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);
            }
        }

        // =====================================================================
        // DC 与费用查询
        // =====================================================================
        public static int GetTierDc(int tier)
        {
            switch (tier)
            {
                case 0: return DcTier0;
                case 1: return DcTier1;
                case 2: return DcTier2;
                case 3: return DcTier3;
                case 4: return DcTier4;
                case 5: return DcTier5;
                default: return DcTier5;
            }
        }

        public static int GetTierCost(int tier)
        {
            switch (tier)
            {
                case 0: return CostTier0;
                case 1: return CostTier1;
                case 2: return CostTier2;
                case 3: return CostTier3;
                case 4: return CostTier4;
                case 5: return CostTier5;
                default: return CostTier5;
            }
        }

        public static string GetFirmwareItemGuid(int tier)
        {
            switch (tier)
            {
                case 1: return ModGuids.MechV3.Item_Firmware_1;
                case 2: return ModGuids.MechV3.Item_Firmware_2;
                case 3: return ModGuids.MechV3.Item_Firmware_3;
                case 4: return ModGuids.MechV3.Item_Firmware_4;
                case 5: return ModGuids.MechV3.Item_Firmware_5;
                default: return null;
            }
        }

        public static bool PartyHasItem(string itemGuid)
        {
            if (string.IsNullOrEmpty(itemGuid)) return false;
            var inv = Game.Instance?.Player?.Inventory;
            var item = BlueprintHelper.GetBlueprint<BlueprintItem>(itemGuid);
            return inv != null && item != null && inv.Contains(item);
        }

        // =====================================================================
        // 三通道手术检定
        // =====================================================================
        public static bool GetBestScholar(out UnitEntityData roller, out StatType bestStat, out int bestValue)
        {
            roller = null;
            bestStat = StatType.SkillKnowledgeArcana;
            bestValue = int.MinValue;

            var party = Game.Instance?.Player?.Party;
            if (party == null) return false;

            StatType[] stats =
            {
                StatType.SkillKnowledgeArcana,
                StatType.SkillKnowledgeWorld,
                StatType.SkillUseMagicDevice
            };

            foreach (var member in party)
            {
                if (member == null || member.Descriptor.State.IsDead || member.IsPet)
                    continue;

                foreach (var st in stats)
                {
                    var mod = member.Stats?.GetStat(st);
                    if (mod == null) continue;
                    int val = mod.ModifiedValue;
                    if (val > bestValue)
                    {
                        bestValue = val;
                        bestStat = st;
                        roller = member;
                    }
                }
            }

            return roller != null;
        }

        public static bool GetBestDivineHelper(out UnitEntityData roller, out int bestValue)
        {
            roller = null;
            bestValue = int.MinValue;

            var party = Game.Instance?.Player?.Party;
            if (party == null) return false;

            foreach (var member in party)
            {
                if (member == null || member.Descriptor.State.IsDead || member.IsPet)
                    continue;

                bool isDivine = false;
                var classes = member.Progression?.Classes;
                if (classes != null)
                {
                    foreach (var cd in classes)
                    {
                        if (cd?.CharacterClass != null && cd.Level > 0 &&
                            DivineHelperClassGuids.Contains(cd.CharacterClass.AssetGuid.ToString()))
                        {
                            isDivine = true;
                            break;
                        }
                    }
                }

                if (!isDivine)
                    continue;

                var stat = member.Stats?.GetStat(StatType.SkillLoreReligion);
                if (stat == null) continue;
                int val = stat.ModifiedValue;
                if (val > bestValue)
                {
                    bestValue = val;
                    roller = member;
                }
            }

            return roller != null;
        }

        public static string GetSkillLabelZh(StatType stat)
        {
            switch (stat)
            {
                case StatType.SkillKnowledgeArcana: return "知识（神秘）";
                case StatType.SkillKnowledgeWorld: return "知识（世界）";
                case StatType.SkillUseMagicDevice: return "使用魔法装置";
                case StatType.SkillLoreReligion: return "学识（宗教）";
                default: return stat.ToString();
            }
        }

        private static bool ExecuteSurgeryGate(
            UnitEntityData patient,
            SurgeryChannel channel,
            int dc,
            int clinicCost,
            string procedureLabel,
            out string resultMsg)
        {
            if (patient == null)
            {
                resultMsg = "未选择有效角色。";
                return false;
            }

            if (Main.Settings.AllowFreeSurgeryCheat && channel == SurgeryChannel.FreeCheat)
            {
                resultMsg = $"已直接为 {patient.CharacterName} 完成「{procedureLabel}」。";
                PostCombatLog($"[纽玫瑞亚义体终端] {resultMsg}", new Color(0.45f, 0.85f, 0.95f));
                return true;
            }

            if (channel == SurgeryChannel.ClinicPaid)
            {
                var player = Game.Instance?.Player;
                if (player == null)
                {
                    resultMsg = "暂时无法清点队伍钱袋与物资。";
                    return false;
                }
                if (!player.SpendMoney(clinicCost))
                {
                    resultMsg = $"金币不足：本次手术需要 {clinicCost:N0} 枚金币，当前持有 {player.Money:N0} 枚。";
                    return false;
                }

                resultMsg = $"已支付 {clinicCost:N0} 枚金币，由营地医师稳妥完成「{procedureLabel}」。";
                PostCombatLog($"[纽玫瑞亚义体终端] {resultMsg}", new Color(0.5f, 0.9f, 0.55f));
                return true;
            }

            UnitEntityData roller;
            StatType stat;
            int value;

            if (channel == SurgeryChannel.ScholarCheck)
            {
                if (!GetBestScholar(out roller, out stat, out value))
                {
                    resultMsg = "当前出战队伍中没有可主刀施行学者检定的成员。";
                    return false;
                }
            }
            else if (channel == SurgeryChannel.ClericCheck)
            {
                if (!GetBestDivineHelper(out roller, out value))
                {
                    resultMsg = "当前出战队伍中没有牧师、先知、审判官、萨满或德鲁伊同伴可提供神术辅助。";
                    return false;
                }
                stat = StatType.SkillLoreReligion;
            }
            else
            {
                resultMsg = "请选择学者检定、神术辅助或营地医师通道施行手术。";
                return false;
            }

            var rule = new RuleSkillCheck(roller, stat, dc);
            Rulebook.Trigger(rule);
            string skillName = GetSkillLabelZh(stat);
            int rollTotal = rule.RollResult;

            if (rule.Success)
            {
                resultMsg = $"{roller.CharacterName} 通过了{skillName}检定（掷得 {rollTotal}，难度等级 {dc}），顺利完成「{procedureLabel}」。";
                PostCombatLog($"[纽玫瑞亚义体终端] {resultMsg}", new Color(0.45f, 0.9f, 0.65f));
                return true;
            }

            ApplyRejectionFatigue(patient);
            resultMsg = $"{roller.CharacterName} 未能通过{skillName}检定（掷得 {rollTotal}，难度等级 {dc}）。{patient.CharacterName} 陷入短暂的「排异疲劳」（休息后即消），所持固件完好无损。";
            PostCombatLog($"[纽玫瑞亚义体终端] {resultMsg}", new Color(0.95f, 0.45f, 0.35f));
            return false;
        }

        private static void ApplyRejectionFatigue(UnitEntityData unit)
        {
            var buff = MechV3BlueprintFactory.RejectionFatigueBuff
                       ?? BlueprintHelper.GetBlueprint<BlueprintBuff>(ModGuids.MechV3.Buff_RejectionFatigue);
            if (unit?.Buffs != null && buff != null)
            {
                unit.Buffs.AddBuff(buff, unit, duration: null);
            }
        }

        public static void PostCombatLog(string text, Color color)
        {
            try
            {
                if (MethodAddLogMessage == null) return;
                var service = LogThreadService.Instance;
                if (service == null) return;
                var threads = service.GetThreadsByChannelType(LogChannelType.Common);
                if (threads == null || threads.Count == 0) return;

                // ReportCombatLogManager 订阅 AddMessage 时会读取 GameLogContext 属性，必须包裹在 GameLogContext.Scope 内，避免海量 CheckScopeGet 堆栈写盘
                using (GameLogContext.Scope)
                {
                    var msg = new CombatLogMessage(text, color, PrefixIcon.RightArrow, null, false);
                    var args = new object[] { msg };
                    foreach (var t in threads)
                    {
                        if (t != null)
                            MethodAddLogMessage.Invoke(t, args);
                    }
                }
            }
            catch (Exception ex)
            {
                Main.Warning($"[MechSurgeryService] 写入战斗日志失败：{ex.Message}");
            }
        }

        // =====================================================================
        // 底座开关兜底保障（洗点/读档安全）
        // =====================================================================
        public static void EnsureBaseNeuralToggles(UnitEntityData unit)
        {
            if (unit == null || !MechRankHelper.HasImplantBase(unit))
                return;

            BlueprintActivatableAbility[] toggles =
            {
                MechV3BlueprintFactory.NeuralOffenseToggle ?? BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(ModGuids.MechV3.NeuralV3_Offense_Toggle),
                MechV3BlueprintFactory.NeuralDefenseToggle ?? BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(ModGuids.MechV3.NeuralV3_Defense_Toggle),
                MechV3BlueprintFactory.NeuralComputeToggle ?? BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(ModGuids.MechV3.NeuralV3_Compute_Toggle)
            };

            for (int i = 0; i < toggles.Length; i++)
            {
                var t = toggles[i];
                if (t != null && !unit.HasFact(t))
                {
                    unit.AddFact(t);
                }
            }
        }

        public static void EnsurePartyBaseNeuralToggles()
        {
            var all = Game.Instance?.Player?.AllCharacters;
            if (all == null) return;
            foreach (var u in all)
            {
                if (u == null || u.IsPet || u.IsSummoned())
                    continue;
                EnsureBaseNeuralToggles(u);
            }
        }

        // =====================================================================
        // 0–5 阶安装与升级
        // =====================================================================
        public static bool InstallBaseSystem(UnitEntityData unit, SurgeryChannel channel, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (MechRankHelper.HasImplantBase(unit))
            {
                msg = $"{unit.CharacterName} 已植入「义体植入系统」。";
                return false;
            }

            if (!ExecuteSurgeryGate(unit, channel, DcTier0, CostTier0, "义体植入系统", out msg))
                return false;

            var baseFeat = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_ImplantSystem_Base);
            if (baseFeat == null)
            {
                msg = "未能读取义体底座协议，请检查初始化记录。";
                return false;
            }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, baseFeat);
            EnsureBaseNeuralToggles(unit);
            Components.NeuralLinkV3SyncHelper.SyncParty();
            RefreshUnitStaticStatsSafe(unit);
            return true;
        }

        public static bool UpgradeToTier(UnitEntityData unit, int targetTier, SurgeryChannel channel, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (targetTier < 1 || targetTier > 5)
            {
                msg = "无效的飞升阶层。";
                return false;
            }
            if (!MechRankHelper.HasImplantBase(unit))
            {
                msg = $"请先为 {unit.CharacterName} 植入「义体植入系统」。";
                return false;
            }

            int current = MechRankHelper.GetAscensionTier(unit);
            if (current >= targetTier)
            {
                msg = $"{unit.CharacterName} 已完成第 {targetTier} 阶校准。";
                return false;
            }
            if (targetTier != current + 1)
            {
                msg = $"请循序渐进：当前处于第 {current} 阶，须先完成第 {current + 1} 阶校准。";
                return false;
            }

            string fwGuid = GetFirmwareItemGuid(targetTier);
            if (!PartyHasItem(fwGuid) && !(Main.Settings.AllowFreeSurgeryCheat && channel == SurgeryChannel.FreeCheat))
            {
                msg = $"队伍行囊中尚未寻得「核心固件 · {ToRoman(targetTier)}型」，暂时无法施行此阶校准。";
                return false;
            }

            string label = $"机械飞升 · {ToRoman(targetTier)}阶校准";
            if (!ExecuteSurgeryGate(unit, channel, GetTierDc(targetTier), GetTierCost(targetTier), label, out msg))
                return false;

            var meta = MechImplantCatalog.TierMilestones[targetTier];
            var tierFeat = BlueprintHelper.GetBlueprint<BlueprintFeature>(meta.Guid);
            if (tierFeat == null)
            {
                msg = "未能读取目标阶层协议，请检查初始化记录。";
                return false;
            }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, tierFeat);

            // V 阶自动授予钢铁神格（全属性 +4）
            if (targetTier == 5)
            {
                var ironGod = MechV3BlueprintFactory.IronGodhoodFeature
                              ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_IronGodhood);
                if (ironGod != null)
                {
                    BlueprintHelper.GrantFeatureBypassPrerequisites(unit, ironGod);
                }
            }

            SyncUnitImplantProgression(unit);
            RefreshUnitStaticStatsSafe(unit);
            Components.NeuralLinkV3SyncHelper.SyncParty();
            return true;
        }

        // =====================================================================
        // 核心操作系统 / 天陨铁 / 植入物 / 终极核心 / 第 4-5 章
        // =====================================================================
        public static string GetInstalledOsGuid(UnitEntityData unit)
        {
            if (unit == null) return null;
            foreach (var os in MechImplantCatalog.OperatingSystems)
            {
                var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(os.Guid);
                if (bp != null && unit.HasFact(bp))
                    return os.Guid;
            }
            return null;
        }

        public static bool SelectOperatingSystem(UnitEntityData unit, string osGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (MechRankHelper.GetAscensionTier(unit) < 1)
            {
                msg = "需要至少完成「一阶校准」后才能安装核心操作系统。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(osGuid);
            if (entry == null || entry.Category != MechOptionCategory.OperatingSystem)
            {
                msg = "无效的核心操作系统。";
                return false;
            }

            string existing = GetInstalledOsGuid(unit);
            if (existing != null)
            {
                if (string.Equals(existing, osGuid, StringComparison.OrdinalIgnoreCase))
                {
                    msg = $"{unit.CharacterName} 已安装「{entry.NameZh}」。";
                    return false;
                }
                msg = $"{unit.CharacterName} 已装有核心操作系统，若需更换请先重置该角色的义体配置。";
                return false;
            }

            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(osGuid);
            if (bp == null) { msg = "未能读取核心操作系统协议。"; return false; }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);
            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 载入核心操作系统「{entry.NameZh}」。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.45f, 0.85f, 0.95f));
            return true;
        }

        public static bool InstallSkymetal(UnitEntityData unit, string skymetalGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            int unlocked = MechRankHelper.GetUnlockedSkymetalSlots(unit);
            if (unlocked <= 0)
            {
                msg = "须先完成「机械飞升 · 一阶校准」，方可铸入天陨铁锻体。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(skymetalGuid);
            if (entry == null || entry.Category != MechOptionCategory.Skymetal)
            {
                msg = "无效的天陨铁锻体。";
                return false;
            }

            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(skymetalGuid);
            if (bp == null) { msg = "未能读取天陨铁锻体协议。"; return false; }
            if (unit.HasFact(bp))
            {
                msg = $"{unit.CharacterName} 已铸入「{entry.NameZh}」。";
                return false;
            }

            int installed = MechRankHelper.GetInstalledSkymetalCount(unit);
            if (installed >= unlocked)
            {
                msg = $"天陨铁锻体槽位已满（{installed}/{unlocked}），提升机械飞升阶层可解锁更多槽位。";
                return false;
            }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);
            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 铸入「{entry.NameZh}」（{installed + 1}/{unlocked}）。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.95f, 0.78f, 0.35f));
            return true;
        }

        public static bool InstallImplant(UnitEntityData unit, string implantGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            int unlocked = MechRankHelper.GetUnlockedImplantSlots(unit);
            int maxSlots = MechRankHelper.GetMaxImplantSlots(unit);
            if (unlocked <= 0)
            {
                msg = "须先完成「机械飞升 · 二阶校准」，方可安装赛博植入物。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(implantGuid);
            if (entry == null || entry.Category != MechOptionCategory.Implant)
            {
                msg = "无效的赛博植入物。";
                return false;
            }

            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(implantGuid);
            if (bp == null) { msg = "未能读取赛博植入物协议。"; return false; }
            if (unit.HasFact(bp))
            {
                msg = $"{unit.CharacterName} 已植入「{entry.NameZh}」。";
                return false;
            }

            int installed = MechRankHelper.GetInstalledImplantCount(unit);
            if (installed >= unlocked)
            {
                msg = $"赛博植入物槽位已满（{installed}/{unlocked}，至多 {maxSlots} 处）。";
                return false;
            }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);
            string autoNote = SyncUnitImplantProgressionInternal(unit);
            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 植入「{entry.NameZh}」（{installed + 1}/{unlocked}）。";
            if (!string.IsNullOrEmpty(autoNote))
                msg += " " + autoNote;
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.55f, 0.88f, 0.98f));
            return true;
        }

        public static string GetInstalledCapstoneGuid(UnitEntityData unit)
        {
            if (unit == null) return null;
            foreach (var cap in MechImplantCatalog.Capstones)
            {
                var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(cap.Guid);
                if (bp != null && unit.HasFact(bp))
                    return cap.Guid;
            }
            return null;
        }

        public static bool SelectCapstone(UnitEntityData unit, string capstoneGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (MechRankHelper.GetAscensionTier(unit) < 5)
            {
                msg = "须先完成「机械飞升 · 五阶圆满」，方可启封终极飞升核心。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(capstoneGuid);
            if (entry == null || entry.Category != MechOptionCategory.Capstone)
            {
                msg = "无效的终极飞升核心。";
                return false;
            }

            string existing = GetInstalledCapstoneGuid(unit);
            if (existing != null)
            {
                msg = $"{unit.CharacterName} 已选定终极飞升核心，若需更改请先重置该角色的义体配置。";
                return false;
            }

            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(capstoneGuid);
            if (bp == null) { msg = "未能读取终极飞升核心协议。"; return false; }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);

            var ironGod = MechV3BlueprintFactory.IronGodhoodFeature
                          ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_IronGodhood);
            if (ironGod != null && !unit.HasFact(ironGod))
            {
                BlueprintHelper.GrantFeatureBypassPrerequisites(unit, ironGod);
            }

            RefreshUnitStaticStatsSafe(unit);
            Components.NeuralLinkV3SyncHelper.SyncParty();
            msg = $"已为 {unit.CharacterName} 启封终极飞升核心「{entry.NameZh}」。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(1.0f, 0.85f, 0.35f));
            return true;
        }

        public static bool SelectAct4Branch(UnitEntityData unit, string branchGuid, SurgeryChannel channel, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (MechRankHelper.GetAscensionTier(unit) < 5)
            {
                msg = $"请先将 {unit.CharacterName} 校准至「五阶圆满」，再开启深渊歧路抉择。";
                return false;
            }
            if (MechRankHelper.HasAct5Harmony(unit))
            {
                msg = $"{unit.CharacterName} 已完成「星渊同谐」合流升华，无需再行选择歧路分支。";
                return false;
            }
            if (MechRankHelper.HasAct4Abyss(unit) || MechRankHelper.HasAct4Starship(unit))
            {
                msg = $"{unit.CharacterName} 已选定歧路分支，若需重选请先重置该角色的义体配置。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(branchGuid);
            if (entry == null || entry.Category != MechOptionCategory.Act4Branch)
            {
                msg = "无效的歧路分支选项。";
                return false;
            }

            if (!PartyHasItem(ModGuids.MechV3.Item_AbyssFurnaceModule) &&
                !(Main.Settings.AllowFreeSurgeryCheat && channel == SurgeryChannel.FreeCheat))
            {
                msg = "队伍行囊中尚未寻得「深渊熔炉模块」，暂时无法开启此项抉择。";
                return false;
            }

            if (!ExecuteSurgeryGate(unit, channel, DcAct4, CostAct4, entry.NameZh, out msg))
                return false;

            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(branchGuid);
            if (bp == null) { msg = "未能读取歧路分支协议。"; return false; }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, bp);
            RefreshUnitStaticStatsSafe(unit);
            return true;
        }

        public static bool PerformAct5Harmony(UnitEntityData unit, SurgeryChannel channel, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (MechRankHelper.GetAscensionTier(unit) < 5)
            {
                msg = $"请先将 {unit.CharacterName} 校准至「五阶圆满」，再施行「星渊同谐」合流净化。";
                return false;
            }
            if (MechRankHelper.HasAct5Harmony(unit))
            {
                msg = $"{unit.CharacterName} 已完成「星渊同谐」合流升华。";
                return false;
            }

            bool hadAbyss = MechRankHelper.HasAct4Abyss(unit);
            bool hadStarship = MechRankHelper.HasAct4Starship(unit);
            if (!hadAbyss && !hadStarship)
            {
                msg = $"请先为 {unit.CharacterName} 完成深渊歧路抉择（「深渊血肉超频」或「星舰稳态校准」），再施行合流净化以铭刻纪念烙印。";
                return false;
            }

            if (!PartyHasItem(ModGuids.MechV3.Item_AstralStabilizer) &&
                !(Main.Settings.AllowFreeSurgeryCheat && channel == SurgeryChannel.FreeCheat))
            {
                msg = "队伍行囊中尚未寻得「星渊同谐稳定器」，暂时无法施行同谐净化。";
                return false;
            }

            if (!ExecuteSurgeryGate(unit, channel, DcAct5, CostAct5, "星渊同谐合流净化", out msg))
                return false;

            RemoveFeatureIfHas(unit, ModGuids.MechV3.Act4_AbyssOverclock_Feature);
            RemoveFeatureIfHas(unit, ModGuids.MechV3.Act4_StarshipCalib_Feature);
            RemoveBuffIfHas(unit, ModGuids.MechV3.Buff_Act4_Abyss_Madness);
            RemoveBuffIfHas(unit, ModGuids.VanillaV3.SongOfDiscordEnragedBuff);

            var harmony = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_AstralHarmony_Feature);
            if (harmony == null) { msg = "未能读取星渊同谐协议。"; return false; }
            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, harmony);

            if (hadAbyss)
            {
                var imp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_Imprint_Abyss_Feature);
                if (imp != null) BlueprintHelper.GrantFeatureBypassPrerequisites(unit, imp);
                msg += " 深渊反噬已彻底净化，永久铭刻纪念烙印「深渊余烬」。";
            }
            else if (hadStarship)
            {
                var imp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Act5_Imprint_Starship_Feature);
                if (imp != null) BlueprintHelper.GrantFeatureBypassPrerequisites(unit, imp);
                msg += " 稳态回路已升华为星渊同谐，永久铭刻纪念烙印「稳态谐振」。";
            }

            RefreshUnitStaticStatsSafe(unit);
            PostCombatLog($"[纽玫瑞亚义体终端] {unit.CharacterName} 完成了「星渊同谐」合流升华。", new Color(0.75f, 0.7f, 1.0f));
            return true;
        }

        // =====================================================================
        // 原版蓝图直接授予 + 持久化账本幂等补偿 + 防重复自选刷补偿 + 4 项自选子项 API
        // =====================================================================
        private static string TryGrantVanillaOrCompensate(
            UnitEntityData unit,
            string vanillaGuid,
            SpellSchool? school,
            WeaponCategory? weaponCat,
            string ledgerGuid,
            bool isCaster,
            string labelZh,
            bool blockDuplicateSelfGrant,
            BlueprintFeature fallbackWhenMissing = null)
        {
            if (unit == null || HasLedger(unit, ledgerGuid))
                return null;

            var ledgerPart = unit.Ensure<UnitPartMechAscensionLedger>();
            var vanillaBp = BlueprintHelper.GetBlueprint<BlueprintFeature>(vanillaGuid);
            var targetBp = vanillaBp ?? fallbackWhenMissing;
            if (targetBp == null)
                return null;

            string grantedGuid = targetBp.AssetGuid.ToString();
            if (blockDuplicateSelfGrant && ledgerPart.HasNonCompensatedGrant(grantedGuid, school, weaponCat))
            {
                return null;
            }

            FeatureParam param = null;
            if (school.HasValue) param = new FeatureParam(school.Value);
            else if (weaponCat.HasValue) param = new FeatureParam(weaponCat.Value);

            bool alreadyOwned = unit.GetFeature(targetBp, param) != null;
            if (alreadyOwned)
            {
                var compBp = isCaster
                    ? (MechV3BlueprintFactory.LegacyCompCasterFeature ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Caster))
                    : (MechV3BlueprintFactory.LegacyCompMartialFeature ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Martial));

                if (compBp != null)
                {
                    unit.AddFact(compBp);
                }

                MarkLedger(unit, ledgerGuid);
                ledgerPart.Upsert(new MechLedgerEntry
                {
                    LedgerGuid = ledgerGuid,
                    GrantedGuid = grantedGuid,
                    HasSchool = school.HasValue,
                    School = school.GetValueOrDefault(),
                    HasWeaponCat = weaponCat.HasValue,
                    WeaponCat = weaponCat.GetValueOrDefault(),
                    WasCompensated = true,
                    IsCaster = isCaster,
                    LabelZh = labelZh
                });

                string compLabel = isCaster
                    ? "奥术冗余补偿（施法者等级与法术难度等级各加 1、法术穿透加 2）"
                    : "战备冗余补偿（攻击与防御等级各加 2、伤害加 3、最大生命值加 20）";
                string note = $"{unit.CharacterName} 早已掌握「{labelZh}」，冗余算力已自动转化为一层{compLabel}。";
                PostCombatLog($"[纽玫瑞亚义体终端] {note}", new Color(0.95f, 0.85f, 0.45f));
                return note;
            }

            BlueprintHelper.GrantFeatureBypassPrerequisites(unit, targetBp, param);
            MarkLedger(unit, ledgerGuid);
            ledgerPart.Upsert(new MechLedgerEntry
            {
                LedgerGuid = ledgerGuid,
                GrantedGuid = grantedGuid,
                HasSchool = school.HasValue,
                School = school.GetValueOrDefault(),
                HasWeaponCat = weaponCat.HasValue,
                WeaponCat = weaponCat.GetValueOrDefault(),
                WasCompensated = false,
                IsCaster = isCaster,
                LabelZh = labelZh
            });

            string grantNote = $"{unit.CharacterName} 习得了「{labelZh}」。";
            PostCombatLog($"[纽玫瑞亚义体终端] {grantNote}", new Color(0.55f, 0.9f, 0.75f));
            return grantNote;
        }

        public static bool GrantMetamagicChoice(
            UnitEntityData unit,
            int slotIndex,
            string choiceGuid,
            SpellSchool? school,
            out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (!HasFeatureGuid(unit, ModGuids.MechV3.Imp_MetamagicCoproc_Feature))
            {
                msg = "尚未植入「奥术超魔协处理器」。";
                return false;
            }

            int lv = unit.Progression?.CharacterLevel ?? 1;
            string ledger;
            SpellSchool? actualSchool = null;
            string label;

            switch (slotIndex)
            {
                case 1:
                    ledger = LedgerGuids.Metamagic_Slot1;
                    label = FindVanillaName(MechImplantCatalog.MetamagicFeats, choiceGuid);
                    break;
                case 2:
                    ledger = LedgerGuids.Metamagic_Slot2;
                    label = FindVanillaName(MechImplantCatalog.FavoriteMetamagics, choiceGuid);
                    break;
                case 3:
                    if (lv < 9) { msg = "当角色等级达到 9 级时，方可解锁此项法术专攻选择。"; return false; }
                    if (!school.HasValue) { msg = "请选择一个法术学派。"; return false; }
                    ledger = LedgerGuids.Metamagic_Slot3;
                    choiceGuid = ModGuids.VanillaV3.SpellFocusMythicFeat;
                    actualSchool = school.Value;
                    label = $"法术专攻（神话：{GetSchoolNameZh(school.Value)}）";
                    break;
                case 4:
                    if (lv < 13) { msg = "当角色等级达到 13 级时，方可解锁第二项偏好超魔选择。"; return false; }
                    ledger = LedgerGuids.Metamagic_Slot4;
                    label = FindVanillaName(MechImplantCatalog.FavoriteMetamagics, choiceGuid);
                    break;
                case 5:
                    if (lv < 13) { msg = "当角色等级达到 13 级时，方可解锁第二项法术专攻选择。"; return false; }
                    if (!school.HasValue) { msg = "请选择一个法术学派。"; return false; }
                    ledger = LedgerGuids.Metamagic_Slot5;
                    choiceGuid = ModGuids.VanillaV3.SpellFocusMythicFeat;
                    actualSchool = school.Value;
                    label = $"法术专攻（神话：{GetSchoolNameZh(school.Value)}）";
                    break;
                default:
                    msg = "无效的协处理器选项目标。";
                    return false;
            }

            if (HasLedger(unit, ledger))
            {
                msg = "此项协处理器能力已完成选择。";
                return false;
            }

            var ledgerPart = unit.Ensure<UnitPartMechAscensionLedger>();
            if (ledgerPart.HasNonCompensatedGrant(choiceGuid, actualSchool, null))
            {
                msg = $"「{label}」已由义体回路授予，请选择其他未重复项目。";
                return false;
            }

            string note = TryGrantVanillaOrCompensate(unit, choiceGuid, actualSchool, null, ledger, isCaster: true, label, blockDuplicateSelfGrant: true);
            if (note == null)
            {
                msg = "未能授予所选能力，请确认选择是否有效。";
                return false;
            }
            RefreshUnitStaticStatsSafe(unit);
            msg = note;
            return true;
        }

        public static bool GrantServoArmChoice(UnitEntityData unit, int slotIndex, string choiceGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (!HasFeatureGuid(unit, ModGuids.MechV3.Imp_ServoArm_Feature))
            {
                msg = "尚未植入「伺服战斗机械臂」。";
                return false;
            }

            int lv = unit.Progression?.CharacterLevel ?? 1;
            string ledger;
            if (slotIndex == 1)
            {
                ledger = LedgerGuids.ServoArm_Slot1;
            }
            else if (slotIndex == 2)
            {
                if (lv < 11) { msg = "当角色等级达到 11 级时，方可解锁第二项战技专长选择。"; return false; }
                ledger = LedgerGuids.ServoArm_Slot2;
            }
            else
            {
                msg = "无效的机械臂选项目标。";
                return false;
            }

            if (HasLedger(unit, ledger))
            {
                msg = "此项机械臂专长已完成选择。";
                return false;
            }

            string label = FindVanillaName(MechImplantCatalog.ServoArmChoices, choiceGuid);
            var ledgerPart = unit.Ensure<UnitPartMechAscensionLedger>();
            if (ledgerPart.HasNonCompensatedGrant(choiceGuid, null, null))
            {
                msg = $"「{label}」已由义体回路授予，请选择同池内的另一项专长。";
                return false;
            }

            string note = TryGrantVanillaOrCompensate(unit, choiceGuid, null, null, ledger, isCaster: false, label, blockDuplicateSelfGrant: true);
            if (note == null)
            {
                msg = "未能授予所选神话专长。";
                return false;
            }
            RefreshUnitStaticStatsSafe(unit);
            msg = note;
            return true;
        }

        public static bool GrantVisualCortexChoice(UnitEntityData unit, int slotIndex, WeaponCategory category, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (!HasFeatureGuid(unit, ModGuids.MechV3.Imp_VisualCortex_Feature))
            {
                msg = "尚未植入「视觉皮层超算模块」。";
                return false;
            }

            int lv = unit.Progression?.CharacterLevel ?? 1;
            string ledger;
            string vanillaGuid;
            string catZh = WeaponGroupService.GetGroupDisplayNameZh(category);
            string label;

            if (slotIndex == 1)
            {
                ledger = LedgerGuids.VisualCortex_Slot1;
                vanillaGuid = ModGuids.VanillaV3.WeaponFocusMythicFeat;
                label = $"武器专攻（神话：{catZh}）";
            }
            else if (slotIndex == 2)
            {
                if (lv < 11) { msg = "当角色等级达到 11 级时，方可解锁「精通重击（神话）」选择。"; return false; }
                ledger = LedgerGuids.VisualCortex_Slot2;
                vanillaGuid = ModGuids.VanillaV3.ImprovedCriticalMythicFeat;
                label = $"精通重击（神话：{catZh}）";
            }
            else
            {
                msg = "无效的视觉皮层选项目标。";
                return false;
            }

            if (HasLedger(unit, ledger))
            {
                msg = "此项视觉皮层专长已完成选择。";
                return false;
            }

            var ledgerPart = unit.Ensure<UnitPartMechAscensionLedger>();
            if (HasNonCompensatedWeaponGroupGrant(ledgerPart, vanillaGuid, category))
            {
                msg = $"「{label}」所属武器分组已由义体回路授予，请选择其他武器分组。";
                return false;
            }

            string note = TryGrantVanillaOrCompensate(unit, vanillaGuid, null, category, ledger, isCaster: false, label, blockDuplicateSelfGrant: true);
            if (note == null)
            {
                msg = "未能授予所选武器神话专长。";
                return false;
            }
            RefreshUnitStaticStatsSafe(unit);
            msg = note;
            return true;
        }

        public static bool GrantMithralPlatingChoice(UnitEntityData unit, string choiceGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;
            if (!HasFeatureGuid(unit, ModGuids.MechV3.Imp_MithralPlating_Feature))
            {
                msg = "尚未植入「青凝钢骨架镀层」。";
                return false;
            }

            if (HasLedger(unit, LedgerGuids.MithralPlating_Slot1))
            {
                msg = "青凝钢骨架镀层的防护能力已完成选择。";
                return false;
            }

            string label = FindVanillaName(MechImplantCatalog.MithralPlatingChoices, choiceGuid);
            var ledgerPart = unit.Ensure<UnitPartMechAscensionLedger>();
            if (ledgerPart.HasNonCompensatedGrant(choiceGuid, null, null))
            {
                msg = $"「{label}」已由义体回路授予，请选择其他项。";
                return false;
            }

            string note = TryGrantVanillaOrCompensate(unit, choiceGuid, null, null, LedgerGuids.MithralPlating_Slot1, isCaster: false, label, blockDuplicateSelfGrant: true);
            if (note == null)
            {
                msg = "未能授予所选神话防护能力。";
                return false;
            }
            RefreshUnitStaticStatsSafe(unit);
            msg = note;
            return true;
        }

        // =====================================================================
        // 自动等级同步、洗点恢复与待自选数量统计
        // =====================================================================
        public static void SyncPartyImplantProgression()
        {
            var all = Game.Instance?.Player?.AllCharacters;
            if (all == null) return;

            foreach (var u in all)
            {
                if (u == null || u.IsPet || u.IsSummoned())
                    continue;
                SyncUnitImplantProgressionInternal(u);
            }
        }

        public static void SyncUnitImplantProgression(UnitEntityData unit)
        {
            if (unit == null || unit.IsPet || unit.IsSummoned())
                return;
            SyncUnitImplantProgressionInternal(unit);
        }

        public static void HandleUnitAfterRespec(UnitEntityData unit)
        {
            if (unit == null || unit.IsPet || unit.IsSummoned())
                return;

            EnsureBaseNeuralToggles(unit);

            var ledgerPart = unit.Get<UnitPartMechAscensionLedger>();
            if (ledgerPart?.Entries != null && ledgerPart.Entries.Count > 0)
            {
                var snapshot = new List<MechLedgerEntry>(ledgerPart.Entries.Count);
                for (int i = 0; i < ledgerPart.Entries.Count; i++)
                {
                    if (ledgerPart.Entries[i] != null)
                        snapshot.Add(ledgerPart.Entries[i].Clone());
                }

                // 清空旧记账 Fact 与补偿层数，再按洗点后的新原生专长状态重跑授予/补偿
                foreach (var ledgerGuid in LedgerGuids.All)
                    RemoveFeatureIfHas(unit, ledgerGuid);
                RemoveAllRanks(unit, BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Caster));
                RemoveAllRanks(unit, BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Martial));
                ledgerPart.ClearAll();

                for (int i = 0; i < snapshot.Count; i++)
                {
                    var e = snapshot[i];
                    SpellSchool? sch = e.HasSchool ? (SpellSchool?)e.School : null;
                    WeaponCategory? wc = e.HasWeaponCat ? (WeaponCategory?)e.WeaponCat : null;
                    TryGrantVanillaOrCompensate(unit, e.GrantedGuid, sch, wc, e.LedgerGuid, e.IsCaster, e.LabelZh ?? e.GrantedGuid, blockDuplicateSelfGrant: false);
                }

                Main.Log($"[MechSurgeryService] 洗点后已依据持久化账本为 {unit.CharacterName} 重同步 {snapshot.Count} 条植入物专长/补偿记录。");
            }

            SyncUnitImplantProgressionInternal(unit);
            RefreshUnitStaticStatsSafe(unit);
            Components.NeuralLinkV3SyncHelper.SyncParty();
        }

        private static string SyncUnitImplantProgressionInternal(UnitEntityData unit)
        {
            if (unit == null) return null;
            int lv = unit.Progression?.CharacterLevel ?? 1;
            var notes = new List<string>();

            // 1. 星舰奥能电容器（Lv1/9/13）
            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_Capacitor_Feature))
            {
                TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.AbundantCasting, null, null, LedgerGuids.Capacitor_Lv1, true, "充裕施法", false));
                if (lv >= 9)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.AbundantCastingImproved, null, null, LedgerGuids.Capacitor_Lv9, true, "精通充裕施法", false));
                if (lv >= 13)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.AbundantCastingGreater, null, null, LedgerGuids.Capacitor_Lv13, true, "高等充裕施法", false));
            }

            // 2. 时序稳态记忆核（Lv1/10/13）
            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_MemoryCore_Feature))
            {
                TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.EnduringSpells, null, null, LedgerGuids.MemoryCore_Lv1, true, "持久法术", false));
                if (lv >= 10)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.EnduringSpellsGreater, null, null, LedgerGuids.MemoryCore_Lv10, true, "高等持久法术", false));
                if (lv >= 13)
                {
                    var fallback = MechV3BlueprintFactory.SupremeEnduringFallbackFeature
                                   ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_SupremeEnduringFallback);
                    TryAddNote(notes, TryGrantVanillaOrCompensate(
                        unit,
                        ModGuids.VanillaV3.WorldCrawl_SupremeEnduringSpells,
                        null, null,
                        LedgerGuids.MemoryCore_Lv13,
                        true,
                        "至高持久法术",
                        false,
                        fallback));
                }
            }

            // 3. 智能弹道链路（Lv1/9/13）
            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_SmartBallistics_Feature))
            {
                TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.RapidShotMythicFeat, null, null, LedgerGuids.SmartBallistics_Lv1, false, "快速射击（神话）", false));
                if (lv >= 9)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.RangedCleave, null, null, LedgerGuids.SmartBallistics_Lv9, false, "分裂射击", false));
                if (lv >= 13)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.DeadlyAimMythicFeat, null, null, LedgerGuids.SmartBallistics_Lv13, false, "致命瞄准（神话）", false));
            }

            // 4. 反射神经协同器（Lv1/10）
            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_ReflexSynergy_Feature))
            {
                TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.ImprovedInitiativeMythicFeat, null, null, LedgerGuids.ReflexSynergy_Lv1, false, "精通先攻（神话）", false));
                if (lv >= 10)
                    TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.EverReady, null, null, LedgerGuids.ReflexSynergy_Lv10, false, "常备不怠", false));
            }

            // 5. 备用纳米心脏（Lv8）
            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_NaniteHeart_Feature) && lv >= 8)
            {
                TryAddNote(notes, TryGrantVanillaOrCompensate(unit, ModGuids.VanillaV3.LastStand, null, null, LedgerGuids.NaniteHeart_Lv8, false, "屹立不倒", false));
            }

            return notes.Count > 0 ? string.Join(" ", notes) : null;
        }

        public static int GetPendingChoiceCount(UnitEntityData unit)
        {
            if (unit == null) return 0;
            int lv = unit.Progression?.CharacterLevel ?? 1;
            int count = 0;

            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_MetamagicCoproc_Feature))
            {
                if (!HasLedger(unit, LedgerGuids.Metamagic_Slot1)) count++;
                if (!HasLedger(unit, LedgerGuids.Metamagic_Slot2)) count++;
                if (lv >= 9 && !HasLedger(unit, LedgerGuids.Metamagic_Slot3)) count++;
                if (lv >= 13 && !HasLedger(unit, LedgerGuids.Metamagic_Slot4)) count++;
                if (lv >= 13 && !HasLedger(unit, LedgerGuids.Metamagic_Slot5)) count++;
            }

            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_ServoArm_Feature))
            {
                if (!HasLedger(unit, LedgerGuids.ServoArm_Slot1)) count++;
                if (lv >= 11 && !HasLedger(unit, LedgerGuids.ServoArm_Slot2)) count++;
            }

            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_VisualCortex_Feature))
            {
                if (!HasLedger(unit, LedgerGuids.VisualCortex_Slot1)) count++;
                if (lv >= 11 && !HasLedger(unit, LedgerGuids.VisualCortex_Slot2)) count++;
            }

            if (HasFeatureGuid(unit, ModGuids.MechV3.Imp_MithralPlating_Feature))
            {
                if (!HasLedger(unit, LedgerGuids.MithralPlating_Slot1)) count++;
            }

            return count;
        }

        // =====================================================================
        // 老档迁移、补发道具与局部重置
        // =====================================================================
        public static int MigrateLegacyUnit(UnitEntityData unit)
        {
            if (unit == null) return 0;
            int removed = 0;

            var legacyTiers = MechRankHelper.GetLegacyTierFeatures();
            if (legacyTiers != null)
            {
                foreach (var feat in legacyTiers)
                {
                    if (feat != null && unit.HasFact(feat))
                    {
                        unit.RemoveFact(feat);
                        removed++;
                    }
                }
            }

            string[] legacyBuffs =
            {
                ModGuids.Mech.NaniteOverclock_Buff,
                ModGuids.Mech.DivinityMatrix_Buff,
                ModGuids.Mech.Proto_Adamantine_Buff,
                ModGuids.Mech.Proto_Inubrix_Buff,
                ModGuids.Mech.Proto_SiccatiteHot_Buff,
                ModGuids.Mech.Proto_SiccatiteCold_Buff,
                ModGuids.Mech.Proto_Djezet_Buff,
                ModGuids.Mech.Proto_Noqual_Buff,
                ModGuids.Mech.Proto_Abysium_Buff,
                ModGuids.Mech.Proto_Abysium_EnemyDebuff,
                ModGuids.Mech.Proto_Horacalcum_Buff,
                ModGuids.Mech.Proto_Horacalcum_OverloadBuff,
                ModGuids.Mech.NeuralLink_Offense_Buff,
                ModGuids.Mech.NeuralLink_Defense_Buff,
                ModGuids.Mech.NeuralLink_AllyOffense_Buff,
                ModGuids.Mech.NeuralLink_AllyDefense_Buff,
                ModGuids.Mech.ForceField_Buff,
                ModGuids.MechV3.Imp_ForceField_Buff,
                ModGuids.Mech.PlasmaOverload_WeaponBuff
            };

            foreach (var guid in legacyBuffs)
            {
                if (RemoveBuffIfHas(unit, guid))
                    removed++;
            }

            string[] legacyToggles =
            {
                ModGuids.Mech.NaniteOverclock_EndlessToggle,
                ModGuids.Mech.Proto_Adamantine_Toggle,
                ModGuids.Mech.Proto_Inubrix_Toggle,
                ModGuids.Mech.Proto_SiccatiteHot_Toggle,
                ModGuids.Mech.Proto_SiccatiteCold_Toggle,
                ModGuids.Mech.Proto_Djezet_Toggle,
                ModGuids.Mech.Proto_Noqual_Toggle,
                ModGuids.Mech.Proto_Abysium_Toggle,
                ModGuids.Mech.Proto_Horacalcum_Toggle,
                ModGuids.Mech.NeuralLink_Offense_Toggle,
                ModGuids.Mech.NeuralLink_Defense_Toggle,
                ModGuids.Mech.ForceField_Toggle
            };

            foreach (var guid in legacyToggles)
            {
                var abil = BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(guid);
                if (abil != null && unit.HasFact(abil))
                {
                    unit.RemoveFact(abil);
                    removed++;
                }
            }

            string[] legacyAbilities =
            {
                ModGuids.Mech.NaniteOverclock_Ability,
                ModGuids.Mech.DivinityMatrix_Ability,
                ModGuids.Mech.Proto_Horacalcum_OverloadAbility,
                ModGuids.Mech.PlasmaOverload_ParentAbility,
                ModGuids.Mech.PlasmaOverload_WeaponAbility,
                ModGuids.Mech.PlasmaOverload_RayAbility
            };

            foreach (var guid in legacyAbilities)
            {
                var abil = BlueprintHelper.GetBlueprint<BlueprintAbility>(guid);
                if (abil != null && unit.HasFact(abil))
                {
                    unit.RemoveFact(abil);
                    removed++;
                }
            }

            var resources = unit.Descriptor?.Resources;
            if (resources != null)
            {
                foreach (var guid in LegacyResources)
                {
                    var resource = BlueprintHelper.GetBlueprint<BlueprintAbilityResource>(guid);
                    if (resource == null || !resources.ContainsResource(resource)) continue;
                    resources.Remove(resource);
                    removed++;
                }
            }
            return removed;
        }

        private static readonly string[] LegacyResources =
        {
            ModGuids.Mech.NaniteOverclock_Resource,
            ModGuids.Mech.DivinityMatrix_Resource,
            ModGuids.Mech.Proto_Horacalcum_OverloadResource,
            ModGuids.Mech.PlasmaOverload_Resource
        };

        public static int MigrateLegacyParty()
        {
            var all = Game.Instance?.Player?.AllCharacters;
            if (all == null) return 0;

            int total = 0;
            foreach (var u in all)
            {
                if (u == null || u.IsPet || u.IsSummoned())
                    continue;
                int n = 0;
                if (!Main.TryStage("Legacy unit migration", () => n = MigrateLegacyUnit(u))) continue;
                if (n > 0)
                {
                    Main.Log($"[MechAscension] 已静默清理 {u.CharacterName} 身上的 {n} 项旧版 v0.2.0 残留。");
                    total += n;
                }
            }
            return total;
        }

        public static int GrantCoreAndLogbookToParty()
        {
            var inv = Game.Instance?.Player?.Inventory;
            if (inv == null) return 0;

            int added = 0;
            added += AddItemIfMissing(inv, ModGuids.MechV3.Item_ImplantLogbook);
            added += AddItemIfMissing(inv, ModGuids.MechV3.Item_ImplantCore);
            return added;
        }

        public static int GrantFirmwareByProgress()
        {
            var player = Game.Instance?.Player;
            var inv = player?.Inventory;
            var main = player?.MainCharacter.Value;
            if (inv == null || main == null) return 0;

            int chapter = player.Chapter;
            int mr = main.Progression?.MythicLevel ?? 0;
            int added = GrantCoreAndLogbookToParty();

            if (chapter >= 1 || mr >= 1)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_Firmware_1);
            if (chapter >= 2 || mr >= 2)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_Firmware_2);
            if (chapter >= 3 || mr >= 3)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_Firmware_3);
            if (chapter >= 3 || mr >= 4)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_Firmware_4);
            if (chapter >= 4 || mr >= 6)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_Firmware_5);
            if (chapter >= 4 || mr >= 7)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_AbyssFurnaceModule);
            if (chapter >= 5 || mr >= 8)
                added += AddItemIfMissing(inv, ModGuids.MechV3.Item_AstralStabilizer);

            return added;
        }

        /// <summary>
        /// 按武器分组检查持久化账本是否已亲授同组武器专长，避免重复授予。
        /// </summary>
        public static bool HasNonCompensatedWeaponGroupGrant(UnitPartMechAscensionLedger ledgerPart, string vanillaGuid, WeaponCategory category)
        {
            if (ledgerPart?.Entries == null || string.IsNullOrEmpty(vanillaGuid))
                return false;

            for (int i = 0; i < ledgerPart.Entries.Count; i++)
            {
                var e = ledgerPart.Entries[i];
                if (e == null || e.WasCompensated || !e.HasWeaponCat)
                    continue;
                if (!string.Equals(e.GrantedGuid, vanillaGuid, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (WeaponGroupService.AreInSameGroup(e.WeaponCat, category))
                    return true;
            }
            return false;
        }

        // =====================================================================
        // 非阶层校准项：按项付费卸载 API（脱战、免检定、精准回收单件账本）
        // =====================================================================
        public static bool CanUninstallImplantSingle(string implantGuid)
        {
            if (string.IsNullOrEmpty(implantGuid))
                return false;
            // 奥术超魔协处理器涉及普通超魔前置链与法术书，锁定单件卸载以防专长乱跳
            return !string.Equals(implantGuid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase);
        }

        private static bool SpendUninstallGold(int cost, out string msg)
        {
            if (cost <= 0 || Main.Settings.AllowFreeSurgeryCheat)
            {
                msg = string.Empty;
                return true;
            }

            var player = Game.Instance?.Player;
            if (player == null)
            {
                msg = "无法读取队伍资金。";
                return false;
            }

            if (player.Money < cost)
            {
                msg = $"队伍金币不足（需 {cost:N0} 金币，当前 {player.Money:N0} 金币）。";
                return false;
            }

            if (!player.SpendMoney(cost))
            {
                msg = "扣除拆装耗材费用失败。";
                return false;
            }

            msg = string.Empty;
            return true;
        }

        public static bool UninstallSkymetal(UnitEntityData unit, string skymetalGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;

            var entry = MechImplantCatalog.FindByGuid(skymetalGuid);
            if (entry == null || entry.Category != MechOptionCategory.Skymetal)
            {
                msg = "无效的天陨铁锻体。";
                return false;
            }

            if (!HasFeatureGuid(unit, skymetalGuid))
            {
                msg = $"{unit.CharacterName} 尚未铸入「{entry.NameZh}」。";
                return false;
            }

            if (!SpendUninstallGold(CostUninstallMinor, out msg))
                return false;

            RemoveFeatureIfHas(unit, skymetalGuid);
            if (string.Equals(skymetalGuid, ModGuids.MechV3.Sky_Noqual_Feature, StringComparison.OrdinalIgnoreCase))
            {
                RemoveBuffIfHas(unit, ModGuids.MechV3.Sky_Noqual_DispelBuff);
            }

            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 熔解卸除天陨铁「{entry.NameZh}」，现可重新铸入其他天陨铁锻体。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.95f, 0.78f, 0.45f));
            return true;
        }

        public static bool UninstallOperatingSystem(UnitEntityData unit, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;

            string installed = GetInstalledOsGuid(unit);
            if (string.IsNullOrEmpty(installed))
            {
                msg = $"{unit.CharacterName} 尚未载入核心操作系统。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(installed);
            if (!SpendUninstallGold(CostUninstallMajor, out msg))
                return false;

            RemoveFeatureIfHas(unit, installed);
            RemoveBuffIfHas(unit, ModGuids.MechV3.Os_HoracalcumAccel_Buff);
            RemoveBuffIfHas(unit, ModGuids.MechV3.Os_NaniteBerserk_Buff);

            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 卸载核心操作系统「{entry?.NameZh ?? installed}」，现可重选其他核心系统。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.65f, 0.85f, 0.95f));
            return true;
        }

        public static bool UninstallCapstone(UnitEntityData unit, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;

            string installed = GetInstalledCapstoneGuid(unit);
            if (string.IsNullOrEmpty(installed))
            {
                msg = $"{unit.CharacterName} 尚未启封终极飞升核心。";
                return false;
            }

            var entry = MechImplantCatalog.FindByGuid(installed);
            if (!SpendUninstallGold(CostUninstallMajor, out msg))
                return false;

            RemoveFeatureIfHas(unit, installed);
            RemoveBuffIfHas(unit, ModGuids.MechV3.DivinityMatrixV3_AuraBuff);
            RemoveBuffIfHas(unit, ModGuids.MechV3.DivinityMatrixV3_Peak3RoundBuff);

            // 保留五阶附赠的钢铁神格，同步刷新神经网与静态属性
            Components.NeuralLinkV3SyncHelper.SyncParty();
            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 卸除终极飞升核心「{entry?.NameZh ?? installed}」，现可重选其他终极核心。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(1.0f, 0.85f, 0.45f));
            return true;
        }

        public static bool UninstallAct4Branch(UnitEntityData unit, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;

            if (MechRankHelper.HasAct5Harmony(unit))
            {
                msg = $"{unit.CharacterName} 已完成终局「星渊同谐」合流升华，无法再单独退回第 4 章歧路分支。";
                return false;
            }

            bool hasAbyss = MechRankHelper.HasAct4Abyss(unit);
            bool hasStarship = MechRankHelper.HasAct4Starship(unit);
            if (!hasAbyss && !hasStarship)
            {
                msg = $"{unit.CharacterName} 尚未择定第 4 章歧路分支。";
                return false;
            }

            if (!SpendUninstallGold(CostUninstallMajor, out msg))
                return false;

            string branchName = hasAbyss ? "深渊血肉超频" : "星舰稳态校准";
            RemoveFeatureIfHas(unit, ModGuids.MechV3.Act4_AbyssOverclock_Feature);
            RemoveFeatureIfHas(unit, ModGuids.MechV3.Act4_StarshipCalib_Feature);
            RemoveBuffIfHas(unit, ModGuids.MechV3.Buff_Act4_Abyss_Madness);
            RemoveBuffIfHas(unit, ModGuids.VanillaV3.SongOfDiscordEnragedBuff);

            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 卸除歧路分支「{branchName}」，现可重新择定第 4 章路线。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.85f, 0.72f, 0.98f));
            return true;
        }

        public static bool UninstallImplant(UnitEntityData unit, string implantGuid, out string msg)
        {
            if (!CheckNotInCombat(out msg)) return false;
            if (!CheckUnitAlive(unit, out msg)) return false;

            var entry = MechImplantCatalog.FindByGuid(implantGuid);
            if (entry == null || entry.Category != MechOptionCategory.Implant)
            {
                msg = "无效的赛博植入物。";
                return false;
            }

            if (!CanUninstallImplantSingle(implantGuid))
            {
                msg = "「奥术超魔协处理器」涉及普通超魔前置链与法术书配置，为防专长异常不支持单件卸载；如需改换，请使用左下角维护工具执行整套重置。";
                return false;
            }

            if (!HasFeatureGuid(unit, implantGuid))
            {
                msg = $"{unit.CharacterName} 尚未植入「{entry.NameZh}」。";
                return false;
            }

            if (!SpendUninstallGold(CostUninstallMinor, out msg))
                return false;

            RemoveFeatureIfHas(unit, implantGuid);

            // 清理纯自定义植入物的对应 Buff
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ForceField_Feature, StringComparison.OrdinalIgnoreCase))
                RemoveBuffIfHas(unit, ModGuids.MechV3.Imp_ForceField_Buff);
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_AdrenalinePump_Feature, StringComparison.OrdinalIgnoreCase))
                RemoveBuffIfHas(unit, ModGuids.MechV3.Imp_AdrenalinePump_Buff);
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MemoryCore_Feature, StringComparison.OrdinalIgnoreCase))
                RemoveFeatureIfHas(unit, ModGuids.MechV3.Feat_SupremeEnduringFallback);

            // 精准回收仅归属该植入物的账本记录（亲授回收蓝图，补偿扣减 1 层，绝不动原生专长）
            string[] ownedLedgers = GetOwnedLedgerGuidsForImplant(implantGuid);
            if (ownedLedgers.Length > 0)
            {
                var ledgerPart = unit.Get<UnitPartMechAscensionLedger>();
                for (int i = 0; i < ownedLedgers.Length; i++)
                {
                    string lg = ownedLedgers[i];
                    var rec = ledgerPart?.FindByLedger(lg);
                    if (rec != null)
                    {
                        if (!rec.WasCompensated && !string.IsNullOrEmpty(rec.GrantedGuid))
                        {
                            var grantedBp = BlueprintHelper.GetBlueprint<BlueprintFeature>(rec.GrantedGuid);
                            if (grantedBp != null)
                            {
                                var param = rec.BuildParam();
                                if (unit.GetFeature(grantedBp, param) != null)
                                    unit.Descriptor.RemoveFact(grantedBp, param);
                            }
                        }
                        else if (rec.WasCompensated)
                        {
                            var compBp = rec.IsCaster
                                ? (MechV3BlueprintFactory.LegacyCompCasterFeature ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Caster))
                                : (MechV3BlueprintFactory.LegacyCompMartialFeature ?? BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Martial));
                            if (compBp != null && unit.HasFact(compBp))
                                unit.RemoveFact(compBp);
                        }
                        ledgerPart.Entries?.Remove(rec);
                    }
                    RemoveFeatureIfHas(unit, lg);
                }
            }

            RefreshUnitStaticStatsSafe(unit);
            msg = $"已为 {unit.CharacterName} 摘除赛博植入物「{entry.NameZh}」并精准回收关联回路，现可重新植入其他模块。";
            PostCombatLog($"[纽玫瑞亚义体终端] {msg}", new Color(0.60f, 0.88f, 0.96f));
            return true;
        }

        private static string[] GetOwnedLedgerGuidsForImplant(string implantGuid)
        {
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_Capacitor_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.Capacitor_Lv1, LedgerGuids.Capacitor_Lv9, LedgerGuids.Capacitor_Lv13 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MemoryCore_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.MemoryCore_Lv1, LedgerGuids.MemoryCore_Lv10, LedgerGuids.MemoryCore_Lv13 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_SmartBallistics_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.SmartBallistics_Lv1, LedgerGuids.SmartBallistics_Lv9, LedgerGuids.SmartBallistics_Lv13 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ReflexSynergy_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.ReflexSynergy_Lv1, LedgerGuids.ReflexSynergy_Lv10 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_NaniteHeart_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.NaniteHeart_Lv8 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.ServoArm_Slot1, LedgerGuids.ServoArm_Slot2 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.VisualCortex_Slot1, LedgerGuids.VisualCortex_Slot2 };
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MithralPlating_Feature, StringComparison.OrdinalIgnoreCase))
                return new[] { LedgerGuids.MithralPlating_Slot1 };
            return Array.Empty<string>();
        }

        /// <summary>
        /// 局部重置指定角色的机械飞升 v3.1 全部特性、Buff、补偿与记账标记。
        /// 精准回收账本中“仅机飞亲授（WasCompensated == false）”的原版专长，
        /// 绝不删除玩家原生习得的任何原版神话能力或专长。
        /// </summary>
        public static string ResetUnitMechAscension(UnitEntityData unit)
        {
            if (!CheckNotInCombat(out string combatMsg)) return combatMsg;
            if (!CheckUnitAlive(unit, out string aliveMsg)) return aliveMsg;
            int removed = 0;

            // 1. 精准回收账本记录中由机飞亲授的原版专长（绝不碰原生已学专长）
            var ledgerPart = unit.Get<UnitPartMechAscensionLedger>();
            if (ledgerPart?.Entries != null)
            {
                for (int i = 0; i < ledgerPart.Entries.Count; i++)
                {
                    var e = ledgerPart.Entries[i];
                    if (e == null || e.WasCompensated || string.IsNullOrEmpty(e.GrantedGuid))
                        continue;

                    var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(e.GrantedGuid);
                    if (bp == null) continue;
                    var param = e.BuildParam();
                    if (unit.GetFeature(bp, param) != null)
                    {
                        unit.Descriptor.RemoveFact(bp, param);
                        removed++;
                    }
                }
                ledgerPart.ClearAll();
            }

            // 2. 移除所有 v3 里程碑、钢铁神格、第 4/5 章、补偿与自研附属特性
            string[] coreFeatures =
            {
                ModGuids.MechV3.Feat_ImplantSystem_Base,
                ModGuids.MechV3.Feat_MechTier_1,
                ModGuids.MechV3.Feat_MechTier_2,
                ModGuids.MechV3.Feat_MechTier_3,
                ModGuids.MechV3.Feat_MechTier_4,
                ModGuids.MechV3.Feat_MechTier_5,
                ModGuids.MechV3.Feat_IronGodhood,
                ModGuids.MechV3.Act4_AbyssOverclock_Feature,
                ModGuids.MechV3.Act4_StarshipCalib_Feature,
                ModGuids.MechV3.Act5_AstralHarmony_Feature,
                ModGuids.MechV3.Act5_Imprint_Abyss_Feature,
                ModGuids.MechV3.Act5_Imprint_Starship_Feature,
                ModGuids.MechV3.Feat_FavoriteMetamagicCompletelyNormal,
                ModGuids.MechV3.Feat_SupremeEnduringFallback
            };
            foreach (var guid in coreFeatures)
                if (RemoveFeatureIfHas(unit, guid)) removed++;

            var casterComp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Caster);
            var martialComp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_LegacyComp_Martial);
            removed += RemoveAllRanks(unit, casterComp);
            removed += RemoveAllRanks(unit, martialComp);

            foreach (var os in MechImplantCatalog.OperatingSystems)
                if (RemoveFeatureIfHas(unit, os.Guid)) removed++;
            foreach (var sky in MechImplantCatalog.Skymetals)
                if (RemoveFeatureIfHas(unit, sky.Guid)) removed++;
            foreach (var imp in MechImplantCatalog.Implants)
                if (RemoveFeatureIfHas(unit, imp.Guid)) removed++;
            foreach (var cap in MechImplantCatalog.Capstones)
                if (RemoveFeatureIfHas(unit, cap.Guid)) removed++;

            foreach (var ledger in LedgerGuids.All)
                if (RemoveFeatureIfHas(unit, ledger)) removed++;

            string[] v3Buffs =
            {
                ModGuids.MechV3.Buff_RejectionFatigue,
                ModGuids.MechV3.NeuralV3_Offense_Buff,
                ModGuids.MechV3.NeuralV3_Offense_AllyBuff,
                ModGuids.MechV3.NeuralV3_Defense_Buff,
                ModGuids.MechV3.NeuralV3_Defense_AllyBuff,
                ModGuids.MechV3.NeuralV3_Compute_Buff,
                ModGuids.MechV3.NeuralV3_Compute_AllyBuff,
                ModGuids.MechV3.Os_HoracalcumAccel_Buff,
                ModGuids.MechV3.Os_NaniteBerserk_Buff,
                ModGuids.MechV3.Sky_Noqual_DispelBuff,
                ModGuids.MechV3.Imp_ForceField_Buff,
                ModGuids.MechV3.Imp_AdrenalinePump_Buff,
                ModGuids.MechV3.DivinityMatrixV3_AuraBuff,
                ModGuids.MechV3.DivinityMatrixV3_Peak3RoundBuff,
                ModGuids.MechV3.Buff_AbyssEmberKill,
                ModGuids.MechV3.Buff_Act4_Abyss_Madness,
                ModGuids.MechV3.Buff_Act5_Round1NoAoO,
                ModGuids.VanillaV3.SongOfDiscordEnragedBuff
            };
            foreach (var guid in v3Buffs)
                if (RemoveBuffIfHas(unit, guid)) removed++;

            string[] v3Toggles =
            {
                ModGuids.MechV3.NeuralV3_Offense_Toggle,
                ModGuids.MechV3.NeuralV3_Defense_Toggle,
                ModGuids.MechV3.NeuralV3_Compute_Toggle
            };
            foreach (var guid in v3Toggles)
            {
                var t = BlueprintHelper.GetBlueprint<BlueprintActivatableAbility>(guid);
                if (t != null && unit.HasFact(t))
                {
                    unit.RemoveFact(t);
                    removed++;
                }
            }

            Components.NeuralLinkV3SyncHelper.SyncParty();
            RefreshUnitStaticStatsSafe(unit);
            return $"已重置 {unit.CharacterName} 的全部义体配置（共移除 {removed} 项回路与相关专长，角色原有的神话能力与专长均完整保留）。";
        }

        // =====================================================================
        // 内部辅助
        // =====================================================================
        private static int AddItemIfMissing(Kingmaker.Items.ItemsCollection inv, string itemGuid)
        {
            var item = BlueprintHelper.GetBlueprint<BlueprintItem>(itemGuid);
            if (item == null || inv.Contains(item))
                return 0;
            inv.Add(item);
            return 1;
        }

        private static bool HasFeatureGuid(UnitEntityData unit, string guid)
        {
            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            return bp != null && unit.HasFact(bp);
        }

        private static bool RemoveFeatureIfHas(UnitEntityData unit, string guid)
        {
            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            if (bp != null && unit.HasFact(bp))
            {
                unit.RemoveFact(bp);
                return true;
            }
            return false;
        }

        private static int RemoveAllRanks(UnitEntityData unit, BlueprintFeature bp)
        {
            if (unit == null || bp == null) return 0;
            int count = 0;
            int guard = 32;
            while (unit.HasFact(bp) && guard-- > 0)
            {
                unit.RemoveFact(bp);
                count++;
            }
            return count;
        }

        private static bool RemoveBuffIfHas(UnitEntityData unit, string guid)
        {
            var bp = BlueprintHelper.GetBlueprint<BlueprintBuff>(guid);
            if (bp != null && unit.Buffs != null && unit.Buffs.HasFact(bp))
            {
                unit.Buffs.RemoveFact(bp);
                return true;
            }
            return false;
        }

        private static void TryAddNote(List<string> notes, string note)
        {
            if (!string.IsNullOrEmpty(note))
                notes.Add(note);
        }

        private static string FindVanillaName(VanillaChoiceEntry[] list, string guid)
        {
            for (int i = 0; i < list.Length; i++)
            {
                if (string.Equals(list[i].Guid, guid, StringComparison.OrdinalIgnoreCase))
                    return list[i].NameZh;
            }
            return guid;
        }

        public static string GetSchoolNameZh(SpellSchool school)
        {
            for (int i = 0; i < MechImplantCatalog.SpellSchools.Length; i++)
                if (MechImplantCatalog.SpellSchools[i].School == school)
                    return MechImplantCatalog.SpellSchools[i].NameZh;
            return school.ToString();
        }

        public static string GetWeaponCategoryNameZh(WeaponCategory category)
        {
            for (int i = 0; i < MechImplantCatalog.WeaponCategories.Length; i++)
                if (MechImplantCatalog.WeaponCategories[i].Category == category)
                    return MechImplantCatalog.WeaponCategories[i].NameZh;
            return category.ToString();
        }

        public static string ToRoman(int value)
        {
            switch (value)
            {
                case 0: return "0";
                case 1: return "I";
                case 2: return "II";
                case 3: return "III";
                case 4: return "IV";
                case 5: return "V";
                default: return value.ToString();
            }
        }
    }
}
