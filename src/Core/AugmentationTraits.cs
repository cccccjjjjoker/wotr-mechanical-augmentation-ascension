using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DCE.Modules.MechAscension;
using DCE.Modules.NumerianAugments;
using HarmonyLib;
using Kingmaker.Blueprints.Classes;
using Kingmaker.EntitySystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic;

namespace DCE.Core
{
    // 只在结算时补差。原始 Modifier 仍由原版组件持有、存取和卸除。
    [HarmonyPatch]
    internal static class AugmentationTraits
    {
        internal const string DescriptionZh = "\n\n改造特质：不死生物从改造获得的六项属性值加值翻倍。活物获得的士气加值翻倍。多项改造不重复生效。";
        internal const string DescriptionEn = "\n\nAugmentation: Undead double ability score bonuses from augmentations. Living creatures double morale bonuses. This benefit applies only once.";

        internal static readonly HashSet<BlueprintFeature> LegacyMorale = new HashSet<BlueprintFeature>();
        private static readonly HashSet<BlueprintFeature> Sources = new HashSet<BlueprintFeature>();
        private static readonly ConditionalWeakTable<UnitDescriptor, Trait> Traits = new ConditionalWeakTable<UnitDescriptor, Trait>();
        private sealed class Trait { public bool Undead; }
        private static BlueprintFeature _undead, _construct;
        private static bool _ready;
        [ThreadStatic] private static int _descriptorQueryDepth;

        private static void AddSource(BlueprintFeature feature)
        {
            if (feature != null) Sources.Add(feature);
        }

        internal static void Initialize()
        {
            _undead = BlueprintHelper.GetBlueprint<BlueprintFeature>("734a29b693e9ec346ba2951b27987e33");
            _construct = BlueprintHelper.GetBlueprint<BlueprintFeature>("fd389783027d63343b4a5634bd81645f");
            if (Main.Settings.EnableNumerianAugments)
                foreach (var entry in NumerianAugmentsModule.Entries)
                {
                    AddSource(entry?.FeatureT1);
                    AddSource(entry?.FeatureT2);
                }
            if (Main.Settings.EnableMechAscension)
            {
                AddSource(BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.MechV3.Feat_ImplantSystem_Base));
                AddSource(MechV3BlueprintFactory.IronGodhoodFeature);
            }
            _ready = true;
        }

        // Attach/Detach 位于原版事实列表增删之后。只在改造或生物类型变化时重算已有加值。
        [HarmonyPostfix, HarmonyPatch(typeof(EntityFact), nameof(EntityFact.Attach))]
        private static void Attached(EntityFact __instance) => FactChanged(__instance);

        [HarmonyPrefix, HarmonyPatch(typeof(EntityFact), nameof(EntityFact.Detach))]
        private static void FactChanged(EntityFact __instance)
        {
            if (!_ready || !(__instance.Blueprint is BlueprintFeature feature)
                || (feature != _undead && feature != _construct && !Sources.Contains(feature))
                || !(__instance.Owner is UnitEntityData unit) || unit.IsDisposingNow)
                return;
            Refresh(unit.Descriptor);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(CharacterStats), nameof(CharacterStats.PostLoad))]
        private static void Loaded(CharacterStats __instance)
        {
            if (!_ready) return;
            // v0.6.x 的 AddContextStatBonus 可能已写入 PersistentModifierList。
            foreach (var stat in __instance.AllStats)
            {
                var old = stat?.GetModifiers(ModifierDescriptor.None);
                if (old == null) continue;
                for (int i = old.Count - 1; i >= 0; --i)
                    if (old[i].Source?.Blueprint is BlueprintFeature source && LegacyMorale.Contains(source))
                        stat.RemoveModifier(old[i]);
            }
            Refresh(__instance.Owner);
        }

        private static void Refresh(UnitDescriptor owner)
        {
            if (owner?.Unit?.Facts == null || owner.Stats?.AllStats == null) return;
            bool previous = Traits.Remove(owner);
            bool current = false;
            foreach (var fact in owner.Unit.Facts.List)
            {
                if (!(fact?.Blueprint is BlueprintFeature feature) || !Sources.Contains(feature)) continue;
                // 本版 UnitDescriptor.IsUndead 检查的是负向能量亲和，吸血裔也有。
                // 巫妖转化和不死生物同伴实际使用的是 UndeadType。
                bool undead = owner.HasFact(_undead);
                if (undead || _construct == null || !owner.HasFact(_construct))
                {
                    Traits.Add(owner, new Trait { Undead = undead });
                    current = true;
                }
                break;
            }
            if (!previous && !current) return;
            foreach (var stat in owner.Stats.AllStats)
                if (stat is ModifiableValueAttributeStat || stat?.ContainsModifier(ModifierDescriptor.Morale) == true)
                    stat.UpdateValue();
        }

        private static bool Living(UnitEntityData unit) =>
            unit?.Descriptor != null && Traits.TryGetValue(unit.Descriptor, out var trait) && !trait.Undead;

        private static bool Eligible(ModifiableValue.Modifier mod, bool undead) =>
            mod.ModValue > 0 && (undead
                ? mod.ModDescriptor == BonusDescriptors.Technology && mod.Source?.Blueprint is BlueprintFeature source && Sources.Contains(source)
                : mod.ModDescriptor == ModifierDescriptor.Morale);

        // 高奏凯歌戒指等效果按原始加值计算。即使嵌套查询或抛出异常也须恢复上一层。
        [HarmonyPrefix, HarmonyPatch(typeof(ModifiableValue), nameof(ModifiableValue.GetDescriptorBonus))]
        private static void BeginDescriptorQuery(out int __state) => __state = ++_descriptorQueryDepth;

        [HarmonyFinalizer, HarmonyPatch(typeof(ModifiableValue), nameof(ModifiableValue.GetDescriptorBonus))]
        private static void EndDescriptorQuery(int __state)
        {
            if (__state > 0) _descriptorQueryDepth = __state - 1;
        }

        // 使用与原版相同的筛选器和叠加规则，保留无士气、接触 AC、永久属性等独立计算。
        [HarmonyPrefix, HarmonyPatch(typeof(ModifiableValue), "ApplyModifiersFiltered")]
        private static void StatBonus(ModifiableValue __instance, ref int baseValue, Func<ModifiableValue.Modifier, bool> filter)
        {
            if (_descriptorQueryDepth != 0) return;
            var owner = __instance.Owner;
            if (owner == null || !Traits.TryGetValue(owner, out var trait)) return;
            if (trait.Undead && !(__instance is ModifiableValueAttributeStat)) return;
            baseValue += Extra(__instance, trait.Undead, filter);
        }

        private static int Extra(ModifiableValue stat, bool undead, Func<ModifiableValue.Modifier, bool> filter)
        {
            var mods = stat.GetModifiers(undead ? BonusDescriptors.Technology : ModifierDescriptor.Morale);
            if (mods == null) return 0;
            int total = 0, highest = 0;
            for (int i = 0; i < mods.Count; i++)
            {
                var mod = mods[i];
                if (!Eligible(mod, undead) || (filter != null && !filter(mod))) continue;
                if (mod.Stacks) total += mod.ModValue;
                else highest = Math.Max(highest, mod.ModValue);
            }
            return total + highest;
        }

        // 面板和日志展示副本，不改写原版来源、移除键或存档值。
        [HarmonyPostfix, HarmonyPatch(typeof(ModifiableValue), nameof(ModifiableValue.GetDisplayModifiers))]
        private static void Display(ModifiableValue __instance, ref IEnumerable<ModifiableValue.Modifier> __result)
        {
            if (__instance.Owner != null && Traits.TryGetValue(__instance.Owner, out var trait)
                && (!trait.Undead || __instance is ModifiableValueAttributeStat))
                __result = DisplayBonuses(__result, trait.Undead);
        }

        private static IEnumerable<ModifiableValue.Modifier> DisplayBonuses(IEnumerable<ModifiableValue.Modifier> mods, bool undead)
        {
            foreach (var mod in mods)
            {
                if (!Eligible(mod, undead)) { yield return mod; continue; }
                var copy = mod.GetCopy();
                copy.ModValue *= 2;
                copy.AppliedTo = mod.AppliedTo;
                yield return copy;
            }
        }

        // 豁免和 AC 通过临时属性结算；直接汇总规则加值的检定才经过此 getter。
        [HarmonyPostfix, HarmonyPatch(typeof(RulebookEvent), "get_TotalBonusValue")]
        private static void RuleBonus(RulebookEvent __instance, ref int __result)
        {
            if (!Living(__instance.Initiator)) return;
            __result += Morale(__instance.AllBonuses);
        }

        private static int Morale(IEnumerable<Modifier> bonuses)
        {
            foreach (var mod in bonuses)
                if (mod.Descriptor == ModifierDescriptor.Morale && mod.Value > 0)
                    return mod.Value; // ModifiableBonus 已取同类最高值
            return 0;
        }

        // 临时技能检定 Bonus 没有 CharacterStats.Owner。
        [HarmonyPostfix, HarmonyPatch(typeof(RuleSkillCheck), "get_TotalBonus")]
        private static void SkillBonus(RuleSkillCheck __instance, ref int __result)
        {
            if (Living(__instance.Initiator))
                __result += Extra(__instance.Bonus, false, null);
        }

        // 原版直接复制 AdditionalDamage.Modifiers，不读取其 ModifiedValue。
        [HarmonyPostfix, HarmonyPatch(typeof(RuleCalculateWeaponStats), nameof(RuleCalculateWeaponStats.OnTrigger))]
        private static void WeaponDamage(RuleCalculateWeaponStats __instance)
        {
            if (!Living(__instance.Initiator) || __instance.DamageDescription.Count == 0) return;
            var damage = __instance.DamageDescription[0];
            if (damage != null) damage.Bonus += Morale(damage.Modifiers);
        }
    }
}
