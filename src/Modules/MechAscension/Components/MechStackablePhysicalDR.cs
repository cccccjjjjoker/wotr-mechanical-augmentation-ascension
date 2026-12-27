using System;
using Kingmaker.Blueprints;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UnitLogic.FactLogic;

namespace DCE.Modules.MechAscension.Components
{
    public enum MechDrFormulaKind
    {
        Fixed = 0,
        AdamantineSkymetal = 1,
        NaniteBerserkOs = 2
    }

    /// <summary>
    /// 原生可叠加物理伤害减免组件（继承自 AddDamageResistancePhysical）：
    /// - IsStackable = true：接入游戏原生 UnitPartDamageReduction，
    ///   在角色面板 DR 栏正常显示，并在关闭 TTT 禁叠后与职业/装备及彼此真实叠加；
    /// - 通过覆写 CalculateValue 动态随机械飞升阶层与「超限天陨熔炉」成长，零 ContextRankConfig 槽位冲突。
    /// </summary>
    [AllowMultipleComponents]
    public class MechStackablePhysicalDR : AddDamageResistancePhysical
    {
        public MechDrFormulaKind FormulaKind = MechDrFormulaKind.Fixed;
        public int FixedValue = 10;

        public override bool IsStackable => true;

        protected override int CalculateValue(ComponentRuntime runtime)
        {
            var owner = runtime?.Owner;
            switch (FormulaKind)
            {
                case MechDrFormulaKind.AdamantineSkymetal:
                {
                    if (owner == null) return 8;
                    int tier = SkymetalHelper.GetTier(owner);
                    int baseDr = tier == 1 ? 8 : (tier == 2 ? 15 : 25);
                    return baseDr * SkymetalHelper.GetMult(owner);
                }
                case MechDrFormulaKind.NaniteBerserkOs:
                {
                    if (owner == null) return 7;
                    int tier = Math.Max(1, MechRankHelper.GetAscensionTier(owner));
                    return 5 + 2 * tier;
                }
                default:
                    return FixedValue;
            }
        }
    }
}
