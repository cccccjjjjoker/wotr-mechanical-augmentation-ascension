using UnityModManagerNet;

namespace DCE
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool EnableNumerianAugments = true;
        public bool InjectBooksIntoChests = true;

        // 机械飞升副神话道途模块（第一期主干）
        public bool EnableMechAscension = true;
        public bool EnableMechProgressionInjection = true; // 方式 B：新档原生注入神话道途升级树
        public bool EnableMechAutoSync = true;             // 方式 A：老档/切图/传奇自动幂等同步
        public bool EnableMechForCompanions = true;        // 同步为队友神话进度树补上机械飞升（直直的三条轴）

        // 机械飞升 v3.1+ 新增配置
        public bool EnableMechLootInjection = true;        // 在序章至第 5 章探索点投放固件与遗物道具
        public bool EnableMechRightAxisDisplay = true;     // 在神话道途页最右侧独立纵轴动态展示机飞节点
        public bool EnableMechSubAxisDisplay = true;       // 在神话道途页主纵轴紧邻左侧按需展开天陨铁与第 4 枚植入物副纵轴
        public bool EnableMechServiceTab = true;           // 在顶部原生服务栏（神话道途与法术书之间）插入「义体改造」页签
        public bool EnableBuiltInWeaponGroups = true;      // 未检测到 WeaponFocusPlus 时，启用内置轻量武器分组匹配（装有 WFP 时自动让权）
        public bool AllowFreeSurgeryCheat = false;         // 测试/便利开关：允许跳过检定与耗材费用直接完成改造

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}
