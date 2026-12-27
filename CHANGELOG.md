# 更新日志

## [0.6.1 启动闪退与战斗日志上下文修复](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)（2026-12-27）

本版包含 `0.6.0` 的全部功能更新，从 `0.5.0` 或更早 `DCE` 版本可直接覆盖升级，保留原有存档与 `Settings.xml`。

### 关键修复
- 修复启动加载阶段因 `DCE` 字母序早于 `WeaponFocusPlus` 导致的误判挂载，将武器分组初始化延迟至全部模组加载完成后的 `BlueprintsCache.Init` 阶段。
- 修复内置 `FeatureParam.Equals` 分组补丁中 `== null` 触发结构体重载无限递归导致的启动闪退（改用 `object.ReferenceEquals` 并增加 `[ThreadStatic]` 重入守卫）。
- 为 `MechSurgeryService.PostCombatLog` 补全 `using (GameLogContext.Scope)`，消除 `GameLogFull.txt` 中 `ReportCombatLogManager` 反复记录 `CheckScopeGet` 堆栈的问题。

### 包含的 0.6.0 更新
- **固定三栏布局与原版交互音效**：「义体改造」页签改为固定百分比三栏（左 24% / 中 36% / 右 40%），消除升级与切换条目时的面板宽度跳动；全控件接入原版 `UISoundController` 音效。
- **非阶层改造项单件付费卸载**：支持脱战免检定单件拆装更换（天陨铁锻体 / 赛博植入物 2,000 金币；核心操作系统 / 终极核心 / 合流前分支 5,000 金币；「奥术超魔协处理器」维持单件锁定以保护超魔前置链）。
- **武器分组适配与 WeaponFocusPlus 兼容**：武器专攻、精通重击及其神话版本按武器分组生效，底层仅授予单代表武器类别防叠层；检测到 `WeaponFocusPlus` 时自动复用 `groups.json` 并让权，未安装时默认启用内置轻量武器分组匹配（可在 UMM 面板开关）。
- **后期击杀爆裂平衡调整**：新增共用 `KillBlastHelper`（武器与施法击杀均触发、幂等防重）；星舰稳态校准补齐深渊路线 50% 强度的纯力场击杀爆裂，星渊同谐合流线保留击杀爆裂并改为纯力场伤害（五阶 50 点）。
- **可叠加物理 DR 重构**：精金锻体、纳米狂暴核心、超限天陨熔炉与神圣号超载矩阵光环全部改接继承原版 `AddDamageResistancePhysical`（`IsStackable = true`）的 `MechStackablePhysicalDR`，角色面板可见并兼容叠加规则。

## [0.6.0 固定布局、单件拆装、武器分组与可叠加 DR（已归档 · 含已知启动闪退）](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0)（2026-12-27）

> 此版本存在启动加载阶段 `FeatureParam.Equals` 递归栈溢出闪退问题，仅作历史版本留存，请直接使用 [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)。

- 重构「义体改造」页签为固定三栏布局并接入原版交互音效。
- 新增非阶层校准项脱战单件付费卸载。
- 武器相关专长改为按武器分组运作并兼容 `WeaponFocusPlus`。
- 调整第 4 章稳态线与第 5 章星渊同谐合流线的击杀爆裂为纯力场伤害（武器与施法击杀均触发）。
- 将 4 处物理 DR 改接原生可叠加 `AddDamageResistancePhysical`。

## [0.5.0 原版羊皮纸改造页签与 VA2 顶栏共存](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)（2026-12-26）

- 全面重构原生顶部服务栏中的「义体改造」页签，采用原版羊皮纸底纹与金属按钮材质，修复右侧详情区域排版异常。
- 自动将 `VisualAdjustments2` 的 `VISUAL` 按钮排至顶栏正下方第二排右上角，解决顶栏按钮溢出问题。
- 实装完整机械飞升副神话道途（五阶校准、战术神经网、3 套核心操作系统、8 种天陨铁锻体、17 项赛博植入物、3 项终极飞升核心、后期双分支与终局星渊同谐、48 枚原版风定制图标）及 6 项纽玫瑞亚科技改造手册。
