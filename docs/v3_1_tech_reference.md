# DCE 机械飞升副神话道途 v3.1 技术基准文档

- **目标版本**：《开拓者：正义之怒》（Pathfinder: Wrath of the Righteous）`2.7.0x`
- **适用工程**：`e:\Antigravity workspace\DCE`（`net481` / UMM / Harmony）
- **数据来源（均经本机实测核实）**：
  - `D:\Steam\steamapps\common\Pathfinder Second Adventure\blueprints.zip`
  - `D:\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed\`
  - `D:\Steam\steamapps\common\Pathfinder Second Adventure\Mods\WorldCrawl\WorldCrawl.dll`
  - `e:\Antigravity workspace\PathfinderToolkit\artifacts\blueprints\WOTR.sqlite`
  - `e:\Antigravity workspace\PathfinderToolkit\artifacts\indexes\WOTR-api.sqlite`
  - `e:\Antigravity workspace\wotr-glossary\wotr_glossary.sqlite`
- **工程红线**：优先复用原版蓝图、零修改原版蓝图属性、事件驱动、零每帧开销。

---

## A. 复用原版蓝图精确 GUID、类类型与关键字段

### A.1 三充裕与双持久（含 WorldCrawl `SupremeEnduringSpells`）

| 蓝图名 | GUID | 类型 | 路径 / 来源 | 关键组件与说明 |
| --- | --- | --- | --- | --- |
| `AbundantCasting` | `cf594fa8871332a4ba861c6002480ec2` | `BlueprintFeature` | `Mythic/MythicAbilities/AbundantCasting.jbp` | 充裕施法 |
| `AbundantCastingImproved` | `37046a54739ed4844b8e8307bbbeece2` | `BlueprintFeature` | `Mythic/MythicAbilities/AbundantCastingImproved.jbp` | 精通充裕施法 |
| `AbundantCastingGreater` | `db5be78901afbfa4e8ea5b399a88b92d` | `BlueprintFeature` | `Mythic/MythicAbilities/AbundantCastingGreater.jbp` | 高等充裕施法 |
| `EnduringSpells` | `2f206e6d292bdfb4d981e99dcf08153f` | `BlueprintFeature` | `Mythic/MythicAbilities/EnduringSpells.jbp` | 含 `EnduringSpells` 组件，`m_Greater = 13f9269b3b48ae94c896f0371ce5e23c` |
| `EnduringSpellsGreater` | `13f9269b3b48ae94c896f0371ce5e23c` | `BlueprintFeature` | `Mythic/MythicAbilities/EnduringSpellsGreater.jbp` | 仅含 `PrerequisiteFeature(EnduringSpells)` |
| `SupremeEnduringSpells` | **`2deff68d48ff2cde3433f26c826651c1`** | `BlueprintFeature`（Mod 动态注册） | **本机已安装 WorldCrawl**（`Mods/WorldCrawl/WorldCrawl.dll`） | 显示名 `Supreme Enduring Spells`；描述原文：*"all spells that would have last 1-5 minutes will now last 25 minutes."*。运行时须用 `ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(BlueprintGuid.Parse("2deff68d48ff2cde3433f26c826651c1"))` 判空兼容；若返回 `null`（玩家未装 WC），走 B.4 节轻量化钩子方案。 |

> **关键发现**：`EnduringSpells` 的真正逻辑组件只挂在基础 `EnduringSpells` 上，通过 `m_Greater` 字段检查角色是否拥有 `EnduringSpellsGreater`。若直接绕过前置只授予 `EnduringSpellsGreater` 而未授予 `EnduringSpells`，原版逻辑不会生效。本方案中「时序稳态记忆核」装入即同时授予 `EnduringSpells`，因此天然满足依赖。

### A.2 超魔专长、`FavoriteMetamagicSelection` 与 `SpellFocusMythicFeat`

#### 1) 全部 12 项原版玩家超魔专长（`BlueprintFeature`）

| 枚举 `Metamagic` | 蓝图名 | GUID | 路径 | 官方译名 |
| --- | --- | --- | --- | --- |
| `Bolstered` | `BolsteredSpellFeat` | `fbf5d9ce931f47f3a0c818b3f8ef8414` | `Feats/Metamagic/BolsteredSpellFeat.jbp` | 超魔（法术增效） |
| `CompletelyNormal` | `CompletelyNormalSpellFeat` | `094b6278f7b570f42aeaa98379f07cf2` | `Feats/Metamagic/CompletelyNormalSpellFeat.jbp` | 超魔（超正常法术） |
| `Empower` | `EmpowerSpellFeat` | `a1de1e4f92195b442adb946f0e2b9d4e` | `Feats/Metamagic/EmpowerSpellFeat.jbp` | 超魔（法术强效） |
| `Extend` | `ExtendSpellFeat` | `f180e72e4a9cbaa4da8be9bc958132ef` | `Feats/Metamagic/ExtendSpellFeat.jbp` | 超魔（法术延时） |
| `Heighten` | `HeightenSpellFeat` | `2f5d1e705c7967546b72ad8218ccf99c` | `Feats/Metamagic/HeightenSpellFeat.jbp` | 超魔（法术升阶） |
| `Intensified` | `IntensifiedSpell` | `8ad7fd39abea4722b39eb5a67d606a41` | `Feats/DLC6/IntensifiedSpell.jbp` | 超魔（法术加剧） |
| `Maximize` | `MaximizeSpellFeat` | `7f2b282626862e345935bbea5e66424b` | `Feats/Metamagic/MaximizeSpellFeat.jbp` | 超魔（法术极效） |
| `Persistent` | `PersistentSpellFeat` | `cd26b9fa3f734461a0fcedc81cafaaac` | `Feats/Metamagic/PersistentSpellFeat.jbp` | 超魔（法术顽强） |
| `Piercing` | `PiercingSpell` | `c101ad6879a94204a780506f7a554865` | `Feats/DLC6/PiercingSpell.jbp` | 超魔（法术洞穿） |
| `Quicken` | `QuickenSpellFeat` | `ef7ece7bb5bb66a41b256976b27f424e` | `Feats/Metamagic/QuickenSpellFeat.jbp` | 超魔（法术瞬发） |
| `Reach` | `ReachSpellFeat` | `46fad72f54a33dc4692d3b62eca7bb78` | `Feats/Metamagic/ReachSpellFeat.jbp` | 超魔（法术及远） |
| `Selective` | `SelectiveSpellFeat` | `85f3340093d144dd944fff9a9adfd2f2` | `Feats/Metamagic/SelectiveSpellFeat.jbp` | 超魔（法术甄选） |

- `CompletelyNormalSpellFeat` 含 `AddMetamagicFeat(Metamagic.CompletelyNormal)` 以及诡计大师 `PrerequisiteFeature` 等限制组件；绕过前置直接 `UnitHelper.AddFact` 即可赋予任意施法者，无需改动原版蓝图。

#### 2) `FavoriteMetamagicSelection` 及其全部子 `BlueprintFeature`

- **主选择蓝图**：`FavoriteMetamagicSelection` — **`503fb196aa222b24cb6cfdc9a284e838`**（`BlueprintFeatureSelection`，`Mythic/MythicAbilities/FavoriteMetamagicSelection.jbp`）
- **实测子项共 10 项**（`m_AllFeatures` 完整核对）：

| 蓝图名 | GUID | 路径 | 官方译名 |
| --- | --- | --- | --- |
| `FavoriteMetamagicEmpower` | `abebb469211025b48ac7a32da41f06e8` | `Mythic/MythicAbilities/FavoriteMetamagicEmpower.jbp` | 偏好超魔（强效） |
| `FavoriteMetamagicExtend` | `37118163dcb572047b995158346f0058` | `Mythic/MythicAbilities/FavoriteMetamagicExtend.jbp` | 偏好超魔（延时） |
| `FavoriteMetamagicMaximize` | `9430a7211ba62cb4091d90abfdde58d0` | `Mythic/MythicAbilities/FavoriteMetamagicMaximize.jbp` | 偏好超魔（极效） |
| `FavoriteMetamagicQuicken` | `4ecf1a86ddc45d04c8b2df3a1c318e78` | `Mythic/MythicAbilities/FavoriteMetamagicQuicken.jbp` | 偏好超魔（瞬发） |
| `FavoriteMetamagicReach` | `ac946df6c29143544aeefbde2b360ff1` | `Mythic/MythicAbilities/FavoriteMetamagicReach.jbp` | 偏好超魔（及远） |
| `FavoriteMetamagicBolstered` | `8d44a7d4950f4d6cbfda8530d108e63a` | `Mythic/MythicAbilities/FavoriteMetamagicBolstered.jbp` | 偏好超魔（增效） |
| `FavoriteMetamagicSelective` | `3cdc012185334b7da4ed42c6fcc948cf` | `Mythic/MythicAbilities/FavoriteMetamagicSelective.jbp` | 偏好超魔（甄选） |
| `FavoriteMetamagicPersistent` | `eb6483b366a14a83afda1963799c3387` | `Mythic/MythicAbilities/FavoriteMetamagicPersistent.jbp` | 偏好超魔（顽强） |
| `FavoriteMetamagicIntensified` | `8713d3ce0275459b8ff67ef799d31d4b` | `Feats/DLC6/FavoriteMetamagicIntensified.jbp` | 偏好超魔（加剧） |
| `FavoriteMetamagicPiercing` | `bd38adc649b9431d89269f00b55014bc` | `Feats/DLC6/FavoriteMetamagicPiercing.jbp` | 偏好超魔（洞穿） |

> **关键结论（需告知作者避坑）**：
> - 原版 `blueprints.zip` 与本机 `WorldCrawl.dll` **均不存在 `FavoriteMetamagicCompletelyNormal`**，也没有 `FavoriteMetamagicHeighten`。
> - 原因：`CompletelyNormalSpell` 本身环阶修正为 `-1`，`Heighten` 为可变环阶，原版未制作对应偏好超魔蓝图。
> - 实现建议：「奥术超魔协处理器」的偏好超魔池仅提供上述 **10 项原版偏好超魔**；若要支持“超正常环阶再 -1”，须单独自定义 DCE 专属 `BlueprintFeature`（或明确在文案中改为“可选 10 项原版偏好超魔，超魔专长池含超正常法术”）。

#### 3) 参数化神话专长：`SpellFocusMythicFeat` 等

| 蓝图名 | GUID | 类类型 | `ParameterType` | `m_Prerequisite` |
| --- | --- | --- | --- | --- |
| `SpellFocusMythicFeat` | `41fa2470ab50ff441b4cfbb2fc725109` | `BlueprintParametrizedFeature` | `FeatureParameterType.SpellSchool` | `16fa59cc9a72a6043b566b49184f53fe` (`SpellFocus`) |
| `WeaponFocusMythicFeat` | `74eb201774bccb9428ba5ac8440bf990` | `BlueprintParametrizedFeature` | `FeatureParameterType.WeaponCategory` | `1e1f627d26ad36f43bbd26cc2bf8ac7e` (`WeaponFocus`) |
| `ImprovedCriticalMythicFeat` | `8bc0190a4ec04bd489eec290aeaa6d07` | `BlueprintParametrizedFeature` | `FeatureParameterType.WeaponCategory` | `f4201c85a991369408740c6888362e20` (`ImprovedCritical`) |

### A.3 物理 / 远程 / 坦克 / 保命原版神话蓝图

| 蓝图名 | GUID | 类型 | 路径 | 官方译名 / 备注 |
| --- | --- | --- | --- | --- |
| `TwoWeaponFightingMythicFeat` | `c6afbb8c1a36a704a8041f35498f41a4` | `BlueprintFeature` | `Mythic/Feats/TwoWeaponFightingMythicFeat.jbp` | 双武器战斗（神话） |
| `PowerAttackMythicFeat` | `d3ff895f7a79a764f9e16c588c781ab5` | `BlueprintFeature` | `Mythic/Feats/PowerAttackMythicFeat.jbp` | 猛力攻击（神话） |
| `WeaponFinesseMythicFeat` | `d791af1bc179e0e44a0ca1fa6c418993` | `BlueprintFeature` | `Mythic/Feats/WeaponFinesseMythicFeat.jbp` | 武器娴熟（神话） |
| `WeaponFocusMythicFeat` | `74eb201774bccb9428ba5ac8440bf990` | `BlueprintParametrizedFeature` | `Mythic/Feats/WeaponFocusMythicFeat.jbp` | 武器专攻（神话），`WeaponCategory` |
| `ImprovedCriticalMythicFeat` | `8bc0190a4ec04bd489eec290aeaa6d07` | `BlueprintParametrizedFeature` | `Mythic/Feats/ImprovedCriticalMythicFeat.jbp` | 精通重击（神话），`WeaponCategory` |
| `RapidShotMythicFeat` | `e332694d67066f24da821f119201b5c7` | `BlueprintFeature` | `Mythic/Feats/RapidShotMythicFeat.jbp` | 快速射击（神话） |
| `RangedCleave` | `b3fb61cecd4de98419d82e465bc588f2` | `BlueprintFeature` | `Mythic/MythicAbilities/RangedCleave.jbp` | 分裂射击（英文 `Cleaving Shot`，范围 `10.0`） |
| `DeadlyAimMythicFeat` | `ec661a003088c174ca3d477b51d35e03` | `BlueprintFeature` | `Mythic/Feats/DeadlyAimMythicFeat.jbp` | 致命瞄准（神话） |
| `ImprovedInitiativeMythicFeat` | `25f4cb387ba4ab94d944fdef3da9ab97` | `BlueprintFeature` | `Mythic/Feats/ImprovedInitiativeMythicFeat.jbp` | 精通先攻（神话） |
| `EverReady` | `8161528d5b98b3e4a8a6a0ed327c3b6a` | `BlueprintFeature` | `Mythic/MythicAbilities/EverReady.jbp` | 常备不怠（`AttackOfOpportunityCount +2` + 按 `MythicLevel` 成长） |
| `LastStand` | `d25326011c45a5942bc12f5d4401d4ae` | `BlueprintFeature` | `Mythic/MythicAbilities/LastStand/LastStand.jbp` | 屹立不倒（内部赋予常驻隐藏 Buff `c5455f88975e16648b4abc47a28fa120`） |
| `ArchmageArmor` | `c3ef5076c0feb3c4f90c229714e62cd0` | `BlueprintFeature` | `Mythic/MythicAbilities/ArchmageArmor.jbp` | 大法师护甲（自我施法触发 `355be0688dabc21409f37942d637cdab`） |

#### `ArmorFocusMythicSelection` 完整结构（非单蓝图，共 9 个子蓝图）

- **主选择蓝图**：`ArmorFocusMythicSelection` — **`068f833e8aea4cd58df003543e11b207`**（`BlueprintFeatureSelection`，`Mythic/Feats/ArmorFocusMythicSelection.jbp`）
- 含轻/中/重甲各 3 种变体（进攻 / 变体 1 / 变体 2），**终端子选单应直接让玩家在以下 9 项中选择 1 项并绕过前置授予**（不要直接授 Selection 本身）：

| 护甲类型 | 蓝图名 | GUID | `m_NewFact`（内部赋予效果） | 前置原版专长 |
| --- | --- | --- | --- | --- |
| 轻甲 | `ArmorFocusLightMythicFeature` | `40be409a44084b2998eda225dd9c544a` | `b1217085b7004b11a719ea075fba8ea7` | `ArmorFocusLight` (`3bc6e1d2b44b5bb4d92e6ba59577cf62`) |
| 轻甲 | `ArmorFocusLightMythicFeatureVar2` | `3260cacb9fa64d3bba6f179cfb026abd` | `7c483825698f45bd8c1c1a6a9054e963` | `ArmorFocusLight` |
| 轻甲 | `ArmorFocusLightMythicOffenceFeature` | `48168449f8ba465fab2843ba2dada063` | `b4583316ff014878809e57fc24d19229` | `ArmorFocusLight` |
| 中甲 | `ArmorFocusMediumMythicFeatureVar1` | `b152e7fdfc6a452c8c47dd76de83e1aa` | `262ffe91ee5749c19005657c6aa5e818` | `ArmorFocusMedium` (`7dc004879037638489b64d5016997d12`) |
| 中甲 | `ArmorFocusMediumMythicFeatureVar2` | `4243c96836bf4b54aa4b36e1ab0c7fb1` | `93e80467a5fc4e68927b99732484fbd4` | `ArmorFocusMedium` |
| 中甲 | `ArmorFocusMediumMythicFeatureOffence` | `6c6b8ba0ad1141df9316ab0ee28cbb77` | `a9446282d567471496566a3b464559dc` | `ArmorFocusMedium` |
| 重甲 | `ArmorFocusHeavyMythicFeatureVar1` | `b28a0e962e3c40ee84411cccef31d4d0` | `af7a83e16d1442cb87e84f879bf2141b` | `ArmorFocusHeavy` (`c27e6d2b0d33d42439f512c6d9a6a601`) |
| 重甲 | `ArmorFocusHeavyMythicFeatureVar2` | `9b83bd09e7154b5f9c22a172efaaef4e` | `95a2856c0369449db24000d2fb4e9277` | `ArmorFocusHeavy` |
| 重甲 | `ArmorFocusHeavyMythicFeatureOffence` | `037c3fde2ad14767a92768c9aa6d6de2` | `fcd913568e1544108eceb8db2a90cd0f` | `ArmorFocusHeavy` |

> 注：以上 `ArmorFocus*Mythic*` 子特性只检查装备的护甲类别（`FilterByArmorProficiencyGroup: true`），绕过前置授予后无需同时塞入普通 `ArmorFocus`。

### A.4 机制参考蓝图实现拆解

1. **DLC1「天命所归」`MythicPowersFromDLC1Ability`**（`cf6133b66ec64f078d76171ba316ce9f`）
   - `ActionType = Standard`，`Type = Extraordinary`
   - 资源：`MythicPowersFromDLC1AbilityResource`（`30f78d5b0b2a4272a02962369dab4edc`），消耗 `Amount = 1`
   - `AbilityEffectRunAction` 施加 **`MythicPowersFromDLC1EffectBuff`**（`08eba577806847ac9a814694013f7783`），`DurationValue = { Rate: Minutes, BonusValue: 10, m_IsExtendable: true }`（`AsChild = true`, `IsFromSpell = false`）
   - 配套隐藏特性 `MythicPowersFromDLC1Feature`（`810232140a454aafaee28ee9666b4ec6`）及计数 Buff `MythicPowersFromDLC1Buff`（`b5170680e13644bc9a365bbd2a02cd28`）
   - `MythicPowersFromDLC1EffectBuff` 内部用 `AddContextStatBonus(Descriptor: Mythic)` + `ContextRankConfig(MythicLevel)` + `AddFortification(UseContextValue: true)` 实现，完全事件驱动、零每帧开销。

2. **「恶魔移植」`DemongraftBuff`**（`c54c89462a5845bda5587b881ed812bb`）
   - 正面加值：`AC +2 (NaturalArmorEnhancement)`、`AdditionalAttackBonus +2 (Inherent)`、`AdditionalDamage +2 (Inherent)`、`BuffAllSavesBonus +2 (Inherent)`、`SpellPenetrationBonus +2 (Inherent)`、`ConcentrationBonus +2`、`IncreaseAllSpellsDC +2 (Inherent)`。
   - **狂怒失控机制（原版实锤）**：
     - `AddFactContextActions.NewRound`：若 `ContextConditionIsInCombat` 且 **`HPPercent <= 20`**（注：v3.1 方案草案写作 25%，实现时按设计选 25% 或对齐原版 20% 即可），对自己（`ToCaster = true`, `AsChild = true`）施加 **`SongOfDiscordEnragedBuff`**（**`5d3029eb16956124da2c6b79ed32c675`**，`Spells/Level5/SongOfDiscordEnragedBuff.jbp`）；
     - `CombatStateTrigger.CombatEndActions`：自动 `ContextActionRemoveBuff(5d3029eb16956124da2c6b79ed32c675)`。
   - 零每帧轮询，完全依赖回合事件 + 战斗结束事件。

3. **「高奏凯歌戒指」`DLC3_RingOfInstantTriumphItem`**（`b631f6412333463eb620b4fd0571698c`）
   - 附魔 `DLC3_RingOfInstantTriumphEnchantment`（`cf86e52d03964ac4af5203ab478deba7`）通过 25 个 `AddUnitFeatureEquipment` 挂接各属性专属子 Feature（如 `AC` `43e5810fc4eb4865984468c2eda9d851`、`Attack` `4c38ba233ef54c7886f0952c1e9ff38f`、`Damage` `ec4a2b7a15a84ac89547ac4c5d4d20f0` 等）。
   - 每个子 Feature 固定三件套（**纯事件驱动、零每帧开销**）：
     1. `AddContextStatBonus`（`Descriptor: None`，`Multiplier: 1`）
     2. `ContextRankConfig`（`m_BaseValueType: StatBonus`, `m_Stat: <目标属性>`, `m_SpecificModifier: Morale`, `m_Progression: AsIs`）
     3. `RecalculateOnStatChange`（`Stat: <目标属性>`）
   - **v3.1 实现提示**：原版为 +100%（翻倍）；若要做 +25% / +50%，只需把 `ContextRankConfig.m_Progression` 设为 `DivStep`（`m_StepLevel: 4` 得 +25%，`m_StepLevel: 2` 得 +50%），或编写一个极简 `AddContextStatBonus` 替代逻辑避免循环递归。

4. **「灵魂之灾」`BrokenPhylacterySoulRingItem`**（`29c12c43b02e5ad41895388d47bf4efb`）
   - 主动技 `BrokenPhylacterySoulRingAbility`（`79858b03ea88801449c95ff9ed813333`，`CustomItemAbilityActionType = Swift`）赋予 `BrokenPhylacterySoulRingChangeTypeBuff`（`aa4143dc7e974b15ac524302d8f95cab`）。
   - **核心转译组件**：`ChangeOutgoingDamageType`（`Kingmaker.UnitLogic.FactLogic.ChangeOutgoingDamageType`），将 `Type.Type` 设为 `DamageType.Force` 实现全伤转力场。
   - **v3.1 注意点**：`ChangeOutgoingDamageType` 是 **100% 全量替换**。方案中第 4 章「30% 转力场/污邪」、第 5 章「50% 转纯力场」需要自定义 `IInitiatorRulebookHandler<RuleCalculateDamage>` / `RuleDealDamage` 组件，在伤害列表中按比例拆分并追加一份 `ForceDamage`（注意避免 `DamageBundle` 在遍历中修改引发异常，并标注来源避免递归）。

5. **原版 `Fatigued` 与 `HasteBuff`**
   - `Fatigued`：`e6f2fc5d73d88064583cb828801212f4`（`Buffs/Fatigued.jbp`），含 `SpellDescriptorComponent` 与 `AddCondition(UnitCondition.Fatigued)`，休息自动移除。
   - `HasteBuff`：`03464790f40c3c24aa684b57155f3280`（`Spells/Level3/HasteBuff.jbp`），挂接子 Buff `HasteBuffEffect`（`17113651fa8b40c2a7bbf9721462e646`），含 `AC +1 (Dodge)`、`SaveReflex +1 (Dodge)`、`AdditionalAttackBonus +1 (UntypedStackable)`、`BuffExtraAttack(Number: 1, Haste: true)`、`BuffMovementSpeed(Descriptor: Enhancement, Value: 30, CappedOnMultiplier: true, MultiplierCap: 2.0)`。
   - 注意：如需与加速叠加额外 1 次满 BAB 攻击，自建 `BuffExtraAttack` 时应设 `Haste = false`。

---

## B. 精确 WotR 2.7.0x C# API 签名（`WOTR-api.sqlite` 核实）

### B.1 运行时加载 PNG 字节为 `Sprite`

- **DLL 核实**：`D:\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed\UnityEngine.ImageConversionModule.dll` **存在**（大小 `24,088` 字节）。
  - 需在 `DCE.csproj` 中追加：
    ```xml
    <Reference Include="UnityEngine.ImageConversionModule" HintPath="$(GameManaged)\UnityEngine.ImageConversionModule.dll" Private="false" />
    ```
- **精确方法签名**：
  - `System.Void UnityEngine.Texture2D::.ctor(System.Int32 width, System.Int32 height, UnityEngine.TextureFormat textureFormat, System.Boolean mipChain)`（或 `.ctor(int, int)`）
  - `System.Boolean UnityEngine.ImageConversion::LoadImage(UnityEngine.Texture2D tex, System.Byte[] data, System.Boolean markNonReadable)`（建议 `markNonReadable: true` 省内存）
  - `UnityEngine.Sprite UnityEngine.Sprite::Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, System.Single pixelsPerUnit)`

### B.2 绕过前置直接授予/检测普通及参数化蓝图

- **关键发现**：`UnitDescriptor` 本身没有 `AddFact`/`HasFact` 实例方法，它们定义在静态扩展类 **`Kingmaker.UnitLogic.UnitHelper`** 中：
  ```csharp
  // 授予（直接绕过前置条件）
  EntityFact UnitHelper.AddFact(UnitDescriptor unit, BlueprintUnitFact blueprint, MechanicsContext parentContext = null, FeatureParam param = null)
  TFact      UnitHelper.AddFact<TFact>(UnitDescriptor unit, BlueprintUnitFact blueprint, MechanicsContext parentContext = null, FeatureParam param = null)
  EntityFact UnitHelper.AddFact(UnitEntityData unit, BlueprintUnitFact blueprint, MechanicsContext parentContext = null, FeatureParam param = null)

  // 普通蓝图存在检测
  bool UnitHelper.HasFact(UnitDescriptor unit, BlueprintFact blueprint)
  bool UnitHelper.HasFact(UnitEntityData unit, BlueprintFact blueprint)

  // 参数化蓝图精确检测（匹配 FeatureParam！）
  Feature UnitHelper.GetFeature(UnitDescriptor unit, BlueprintFeature blueprint, FeatureParam param = null)
  Feature UnitHelper.GetFeature(UnitEntityData unit, BlueprintFeature blueprint, FeatureParam param = null)

  // 移除
  void UnitHelper.RemoveFact(UnitDescriptor unit, BlueprintFeature blueprint, FeatureParam param = null)
  ```
- **`FeatureParam` 构造签名**（命名空间 `Kingmaker.Blueprints.Classes.Selection`）：
  ```csharp
  new FeatureParam(WeaponCategory? weaponCategory)
  new FeatureParam(SpellSchool? spellSchool)
  new FeatureParam(StatType? statType)
  new FeatureParam(BlueprintScriptableObject blueprint)
  ```
  亦支持 `WeaponCategory` / `SpellSchool` / `StatType` / `BlueprintScriptableObject` 的隐式转换。
- **检测/授予示例**：
  ```csharp
  var param = new FeatureParam(SpellSchool.Evocation);
  bool alreadyHas = unit.GetFeature(spellFocusMythicBp, param) != null;
  if (!alreadyHas)
      unit.AddFact(spellFocusMythicBp, null, param);
  ```

> **提示**：对于 `BlueprintFeature`，`FeatureCollection.AddFeature(BlueprintFeature, MechanicsContext)` 也存在，但**不支持传入 `FeatureParam`**；因此统一使用 `UnitHelper.AddFact(unit, bp, null, param)` 更为稳妥，并在授予后对 `Feature` 设置 `feature.IgnorePrerequisites = true`（`Feature` 的公开属性，源自 `<IgnorePrerequisites>k__BackingField`）以防止洗点/升级检查时被标记为禁用（`DisabledBecauseOfPrerequisites`）。

### B.3 5 轮高额快速回复（Fast Healing）组件

- 固定数值版：`Kingmaker.UnitLogic.Buffs.Components.AddEffectFastHealing`
  - 字段：`int Heal`、`ContextValue Bonus`
- 动态上下文值版（推荐随阶层 `L` 成长）：**`Kingmaker.UnitLogic.Buffs.Components.AddEffectContextFastHealing`**
  - 字段：`ContextValue Bonus`（`15 + 8 * L` 可用 `ContextRankConfig` 或 `ContextValueType.Rank` 提供）
- 实现接口：`ITickEachRound.OnNewRound()`，且已实现 `OnEventAboutToTrigger(RuleDealDamage)` / `OnEventDidTrigger(RuleDealDamage)`，天然不会被伤害中断，与原版完全一致。

### B.4 未装 WorldCrawl 时的轻量“1–5 分钟延长至 25 分钟”实现方案

- 原版 `EnduringSpells`（`Kingmaker.Designers.Mechanics.Facts.EnduringSpells`）仅通过两个方法工作：
  - `HandleBuffDidAdded(Buff)`
  - `HandleBuffDidRemoved(Buff)`
- **推荐零每帧开销方案**：
  - 使用一个 Harmony **Postfix** 挂载在 `Kingmaker.Designers.Mechanics.Facts.EnduringSpells.HandleBuffDidAdded(Buff)`（或者直接挂载一个轻量级 `UnitFactComponentDelegate` 实现 `IUnitBuffHandler.HandleBuffDidAdded(Buff)`——后者甚至无需 Harmony Patch，仅对拥有「时序稳态记忆核」满级特性的角色生效！）。
  - 在 `HandleBuffDidAdded(Buff buff)` 中判定：
    1. `buff.Context?.MaybeCaster == Owner`；
    2. `!buff.IsPermanent && buff.Context?.SourceAbility != null && buff.Context.SourceAbility.IsSpell`；
    3. `buff.TimeLeft >= TimeSpan.FromMinutes(1) && buff.TimeLeft <= TimeSpan.FromMinutes(5)`（或更准确地用 `buff.DurationInRounds >= 10 && buff.DurationInRounds <= 50` 排除已受原版 `EnduringSpellsGreater` 延至 24h 的法术）；
    4. 调用 `buff.SetDuration(TimeSpan.FromMinutes(25))`（或者设定 `m_EndTime`）。
  - 仅在施放/附加 Buff 瞬间触发一次，零每帧开销、不修改任何原版蓝图。

### B.5 `MythicInfoProgressionVM` 最右侧独立纵轴动态展示

基于 `WOTR-api.sqlite` 核实（注：WotR 2.7.0x 中**不存在 `ProgressionFeatureData`** 类，真实依赖为 **`Kingmaker.UI.ServiceWindow.CharacterScreen.UIFeature`**）：

- **`FeatureProgressionChupaChupsVM` 构造器签名**：
  ```csharp
  public FeatureProgressionChupaChupsVM(
      UIFeature feature,
      BaseProgressionChupaChupsVM.AccessMode accessMode,
      int? level,
      bool isMythic)
  ```
- **`UIFeature` 构造器签名**：
  ```csharp
  public UIFeature(
      BlueprintFeature feature,
      FeatureParam param,
      int level,
      BlueprintFeatureSelection source,
      FeatureSelectionData selectionData,
      UnitEntityData unit)
  ```
- **`BaseProgressionChupaChupsVM.AccessMode` 枚举**：
  - `Normal`（已获得/高亮）
  - `Future`（未获得/灰显）
- **关键字段**：
  - 基类 `BaseProgressionChupaChupsVM`：`Level` (`int`)、`PrevLevel` (`int?`)、`IsConnected` (`bool`)、`IsMythic` (`bool`)、`MaxLevel` (`int`)
  - 子类 `FeatureProgressionChupaChupsVM`：`Feature` (`UIFeature`)、`IsActive` (`bool`)、`Icon` (`Sprite`)、`Name` (`string`)、`Rank` (`string`)、`HasRank` (`bool`)、`IsSelection` (`bool`)
- **不污染原版 `BlueprintProgression` 的推荐设计**：
  1. 在 `MythicInfoProgressionVM.SortProgressionStrings` 的 **Harmony Postfix** 中，通过 `Traverse` / 反射读取该 VM 当前绑定的单位（从 `m_ProgressionDatas` 首项或 `m_Unit` 订阅源/直接从构造函数 `Postfix` 以 `ConditionalWeakTable<MythicInfoProgressionVM, IReadOnlyReactiveProperty<UnitDescriptor>>` 捕获 `unit`——最安全、零反射开销！）。
  2. 根据该单位（**同时支持主角与全部队友**）当前已完成的机飞节点（0 阶、I–V 阶、第 4 章分支、第 5 章合流），直接构造对应的 `new UIFeature(bp, null, displayLevel, null, null, unit.Unit)` 与 `new FeatureProgressionChupaChupsVM(uiFeat, acquired ? AccessMode.Normal : AccessMode.Future, displayLevel, true)`，并设置 `IsActive = acquired`。
  3. **映射 `displayLevel` 范围**：确保 `displayLevel` 在 `MythicInfoProgressionVM` 的行高区间 `1..10` 内（建议映射：0 阶→`1`、I 阶→`2`、II 阶→`3`、III 阶→`4`、IV 阶→`5`、V 阶→`6`、第 4 章深渊/稳态→`8`、第 5 章合流→`9`；或者在 `Level` 按实际 `1..8` 连续排列避免超过原版最大行高导致越界）。
  4. **连线与防空保护**：按 `Level` 升序串联 `IsConnected = true; PrevLevel = prevNode.Level;`（首节点 `IsConnected = false; PrevLevel = null;`），且严禁往 `ProgressionStrings` 追加空 `List<FeatureProgressionChupaChupsVM>`。
  5. **完全保留旧 `MechAscensionProgressionUIPatch` 抽离逻辑的防兼容回退**：若存在旧档已挂入原版进度表的 `Tier1..Tier10` 节点，仍照旧抽离避免污染原版列。

### B.6 技能检定、金币扣除与不消耗物品打开 IMGUI 窗口

1. **技能检定（自动输出到游戏战斗日志）**：
   - `RuleSkillCheck` 构造器：
     ```csharp
     new RuleSkillCheck(UnitEntityData initiator, StatType statType, int dc)
     ```
   - 推荐触发方式（自动写入战斗日志并触发相关重骰/修正能力）：
     ```csharp
     // 方式 1：直接通过 Rulebook 触发
     var rule = new RuleSkillCheck(unit, StatType.SkillKnowledgeArcana, dc);
     Game.Instance.Rulebook.Trigger(rule);
     bool ok = rule.Success;

     // 方式 2：使用原版封装（可选是否播报语音/日志）
     RuleSkillCheck result = GameHelper.TriggerSkillCheck(rule, context, allowBonus: true);
     ```
   - 涉及的 `StatType` 枚举值：`SkillKnowledgeArcana`、`SkillKnowledgeWorld`、`SkillLoreReligion`、`SkillUseMagicDevice`。
2. **扣除玩家金币**：
   - `bool Kingmaker.Player.SpendMoney(long amount)`（返回 `true` 表示扣除成功且余额充足，`false` 表示余额不足且不扣钱）
   - 读取余额：`Game.Instance.Player.Money`（`long`）
3. **不消耗物品 + 自定义 `ContextAction` 打开独立 IMGUI 改造终端窗口**：
   - **完全可行且为原版标准用法**：
     - 将 `BlueprintItemEquipmentUsable` 的字段设置为：
       ```csharp
       item.Type = UsableItemType.Other; // 或 UsableItemType.Utility
       item.SpendCharges = false;        // 关键：永不消耗！
       item.Charges = 1;
       item.RestoreChargesOnRest = false;
       item.HideAbilityInfo = true;
       ```
     - 注意：现有 `BlueprintHelper.ConfigureBookItem` 默认设了 `SpendCharges = true`，核心道具「便携式植入网核心」必须单独配置 `SpendCharges = false`。
     - 绑定的 `BlueprintAbility` 挂 `AbilityEffectRunAction`，内部放置自定义子类 `public class ContextActionOpenMechTerminal : ContextAction`（重写 `GetCaption()` 与 `RunAction()`），在 `RunAction()` 中调用静态方法打开 UMM/IMGUI 独立 `GUI.Window` 面板，并可通过 `Ability.Caster` 默认选中当前使用者。
     - `ActionType = UnitCommand.CommandType.Free`（或非战斗瞬发），`CanTargetSelf = true`，`Range = AbilityRange.Personal`。

---

## C. 序章至第 5 章道具投放精确 `BlueprintLoot` GUID

> 均已核对不与 `ModGuids.Vanilla` 现有 7 个改造书宝箱冲突：
> `EstrodBasement01` (`12131f3aef679d94397e8e63d0d49edf`)、`GrayGarrison03` (`5965e38f45f039a4b909a2b8b133f262`)、`LostChapel04` (`2012a693f773195469f98657e672ab0a`)、`DrezenLevel2Chest3` (`17509140c5532ad4998a3c7f73d41734`)、`AreeluLabLockpick` (`63a28b29955f4e1f86677eb6dbe85877`)、`WintersunMarhevok` (`cc0b1d5bf22e7744bbb70a25e78ce290`)、黑水工坊 `Forest_WorkshopLoot` (`f040be6c9c93b8d40a036822a8b6b2eb`)。

| 阶段 / 道具 | 区域官方名 & `BlueprintArea` GUID | 推荐主投放 `BlueprintLoot` GUID | 原版容器名与原含物 | 备选容器 GUID | 冲突检查 |
| --- | --- | --- | --- | --- | --- |
| **序章 · 0 阶**<br>《纽玫瑞亚植入日志》+「便携式植入网核心」 | 坎娜布利地底洞穴<br>`Prologue_Caves_1`<br>`bad465e5404604346bdf71ef50b3299a` | **`4092816a67254e7ea4d290c6810faf9e`** | `PF2_NaturalCaves_TerendelevScale`<br>（席拉相遇剧情旁「特伦笛利弗的鳞片」，100% 必经） | `11d711acd9bd4b89b48f920cbc5677ee`<br>`Prologue_Kenabres_Loot`（开局 4 件装备箱） | 无冲突 |
| **第 1 章中段 · I 阶**<br>核心固件 · I型 | 坎娜布利（市集广场）<br>`KenabresBurning`<br>`92180b58582ec5f43a756071cd339f52` | **`4b7d47f312f186646a05beff7f501c3b`** | `SpecialThieflingStash`<br>（提夫林密藏，含隐形魔杖等 4 件） | `7e9961c2361eb3c4baa727ce4c309fbb`<br>`EstrodTower_HiddenLoot01`（伊斯绰德塔 `+1 小圆盾`） | 避开 `EstrodBasement01` 与 `GrayGarrison03` |
| **第 2 章初~中段 · II 阶**<br>核心固件 · II型 | 麻风病人的笑容<br>`GibberingSwarm`<br>`f11fcd859faeb4b4c8299794afc27bf0` | **`df62b7b6ed3938442b35534a57465c67`** | `NaturalCaves_VescavorQueenLoot`<br>（虫母战利品，含「猎手确证」等 3 件） | `8f79b645eb40025418528a25a78ebdaa`<br>`NaturalCaves_CaravanLoot2_Good`（含「缝合戒指」） | 避开 `LostChapel04` |
| **第 2 章末~第 3 章初 · III 阶**<br>核心固件 · III型 | 眷泽城要塞二层<br>`DrezenCitadel_Level2`<br>`019995543cfe2314793bb2898d8fe66f` | **`eb43ac08841b96c4b97342116743f8c0`** | `GoodLootChest_1`（要塞二层探索箱） | `2b8eeefa70435ed46b7c7bc7af5c5a2a` `ChapelChest`；或第 3 章主城 `c651cb37595aa404990cd356138e47aa` `BookOfLaws` | 避开 `DrezenLevel2Chest3` |
| **第 3 章中后期 · IV 阶**<br>核心固件 · IV型 | 象牙迷堂<br>`IvorySanctum`<br>`982abcee3e7b25f459bef22ea22b3ab5` | **`ca51e7a3d035526489498ba816ee2299`** | `GoodLootChest1`（含「圆环面具」） | `f65148f38532e0a4ebacad5e5fe18fd7` `ZantirRuneLootContainer`；`2ea3006eaa384c55bf1b71a30e602974` `LexiconPage` | 避开 `AreeluLabLockpick` 与 `WintersunMarhevok` |
| **第 3 章末 · V 阶**<br>百面终极核心（固件 · V型） | 黑水<br>`KohhDungeon`<br>`5698ef96a0c9ffc4590a1c6a4399846c` | **`f040be6c9c93b8d40a036822a8b6b2eb`** | `Forest_WorkshopLoot`（原装「纽玫瑞亚巨剑」，可与 T2 改造书共用） | `9617e00fec7480f40a1af50a12d27ef5` `WarehouseLoot (7)`（原装「百面的头环」`PsiBlockerHelmet`） | 可共用黑水最终工坊箱 |
| **第 4 章 · 深渊歧路**<br>深渊熔炉模块 | 阿勒什尼拉 / 苛隶斐尔矿井<br>`BattleBliss` `0cf69b691e16dd144b044879b25ea7e6`<br>`ColyphyrDungeon` `c876d5303f4a19f4a80b0cc9b313db6f` | **`c474a2f9105c44e8a5543c716f2d8c9c`** | `LockpickLoot`（战斗极乐锁箱） | `e20a45fa4835b2145a99418ccf0b1aa3` `QueenReward`（苛隶斐尔矿井）；`74b469ac70eb77b45a03543a2440346b` `AasimarsSecretLoot`（下城区）；`b28ddf359d0fd994380ff6b05fa3e6a9` `Chest5_Cool`（中城区） | 无冲突 |
| **第 5 章 · 星渊同谐**<br>星渊同谐稳定器 | 伊兹 / 无间囚牢<br>`Iz` `2ccc6731787b6ec41ab5adc13f1b9ce9`<br>`TheIvoryLabyrinth` `3538511f16d45f44f8249ff710777e2d` | **`3cbfc33caf4c0ab469cd5e4ecb790b41`** | `Loot_Iz_secret`（伊兹「玻璃钥匙」密室） | `c819c42d01514a2b8483f32b8ba3a774` `GoodLoot02`（伊兹）；`10b999564ba022a40a12059dee420d18` `CommandantNotes_Container`（无间囚牢典狱长房间）；`41502f8a8da91f74ba491697d2a63bee` `GrimoireOfTheBeast_Container` | 无冲突 |

> **补充说明**：
> - 黑水 Boss `CR18_MageWithAHundredFaces_Boss`（`b77c75af5cbea5a4db030f3e0331c693`）的 `m_Loot` 为 `None`，无独立掉落表，因此应投放至上述工坊/仓库容器。
> - `World/Dialogs/c5/NumerianCamp/LabEquipment/LabEquipment_dialogue.jbp` 存在，但 `blueprints.zip` 中无独立名为 `NumerianCamp` 的 `BlueprintArea`（属于第 5 章随机遭遇/野外事件）；建议稳定器主投放点采用稳定的 **伊兹 (`Iz`)** 或 **无间囚牢 (`TheIvoryLabyrinth`)**。
> - 新档兜底检测：建议监听区域加载事件，若检测到当前区域 `AssetGuid == bad465e5404604346bdf71ef50b3299a`（`Prologue_Caves_1`）且已错过鳞片容器或玩家启用了补发开关，可安全补发至背包。

---

## D. 官方简体中文术语与有效 `{g|Encyclopedia:...}` 百科标签表

### D.1 地名与易错术语勘误（100% 以本机 `zhCN.json` 为准）

| 英文原文 | 官方简体中文译名 | 常见误译（严禁使用） |
| --- | --- | --- |
| `Leper's Smile` | **麻风病人的笑容** | 麻风病患之笑 |
| `Lost Chapel` | **失陷教堂** | 失落教堂 |
| `Tower of Estrod` | **伊斯绰德塔** | 艾斯特罗德塔 |
| `Market Square` | **市集广场** | 市场广场 |
| `Fleshmarkets` | **活畜市场** | 血肉市场 |
| `Colyphyr Mines` | **苛隶斐尔矿井** | 科里菲尔矿井 |
| `Ivory Sanctum` | **象牙迷堂** | 象牙圣所 |
| `Ineluctable Prison` | **无间囚牢** | 不可避免监狱 |
| `Blackwater` | **黑水** | 黑水镇 |
| `Kenabres` / `Drezen` / `Iz` | **坎娜布利** / **眷泽城** / **伊兹** | — |
| `Gray Garrison` | **灰兵营** | 灰色要塞 |
| `Alushinyrra` / `Battlebliss` | **阿勒什尼拉** / **战斗极乐** | — |
| `Trickster` | **诡计大师** | 诡术大师 |
| `Lore (religion)` | **学识（宗教）** / **学识：宗教** | 知识（宗教） |
| `Use Magic Device` | **使用魔法装置** | 魔法装置使用 |
| `Fast Healing` | **快速回复** | 快速医疗 |
| `Fatigued` | **疲劳** | 疲乏 |
| `Acid` / `Unholy` / `Holy` | **酸蚀** / **污邪** / **神圣** | 强酸 / 邪恶 |
| `True Seeing` | **真知术** | 真实视觉 |
| `Confused` / `Shaken` / `Frightened` | **困惑** / **战栗** / **惊恐** | 混乱 / 震颤 / 恐惧 |
| `Cleaving Shot` (`RangedCleave`) | **分裂射击** | 远程顺势斩 |
| `Spell Resistance`（属性/词条） | **法术抗力** | 法术抵抗（注：同名法术叫“法术抵抗”） |
| `Ring of Triumphant Advance` / `Bane of Spirit` | **高奏凯歌戒指** / **灵魂之灾** | — |

### D.2 职业、属性、状态与能力官方译名

- **职业**：牧师 (`Cleric`)、先知 (`Oracle`)、审判官 (`Inquisitor`)、萨满 (`Shaman`)、德鲁伊 (`Druid`)、诡计大师 (`Trickster`)
- **属性**：力量 (`Strength`)、敏捷 (`Dexterity`)、体质 (`Constitution`)、智力 (`Intelligence`)、感知 (`Wisdom`)、魅力 (`Charisma`)
- **技能**：知识（神秘）、知识（世界）、学识（宗教）、使用魔法装置、察觉 (`Perception`)
- **状态**：疲劳 (`Fatigued`)、力竭 (`Exhausted`)、恶心 (`Sickened`)、反胃 (`Nauseated`)、震慑 (`Stunned`)、麻痹 (`Paralyzed`)、石化 (`Petrified`)、流血 (`Bleed`)、困惑 (`Confused`)、战栗 (`Shaken`)、惊恐 (`Frightened`)、魅惑 (`Charmed`)、措手不及 (`Flat-footed`)
- **机制词**：轻度护命 (`Light Fortification`)、中度护命 (`Moderate Fortification`)、重度护命 (`Heavy Fortification`)、伤害减免 (`Damage Reduction`)、先攻权 (`Initiative`)、接触防御等级 (`Touch AC`)、借机攻击 (`Attack of Opportunity`)、隐蔽 (`Concealment`)、加速术 (`Haste`)、解除魔法 (`Dispel Magic`)、高等解除魔法 (`Greater Dispel Magic`)
- **伤害类型**：火 (`Fire`)、寒冷 (`Cold`)、电击 (`Electricity`)、酸蚀 (`Acid`)、音波 (`Sonic`)、力场 (`Force`)、污邪 (`Unholy`)、神圣 (`Holy`)
- **神话能力/专长**：充裕施法、精通充裕施法、高等充裕施法、持久法术、高等持久法术、偏好超魔、双武器战斗（神话）、猛力攻击（神话）、武器娴熟（神话）、武器专攻（神话）、精通重击（神话）、快速射击（神话）、分裂射击、致命瞄准（神话）、精通先攻（神话）、常备不怠、屹立不倒、盔甲专攻（神话）、大法师护甲、法术专攻（神话）

### D.3 经核实有效的 `{g|...}...{/g}` 百科超链接标签表

> 全部经 `wotr_glossary.sqlite` 的 `encyclopedia_tags` 验证（均来自官方字符串，可直接复制使用）：

| 语义 | 直接复制用法 |
| --- | --- |
| 加值 / 检定 / 技能 | `{g|Encyclopedia:Bonus}加值{/g}`、`{g|Encyclopedia:Check}检定{/g}`、`{g|Encyclopedia:Skills}技能{/g}` |
| 四大手术/探索技能 | `{g|Encyclopedia:Knowledge_Arcana}知识（神秘）{/g}`、`{g|Encyclopedia:Knowledge_World}知识（世界）{/g}`、`{g|Encyclopedia:Lore_Religion}学识（宗教）{/g}`、`{g|Encyclopedia:Use_Magic_Device}使用魔法装置{/g}`、`{g|Encyclopedia:Perception}察觉{/g}` |
| 六维属性 | `{g|Encyclopedia:Strength}力量{/g}`、`{g|Encyclopedia:Dexterity}敏捷{/g}`、`{g|Encyclopedia:Constitution}体质{/g}`、`{g|Encyclopedia:Intelligence}智力{/g}`、`{g|Encyclopedia:Wisdom}感知{/g}`、`{g|Encyclopedia:Charisma}魅力{/g}` |
| 防御 / 攻击 / 伤害 | `{g|Encyclopedia:Armor_Class}防御等级{/g}`、`{g|Encyclopedia:Touch_AC}接触AC{/g}`、`{g|Encyclopedia:TouchAttack}接触攻击{/g}`、`{g|Encyclopedia:Attack}攻击{/g}`、`{g|Encyclopedia:MeleeAttack}近战攻击{/g}`、`{g|Encyclopedia:RangedAttack}远程攻击{/g}`、`{g|Encyclopedia:BAB}基础攻击加值{/g}`、`{g|Encyclopedia:Damage}伤害{/g}`、`{g|Encyclopedia:Critical}重击{/g}`、`{g|Encyclopedia:Damage_Reduction}伤害减免{/g}` |
| 抗性 / 免疫 / 恢复 / 生命 | `{g|Encyclopedia:Energy_Resistance}抗性{/g}`、`{g|Encyclopedia:Energy_Immunity}免疫{/g}`、`{g|Encyclopedia:Fast_Healing}快速回复{/g}`、`{g|Encyclopedia:Regeneration}再生{/g}`、`{g|Encyclopedia:HP}生命值{/g}`、`{g|Encyclopedia:Temporary_HP}临时生命值{/g}` |
| 法术 / 施法 / 豁免 | `{g|Encyclopedia:Spell}法术{/g}`、`{g|Encyclopedia:Caster_Level}施法者等级{/g}`、`{g|Encyclopedia:Spell_Resistance}法术抗力{/g}`、`{g|Encyclopedia:DC}难度等级{/g}`、`{g|Encyclopedia:Saving_Throw}豁免检定{/g}`、`{g|SpellsDispelMagic}解除魔法{/g}`、`{g|SpellsGreaterDispelMagic}高等解除魔法{/g}`、`{g|SpellsHaste}加速术{/g}` |
| 动作 / 战术 / 先攻 | `{g|Encyclopedia:Free_Action}自由动作{/g}`、`{g|Encyclopedia:Swift_Action}迅捷动作{/g}`、`{g|Encyclopedia:Standard_Actions}标准动作{/g}`、`{g|Encyclopedia:Full_Round_Action}整轮动作{/g}`、`{g|Encyclopedia:Combat_Round}轮{/g}`、`{g|Encyclopedia:Initiative}先攻{/g}`、`{g|Encyclopedia:Speed}移动速度{/g}`、`{g|Encyclopedia:Concealment}隐蔽{/g}`、`{g|Encyclopedia:Flat_Footed}措手不及{/g}`、`{g|Encyclopedia:Attack_Of_Opportunity}借机攻击{/g}`、`{g|Encyclopedia:CMB}战技加值{/g}`、`{g|Encyclopedia:CMD}战技防御{/g}` |
| 常见状态 | `{g|ConditionFatigued}疲劳{/g}`、`{g|ConditionExhausted}力竭{/g}`、`{g|ConditionSickened}恶心{/g}`、`{g|ConditionNauseated}反胃{/g}`、`{g|ConditionStunned}震慑{/g}`、`{g|ConditionParalyzed}麻痹{/g}`、`{g|ConditionConfusion}困惑{/g}`、`{g|Disease_condition}疾病{/g}`、`{g|Poison_condition}毒素{/g}`、`{g|Sleeping_condition}睡眠{/g}` |
| 世界观 | `{g|Numeria}纽玫瑞亚{/g}` |

> **说明**：`wotr_glossary.sqlite` 中**无** `Encyclopedia:Spell_Penetration`、`Encyclopedia:Fortification`、`Encyclopedia:Critical_Multiplier`、`Encyclopedia:Morale` 等标签，文案中请直接使用纯文本，不要自造无效 `{g|...}` 标签。

---

## E. 初始化与读档安全红线（`v0.3.0` 故障复盘与静态审计结论）

> **全局通用避坑手册**：详见 [WotR_Mod_Pitfalls_and_SaveSafety_Guide.md](file:///E:/Antigravity%20workspace/WotR_Mod_Pitfalls_and_SaveSafety_Guide.md)。本节记录针对 `DCE 0.3.0` 实证复现及全量源码审计出的全部初始化/读档/存盘恶性隐患与修复约束：

### E.1 已导致 `v0.3.0` 读档失败的两处直接错误（GPT 已定位修复中）
1. **构造函数补丁缺参**（`src/Modules/MechAscension/MechAscensionProgressionUIPatch.cs:64`）：`[HarmonyPatch(MethodType.Constructor)]` 未指定 `new[] { typeof(IReadOnlyReactiveProperty<UnitDescriptor>) }`，导致 Harmony 找不到目标方法、UMM 标记 `[DCE] Not loaded.`。
2. **无效 Buff 标志位枚举名 `"None"`**（`src/Core/BlueprintHelper.cs:259` + `src/Modules/MechAscension/MechV3BlueprintFactory.cs:396, 517, 843`）：2.7.0x `BlueprintBuff.Flags` 中不存在 `None` 成员，三处传 `"None"` 触发 `ArgumentException` 中断 `MechAscensionModule.Configure()`，连带导致旧版兼容蓝图未注册、读档报 `Failed to load blueprint by guid dc02a2014b6a4e9192a2000000000101`。

### E.2 全量静态审计额外发现的 6 处恶性读档/存盘隐患（须一并修复加固）
1. **【P0】自定义持久化类型绑架存档（21 个自定义 `$type` 入档）**：
   - `UnitPartMechAscensionLedger`（`MechSurgeryService.cs:85`）+ 20 个 `UnitFactComponentDelegate<TData>` / `UnitBuffComponentDelegate<TData>` 经反编译 `ComponentDelegateRuntimeConverter.cs` 实证：只要访问过 `Data`（哪怕 `TData` 无 `[JsonProperty]` 字段），存盘即会将 DCE 专属 `$type` 写入 `party.json`；日后卸载 DCE 或改名/删掉任一类即永久 `JsonSerializationException`。
   - **修复要求**：纯运行期/单战临态组件改用无泛型 `UnitFactComponentDelegate` + 内存 `ConditionalWeakTable`；跨存档持久化账本优先改存原版 `Game.Instance.Player.SettingsList` 字典（若暂留 `UnitPartMechAscensionLedger` 则须永久冻结其类名与命名空间）。
2. **【P0】关闭设置开关跳过蓝图注册导致读档必炸**（`src/Main.cs:86–97`）：`if (Settings.EnableNumerianAugments)` / `if (Settings.EnableMechAscension)` 跳过 `Configure()`，关闭开关重启后凡触碰过 DCE 的存档均无法读取。**要求**：所有蓝图注册无条件执行，设置开关仅控制投放、同步与运行时效果。
3. **【P0】旧版兼容占位蓝图顺序靠后且缺少异常隔离**（`src/Modules/MechAscension/MechAscensionModule.cs:84–133`、`src/Main.cs:79–107`）：`RegisterLegacyStubBlueprints()` 必须置顶为第一步执行，且各模块与子阶段各自独立 `try/catch`；`BlueprintHelper.CreateBuff()` 对 `"None"` / `"0"` / 空串安全处理为 `(BlueprintBuff.Flags)0` 并改用 `Enum.TryParse` 降级，避免单点错误连坐炸档。
4. **【P1】`OnTurnOn()` 期间跨单位增删 `Buffs` 引发存读档集合修改异常**（`src/Modules/MechAscension/Components/NeuralLinkV3Components.cs:198`）：`NeuralLinkV3ModeComponent.OnTurnOn()` 直接调用 `NeuralLinkV3SyncHelper.SyncParty()`，在 `PreSave()` / `PostLoad()` 枚举 `Buffs` 时可能抛 `InvalidOperationException`。**要求**：移至 `OnActivate()` 执行（读档同步已由 `MechAscensionSync.OnAreaDidLoad()` 负责）。
5. **【P1】`Harmony.PatchAll()` 失败未回滚且 UI 补丁连坐核心补丁**（`src/Main.cs:40–47`）：失败后须回滚 `_harmony.UnpatchAll(_harmony.Id)`，更优解是将核心 `BlueprintsCache.Init` 补丁与纯 UI 补丁 `MechAscensionProgressionUIPatch` 分离注册，UI 补丁失败仅打日志降级。
6. **【P2】`MechAscensionSync.OnAreaDidLoad()` 无异常保护及旧版残留微漏**（`src/Modules/MechAscension/MechAscensionSync.cs:40–63`、`src/Modules/MechAscension/MechSurgeryService.cs:1659–1716`）：为 `OnAreaDidLoad` 全流程加独立 `try/catch` 保护防止阻断切图事件链；`MigrateLegacyUnit` 顺手补清旧版 `Proto_Abysium_EnemyDebuff` 与 4 个旧 `ModGuids.Mech.*_Resource`。

### E.3 本轮已实证排除的项（2.7.0x 二进制与 `Quick_209.zks` 核验通过）
- `Quick_209.zks` 中全部 44 个 DCE GUID（35 个旧版 `dc02a2...` + 9 个纽玫瑞亚 `dc01a1...`）100% 均在注册表内，且 0.2.0 存档内含 `0` 个 DCE 自定义 `$type`，存档未损坏；
- 除上述两处已知错误外，DCE 中其余全部 57 处 `AccessTools.Field/Method`、`AutoMetamagic` 的 `"SpellOnly"` 枚举及 131/131 原版蓝图 GUID 均经 2.7.0x `Assembly-CSharp.dll` 与 `wotr.sqlite` 核验匹配；
- `UnitPartSpecialMetamagic` / `UnitPartFortification` / `UnitPartSpellResistance` 内部运行态列表均无 `[JsonProperty]`；`ModifiableValue.UpdateDependentFactsAndComponents()` 原生有重入锁，`RecalculateOnStatChange` 不会引发栈溢出。

