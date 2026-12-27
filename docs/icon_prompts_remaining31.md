# 机械飞升 v3.1 剩余 31 枚图标网页端生图 Prompt 清单

> 当前已定制自绘完成 **12 枚**（含 3 枚圣教军军徽风战术神经网、三大核心操作系统、底座与核心道具、以及 v3 无缺晶锻体标杆）。其余 31 枚目前由纯正原版 64×64 手绘图标按语义严选补齐，可零缺图直接进游戏使用。
> 如需在网页端（Gemini / Imagen 等）补充自绘替换，直接复制下列 Prompt（建议生成 `1:1` 方形图）。

## 通用热替换流程

1. 将网页端生成的图片按下方**精确文件名**保存（如 `implant_logbook.png` 或 `.jpg` / `.webp`），放入：
   `e:\Antigravity workspace\DCE\assets\Icons\_raw\`
2. 在终端运行后处理脚本（自动居中 1:1 裁切、Lanczos 降采样至 `64×64`、对比度 +8%、轻度锐化，导出标准 RGBA PNG 并刷新校验图）：
   ```powershell
   python "e:\Antigravity workspace\DCE\assets\Icons\_tools\process_icons.py"
   ```
   若只重导某几枚，也可追加 `--only stem1 stem2`。
3. 导出后的 `e:\Antigravity workspace\DCE\assets\Icons\<stem>.png` 支持**零编译热替换**（同步到 `Mods\DCE\Assets\Icons\` 后重进游戏即可生效）。

## 风格基准（对齐已审定 `skymetal_noqual` v3 标杆）

- 极暗干净背景（深黑 / 暗炭 / 极暗靛蓝，无放射条纹、无外围杂乱符文法阵）
- 居中大体积高明度反差主体（占画面 65%~75%）
- 粗犷 2D 西幻油画手绘笔触，简洁主辅双色高光
- 缩至 64×64 像素轮廓极清晰，**无文字、无边框、无 UI 框**

---

## 一、底座与道具（1 枚）

### `implant_logbook` — 《纽玫瑞亚植入日志》
- 画面意图：金属包角暗色皮革科技手札，封面嵌青绿发光几何锁扣与电路纹饰。
- Prompt（直接复制）：
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid obsidian background without radial rays or clutter, centered bold silhouette of a weathered leather-bound ancient tech journal with heavy bronze metal clasps and a small glowing cyan crystal lock and minimal etched circuit lines on the cover, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

---

## 二、七大天陨铁锻体（7 枚）

> 与已完成的 `skymetal_noqual`（翡翠无缺晶）保持同一材质矿簇/锭块/金属构件语汇。

### `skymetal_adamantine` — 精金锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid charcoal background without radial rays or clutter, centered bold silhouette of an indestructible heavy black-steel adamantine ingot and spiked armor wedge gleaming with sharp silver-blue edge highlights, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_inubrix` — 虚铅锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid indigo-black background without radial rays or clutter, centered bold silhouette of a ghostly pale silver-white translucent phasing metal shard of inubrix passing through a broken dark iron plate, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_siccatite_hot` — 炙热漠石锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid obsidian background without radial rays or clutter, centered bold silhouette of a forged molten-core red-orange siccatite metal crystal held in dark iron tongs, glowing fiery amber fissures and rising embers, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_siccatite_cold` — 极寒漠石锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid midnight-blue background without radial rays or clutter, centered bold silhouette of a jagged frost-rimmed ice-blue siccatite skymetal crystal clasped in dark steel prongs, glowing crisp cyan frost core, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_djezet` — 血汞锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid black-maroon background without radial rays or clutter, centered bold silhouette of swirling vivid crimson liquid metal djezet suspended inside a small open bronze ring clasp, bright scarlet specular sheen, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_abysium` — 渊铀锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid black-green background without radial rays or clutter, centered bold silhouette of a cracked rough dark-iron containment canister revealing a fiercely glowing toxic acid-green radioactive abysium crystal core, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `skymetal_horacalcum` — 时铜锻体
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid black background without radial rays or clutter, centered bold silhouette of a thick coppery-gold horacalcum skymetal ingot etched with a single glowing golden clockwork ring and crisp amber highlights, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

---

## 三、十七项赛博植入物（17 枚）

### `imp_capacitor` — 星舰奥能电容器
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a heavy bronze and iron arcane power capacitor coil cylinder brimming with bright electric cyan-blue energy arcs, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_memory_core` — 时序稳态记忆核
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of an ornate antique-bronze geometric data cube glowing warmly with crisp pale-gold chrono rings inside, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_metamagic_coproc` — 奥术超魔协处理器
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a triangular dark-steel arcane coprocessor prism splitting a bright violet-magenta spell beam into three sharp luminous rays, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_servo_arm` — 伺服战斗机械臂
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a massive armored mechanical cybernetic gauntlet and piston forearm in gunmetal steel with glowing warm amber joint actuators, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_visual_cortex` — 视觉皮层超算模块
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a stylized glowing cyan optical target reticle merged with a sharp diamond crystal lens in a dark bronze housing, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_smart_ballistics` — 智能弹道链路
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a sleek steel arrowhead locked onto a glowing golden-orange ballistic trajectory arc with minimal crosshair tick marks, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_reflex_synergy` — 反射神经协同器
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a sharp golden-white lightning bolt weaving through a dark bronze curved spine relay implant, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_nanite_heart` — 备用纳米心脏
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of an armored mechanical steel heart with crimson glowing core chambers and subtle emerald repair pulse lines, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_mithral_plating` — 青凝钢骨架镀层
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of gleaming silver-white mithral ribcage armor plates bolted over a dark charcoal frame with crisp pale-blue specular highlights, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_force_field` — 微型力场发生器
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a compact dark-iron emitter disc projecting a bright crisp translucent sapphire-cyan hexagonal energy dome shield, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_auto_injector` — 自动纳米注射泵
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a rugged bronze-and-glass medical auto-injector syringe filled with bright glowing emerald-green nanite serum, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_adrenaline_pump` — 肾上腺素超频泵
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a stout steel pump chamber pulsing with vivid fiery orange-crimson fluid and twin pressure pipes, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_mind_firewall` — 思维防火墙
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a dark iron helm-brow barrier plate overlaid with a sharp glowing electric-violet psychic shield wall, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_pain_editor` — 痛觉阻断回路
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a severed jagged crimson pain-wave halted cleanly against a solid bronze-and-ice-blue neural dampener bar, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_construct_frame` — 构装重塑框架
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of an ancient construct armored chest torso frame in gunmetal and weathered brass with a small steady amber power core, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_tactical_eye` — 全光谱战术义眼
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a detailed brass-and-steel bionic cybernetic eye with a glowing vivid teal-cyan multi-ring iris, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `imp_plasma_emitter` — 臂载电浆发射器
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid background without radial rays or clutter, centered bold silhouette of a rugged forearm-mounted dark metal plasma nozzle discharging a bright white-hot blue-orange plasma bolt, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

---

## 四、终极核心与第 4/5 章分支合流（6 枚）

### `cap_casandalee` — 卡桑德莉之境（全能飞升）
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid indigo-black background without radial rays or clutter, centered bold silhouette of a radiant silver-and-cyan divine cybernetic haloed face-emblem crowning a bright white-blue neural star core, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `cap_skymetal_forge` — 超限天陨熔炉（材质飞升）
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid charcoal-black background without radial rays or clutter, centered bold silhouette of a blazing mythic anvil crowned with molten golden-orange and bright cyan skymetal flames, heavy forged steel contour, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `cap_singularity_matrix` — 奇点义体矩阵（义体飞升）
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid void-black background without radial rays or clutter, centered bold silhouette of a dark gravitational singularity sphere encircled by razor-sharp interlocking platinum and bright electric-violet matrix rings, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `act4_abyss_overclock` — 第 4 章：深渊血肉超频
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid black-crimson background without radial rays or clutter, centered bold silhouette of a brutal spiked demonic iron gear fused with glowing blood-red magma veins and violet abyssal energy cracks, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `act4_starship_calib` — 第 4 章：星舰稳态校准
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid deep-navy-black background without radial rays or clutter, centered bold silhouette of a symmetrical antique brass and silver astrolabe calibration compass framing a calm bright azure-gold star core, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```

### `act5_astral_harmony` — 第 5 章：星渊同谐
```text
Pathfinder Wrath of the Righteous 2D painterly fantasy RPG ability icon, thick rough brushstrokes, very dark clean solid void-black background without radial rays or clutter, centered bold silhouette of dual interlocking crescent arcs—one radiant gold-white and one starlight sapphire—merging around a brilliant pure-white force star diamond, high brightness contrast, readable at 64x64 pixels, square 1:1, no text, no frame, no border
```
