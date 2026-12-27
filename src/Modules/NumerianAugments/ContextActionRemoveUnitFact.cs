using Kingmaker.Blueprints;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Mechanics.Actions;

namespace DCE.Modules.NumerianAugments
{
    /// <summary>
    /// 在 T2 进阶典籍生效时，先安全移除角色身上对应的 T1 基础改造特性，
    /// 随后再由原版 ContextActionAddFeature 授予 T2 进阶特性。
    /// 这样角色面板简洁且完全兼容未来 V2 切换为同类取最高的“科技加值”。
    /// </summary>
    public class ContextActionRemoveUnitFact : ContextAction
    {
        public BlueprintFeatureReference FeatureToRemove;

        public override string GetCaption()
        {
            return $"Remove feature {FeatureToRemove?.Guid}";
        }

        public override void RunAction()
        {
            var unit = Target?.Unit ?? Context?.MaybeCaster;
            var feature = FeatureToRemove?.Get();
            if (unit == null || feature == null)
                return;

            if (unit.HasFact(feature))
            {
                unit.RemoveFact(feature);
            }
        }
    }
}
