using Kingmaker.Enums.Damage;
using Kingmaker.UnitLogic.Buffs.Components;

namespace DCE.Modules.MechAscension.Components
{
    /// <summary>
    /// v0.2.0 兼容占位基类：保留原类名及 ClearCache() 签名防止旧档反序列化或过渡调用报错。
    /// v3.1 已迁移至 SkymetalForgingComponents.cs。
    /// </summary>
    public abstract class SkymetalProtocolBase : UnitBuffComponentDelegate
    {
        public static void ClearCache() { }
    }

    public class AdamantineProtocolComponent : SkymetalProtocolBase { }

    public class InubrixProtocolComponent : SkymetalProtocolBase { }

    public class SiccatiteProtocolComponent : SkymetalProtocolBase
    {
        public DamageEnergyType EnergyType = DamageEnergyType.Fire;
    }

    public class DjezetProtocolComponent : SkymetalProtocolBase { }

    public class NoqualProtocolComponent : SkymetalProtocolBase { }

    public class AbysiumProtocolComponent : SkymetalProtocolBase { }

    public class AbysiumEnemyDebuffComponent : UnitBuffComponentDelegate { }

    public class HoracalcumProtocolComponent : SkymetalProtocolBase { }

    public class HoracalcumOverloadBuffComponent : UnitBuffComponentDelegate { }
}
