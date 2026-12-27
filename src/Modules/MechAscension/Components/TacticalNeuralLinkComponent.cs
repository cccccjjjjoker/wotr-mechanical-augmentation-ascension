using Kingmaker.UnitLogic.Buffs.Components;

namespace DCE.Modules.MechAscension.Components
{
    /// <summary>
    /// v0.2.0 兼容占位组件：保留原类名与字段防止旧档反序列化抛异常。
    /// v3.1 已迁移至 NeuralLinkV3Components.cs。
    /// </summary>
    public class TacticalNeuralLinkModeComponent : UnitBuffComponentDelegate
    {
        public bool IsOffenseMode;
    }

    public class NeuralLinkAllyOffenseComponent : UnitBuffComponentDelegate { }

    public class NeuralLinkAllyDefenseComponent : UnitBuffComponentDelegate { }
}
