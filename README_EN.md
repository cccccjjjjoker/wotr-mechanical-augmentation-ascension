# Mechanical Augmentation Ascension

[简体中文](README.md) | English

[![Download v0.6.1](https://img.shields.io/badge/Download-v0.6.1-blue?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip) [![All Releases](https://img.shields.io/badge/GitHub-Releases-24292e?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)

[Release notes](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) · [Changelog (ZH)](CHANGELOG.md)

A standalone Unity Mod Manager (UMM) mod for **Pathfinder: Wrath of the Righteous** (`2.7.0x`) introducing the **Mechanical Ascension** secondary mythic progression path alongside **Numerian Tech Augments**. It ships with Simplified Chinese and English localization, 48 custom vanilla-styled icons, and a native parchment **Augmentation** tab integrated into the top service bar.

Once a game is saved with this mod enabled, keep it installed to load that save. The internal mod `Id` and assembly remain `DCE` / `DCE.dll` with stable blueprint GUIDs across releases; back up your saves and `Settings.xml` before installing or updating.

## How to Install

**Requirement**: [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21).

1. Exit the game and download [MechanicalAugmentationAscension-v0.6.1.zip](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip).
2. Drop the archive into UMM’s Mods tab, or extract it into the game’s `Mods/` directory so that `Mods/DCE/` contains `Info.json` and `DCE.dll`.
3. Launch the game and press `Ctrl + F10` to confirm the mod is enabled. Open the augmentation interface from the native top service bar, your in-game terminal item, or the UMM menu.

<details>
<summary>Updating from older versions / Rollback</summary>

- **Updating**: Overwrite `Mods/DCE/` directly with `v0.6.1` while keeping your existing `Settings.xml` and saves. Legacy saves can also use the built-in maintenance tools inside the augmentation tab if needed.
- **Skip `v0.6.0`**: The archived [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) build has a known startup crash; use [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) instead.
- **Rollback**: Exit the game, remove `Mods/DCE/`, and restore your previously backed-up mod folder (e.g. [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)), `Settings.xml`, and saves.

</details>

---

## Key Features

* **Native Parchment Service Tab**: Seamlessly integrated into the top service bar with a fixed three-column layout, vanilla UI sound effects, and full party switching.
* **Secondary Mythic Axis**: Coexists with your main mythic path and renders Mechanical Ascension progression cleanly along the right edge of the Mythic Path screen.
* **Exploration & Lossless Surgery**: Discover progression firmware and relics across your campaign and install them via Scholar skill checks, Divine companion surgery, or camp-physician gold payment.
* **Out-of-Combat Reconfiguration**: Reconfigure standard augments individually out of combat, with direct vanilla blueprint reuse and duplicate compensation.
* **Event-Driven Performance**: Zero per-frame polling loops and native stackable physical DR integration.

---

## Module Overview

Only module names are listed below — exact scaling, tier evolutions, synergies, and late-game revelations are left for you to discover in-game:

* **Tactical Neural Link (3-Mode Free-Action Toggle)**
  * Offense Protocol · Defense Protocol · Compute Protocol
* **Core Operating Systems (Choose 1 of 3)**
  * Horacalcum Neural Accelerator · Starship Compute Cyberdeck · Nanite Berserk Core
* **Skymetal Forgings (Choose 4 of 8)**
  * Adamantine · Inubrix · Siccatite (Hot) · Siccatite (Cold) · Djezet · Noqual · Abysium · Horacalcum
* **Cybernetic Implants (17 Options)**
  * **Frontal Cortex**: Starship Arcane Capacitor, Chronal Stability Memory Core, Arcane Metamagic Coprocessor
  * **Combat & Frame**: Servo Combat Arm, Visual Cortex Overcompute, Smart Ballistics Link, Reflex Neural Synergy, Backup Nanite Heart, Mithral Frame Plating
  * **Pure Tech**: Micro Force Field Generator, Auto-Injector Nanite Pump, Adrenaline Overclock Pump, Mind Firewall, Pain Editor Circuit, Construct Remodeling Frame, Full-Spectrum Tactical Eye, Arm-Mounted Plasma Emitter
* **Capstone & Late-Game Ascension**
  * Includes 3 Tier-V Capstones plus late-game choices and evolutions to uncover on your own.
* **Numerian Tech Augments (6 Permanent Passives · Base & Overclocked Stackable Manuals)**
  * Fiber Muscles · Augmented Heart · Force Shield · Stainless Skin · Upgraded Neural System · Eye Implant

---

## Compatibility

* **WeaponFocusPlus**: Automatically detected during `BlueprintsCache.Init`; reuses its `groups.json` read-only and yields full control. When absent, an optional built-in lightweight weapon-group matcher is available.
* **VisualAdjustments2**: Automatically repositions the `VISUAL` button into a second top-right row so top-bar tabs never overflow.
* **TabletopTweaks-Core / Base**: Physical DR uses native stackable `AddDamageResistancePhysical`.
* **WorldCrawl / DarkCodex / MorePartySlots**: Soft-integrated with built-in fallbacks and no hard external mod dependencies.

---

## Configuration & Building from Source

<details>
<summary>Settings.xml options</summary>

Toggleable in UMM (`Ctrl + F10`) or `Mods/DCE/Settings.xml`:

| Setting | Default | Description |
| --- | --- | --- |
| `EnableMechAscension` | `true` | Enable the Mechanical Ascension module |
| `EnableNumerianAugments` | `true` | Enable Numerian Tech Augments |
| `EnableMechServiceTab` | `true` | Add the native parchment Augmentation tab to the top service bar |
| `EnableMechRightAxisDisplay` | `true` | Display the Mechanical Ascension axis on the Mythic Path screen |
| `EnableMechSubAxisDisplay` | `true` | Expand Skymetal and Implant sub-axes on the Mythic Path screen |
| `EnableMechForCompanions` | `true` | Enable Mechanical Ascension progression for companions |
| `EnableMechLootInjection` | `true` | Inject progression items across the campaign |
| `EnableBuiltInWeaponGroups` | `true` | Enable built-in weapon-group matching when `WeaponFocusPlus` is not installed |
| `AllowFreeSurgeryCheat` | `false` | Testing/convenience toggle to bypass surgery checks and gold costs |

</details>

<details>
<summary>Building from source</summary>

```powershell
dotnet build src\DCE.csproj -c Release -p:GameDir="<Path to Wrath of the Righteous>"
```

</details>
