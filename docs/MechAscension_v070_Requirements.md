# 机械改造飞升版本更新需求单 · 已发布（v0.7.0）

记录时间：2026-12-31 · 开发基线：`v0.6.3`

状态：**已发布（v0.7.0）**。[发布记录](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.7.0)。实机验收尚未完成。

---

## R1. 「亡灵 vs 活物」改造分流机制（基础属性 ×2 / 士气加值翻倍）

- **状态**：已发布（v0.7.0）
- **归属模块**：`NumerianAugments`（纽玫瑞亚科技改造手册）+ `MechAscension`（机械飞升）
- **关联源码**：
  - `src/Modules/NumerianAugments/NumerianAugmentsModule.cs`
  - `src/Modules/MechAscension/MechV3BlueprintFactory.cs`
  - `src/Core/AugmentationTraits.cs`、`src/Modules/MechAscension/MechImplantCatalog.cs`

### 已拍板规则
1. **亡灵（不死生物）改造特质：全部改造的六维基础属性加值 `×2`**
   - **设定依据**：不死生物对金属与纳米植入物排异更低，能在基础属性承载上发挥出更高上限，并弥补亡灵吃不到变形法术属性红利的短板。
   - **生效范围（全部）**：覆盖**纽玫瑞亚改造书**与**机械飞升**内所有提供**力量、敏捷、体质、智力、感知、魅力**六维基础属性加值的节点；其余非属性词条（AC、接触 AC、护命、技能检定、法术 DC、攻伤等）维持 `×1` 不变。
   - **「增强心脏」保持体质不变**：不做“体质转魅力”的转换，保持设定逻辑一致。
   - **存档安全实现**：不拆独立 GUID，通过运行时不死生物判定动态补齐额外 `1×` 六维属性差值，旧档直接追溯生效、卸载不坏档。
2. **活物改造特质：活物改造体获得的士气加值（`ModifierDescriptor.Morale`）翻倍**
   - **挂载方式**：作为**活物改造体通用特质**生效（对接入改造系统的活物角色生效，不死生物不享受此项）。
   - **与第 4/5 章旧士气增幅的关系**：采用**升级替换**（直接升格为翻倍 `×2`，不叠加成 `+125%`），并同步更新第 4/5 章相关文案。

### 实现说明

- 角色研读任一改造书，或安装「义体植入系统」后生效。读档、研读、替换、拆除及生物类型变化时刷新。仅用运行时弱引用缓存，不另存属性副本。
- 按原版 `UndeadType`（`734a29b693e9ec346ba2951b27987e33`）判定。已核对巫妖转化、同伴及吸血裔蓝图。本机 `UnitDescriptor.IsUndead` 检查的是「负向能量亲和」，仅具有该特性的吸血裔仍按活物结算。构装体不享受活物士气。
- 仅补齐当前有效的改造来源正属性加值。纤维肌肉加力量、敏捷，增强心脏加体质，升级版神经系统加智力，钢铁神格加全六维。增强心脏保留体质目标，若原版 `UndeadHealth` 禁用体质，沿用原版禁用规则，不强制启用或转为魅力。
- 活物沿用原版士气同类取高、过滤和负值规则。额外处理直接相加的规则检定、临时技能加值和直接复制修正值的武器伤害。第 4 章旧值实际为 +25%，第 5 章为 +50%。两组共 24 个旧隐藏蓝图按原 GUID 空置，读档清理它们留下的修正值。
- `GetDescriptorBonus` 保留原始同类加值，供高奏凯歌戒指等效果独立计算。原始士气 +4 时，改造体获得 +8，戒指按原始值再加 +4，合计 +12。嵌套查询或异常退出后恢复正常结算。

### 实机验收清单
- [ ] 不死生物角色同时持有纽玫瑞亚改造书与机械飞升节点时，六维基础属性加值精确翻倍（增强心脏仍为体质），AC/护命/DC/技能等保持 `1×`；旧档载入自动生效无重复叠层。
- [ ] 活物改造体角色在英雄气概、高等英雄气概、英雄祈神、狂暴/血涌等士气加值下精确按翻倍结算，且第 4/5 章合流后为升级替换而非重复叠层。
- [ ] 原始士气 +4 时，活物改造体装备、卸下高奏凯歌戒指后，面板与实际检定依次为 +12、+8。

---

## R2. 现有纽玫瑞亚改造书合法获取数量提升至 3 倍（新增份额由精英/挑战怪掉落）

- **状态**：已发布（v0.7.0）
- **归属模块**：`NumerianAugments`
- **关联源码**：`src/Modules/NumerianAugments/NumerianAugmentsModule.cs`、`src/Modules/NumerianAugments/NumerianAugmentsUI.cs`、`src/Modules/NumerianAugments/BookRewards.cs`

### 已拍板规则
- 不新增新种类改造书，将**现有 6 项纽玫瑞亚改造书（T1 基础手册 + T2 超频卷籍）的合法获取数量提升至目前的 3 倍**（即每项 T1 基础手册 **3 本**、T2 超频卷籍 **3 本**，全流程合计 **36 本**）。
- **投放方式**：
  - 原有 6 处 T1 世界宝箱与第 3 章黑水核心工坊 T2 宝箱各保留既有 `1` 本；
  - 每项**多出来的 2 本 T1 与 2 本 T2（共 12 本 T1 + 12 本 T2）**分配至游戏流程中各章节的**精英怪与可选高难挑战怪（如隐藏挑战怪 / 章节精英 Boss）战利品池**掉落，提升挑战激励；
  - 已从本地 `blueprints.zip` 核对并敲定具体的 24 个精英/挑战怪掉落映射表（按章节节奏分配 T1 于第 1–3 章精英/挑战怪、T2 于第 3–5 章精英/挑战怪），并同步适配旧档已击杀对应怪物时的安全补领逻辑。

### 新增掉落映射

下表均为原版 `BlueprintUnit`。每行掉落 1 本，对应原有物品。已在本机 `blueprints.zip` 和主线场景资源中逐项核对，名称按官方简中与英文词库核对。法雄在两套场景中出现，德斯卡瑞高阶女祭司有两处引用，同一战役按蓝图只结算一次。可选战斗需要实际击杀，绕过或和平解决不掉书。

| 章 | 等级 | 改造 | 官方简中名 | 英文名 | 单位蓝图名 | 蓝图 GUID |
|---:|:---:|---|---|---|---|---|
| 1 | T1 | 升级版神经系统 | 邪教徒死灵师 | Cultist Necromancer | KenabresBurning_Necromancer_Miniboss | d6301782519486e4aacdca6fa3140452 |
| 1 | T1 | 植入眼 | 法雄 | Faxon | Faxon | 973973a64d64bc645941f134ab39e478 |
| 1 | T1 | 不锈皮肤 | 欧席鲁伯 | Othirubo | Othirubo_Boss | 79cf46ea255f8294a9a599b10ff86ffd |
| 1 | T1 | 力场盾牌 | 杰斯琳 | Jeslyn | Jeslyn_Boss | ddada83b9a60a8e4fbc3bb73ac36f66e |
| 2 | T1 | 增强心脏 | 努金尼斯 | Nulkineth | Nulkineth_LostChapel | 54d59e06943b6ee46b7586644813c7d9 |
| 2 | T1 | 纤维肌肉 | 灾劫巨口 | Blightmaw | VeryOptionalGlabrezu_Miniboss | 7a5501ce11c3a2f4d8a99e2c71476eee |
| 2 | T1 | 不锈皮肤 | 乔兰·卫恒 | Joran Vhane | JorunVane_Miniboss | 2d1db3b8106aa974ca0cc998a1e39172 |
| 2 | T1 | 升级版神经系统 | 幽妥利亚斯 | Eustoyriax | Eustoyriax_Miniboss | 2c91c5f6c86b7e949b102aa0cdc01298 |
| 3 | T1 | 纤维肌肉 | 莫维格 | Morveg | Morveg_ForBattle | 9b6e3c07712b06346b50a65e6ece7532 |
| 3 | T1 | 植入眼 | 衰悲野鬼 | Siabrae | WintersunSiabrae | 91e65b4320ecd7a4eb4d06e63bfb846a |
| 3 | T1 | 增强心脏 | 卡菈酋长 | Chief Khara | CyborgChiefFemale_Boss | 4b7ba40dd891acf4bbb0582d65b6f506 |
| 3 | T1 | 力场盾牌 | 增强火蜥蜴监督者 | Augmented Salamander Overseer | CR17_CyborgSalamander_Boss | 1d41c13cb3ac51648b689d3a86d35b92 |
| 3 | T2 | 力场盾牌 | 巴弗灭高阶祭司 | Baphomet High Priest | MidnightFane_BaphometPriest | 9b5c7222d72560544b7c18ff9f6c2595 |
| 3 | T2 | 纤维肌肉 | 德斯卡瑞高阶女祭司 | Deskari High Priestess | MidnightFane_DeskariPriestess | 958f59750bcbd314a860dcaf6ad37829 |
| 3 | T2 | 升级版神经系统 | 诺缇库拉女祭司歌蕊丝乐 | Gresilla, Priestess of Nocticula | MidnightFane_NocticulaPriestess | 2d6fe3abc0ed7364ba48e604ae2471bd |
| 3 | T2 | 植入眼 | 取乐的黑暗 | Playful Darkness | PlayfulDarknessDeathsnatcher | a1b06220efb4f0545a870ce52fadd678 |
| 4 | T2 | 增强心脏 | 米勒兹梅拉 | Melazmera | Melazmera | 85c7a3fd80f93db43a3e588ba5f5f9bc |
| 4 | T2 | 不锈皮肤 | 残暴歼灭魔机 | Vicious Devastator | LairDevastator | 8b9a89943f3c1d144b8ce038587d8d79 |
| 4 | T2 | 植入眼 | 阿勒什尼拉傲慢望族 | Alushinyrra's Arrogant Aristocrat | CambionMinibossKineticist | 6c06f8b57f2c4924e9d4323acc007d9e |
| 4 | T2 | 力场盾牌 | 拉特沃克 | Latverk | Latwerk | 6e7e12e60bfe9d4419aa908c945933d0 |
| 5 | T2 | 升级版神经系统 | 安尼莫拉 | Anemora | Anemora | de4180f17c9f0a64687707cd6af1865a |
| 5 | T2 | 增强心脏 | 剔骨人 | Filleted Man | FilletedMan | df09eefd7ede4f11a6426ea20e12e496 |
| 5 | T2 | 纤维肌肉 | 刀匠 | Bladesmith | FinneanArmourer | 96b1f7d9dc8e2a9408c45c835632d178 |
| 5 | T2 | 不锈皮肤 | 厄德帕希 | Alderpash | AlderpashLich25 | 72bc5adfe506b6f4ba419963b036a553 |

### 发放与补领

- 旧投放开关同时管理宝箱与精英掉落。原 6 个 T1 宝箱及黑水工坊 T2 宝箱保持不变。每项每级 1 本来自宝箱，另 2 本来自上表，合计 T1 和 T2 各 18 本。
- 原版 `IUnitHandler.HandleUnitDeath` 触发后按单位 GUID 加入战利品。若死亡时有 `Unlootable` 状态，直接加入队伍背包。每份存档通过原版 `Player.SettingsList` 保存有命名空间的物品 ID、计数和补领标记，不新增自定义序列化类型。
- 在模组设置中展开「旧存档补领改造书」，按单项或整级补齐。背包、三个共享仓库和全体已研读角色合计，T2 同时占用一本 T1，同一个角色同级只算一次。与本版记录的历史最高计数取大，最多补到 3 本。旧版本已售出、丢弃或离队且不再留有记录的书无法倒推出历史归属。
- 补领用于已错过的掉落，不检查任务进度。**补领会占用同种同级全部剩余份额**，包括尚未击杀的敌人及未拾取的原始掉落。保留既有 T1 防重复研读、T2 前置与替换规则。

### 实机验收清单
- [ ] 新档全流程可合法获取每项 3 本 T1 手册与 3 本 T2 超频卷籍；目标精英/挑战怪掉落正常且无重复/漏掉。
- [ ] 旧档（含已清完对应精英/挑战怪的存档）可通过安全方式补领差额数量；同一角色防重复研读与既有 12 个物品/特性 GUID 保持不变。

---

## 离线验证

- Release 编译 0 警告、0 错误。以本机游戏程序集离线挂接 10 个 Harmony 目标方法，运行 130 项断言，覆盖属性过滤、士气正负值、重复计算、类型切换、武器与技能结算以及补领计数。测试使用内存构造的角色和物品，不涉及实际游戏存档。
- 24 个不同单位全部命中蓝图与场景引用，12 种书各分配 2 个新增掉落点。原 12 个物品、12 个研读能力、12 个特性 GUID 及可叠加物理 DR 实现未修改。
- 实机尚需确认剧情死亡、尸体转掉落袋、旧档加载与升级前后反复读档、补领后再开箱及卸载后的存档加载。

---

## 明确暂缓 / 搁置项
- **前排生存节点 DR 转 AC**（原 `MechAscension_Balance_Backlog.md` 遗留项）：**暂缓**。在当前可叠加物理 DR 机制下前排肉度已足够，不再将 DR 节点改为 AC。
