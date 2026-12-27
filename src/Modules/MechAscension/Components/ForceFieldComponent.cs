using Kingmaker.UnitLogic.Buffs.Components;

namespace DCE.Modules.MechAscension.Components
{
    /// <summary>
    /// v0.2.0 兼容占位组件：保留原类名防止旧档反序列化抛异常。
    /// v3.1 已迁移至 MicroForceFieldComponent（CyberImplantComponents.cs）。
    /// </summary>
    public class ForceFieldComponent : UnitBuffComponentDelegate
    {
        public int CurrentShield => 0;
    }
}
