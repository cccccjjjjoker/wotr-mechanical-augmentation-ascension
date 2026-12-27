# 需求单：DCE（Dark Codex Expanded）v0.3.2 机械飞升操作界面高可读性改造 + 图标修复

> **项目路径**：`e:\Antigravity workspace\DCE`（.NET Framework `net481`，WotR 2.7.0x，UMM + Harmony）
> **部署目录**：`D:\Steam\steamapps\common\Pathfinder Second Adventure\Mods\DCE`
> **参考样本**：本机已安装的附魔 Mod **`CraftingSystem` v1.9.9**（`D:\Steam\steamapps\common\Pathfinder Second Adventure\Mods\CraftingSystem\CraftingSystem.dll`，关键参考类 `CraftingSystem.CraftingUI`）

---

## 一、硬性约束（严禁违背）

1. **严禁破坏既有业务与战斗逻辑**：
   - 严禁修改 `Modules/NumerianAugments/` 下任何文件；
   - 严禁修改 `ModGuids.cs` 中任何已有 GUID，严禁破坏老档迁移、三通道手术检定、记账防重、洗点幸存与战斗组件逻辑；
   - 仅限修改本需求单列出的目标文件（`MechAscensionUI.cs`、`Settings.cs`、`IconLoader.cs`、`assets/Icons/` 及后处理脚本、以及 `Info.json`/`DCE.csproj` 版本号）。
2. **性能红线（零闲置开销）**：
   - `MechTerminalWindowHost` 关闭时必须保持 `enabled = false`（零每帧 `OnGUI` 开销）；
   - 全部 `GUIStyle`、纯色 `Texture2D`（背景/卡片/边框/高亮）必须**静态懒加载缓存**，并统一设置 `hideFlags = HideFlags.DontUnloadUnusedAsset`，严禁在 `OnGUI()` 每帧 `new GUIStyle` 或 `new Texture2D`；
   - 图标与文本查表零每帧磁盘 IO、零热路径 LINQ 分配。
3. **编译与验收标准**：
   - Release 编译（`dotnet build "e:\Antigravity workspace\DCE\src\DCE.csproj" -c Release`）必须 **0 警告 0 错误**；
   - 同步产物（`DCE.dll`、`Info.json`、`Assets\Icons\*.png` 共 45 个文件，不含 `.pdb` / `_raw` / `_tools`）至 `e:\Antigravity workspace\DCE\dist\DCE\` 与游戏目录 `D:\Steam\steamapps\common\Pathfinder Second Adventure\Mods\DCE\`。

---

## 二、任务 A：改造终端操作界面重构（核心重点 · 参考 `CraftingSystem.CraftingUI`）

### 2.1 当前痛点（`e:\Antigravity workspace\DCE\src\Modules\MechAscension\MechAscensionUI.cs`）
- 使用裸 `GUI.Window` 与默认 Unity IMGUI 皮肤：窗口半透明透出背后花哨游戏画面，字号小且无颜色层级，白灰字挤成一团，可读性极差；
- 未做高分辨率（2K/4K）DPI 缩放；
- 所有条目（17 项赛博植入物、8 项天陨铁等）把完整长描述直接平铺在单列滚动框里，没有图标预览、没有分类筛选、没有左右分栏（列表 vs 详情）；
- 4 项自选子项（12 超魔、11 偏好超魔、8 法术学派、38 武器分类、10 防护能力）使用 `< 选项 >` 左右箭头翻页，在 38 种武器分类里翻找非常折磨；
- 缺少 Esc 关闭与窗口区域鼠标/滚轮事件消费，容易穿透缩放游戏地图。

### 2.2 目标设计（对齐 `CraftingSystem.CraftingUI` 的高可读视觉与交互规范）

#### 1) 窗体视觉基底与 DPI 缩放（必做）
- **全屏压暗遮罩**：终端开启时先绘制全屏半透明黑底（如 `new Color(0f, 0f, 0f, 0.72f)`），彻底隔绝背后游戏场景干扰。
- **实心深色不透明主面板 + 清晰边框**：
  - 窗体底板采用不透明深炭色（建议 `new Color(0.11f, 0.12f, 0.15f, 0.98f)`），卡片底板 `new Color(0.16f, 0.18f, 0.22f, 1f)`，选中/高亮卡片 `new Color(0.20f, 0.27f, 0.34f, 1f)`，外框画 `2px` 沉稳金属灰/暗金描边（`DrawBorder`）。
- **自适应 `GUI.matrix` 缩放**（参考 `CraftingSystem.CraftingUI`）：
  - 基于 `1920×1080` / `2560×1440` 自动计算默认缩放倍率（同时在 `Settings.cs` 增加 `TerminalScalePercent` 可调滑块，范围 `75% ~ 200%`，默认按屏幕高度自适应，例如 1080p≈100%、1440p≈125%、4K≈165%）；
  - 渲染时保存/恢复 `GUI.matrix`（`try { ... } finally { GUI.matrix = prevMatrix; }`），确保任何异常绝不污染游戏其他 IMGUI（如 UMM）。
- **明确 5 级字号 + 高对比配色体系**：
  - 标题 `20px`（加粗暖金 `#E8C872`）、分节标题 `16px`（加粗亮白 `#F2F5F8`）、正文 `14px`（高对比浅灰白 `#DCE2EA`，`wordWrap = true`）、次级标注/前置 `12px`（柔灰 `#9BA7B8`）、状态徽章色：已完成/已安装（翡翠绿 `#6EE7B7`）、可操作/待领取（亮青/琥珀金 `#38BDF8` / `#FBBF24`）、未满足/战斗中/代价警告（珊瑚红 `#F87171`）。
- **输入体验**：
  - 支持按 `Esc` 一键关闭终端；
  - 窗口及遮罩层消费鼠标点击与滚轮事件（阻止透传缩放底层地图）；
  - 居中宽幅大窗口（逻辑基准宽约 `1160px`、高约 `740px`，自动按缩放后屏幕钳制不越界）。

#### 2) 结构化分栏布局（告别单列长文字堆砌）
- **顶部固定栏（高度紧凑、信息一眼可读）**：
  - 左：标题「纽玫瑞亚义体改造终端」+ 当前角色核心槽位摘要徽章（如 `阶层 III/V | 天陨铁 2/3 | 植入物 1/2 | 协同 6`）；
  - 右：界面缩放 `- / 100% / +` 快捷微调 + 醒目「关闭 (Esc)」按钮；
  - 第二行：**角色切换条**（支持自动换行或横向清晰按钮卡片，清晰标注主角 `[4槽]`、队友 `[2槽]`、当前阶层、`[待选 N]` 亮黄角标）；
  - 第三行：**三通道手术检定条**（用清晰高亮色块区分当前选中通道，实时对比「学者最高技能 vs 下阶 DC」、「神术同伴学识宗教 vs DC」、「营地金币费用 vs 余额」，战斗中在顶栏展示醒目红色禁止横幅）。
- **主内容区：左列表 + 右详情（双栏大师-详情视图，强烈参考附魔 Mod 体验）**：
  - 适用于 **核心操作系统 / 天陨铁锻体 / 赛博植入物 / 终极与第 4–5 章** 四个核心页签：
    * **左侧列表栏（约 42% 宽）**：
      - 顶部带定位筛选胶囊按钮（仅在「赛博植入物」页签：全部 / 施法 / 近战 / 远程 / 前排与坦克 / 纯科技）+ 快捷搜索框（支持中文关键词筛选）；
      - 紧凑卡片列表：每行显示 **36×36 图标**（调用 `IconLoader.Load(...)?.texture`）+ **加粗名称** + **短状态标签**（`已安装` / `可安装` / `待自选` / `锁定`），点击即在右侧展示完整详情，一目了然不翻页地狱！
    * **右侧详情与操作栏（约 58% 宽）**：
      - 顶部展示 **56×56 大图标** + 名称 + 定位/部位/阶层标签 + 醒目大号主操作按钮（如「安装此系统」「铸入天陨铁」「执行安装」）；
      - 中部为清爽排版、自动换行、带富文本高亮关键字（保留自然段落与数值高亮，清除原始 `{g|...}` 百科标签但可转换为可读颜色高亮）的完整效果说明；
      - 底部（若为 4 项带自选子项的植入物）：直接展开**高可读网格式选择面板**（见下条）。
- **4 项自选子项交互彻底升级（淘汰 `< >` 箭头）**：
  - 「奥术超魔协处理器」「伺服战斗机械臂」「视觉皮层超算模块」「青凝钢骨架镀层」的待选子项不再用 `< >` 一个个点；
  - 改为直观的**多列按钮网格（`SelectionGrid` / 分组流式按钮）**，且对 **38 种武器分类** 增加 1 行即时中文搜索框（输入“长”“巨”“弓”秒筛），点选即高亮预览，再点底部醒目「确认授予」按钮（若老档已学对应原版专长，按钮旁提前标注提示“角色已原生习得，将自动转为数值补偿”）。
- **总览与启程页签（页签 0）**：
  - 改为清晰的**阶层进度时间轴卡片**（0 阶底座 + I–V 阶固件 + 第 4/5 章遗物持有状态），每阶标明产地、固件是否持有、检定 DC/费用与一键手术按钮；
  - 底部/顶部状态反馈条使用醒目带色横幅展示最近一次手术检定骰值、成功/失败结果与补偿日志。

#### 3) 特别细节提醒（与现有 `MechImplantCatalog` 配合）
- 当前 `MechAscensionUI.StripTags` 仅粗暴剥离 `{g|...}` 标签；建议升级为将 `{g|Encyclopedia:...}词条{/g}` 转为温和可读高亮（如 `<color=#93C5FD>词条</color>`），且在 `GUIStyle` 中开启 `richText = true`，阅读体验会瞬间提升一个档次；
- 保留 UMM 面板入口（`MechAscensionUI.Draw()`）简洁清晰，一键即可打开上述游戏内改造终端。

---

## 三、任务 B：新图标 2 项实锤缺陷修复（一并落地）

### 3.1 修复 `IconLoader.cs` 纹理被 Unity 切图/读档卸载的问题
- **文件**：`e:\Antigravity workspace\DCE\src\Core\IconLoader.cs`
- **根因**：`Load()` 中动态创建的 `Texture2D` 与 `Sprite` 未设置 `HideFlags.DontUnloadUnusedAsset`；WotR 切图/读档调用 `Resources.UnloadUnusedAssets()` 时可能将未挂载在当前场景的动态图标卸载，造成游戏内图标变白块或消失。
- **修复**：
  ```csharp
  tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
  sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
  ```
  并在 `Cache.TryGetValue` 命中后额外检查 `cached.texture != null`，确保万无一失。

### 3.2 修复 5 个背包道具图标“不透明实心黑方块”问题
- **根因**：核查 WotR 原版 `Bundles\icons` 及 `DarkCodex`/`ExpandedContent` 确认：
  - **技能/特性/能力图标**在 UI 框内为 `64×64` 不透明底方块（`alpha = 255`）；
  - **背包道具图标**（`BlueprintItem`）全部为 **Alpha 透明底抠图**（`alpha = (0, 255)`），直接悬浮在游戏浅米色羊皮纸物品栏格上。
- 当前以下 **5 个背包道具图标** 误用了实心暗黑背景，导致背包中出现突兀黑方块：
  1. `implant_logbook.png`（《纽玫瑞亚植入日志》）
  2. `implant_core.png`（便携式植入网核心）
  3. `firmware_chip.png`（核心固件 I–V 型共用）
  4. `abyss_furnace_module.png`（深渊熔炉模块）
  5. `astral_stabilizer.png`（星渊同谐稳定器）
- **修复方案**：
  - `implant_logbook.png`：直接从原版 `GoodJoyBook` 保留原生透明 Alpha 通道导出 `64×64` RGBA PNG（**不要**叠加暗色径向背景板！）；
  - `implant_core.png`、`firmware_chip.png`、`abyss_furnace_module.png`、`astral_stabilizer.png`：基于 `e:\Antigravity workspace\DCE\assets\Icons\_raw\` 中对应的 4 张高分辨率原画，编写边缘连通暗色背景智能抠图脚本（基于四角泛洪 + 边缘平滑羽化去黑底，保留主体内部暗部与半透明光晕），导出干净透明底的 `64×64` RGBA PNG；
  - 其余 **38 枚技能/特性/神经网/操作系统/天陨铁/植入物/终极图标** 保持暗底不透明方块风格不变（与原版技能框一致）；
  - 更新 `e:\Antigravity workspace\DCE\assets\Icons\_tools\process_icons.py`，标记这 5 个道具图标为透明通道保留模式，并生成一张**浅米色羊皮纸背景模拟预览图**核实 5 枚道具抠图边缘干净、无黑边锯齿。

---

## 四、交付与自检清单（供 GPT 执行后逐项打勾）

1. [ ] `IconLoader.cs` 已为 `Texture2D` 与 `Sprite` 加上 `HideFlags.DontUnloadUnusedAsset` 且校验 `cached.texture != null`。
2. [ ] 5 枚背包道具图标已全部改为干净 Alpha 透明底 `64×64` PNG，经浅米色底模拟图目视确认无黑方块与毛边；其余 38 枚技能/特性图标保持暗底完整。
3. [ ] `MechAscensionUI.cs` 已完成高可读性重构：全屏暗幕遮罩 + 实心深色不透明底板与描边 + 自适应 `GUI.matrix` 缩放 + 5 级字号与配色层级 + 双栏大师-详情布局 + 图标直显 + 4 项自选子项多列网格与武器搜索 + `Esc` 关闭与滚轮防穿透 + 零每帧 `new GUIStyle`/`new Texture2D`。
4. [ ] 窗口关闭时 `MechTerminalWindowHost.enabled == false`，零闲置开销；`Settings.cs` 兼容旧版配置且新增 `TerminalScalePercent`。
5. [ ] Release 编译 **0 警告 0 错误**，版本号递增（如 `0.3.3`），干净部署 45 个文件至 `e:\Antigravity workspace\DCE\dist\DCE\` 与 `D:\Steam\steamapps\common\Pathfinder Second Adventure\Mods\DCE\` 且三方 `DCE.dll` SHA256 一致。
