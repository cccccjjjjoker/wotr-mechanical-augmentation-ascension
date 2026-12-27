# Mechanical Augmentation Ascension（机械改造飞升 · v0.6.1）

简体中文 | [English](README_EN.md)

[![Game Version](https://img.shields.io/badge/WotR-2.7.0x-blue.svg)](https://store.steampowered.com/app/1184370/Pathfinder_Wrath_of_the_Righteous/)
[![Mod Loader](https://img.shields.io/badge/Loader-UMM%20%2B%20Harmony-orange.svg)](https://www.nexusmods.com/site/mods/21)
[![Latest Release](https://img.shields.io/github/v/release/cccccjjjjoker/wotr-mechanical-augmentation-ascension?label=Release&color=brightgreen)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/latest)
[![Total Downloads](https://img.shields.io/github/downloads/cccccjjjjoker/wotr-mechanical-augmentation-ascension/total?label=Downloads&color=informational)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)
[![Download Zip](https://img.shields.io/badge/Download-v0.6.1%20zip-2ea44f.svg)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip)
[![Languages](https://img.shields.io/badge/Lang-%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87%20%2F%20EN-lightgrey.svg)](README_EN.md)

[本版更新说明](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) · [全部发布记录](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases) · [更新日志](CHANGELOG.md)

> **血肉？多么脆弱，多么可笑的东西口牙！**
>
> 会疲劳、会腐朽、会恐惧，连多承载几份神话伟力都要束手束脚——拿着这样一副残次品，也敢妄称什么圣战指挥官吗？！
>
> **不要开玩笑了！弱者才会向天生的极限低头，而强者，只会亲手把这副没用的皮囊拆开重造！**
>
> 既然凡人的筋骨盛不下你的野心，那便以纽玫瑞亚的异星神铁为骨，以堕落星舰的算力矩阵为脑！
>
> 不必抛弃你原本的神话道途——在这条全新的**机械飞升副道途**之上，无论你是孤身登神，还是率领全队同伴一同踏上手术台，都可以将最冰冷、最狂暴的赛博义体与天陨铁锻体，一寸一寸地嵌进命运之中！
>
> 什么叫做真正的「完全进化」？
>
> **便是当你的心跳被纳米核心接管、神经被时铜电路点燃的那一刻——连深渊的法则，也要在你绝对的算力面前跪下颤抖口牙！！！**
>
> 来吧。手术台已经为你和你的同伴准备好了。
>
> **是守着脆弱的血肉苟活，还是将一切改造成属于强者的终极兵器——这一次，由你自己落刀。**

---

本模组为《开拓者：正义之怒》（*Pathfinder: Wrath of the Righteous* `2.7.0x`）提供一套独立运行的**机械飞升副神话道途**与**纽玫瑞亚科技改造**扩展模块，内置简体中文与英文，并在游戏原生顶部服务栏中无缝集成羊皮纸风格「义体改造」页签。

> [!NOTE]
> **安装或升级前请先备份存档与 `Settings.xml`。** 启用本模组保存游戏后，读档需保持本模组开启；模组内部标识与程序集名保持为 `DCE` / `DCE.dll`，所有已发布蓝图 GUID 稳定不变，旧档可直接覆盖升级。

---

## 🆕 v0.6.1 更新亮点

- **启动稳定性与日志修复**：修复 `v0.6.0` 启动加载阶段的递归闪退问题，延迟武器分组检测至全部模组加载完成，并补齐手术日志上下文消除日志刷屏。
- **固定三栏界面与原生音效**：「义体改造」页签改用固定百分比三栏布局，升级与切项不再跳动，全控件接入原版交互音效。
- **脱战单件付费拆装**：除阶层校准与「奥术超魔协处理器」外，已装部件均支持脱战免检定单件付费卸载重选。
- **武器分组适配**：武器相关专长按武器分组运作；检测到 `WeaponFocusPlus` 时自动复用分组并让权，未安装时默认启用内置轻量武器分组匹配。
- **原生可叠加物理 DR**：全部机械飞升物理伤害减免接入原版可叠加机制，角色面板直接可见并兼容本机叠加配置。

---

## 📊 核心模块总览

以下仅展示各模块体量与定位，具体数值成长、阶位进化与后期隐藏展开留待游戏内自行发掘：

| 模块 | 规模 / 槽位 | 获取与操作形态 | 核心定位与特色 |
| :--- | :---: | :--- | :--- |
| **原生「义体改造」页签** | 全队共享界面 | 顶栏直达 / 终端道具 / `Ctrl + F10` | 原版羊皮纸与金属控件风格、固定三栏、原生音效，兼容 `VisualAdjustments2` 顶栏 |
| **神话道途右侧纵轴** | 主角与同伴 | 原版神话道途页右侧只读展示 | 不替换主线神话道途，直观查阅机械飞升进程与已装部件 |
| **五阶校准与无损手术** | 0 阶启程 → V 阶圆满 | 探索搜集固件 + 三通道无损手术 | 支持学者检定、神术同伴护持或营地医师付费，失败绝不损毁固件 |
| **战术神经网** | 3 态互斥 | 快捷栏自由动作一键切换 | 进攻 / 防御 / 算力三协议，全队不限距离同步并随阶层自动进阶 |
| **核心操作系统** | 3 选 1 | 一阶解锁 · 脱战可付费重选 | 决定核心战斗流派与自由动作爆发机制 |
| **天陨铁锻体** | 8 选 4 | 一至四阶逐步解锁 · 脱战可拆装 | 常驻强化，随飞升阶层自动进化 |
| **赛博植入物池** | 17 项自由混搭 | 二至五阶解锁（主角 4 槽 / 同伴 2 槽） | 直接复用原版神话能力与专长蓝图，重复项自动转为常驻冗余补偿 |
| **高阶飞升与后期延伸** | 3 选 1 + 后期抉择 | 随冒险推进逐步解锁 | 五阶终极飞升核心与贯穿后期的专属歧路与终局升华 |
| **纽玫瑞亚科技改造** | 6 项永久强化 | 基础与超频两档可堆叠手册 | 研读永久习得，并与机械飞升协同联动 |

> [!TIP]
> 常规已装部件（天陨铁锻体、赛博植入物、核心操作系统等）均可在脱战时单件付费卸载更换，探索配装无需担心一步选错锁死全盘。

---

## ⚙️ 改造模块名称清单

* **战术神经网（三态自由动作协议）**
  * 进攻协议 · 防御协议 · 算力协议
* **核心操作系统（3 选 1）**
  * 时铜神经加速器 · 星舰算力接入仓 · 纳米狂暴核心
* **天陨铁锻体（8 选 4）**
  * 精金锻体 · 虚铅锻体 · 炙热漠石锻体 · 极寒漠石锻体 · 血汞锻体 · 无缺晶锻体 · 渊铀锻体 · 时铜锻体
* **赛博植入物池（17 项自由混搭）**
  * **额皮质**：星舰奥能电容器、时序稳态记忆核、奥术超魔协处理器
  * **武备与躯干**：伺服战斗机械臂、视觉皮层超算模块、智能弹道链路、反射神经协同器、备用纳米心脏、青凝钢骨架镀层
  * **纯科技义体**：微型力场发生器、自动纳米注射泵、肾上腺素超频泵、思维防火墙、痛觉阻断回路、构装重塑框架、全光谱战术义眼、臂载电浆发射器
* **高阶飞升与后期延伸**
  * 五阶终极飞升核心（3 选 1）与后期专属分支、终局升华留待游戏内亲手解锁。
* **纽玫瑞亚科技改造（6 项永久强化 · 12 本可堆叠手册）**
  * 纤维肌肉 · 增强心脏 · 力场盾牌 · 不锈皮肤 · 升级版神经系统 · 植入眼

---

## 📦 安装、升级与回退

**前置要求**：[Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21)。

1. **备份存档**：`%UserProfile%\AppData\LocalLow\Owlcat Games\Pathfinder Wrath Of The Righteous\Saved Games`
2. 退出游戏，下载最新稳定版压缩包 [MechanicalAugmentationAscension-v0.6.1.zip](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip)。
3. 将压缩包拖入 UMM 的 Mods 页签安装，或手动解压至 `<游戏目录>/Mods/`（确保目录结构为 `Mods/DCE/Info.json` 与 `Mods/DCE/DCE.dll`）。
4. 启动游戏，按 `Ctrl + F10` 确认模组已启用，随后可通过顶部服务栏「义体改造」页签、行囊内的改造终端或 UMM 面板打开界面。

> [!WARNING]
> 历史归档的 [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) 存在启动加载闪退问题，请跳过该版本，直接安装或升级至 [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)。

<details>
<summary>旧档覆盖升级与版本回退说明</summary>

- **旧档覆盖升级**：从 `v0.5.0` 或更早 `DCE` 版本升级时，直接用 `v0.6.1` 覆盖 `Mods/DCE/` 并保留原 `Settings.xml`；老存档可在改造界面内置的「维护与老档工具」中按需补发缺失的流程道具。
- **版本回退**：退出游戏，移走新版 `Mods/DCE/` 目录，恢复升级前备份的旧版模组（如 [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)）、`Settings.xml` 与存档。

</details>

---

## 🔌 兼容性

- **存档兼容**：`v0.5.0`–`v0.6.1` 保持模组标识 `DCE` 与全部蓝图 GUID 不变，全事件驱动、零每帧轮询。
- **WeaponFocusPlus**：在蓝图初始化阶段自动检测并只读复用 `groups.json` 且完全让权；未安装时默认启用内置轻量武器分组匹配（可在 UMM 面板关闭）。
- **VisualAdjustments2**：自动识别顶栏 `VISUAL` 按钮并将其排至第二排右上角，避免顶栏按钮溢出。
- **TabletopTweaks-Core / Base**：物理伤害减免采用原版可叠加实现，兼容原版及本机叠加配置。
- **WorldCrawl / DarkCodex / MorePartySlots**：已做好软联动与多队友头像栏适配，不强制依赖任何外部模组。

---

## 🛠️ 配置、源码构建与问题反馈

<details>
<summary>UMM 面板与 Settings.xml 常用开关</summary>

可在游戏内按 `Ctrl + F10` 调整，或在 `Mods/DCE/Settings.xml` 中修改：

| 设置项 | 默认值 | 说明 |
| :--- | :---: | :--- |
| `EnableMechAscension` | `true` | 启用机械飞升副神话道途模块 |
| `EnableNumerianAugments` | `true` | 启用纽玫瑞亚科技改造模块 |
| `EnableMechServiceTab` | `true` | 在原生顶部服务栏插入「义体改造」页签 |
| `EnableMechRightAxisDisplay` | `true` | 在神话道途页最右侧展示机械飞升进度纵轴 |
| `EnableMechSubAxisDisplay` | `true` | 在神话道途页按需展开天陨铁与植入物副纵轴 |
| `EnableMechForCompanions` | `true` | 为同伴同步开放机械飞升与改造配装 |
| `EnableMechLootInjection` | `true` | 在冒险进程中投放固件与遗物道具 |
| `EnableBuiltInWeaponGroups` | `true` | 未安装 `WeaponFocusPlus` 时启用内置轻量武器分组补丁 |
| `AllowFreeSurgeryCheat` | `false` | 测试/便利开关：跳过手术检定与耗材费用 |

</details>

<details>
<summary>从源码构建</summary>

- **环境要求**：Windows、.NET SDK（支持 C# / `.NET Framework 4.7.2` 引用程序集）以及已安装 UMM 的游戏本体。
- **编译命令**：

```powershell
dotnet build src\DCE.csproj -c Release -p:GameDir="<游戏安装目录>"
```

</details>

- **问题反馈**：如遇到冲突或异常，请在 [Issues](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/issues) 中附带游戏版本、模组版本、复现步骤、已装模组清单以及 `Player.log` 相关片段。
