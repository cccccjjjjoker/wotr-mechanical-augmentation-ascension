# Mechanical Augmentation Ascension（机械改造飞升）

简体中文 | [English](README_EN.md)

[![下载 v0.6.1 安装包](https://img.shields.io/badge/Download-v0.6.1-blue?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip) [![全部发布记录](https://img.shields.io/badge/GitHub-Releases-24292e?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)

[本版更新说明](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) · [更新日志](CHANGELOG.md)

> **他妈的，玩个正义之怒，为什么血肉之躯还要天天交专长税、交神话税呀？！**
>
> 什么神话位永远不够用？什么必点能力把构筑锁得死死的？什么前期到中期全员漫长刮痧？
>
> **岂有此理！凡俗的血肉早就跟不上强者的脚步——我不知道什么叫做慢热发育，我只知道我的义体他妈的劲！**
>
> 如今，我已将纽玫瑞亚堕落星舰的禁忌科技，直接焊进了葛拉利昂的骨髓里！
>
> **五阶机械飞升副道途**！**三套核心操作系统**！**八大天陨铁锻体**！**十七项赛博义体植入物**！
>
> 精金！虚铅！漠石！血汞！无缺晶！渊铀！时铜！
>
> 原生羊皮纸改造页签、四十八枚原版风定制图标、全员同伴同步配装一应俱全；更有暗藏于高阶与终局之处的终极核心与隐秘歧路，静待真正的强者亲手发掘！
>
> 当凡人的神话道途与异星的钢铁神格合流于一身时，究竟能轰到一个怎样的境界呀？！
>
> **强而有力！**
>
> **无比的强而有力呀！！！**
>
> 施法架构？给我接入额皮质！
>
> 战斗本能？给我装进伺服臂！
>
> 速度、穿透、攻伤、防御、抗性、算力！**全部给我超频谷上去呀！！！**
>
> 一阶校准！二阶增压！三阶超限！四阶破壁！
>
> **五阶圆满——钢铁神格百万伏特超载转动！！！**
>
> 什么深渊领主？什么恶魔大军？什么世界之伤？
>
> **你们全部一起上吧，我他妈的赶时间啊！！！**
>
> 至于克制与抉择？
>
> **那便要看你面对禁忌的星铁与深渊诱惑时，有没有守住本心的完全境界了。**

---

本模组为《开拓者：正义之怒》（*Pathfinder: Wrath of the Righteous* `2.7.0x`）提供一套独立运行的**机械飞升副神话道途**与**纽玫瑞亚科技改造**扩展模块，内置简体中文与英文，并在游戏原生顶部服务栏中无缝集成「义体改造」操作页签。

启用本模组保存游戏后，读档需要保持本模组开启；模组内部标识与程序集名保持为 `DCE` / `DCE.dll`，所有已发布蓝图 GUID 稳定不变，建议在安装或升级前先备份存档与 `Settings.xml`。

## 如何安装

**前置要求**：[Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21)。

1. 退出游戏，下载最新稳定版安装包 [MechanicalAugmentationAscension-v0.6.1.zip](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip)。
2. 将压缩包拖入 UMM 的 Mods 页签安装，或手动解压至游戏根目录的 `Mods/` 下（确保目录结构为 `Mods/DCE/Info.json` 与 `Mods/DCE/DCE.dll`）。
3. 启动游戏，按 `Ctrl + F10` 打开 UMM 确认模组处于启用状态；可通过游戏顶部服务栏「义体改造」页签、行囊内的改造终端或 UMM 面板打开界面。

<details>
<summary>旧档升级与版本回退说明</summary>

- **旧档覆盖升级**：从 `v0.5.0` 或更早 `DCE` 版本升级时，直接用 `v0.6.1` 覆盖 `Mods/DCE/` 即可，保留原有 `Settings.xml` 与存档；老存档可在改造界面内置的「维护与老档工具」中按需补发缺失的流程道具。
- **跳过 `v0.6.0`**：历史归档的 [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) 存在启动加载闪退问题，请直接使用 [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)。
- **版本回退**：退出游戏，移走新版 `Mods/DCE/` 目录，恢复升级前备份的旧版模组（如 [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)）、配置与存档。

</details>

---

## 核心特色

* **原生羊皮纸「义体改造」页签**：无缝接入游戏顶部服务栏，固定三栏布局并内置原版交互音效，主角与全队同伴均可随时切换配装。
* **神话道途双纵轴展示**：不替换原有主线神话道途，可在原版神话道途界面右侧独立查阅机械飞升进程与已装部件。
* **探索搜集 + 多通道无损手术**：在冒险途中发掘固件与遗物推进阶层，每次改造支持学者技能检定、神术同伴护持或营地医师付费三种等价途径，失败不损毁固件。
* **脱战单件拆装与原版复用**：支持常规改造部件脱战单件付费重选，并对原版神话能力与专长蓝图做直接复用与重复补偿。
* **轻量化事件驱动**：零每帧轮询开销，物理伤害减免采用原版可叠加机制。

---

## 改造模块一览

以下仅列出可安装的模块名称，具体数值成长、阶位进化、隐藏联动与后期延伸留待游戏内自行发掘：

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
  * 包含五阶终极飞升核心（3 选 1）以及贯穿后期的专属歧路与终局升华，留待亲手解锁。
* **纽玫瑞亚科技改造（6 项永久强化 · 基础与超频两档可堆叠手册）**
  * 纤维肌肉 · 增强心脏 · 力场盾牌 · 不锈皮肤 · 升级版神经系统 · 植入眼

---

## 兼容性

* **存档兼容**：`v0.5.0`–`v0.6.1` 保持模组标识 `DCE` 与全部蓝图 GUID 不变，可直接覆盖升级。
* **WeaponFocusPlus**：自动检测并只读复用其 `groups.json` 武器分组表且完全让权；未安装时默认启用内置轻量武器分组匹配（可在 UMM 面板关闭）。
* **VisualAdjustments2**：自动识别顶栏 `VISUAL` 按钮并将其排至第二排右上角，避免按钮溢出。
* **TabletopTweaks-Core / Base**：物理伤害减免采用原版可叠加实现，兼容原版与本机叠加配置。
* **WorldCrawl / DarkCodex / MorePartySlots**：已做好软联动与多队友界面适配，不强制依赖任何外部模组。

---

## 高级配置与开发

<details>
<summary>UMM 面板与 Settings.xml 常用开关</summary>

可在游戏内按 `Ctrl + F10` 调整，或在 `Mods/DCE/Settings.xml` 中修改：

| 设置项 | 默认值 | 说明 |
| --- | --- | --- |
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

* **环境要求**：Windows、.NET SDK（支持 C# / `.NET Framework 4.7.2` 引用程序集）以及已安装 UMM 的游戏本体。
* **编译命令**：

```powershell
dotnet build src\DCE.csproj -c Release -p:GameDir="<游戏安装目录>"
```

</details>
