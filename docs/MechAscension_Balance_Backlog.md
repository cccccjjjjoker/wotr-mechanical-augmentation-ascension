# 机械改造飞升（Mechanical Augmentation Ascension）待办平衡需求

记录时间：2026-12-26  
当前版本：`v0.5.0`  
状态：待实装（仅记录需求，暂未改动代码）

---

## 第 4 章双分支与第 5 章合流「击杀爆裂」平衡调整

### 现状基线（`v0.5.0`）
- **第 4 章 · 深渊血肉超频（代价线）**（`CapstoneAndLateGameComponents.cs` → `Act4AbyssOverclockComponent.OnEventDidTrigger(RuleDealDamage)`）：
  - 触发方式：本人通过任意伤害（武器或法术）击杀敌人时触发，按战斗内 `KilledIds` 去重。
  - 范围与伤害：目标周围 `3.5m` 内其余敌人，造成 `15 + 5 × 机飞阶层`（五阶时为 `40` 点）无视减免的**污邪（Unholy）**伤害。
- **第 4 章 · 星舰稳态校准（无代价线）**（`Act4StarshipCalibComponent`）：当前**无**击杀爆裂机制。
- **第 5 章 · 星渊同谐（合流线）**（`Act5AstralHarmonyComponent`）：合流后会移除第 4 章分支本体，当前**无**击杀爆裂机制。

### 拟定调整需求
1. **第 4 章 · 星舰稳态校准（稳态线）**
   - 新增与代价线同源的**击杀爆裂**机制（武器与施法击杀均触发，保留 `KilledIds` 幂等防重与范围 `3.5m`）。
   - **伤害/增幅为代价线的一半**（按五阶基线即 `(15 + 5 × 机飞阶层) / 2`，五阶为 `20` 点；若后续代价线爆裂数值有调整，稳态线同步保持 `50%` 比例）。
   - 伤害类型建议与星舰主题一致（如力场 `Force` 或与合流线保持统一）。
2. **第 5 章 · 星渊同谐（合流线）**
   - 保留/新增**击杀爆裂**机制（武器与施法击杀均触发），避免第 4 章升级到第 5 章合流时丢失该爽感与清杂能力。
   - **伤害类型由污邪（Unholy）改为神圣（Holy）或力场（Force）**（最终实装时在二者中敲定其一；推荐纯力场或神圣无视减免，与“净化深渊反噬”的设定一致）。
   - 数值保持不低于代价线全额（或随合流进一步小幅强化，实装前确认具体系数）。

### 关联源码位置
- 逻辑组件：`src/Modules/MechAscension/Components/CapstoneAndLateGameComponents.cs`
  - `Act4AbyssOverclockComponent`
  - `Act4StarshipCalibComponent`
  - `Act5AstralHarmonyComponent`
- 文案同步：`src/Modules/MechAscension/MechImplantCatalog.cs`（`Act4Branches`、`Act5Harmony`）

---

## 前排生存属性重心调整：提升 AC 权重，削弱对不可叠加 DR 的依赖

### 痛点与设计背景
- 在《开拓者：正义之怒》的战斗结算中，前排坦克对 **防御等级（AC）** 的收益远高于 **伤害减免（DR）**。
- **DR 在规则上不可叠加**（仅取最高值），当前机械飞升中多个节点（如操作系统、天陨铁锻体、赛博植入物、终极飞升核心等）分散提供了不同档位的 `DR X/-`，彼此间或与职业/装备自带 DR 严重重叠、实际收益浪费。

### 拟定调整方向
- 后续统一盘点机械飞升内所有提供 `DR` 的前排/防御向节点（例如「纳米狂暴核心」「精金锻体」「痛觉编辑器」「超限天陨熔炉」「神圣号超载矩阵」等）：
  - 减少重复、低收益的 DR 投放；
  - 将前排防御预算显著向 **AC（优先考虑不易与常规加值冲突的加值类型，如闪避、科技加值等）** 或其他能与 AC 良性互补的生存机制倾斜，避免各模块间互相挤占失效。
- 具体逐项替换数值待后续实装前统一出对照表确认。

### 关联源码位置（待排查与评估）
- `src/Modules/MechAscension/Components/OperatingSystemComponents.cs`
- `src/Modules/MechAscension/Components/SkymetalForgingComponents.cs`
- `src/Modules/MechAscension/Components/CyberImplantComponents.cs`
- `src/Modules/MechAscension/Components/CapstoneAndLateGameComponents.cs`
- `src/Modules/MechAscension/MechImplantCatalog.cs`

---

## 所有武器相关专长与能力统一改为按「武器分组」生效

### 痛点与设计背景
- 目前机械飞升中涉及特定武器的授予（如「视觉皮层超算模块」的武器专攻、精通重击及其神话版本等）均按单一具体 `WeaponCategory` 选择（下拉多达 38 种武器），不仅选单冗长，流程中更换同类武器也会导致专长/能力失效。

### 拟定调整方向
- **适用范围扩大至全部武器相关项**：不止武器专攻与精通重击，**只要是武器相关、涉及武器类别/分组的专长与能力（无论普通版还是神话版，含现有及后续新增项）**，统一改为**按武器分组（Weapon Group）**选择与生效，覆盖该分组下的全部武器。
- **参考与兼容**：实装前先考察本机游戏 `Mods\` 目录下已安装的**武器分组 Mod**（如 `WeaponFocusPlus` 等）的分组划分与实现方式：
  - 对齐该 Mod 的武器分组表与扩展逻辑；
  - 若本机已安装该 Mod，确认兼容性，避免重复授予、重复叠层、账本冗余或漏武器；
  - 同时兼顾未安装该 Mod 的玩家，确保按武器分组选择与生效开箱可用。

### 关联源码位置
- `src/Modules/MechAscension/MechImplantCatalog.cs`（`WeaponCategories` 及所有武器相关选项定义）
- `src/Modules/MechAscension/MechSurgeryService.cs`（所有涉及 `WeaponCategory` 的授予与账本记录逻辑）
- `src/Modules/MechAscension/MechAugmentWindowPCView.cs`（武器选择子面板）
- 其余后续涉及武器类别筛选的组件文件

---

### 暂不处理项（用户已明确搁置）
- 两道第 5 章纪念烙印的加值类型与老档 `dc02` 残留开关清理，暂不改动。
