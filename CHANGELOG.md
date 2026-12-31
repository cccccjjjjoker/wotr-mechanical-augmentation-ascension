# 更新日志

## [0.7.0 改造特质与改造书掉落](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.7.0)（2026-12-31）

- 研读改造书或安装义体植入系统后，不死生物从改造获得的六项属性值加值翻倍，活物获得的士气加值翻倍。多项改造只生效一次。
- 星舰稳态校准和星渊同谐改用同一项活物特质。高奏凯歌戒指按原始士气加值计算，原始 +4 时合计 +12。
- 原有 12 种改造书各增加 2 本，宝箱保留原有 12 本，全流程共 36 本。[查看 24 处精英与挑战怪掉落（含剧透）](docs/MechAscension_v070_Requirements.md#新增掉落映射)
- 旧档可在 UMM 中按种类或等级补领。补领计入已研读数量，并用尽所选书籍的剩余掉落份额。原有蓝图 GUID 和研读条件不变。

## 0.6.3　无缺晶锻体驱散修复（2026-12-31）

- 修复攻击命中或法术造成伤害时，无缺晶锻体可能解除队友施加的「神威如岳」等控制效果的问题。
- 自动驱散只选择目标或其盟友施加的法术增益。跳过己方召唤物施加的效果和无法确认施法者的效果。
- 保留施法者等级优先顺序、每轮每目标触发上限和驱散成功后的伤害加成。旧存档无需重选锻体。

## 0.6.2　菜单兼容性测试版

- 义体改造独立运行时分配空闲编号，仅插入本页签，移除旧的 VA2 强制位移和按编号重复绑定。
- 可选接入 WotR Service Bar 0.2.0。道具、UMM 和菜单共用页面，保留队友切换和子页定位。
- 蓝图、职业规则、图标、存档字段及 MOD ID 保持不变。

## [0.6.1 启动闪退与战斗日志上下文修复](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)（2026-12-27）

本版包含 `0.6.0` 的全部功能更新，从 `0.5.0` 或更早 `DCE` 版本可直接覆盖升级，保留原有存档与 `Settings.xml`。

### 关键修复
- 修复启动加载阶段因 `DCE` 字母序早于 `WeaponFocusPlus` 导致的误判挂载，将武器分组初始化延迟至全部模组加载完成后的 `BlueprintsCache.Init` 阶段。
- 修复内置 `FeatureParam.Equals` 分组补丁中 `== null` 触发结构体重载无限递归导致的启动闪退（改用 `object.ReferenceEquals` 并增加 `[ThreadStatic]` 重入守卫）。
- 为 `MechSurgeryService.PostCombatLog` 补全 `using (GameLogContext.Scope)`，消除 `GameLogFull.txt` 中 `ReportCombatLogManager` 反复记录 `CheckScopeGet` 堆栈的问题。

### 包含的 0.6.0 更新
- **固定三栏布局与原版交互音效**：「义体改造」页签改为固定百分比三栏布局，消除升级与切换条目时的面板宽度跳动；全控件接入原版 `UISoundController` 交互音效。
- **常规改造部件脱战单件拆装**：支持除阶层校准与「奥术超魔协处理器」外的已装部件脱战免检定单件付费卸载重选。
- **武器分组适配与 WeaponFocusPlus 兼容**：武器相关专长改为按武器分组生效并防叠层；检测到 `WeaponFocusPlus` 时自动复用 `groups.json` 并让权，未安装时默认启用内置轻量武器分组匹配（可在 UMM 面板开关）。
- **后期延伸路线平衡调整**：统一武器与施法击杀触发逻辑，并调整后期两条路线与终局形态的击杀爆裂机制与伤害类型。
- **可叠加物理 DR 重构**：全部机械飞升物理伤害减免改接原生可叠加 `AddDamageResistancePhysical` 实现，角色面板直接可见并兼容叠加规则。

## [0.6.0 固定布局、单件拆装、武器分组与可叠加 DR（已归档 · 含已知启动闪退）](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0)（2026-12-27）

> 此版本存在启动加载阶段 `FeatureParam.Equals` 递归栈溢出闪退问题，仅作历史版本留存，请直接使用 [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)。

- 重构「义体改造」页签为固定三栏布局并接入原版交互音效。
- 新增常规改造部件脱战单件付费拆装。
- 武器相关专长改为按武器分组运作并兼容 `WeaponFocusPlus`。
- 调整后期延伸路线与终局形态的击杀爆裂触发与伤害类型。
- 将机械飞升物理伤害减免改接原生可叠加实现。

## [0.5.0 原版羊皮纸改造页签与 VA2 顶栏共存](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)（2026-12-26）

- 全面重构原生顶部服务栏中的「义体改造」页签，采用原版羊皮纸底纹与金属按钮材质，修复右侧详情区域排版异常。
- 自动将 `VisualAdjustments2` 的 `VISUAL` 按钮排至顶栏正下方第二排右上角，解决顶栏按钮溢出问题。
- 实装完整机械飞升副神话道途（五阶校准、战术神经网、3 套核心操作系统、8 种天陨铁锻体、17 项赛博植入物、3 项终极核心、后期延伸与 48 枚原版风定制图标）及 6 项纽玫瑞亚科技改造手册。
