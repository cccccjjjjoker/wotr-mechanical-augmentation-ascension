using Kingmaker.Enums;

namespace DCE.Core
{
    /// <summary>
    /// 集中管理 DCE 科技改造使用的加值类型。
    /// V1（当前）：统一使用原版 UntypedStackable（无类型可叠加），零底层侵入，与 TabletopTweaks-Core 等 Mod 完全兼容。
    /// V2（长远）：升级为独立自定义“科技加值”（例如自定义 ModifierDescriptor 枚举值 + Harmony 本地化与叠加补丁）时，
    /// 只需在此处统一切换，由于 T2 改造采用“替换 T1”架构，所有数值与叠加行为将无缝过渡。
    /// </summary>
    public static class BonusDescriptors
    {
        public static ModifierDescriptor Technology => ModifierDescriptor.UntypedStackable;
    }
}
