# Mechanical Augmentation Ascension (机械改造飞升)

A standalone Unity Mod Manager (UMM) mod for **Pathfinder: Wrath of the Righteous** (`2.7.0x`) introducing the **Mechanical Ascension** secondary mythic progression path alongside permanent **Numerian Tech Augments**.

适用于《开拓者：正义之怒》（Pathfinder: Wrath of the Righteous `2.7.0x`）的独立 UMM 扩展模组，提供**机械飞升副神话道途**与**纽玫瑞亚科技改造手册**两套模块，可独立运行，并与主流 Mod 和平共存。

> **Save Compatibility Notice / 存档兼容性提示**：Mod 内部 `Id` 与程序集名保持为 `DCE` / `DCE.dll`，所有已发布蓝图 GUID 均保持稳定，老存档可直接升级覆盖。

---

## 主要特性 / Features

### 1. 机械飞升副神话道途（Mechanical Ascension）
- **原生顶栏「义体改造」页签**：在游戏原生顶部服务栏（「神话道途」与「法术书」之间）无缝接入羊皮纸风格原生 UGUI 改造界面，固定三栏布局、内置原版交互音效，并兼容 `VisualAdjustments2` 顶栏布局。
- **神话道途双纵轴展示**：在原版神话道途页最右侧独立展示机械飞升进程、核心系统、植入物与天陨铁锻体（支持在 UMM 面板开关）。
- **道具与手术驱动的五阶成长**：在冒险旅途中搜集植入日志、便携式植入网核心、五阶核心固件与高阶遗物，通过学者知识检定、神术同伴护持或营地医师付费三条通道完成无损手术，填补前期至神话 6 阶之间的构筑空白。
- **模块化构筑与单件付费拆装**：
  - **战术神经网**：唯一保留为快捷栏自由动作三态互斥开关（进攻 / 防御 / 算力），全队不限距离同步；
  - **3 套核心操作系统**（时铜神经加速器 / 星舰算力接入仓 / 纳米狂暴核心）；
  - **8 种常驻天陨铁锻体**（精金 / 虚铅 / 炙热漠石 / 极寒漠石 / 血汞 / 无缺晶 / 渊铀 / 时铜，8 选 4）；
  - **17 项赛博植入物**（主角 4 槽 / 同伴 2 槽，直接复用原版神话能力与专长蓝图，带跨洗点持久化账本与原生已学冗余补偿；武器专长按武器分组生效）；
  - **3 项终极飞升核心** + **钢铁神格**，以及后期双分支抉择与终局「星渊同谐」净化合流；
  - 除阶层校准与「奥术超魔协处理器」外，其余已装部件均支持脱战免检定单件付费拆装更换。
- **零每帧轮询与原生 DR 兼容**：全事件驱动架构（0 处 `Update()` / `OnGUI()` / `AreaEffect` 轮询）；物理 DR 接入原版 `AddDamageResistancePhysical`（`IsStackable = true`），角色面板直接可见并兼容原版/本机 DR 叠加配置。

### 2. 纽玫瑞亚科技改造模块（Numerian Tech Augments）
- 将 6 项纽玫瑞亚科技改造重构为可永久习得的被动特性与 12 本可堆叠改造手册（基础 T1 与翻倍超频 T2，T2 自动替换 T1），并与机械飞升协同联动。

---

## 安装 / Installation

1. 前往本仓库右侧 **[Releases](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)** 页面下载最新版压缩包（推荐最新稳定版 `v0.6.1`）。
2. 打开 **Unity Mod Manager（UMM）**，将压缩包直接拖入安装（或解压其中的 `DCE` 文件夹至游戏目录的 `Mods\` 下）。
3. 启动游戏后，可通过顶部服务栏「义体改造」页签、行囊中的「便携式植入网核心」或 UMM 面板（`Ctrl+F10`）打开界面。

---

## 兼容性 / Compatibility

- **WeaponFocusPlus**：自动检测并只读复用其 `groups.json` 分组表且完全让权；未安装 `WeaponFocusPlus` 时默认启用内置轻量武器分组匹配（可在 UMM 面板开关）。
- **VisualAdjustments2**：顶栏页签自动错位兼容，避免挤占第一排与关闭按钮。
- **TabletopTweaks-Core / Base、WorldCrawl、DarkCodex、MorePartySlots**：已做软联动与冲突规避。

---

## 从源码编译 / Build from Source

```powershell
dotnet build src\DCE.csproj -c Release
```

默认读取 `D:\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed`，也可通过 `-p:GameDir="你的游戏目录"` 指定其他路径。
