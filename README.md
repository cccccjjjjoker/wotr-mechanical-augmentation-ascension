# Mechanical Augmentation Ascension（机械改造飞升）

简体中文 | [English](README_EN.md)

[![下载 v0.6.1 安装包](https://img.shields.io/badge/Download-v0.6.1-blue?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip) [![全部发布记录](https://img.shields.io/badge/GitHub-Releases-24292e?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)

[本版更新说明](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) · [更新日志](CHANGELOG.md)

> **他妈的，玩个正义之怒，为什么血肉之躯还要天天交专长税、交神话税呀？！**
>
> 什么三充裕锁死神话位？什么双持久不点就没法玩？什么屹立不倒、武器专攻、猛力攻击占光格子？什么神话六阶之前全员漫长刮痧？
>
> **岂有此理！凡俗的血肉早就跟不上强者的脚步——我不知道什么叫做慢热发育，我只知道我的义体他妈的劲！**
>
> 如今，我已将纽玫瑞亚堕落星舰的禁忌科技，直接焊进了葛拉利昂的骨髓里！
>
> **五阶机械飞升副道途**！**三套自由动作核心系统**！**八大常驻天陨铁锻体**！**十七项赛博义体植入物**！
>
> 精金护体！虚铅穿甲！血汞沸魔！时铜加速！卡桑德莉之境！
>
> 原生羊皮纸改造页签、四十八枚原版风定制图标、全员同伴同步手术一应俱全；更有深渊血肉超频与星渊同谐的终局抉择，静待真正的强者亲手驾驭！
>
> 当凡人的神话道途与异星的钢铁神格合流于一身时，究竟能轰到一个怎样的境界呀？！
>
> **强而有力！**
>
> **无比的强而有力呀！！！**
>
> 充裕持久？给我植入额皮质！
>
> 神话专长？给我接进伺服臂！
>
> 施法者等级、法术穿透、先攻、攻伤、减伤、接触命中！**全部给我超频谷上去呀！！！**
>
> 一阶校准！二阶增压！三阶超限！四阶破壁！
>
> **五阶圆满——钢铁神格百万伏特超载转动！！！**
>
> 什么百面？什么巴弗灭？什么德斯卡瑞？
>
> **别废话了，把你们的深渊魔血都亮出来吧，我他妈的赶时间啊！！！**
>
> 至于克制与平衡？
>
> **那便要看你面对深渊超频与星舰稳态时，有没有守住理智的完全境界了。**

---

本模组为《开拓者：正义之怒》（*Pathfinder: Wrath of the Righteous* `2.7.0x`）提供一套独立运行的**机械飞升副神话道途**与**纽玫瑞亚科技改造**扩展模块，内置简体中文与英文，并在游戏原生顶部服务栏中无缝集成「义体改造」操作页签。

> **存档与升级提示**：模组内部 `Id` 与程序集名保持为 `DCE` / `DCE.dll`，所有已发布蓝图 GUID 保持稳定。启用本模组保存游戏后，读档需保持本模组开启；建议在安装或升级前先备份存档与 `Settings.xml`。

## 如何安装

**前置要求**：[Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21)。

1. 退出游戏，下载最新稳定版安装包 [MechanicalAugmentationAscension-v0.6.1.zip](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip)。
2. 将压缩包拖入 UMM 的 Mods 页签安装，或手动解压至游戏根目录的 `Mods/` 下（确保目录结构为 `Mods/DCE/Info.json` 与 `Mods/DCE/DCE.dll`）。
3. 启动游戏，按 `Ctrl + F10` 打开 UMM 确认模组处于启用状态；可通过游戏顶部服务栏「义体改造」页签、行囊内的「便携式植入网核心」或 UMM 面板打开界面。

<details>
<summary>旧档升级与版本回退说明</summary>

- **旧档覆盖升级**：从 `v0.5.0` 或更早 `DCE` 版本升级时，直接用 `v0.6.1` 覆盖 `Mods/DCE/` 即可，保留原有 `Settings.xml` 与存档；老存档亦可在改造界面内置的「老档与维护工具」中按需补发核心遗物与固件。
- **跳过 `v0.6.0`**：历史归档的 [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) 存在启动加载闪退问题，请直接使用 [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1)。
- **版本回退**：退出游戏，移走新版 `Mods/DCE/` 目录，恢复升级前备份的旧版模组（如 [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)）、配置与存档。

</details>

---

## 核心系统一览

* **原生顶栏「义体改造」页签**：嵌入在游戏顶部服务栏（「神话道途」与「法术书」之间），采用原版羊皮纸与金属控件风格、固定三栏比例布局与原版交互音效，并自动与 `VisualAdjustments2` 顶栏按钮错位共存。
* **神话道途页右侧双纵轴**：在原版神话道途界面的最右侧独立展示机械飞升进程、核心系统、植入物与天陨铁锻体，主角与同伴均清晰可见（可在 UMM 面板开关）。
* **探索固件 + 三通道无损手术**：在冒险进程中搜集植入日志、便携式植入网核心、五阶核心固件与高阶遗物，填补从序章到神话六阶之间的构筑空白。每次改造均提供三种等价通道：
  * **学者主刀检定（免费）**：由队伍中知识（神秘）、知识（世界）或魔法装置使用最高者主持手术；
  * **神术同伴护持（免费）**：由队内神术治疗职业同伴以学识（宗教）检定主持；
  * **营地医师稳妥施术（金币）**：直接支付手术耗材费用稳妥完成，免除检定风险；检定失败亦绝不损毁固件或永久伤害角色。
* **唯一灵活开关「战术神经网」**：全模块唯一保留在快捷栏的三态互斥自由动作开关（**进攻协议** / **防御协议** / **算力协议**），全队不限距离同步生效，并随飞升阶层自动进阶。
* **脱战单件付费拆装**：除阶层校准与「奥术超魔协处理器」外，核心操作系统、天陨铁锻体、赛博植入物、终极核心与合流前的分支均可脱战免检定单件付费卸载重选（天陨铁与植入物 2,000 金币，核心系统 / 终极核心 / 分支 5,000 金币），跨洗点账本精准回收。
* **零每帧轮询架构**：全事件驱动实现，不含 `Update()`、`OnGUI()` 或地面 `AreaEffect` 轮询；全部物理 DR 接入原版可叠加 `AddDamageResistancePhysical`。

---

## 机械飞升构筑目录

### 核心操作系统（一阶 · 3 选 1 · 自由动作爆发）

* **时铜神经加速器（Horacalcum Neural Accelerator）**：常驻敏捷、先攻、反射与高速移动，附带自由动作「时隙加速」爆发，提供额外攻击与时间加速收益。
* **星舰算力接入仓（Starship Compute Cyberdeck）**：常驻施法者等级、法术穿透与法术难度等级加成，每战免费强效 / 极效 / 瞬发法术，并对受击敌人施加「算力侵蚀」。
* **纳米狂暴核心（Nanite Berserk Core）**：常驻近战伤害、最大生命与可叠加物理 DR，附带自由动作「狂暴超载」爆发，提供高额不间断快速回复、攻伤强化与锁血不倒。

### 天陨铁锻体（一至四阶 · 8 选 4 · 常驻进化）

所有已铸入的天陨铁锻体均随机械飞升阶层在一至二阶（基础态）、三至四阶（超限态）与五阶（满载态）自动成长：

* **精金锻体（Adamantine Forging）**：穿透精金与全部物理减免、重击确认与重击倍率提升、高额可叠加物理 DR 与额外穿刺直伤。
* **虚铅锻体（Inubrix Forging）**：高额命中与无视隐蔽，高阶起武器攻击直接对抗目标接触防御等级。
* **炙热漠石锻体（Siccatite (Hot) Forging）**：武器与法术附加火焰伤害、穿透火焰抗性与免疫、自身火焰抗性乃至免疫与按骰增伤。
* **极寒漠石锻体（Siccatite (Cold) Forging）**：武器与法术附加寒冷伤害、穿透寒冷抗性与免疫、自身寒冷抗性乃至免疫与按骰增伤。
* **血汞锻体（Djezet Forging）**：施法者等级、法术穿透（双骰取高）、法术难度等级提升，每战免费强效与自动瞬发及按骰增伤。
* **无缺晶锻体（Noqual Forging）**：法术抗力、对抗法术豁免、对施法者与召唤物增伤，以及攻击/法术命中自动触发解除魔法与驱散后增伤。
* **渊铀锻体（Abysium Forging）**：攻击与法术施加「渊铀辐射」，持续削弱敌人攻击、防御等级、豁免与属性，满载时令敌方对抗豁免双骰取低。
* **时铜锻体（Horacalcum Forging）**：常驻先攻、移速与加速术，高阶附加闪避防御、额外全 BAB 攻击，满载时首轮法术自动瞬发并附带力场震荡。

### 赛博植入物池（二至五阶 · 17 项自由混搭 · 主角 4 槽 / 同伴 2 槽）

直接复用原版神话能力与专长蓝图，随角色等级平滑解锁完整能力链；若角色已通过常规途径习得重复项，会自动转化为常驻「奥术冗余补偿」或「战备冗余补偿」：

* **施法者额皮质（3 项）**
  * **星舰奥能电容器**：逐步解锁充裕施法、精通充裕施法、高等充裕施法。
  * **时序稳态记忆核**：逐步解锁持久法术、高等持久法术，并延长 1–5 分钟增益法术至 25 分钟，额外增加核心主动技次数。
  * **奥术超魔协处理器**：无视道途与前置自选超魔专长（含超正常法术）、两项偏好超魔与两项法术专攻（神话）。
* **武备与前排定位（6 项）**
  * **伺服战斗机械臂**：力敏检定加值，并在双武器战斗 / 猛力攻击 / 武器娴熟（神话）中逐步自选两项。
  * **视觉皮层超算模块**：自选武器分组的武器专攻（神话）与精通重击（神话），高阶每战首次武器或射线伤害最大化。
  * **智能弹道链路**：逐步解锁快速射击（神话）、分裂射击、致命瞄准（神话）及无视掩蔽与隐蔽。
  * **反射神经协同器**：逐步解锁精通先攻（神话）、常备不怠、免疫措手不及与闪避防御等级。
  * **备用纳米心脏**：免疫疾病与毒素，解锁屹立不倒并在触发时立即恢复 40% 最大生命。
  * **青凝钢骨架镀层**：自选九项神话盔甲专攻之一或大法师护甲，高阶附加 50% 护命与战技防御。
* **特色纯科技义体（8 项）**
  * **微型力场发生器** · **自动纳米注射泵** · **肾上腺素超频泵** · **思维防火墙** · **痛觉阻断回路** · **构装重塑框架** · **全光谱战术义眼** · **臂载电浆发射器**

### 终极飞升核心（五阶 · 3 选 1）与后期延伸

完成五阶校准时同步获赠「**钢铁神格**」（全部六项属性 +4 科技加值）：

* **卡桑德莉之境（Aspect of Casandalee）**：战术神经网三协议同时全额生效，解锁每日 1 次标准动作决战光环「神圣号超载矩阵」。
* **超限天陨熔炉（Overclocked Skymetal Forge）**：已铸入天陨铁锻体的核心数值、减伤与附伤翻倍，额外获得常驻可叠加物理 DR、全元素抗性与 50% 减免/抗性穿透。
* **奇点义体矩阵（Singularity Implant Matrix）**：「时隙加速」与「狂暴超载」无每日次数限制，接入仓免费强效翻倍，纽玫瑞亚改造协同翻倍。
* **深渊歧路与终局合流**：进入后期后可在高收益伴随代价的「**深渊血肉超频**」与零代价稳健强化的「**星舰稳态校准**」间抉择（双线均具击杀爆裂机制），并于终局通过「**星渊同谐**」彻底净化代价、统一升华并附带力场伤害转化与星渊力场爆裂。

### 纽玫瑞亚科技改造模块（6 项永久被动 · 12 本可堆叠手册）

将 6 项纽玫瑞亚科技强化重构为可永久研读的被动特性与基础 / 超频两档可堆叠手册（超频态数值翻倍并自动替代基础态），同时为机械飞升提供协同计数加成：

* **纤维肌肉（Fiber Muscles）** · **增强心脏（Augmented Heart）** · **力场盾牌（Force Shield）** · **不锈皮肤（Stainless Skin）** · **升级版神经系统（Upgraded Neural System）** · **植入眼（Eye Implant）**

---

## 兼容性

* **存档兼容**：`v0.5.0`–`v0.6.1` 保持模组标识 `DCE` 与全部蓝图 GUID 不变，可直接覆盖升级。
* **WeaponFocusPlus**：在全部模组加载完成后的蓝图初始化阶段自动检测并只读复用 `groups.json` 武器分组表且完全让权；未安装时默认启用内置轻量武器分组匹配（可在 UMM 面板关闭）。
* **VisualAdjustments2**：自动识别其顶栏 `VISUAL` 按钮并将其排至顶栏正下方第二排右上角，避免按钮溢出或挤占关闭键。
* **TabletopTweaks-Core / Base**：全套物理 DR 均走原版 `AddDamageResistancePhysical`（`IsStackable = true`），兼容原版及本机 DR 叠加配置。
* **WorldCrawl / DarkCodex / MorePartySlots**：已针对至高持久法术（无 WorldCrawl 时自动启用内置回退组件）、多队友头像切换与蓝图共存完成软联动适配。

---

## 高级配置与开发

<details>
<summary>UMM 面板与 Settings.xml 常用开关</summary>

可在游戏内按 `Ctrl + F10` 调整，或在 `Mods/DCE/Settings.xml` 中修改：

| 设置项 | 默认值 | 说明 |
| --- | --- | --- |
| `EnableMechAscension` | `true` | 启用机械飞升副神话道途模块 |
| `EnableNumerianAugments` | `true` | 启用纽玫瑞亚科技改造手册与永久被动模块 |
| `EnableMechServiceTab` | `true` | 在原生顶部服务栏插入「义体改造」羊皮纸页签 |
| `EnableMechRightAxisDisplay` | `true` | 在神话道途页最右侧展示机械飞升进度纵轴 |
| `EnableMechSubAxisDisplay` | `true` | 在神话道途页按需展开天陨铁与植入物副纵轴 |
| `EnableMechForCompanions` | `true` | 为同伴同步开放机械飞升与改造配装 |
| `EnableMechLootInjection` | `true` | 在冒险进程探索点投放固件与遗物道具 |
| `EnableBuiltInWeaponGroups` | `true` | 未安装 `WeaponFocusPlus` 时启用内置轻量武器分组补丁 |
| `AllowFreeSurgeryCheat` | `false` | 测试/便利开关：跳过手术检定与耗材费用 |

</details>

<details>
<summary>从源码构建与开发说明</summary>

* **环境要求**：Windows、.NET SDK（支持 C# / `.NET Framework 4.7.2` 引用程序集）以及已安装 UMM 的《开拓者：正义之怒》本体。
* **编译命令**：

```powershell
dotnet build src\DCE.csproj -c Release
```

默认读取 `D:\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed`，如游戏安装于其他目录，可通过参数指定：

```powershell
dotnet build src\DCE.csproj -c Release -p:GameDir="你的游戏安装目录"
```

* **设计文档索引**：[v0.6.0 需求与可行性调研](docs/MechAscension_v060_Requirements_and_Feasibility.md) · [平衡调整备忘](docs/MechAscension_Balance_Backlog.md) · [机械飞升规则参考集](docs/Mechanical_Ascension_Reference_Compendium.md)

</details>
