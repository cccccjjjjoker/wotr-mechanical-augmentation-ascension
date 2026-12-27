using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Mechanics.Actions;

namespace DCE.Modules.MechAscension.Components
{
    /// <summary>
    /// v0.2.0 兼容占位组件：保留原类名防止旧档反序列化抛异常。
    /// v3.1 已迁移至 PlasmaEmitterPassiveComponent（CyberImplantComponents.cs）。
    /// </summary>
    public class PlasmaOverloadWeaponComponent : UnitBuffComponentDelegate
    {
    }

    /// <summary>
    /// v0.2.0 兼容占位 Action：保留原类名防止旧档反序列化抛异常。
    /// </summary>
    public class ContextActionPlasmaRayDamage : ContextAction
    {
        public override string GetCaption() => "Legacy Plasma Overload ray (no-op)";
        public override void RunAction() { }
    }

    /// <summary>
    /// v0.2.0 兼容占位 Action：保留原类名防止旧档反序列化抛异常。
    /// </summary>
    public class ContextActionApplyDivinityMatrixParty : ContextAction
    {
        public override string GetCaption() => "Legacy Divinity Overclock Matrix (no-op)";
        public override void RunAction() { }
    }
}
