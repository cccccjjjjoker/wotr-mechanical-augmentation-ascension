using Kingmaker;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.PubSubSystem;
using Kingmaker.UnitLogic.Class.LevelUp;
using DCE.Core;
using DCE.Modules.MechAscension.Components;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升 v3.1 事件驱动同步器（零每帧开销）。
    /// - OnAreaDidLoad：静默清理旧版 v0.2.0 残留、老档补发日志与核心、兜底神经网开关、同步植入物等级成长与静态属性、同步战术神经网 v3；
    /// - HandleUnitAfterLevelUp：按等级解锁原版蓝图、刷新静态属性并同步神经网；
    /// - HandleUnitChangedAfterRespec：依据持久化账本重同步洗点后的原版专长/冗余补偿与神经网；
    /// - HandleUnitJoinCombat / HandleUnitLeaveCombat：同步全队战术神经网 v3；
    /// - OnAreaBeginUnloading：清理运行时缓存。
    /// </summary>
    public sealed class MechAscensionSync :
        IAreaHandler,
        IUnitLevelUpHandler,
        IUnitChangedAfterRespecHandler,
        IUnitCombatHandler
    {
        private static MechAscensionSync _instance;

        public static void Register()
        {
            if (_instance != null)
                return;

            _instance = new MechAscensionSync();
            EventBus.Subscribe(_instance);
        }

        public void OnAreaBeginUnloading()
        {
            MechV3BlueprintFactory.ClearRuntimeCaches();
            SkymetalProtocolBase.ClearCache();
        }

        public void OnAreaDidLoad()
        {
            if (!Main.Settings.EnableMechAscension)
                return;

            int migrated = 0;
            Main.TryStage("Legacy party migration", () => migrated = MechSurgeryService.MigrateLegacyParty());
            Main.TryStage("Starting items", () =>
            {
                var area = Game.Instance?.CurrentlyLoadedArea;
                bool isPastPrologue = area != null && area.AssetGuid.ToString() != ModGuids.VanillaV3.Area_Prologue_Caves_1;
                if (migrated > 0 || (Main.Settings.EnableMechAutoSync && isPastPrologue))
                {
                    int added = MechSurgeryService.GrantCoreAndLogbookToParty();
                    if (added > 0)
                    {
                        Main.Log($"[MechAscensionSync] 已自动为老档补发 {added} 件启程道具（日志/植入网核心）。");
                    }
                }
            });
            Main.TryStage("Neural toggles", MechSurgeryService.EnsurePartyBaseNeuralToggles);
            Main.TryStage("Implant progression", MechSurgeryService.SyncPartyImplantProgression);
            Main.TryStage("Implant stats", MechSurgeryService.RefreshPartyStaticStats);
            Main.TryStage("Neural party buffs", NeuralLinkV3SyncHelper.SyncParty);
        }

        public void HandleUnitBeforeLevelUp(UnitEntityData unit) { }

        public void HandleUnitAfterLevelUp(UnitEntityData unit, LevelUpController controller)
        {
            if (!Main.Settings.EnableMechAscension)
                return;

            MechSurgeryService.EnsureBaseNeuralToggles(unit);
            MechSurgeryService.SyncUnitImplantProgression(unit);
            MechSurgeryService.RefreshUnitStaticStatsSafe(unit);
            NeuralLinkV3SyncHelper.SyncParty();
        }

        public void HandleUnitChangedAfterRespec(UnitEntityData unit)
        {
            if (!Main.Settings.EnableMechAscension || unit == null || unit.IsPet || unit.IsSummoned())
                return;

            MechSurgeryService.HandleUnitAfterRespec(unit);
        }

        public void HandleUnitJoinCombat(UnitEntityData unit)
        {
            if (unit != null && unit.IsPlayerFaction && Main.Settings.EnableMechAscension)
            {
                NeuralLinkV3SyncHelper.SyncParty();
            }
        }

        public void HandleUnitLeaveCombat(UnitEntityData unit)
        {
            if (unit != null && unit.IsPlayerFaction && Main.Settings.EnableMechAscension)
            {
                NeuralLinkV3SyncHelper.SyncParty();
            }
        }

        /// <summary>
        /// 兼容桥接方法：供旧版组件文件安全调用。
        /// </summary>
        public static void SyncTacticalNeuralLinkParty()
        {
            NeuralLinkV3SyncHelper.SyncParty();
        }

        /// <summary>
        /// 兼容桥接方法：返回 0（旧版神经网已迁移至 NeuralLinkV3SyncHelper）。
        /// </summary>
        public static int GetActiveNeuralLinkTier(bool isOffense)
        {
            return 0;
        }
    }
}
