using System;
using Kingmaker.Blueprints;

namespace DCE.Modules.NumerianAugments
{
    public sealed class AugmentDefinition
    {
        public string Id { get; set; }
        public string NameZh { get; set; }
        public string NameEn { get; set; }
        public string BookT1NameZh { get; set; }
        public string BookT1NameEn { get; set; }
        public string BookT2NameZh { get; set; }
        public string BookT2NameEn { get; set; }
        public string BookT1DescZh { get; set; }
        public string BookT1DescEn { get; set; }
        public string BookT2DescZh { get; set; }
        public string BookT2DescEn { get; set; }
        public string DescT1Zh { get; set; }
        public string DescT1En { get; set; }
        public string DescT2Zh { get; set; }
        public string DescT2En { get; set; }
        public string BookFlavorZh { get; set; }
        public string BookFlavorEn { get; set; }

        public string IconSourceGuid { get; set; }
        public string T1LootGuid { get; set; }
        public string T1LootLocationZh { get; set; }

        public string FeatT1Guid { get; set; }
        public string FeatT2Guid { get; set; }
        public string AbilT1Guid { get; set; }
        public string AbilT2Guid { get; set; }
        public string BookT1Guid { get; set; }
        public string BookT2Guid { get; set; }

        /// <summary>
        /// 传入倍率（T1 = 1，T2 = 2），返回对应特性的蓝图组件数组。
        /// </summary>
        public Func<int, BlueprintComponent[]> BuildComponents { get; set; }
    }
}
