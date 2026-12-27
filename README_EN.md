# Mechanical Augmentation Ascension

[简体中文](README.md) | English

[![Download v0.6.1](https://img.shields.io/badge/Download-v0.6.1-blue?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip) [![All Releases](https://img.shields.io/badge/GitHub-Releases-24292e?style=for-the-badge)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)

[Release notes](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) · [Changelog (ZH)](CHANGELOG.md)

A standalone Unity Mod Manager (UMM) mod for **Pathfinder: Wrath of the Righteous** (`2.7.0x`) introducing the **Mechanical Ascension** secondary mythic progression path alongside **Numerian Tech Augments**. It ships with both Simplified Chinese and English localization, 48 custom vanilla-styled icons, and a native parchment **Augmentation** tab integrated directly into the top service bar.

> **Save Compatibility Notice**: The internal mod `Id` and assembly remain `DCE` / `DCE.dll`, and all published blueprint GUIDs stay unchanged across releases. Once a game is saved with this mod enabled, keep it installed to load that save. Back up your saves and `Settings.xml` before installing or updating.

## How to Install

**Requirement**: [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21).

1. Exit the game and download [MechanicalAugmentationAscension-v0.6.1.zip](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.6.1/MechanicalAugmentationAscension-v0.6.1.zip).
2. Drop the archive into UMM’s Mods tab, or extract it into the game’s `Mods/` directory so that `Mods/DCE/` contains `Info.json` and `DCE.dll`.
3. Launch the game and press `Ctrl + F10` to confirm the mod is enabled. Access the augmentation interface via the native top-bar tab, the Portable Implant Core item, or the UMM menu.

<details>
<summary>Updating from older versions / Rollback</summary>

- **Updating**: Overwrite `Mods/DCE/` directly with `v0.6.1` while keeping your existing `Settings.xml` and saves. Legacy saves can also use the built-in maintenance tools inside the augmentation tab to issue missing progression items.
- **Skip `v0.6.0`**: The archived [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) build has a known startup crash; use [v0.6.1](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.1) instead.
- **Rollback**: Exit the game, remove `Mods/DCE/`, and restore your previously backed-up mod folder (e.g. [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)), `Settings.xml`, and saves.

</details>

---

## Core Systems

* **Native Parchment Service Tab**: Inserts an Augmentation window directly between Mythic Path and Spellbook on the top service bar with fixed three-column layout, vanilla UI audio feedback, and automatic top-bar coexistence with `VisualAdjustments2`.
* **Right-Side Mythic Path Display**: Renders your Mechanical Ascension progression, Core OS, Implants, and Skymetal Forgings cleanly along the right edge of the Mythic Path screen for both the main character and companions.
* **5-Tier Item & Surgery Progression**: Collect progression firmware and relics throughout your campaign to bridge the gap before Mythic Rank 6. Every installation offers three lossless channels — Scholar skill check (Knowledge Arcana / World / Use Magic Device), Divine companion surgery (Lore Religion), or safe camp-physician payment in gold.
* **Tactical Neural Link**: A single free-action, three-mode party toggle (**Offense** / **Defense** / **Compute**) that applies party-wide without range limits and scales automatically with your ascension tier.
* **Out-of-Combat Single-Item Removal**: Reconfigure Core OS, Skymetal Forgings, Cybernetic Implants (except Arcane Metamagic Coprocessor), Capstones, and pre-harmony Act 4 choices individually for a gold fee out of combat, with full respec-safe ledger tracking.
* **Zero Per-Frame Polling**: 100% event-driven implementation with no `Update()`, `OnGUI()`, or ground `AreaEffect` loops; physical DR uses native stackable `AddDamageResistancePhysical`.

---

## Content Overview

### Core Operating Systems (Tier I · Choose 1 · Free-Action Burst)

* **Horacalcum Neural Accelerator** — Agility, initiative, speed, and free-action *Chrono Surge* bursts.
* **Starship Compute Cyberdeck** — Caster level, spell penetration, DCs, free Empowered / Maximized / Quickened combat spells, and *Compute Erosion* on spell hit.
* **Nanite Berserk Core** — Melee damage, bonus HP per level, stackable physical DR, and free-action *Berserk Overdrive* with uninterrupted Fast Healing and death-defying grit.

### Skymetal Forgings (Tiers I–IV · Choose 4 of 8 · Auto-Scaling)

* **Adamantine Forging** · **Inubrix Forging** · **Siccatite (Hot) Forging** · **Siccatite (Cold) Forging** · **Djezet Forging** · **Noqual Forging** · **Abysium Forging** · **Horacalcum Forging**

### Cybernetic Implants (Tiers II–V · 17 Options · 4 Slots for MC / 2 for Companions)

Directly reuses vanilla mythic ability and feat blueprints, unlocking smoothly with character level and converting already-known duplicates into permanent Arcane or Martial Redundancy Compensation:

* **Frontal Cortex (Caster · 3)**: *Starship Arcane Capacitor* (Abundant Casting chain), *Chronal Stability Memory Core* (Enduring Spells chain + 25-min extension), *Arcane Metamagic Coprocessor* (Metamagic incl. Completely Normal Spell, Favorite Metamagic, Mythic Spell Focus).
* **Combat & Tank (6)**: *Servo Combat Arm*, *Visual Cortex Overcompute* (weapon-group Mythic Weapon Focus & Improved Critical), *Smart Ballistics Link*, *Reflex Neural Synergy*, *Backup Nanite Heart*, *Mithral Frame Plating*.
* **Pure Tech Implants (8)**: *Micro Force Field Generator*, *Auto-Injector Nanite Pump*, *Adrenaline Overclock Pump*, *Mind Firewall*, *Pain Editor Circuit*, *Construct Remodeling Frame*, *Full-Spectrum Tactical Eye*, *Arm-Mounted Plasma Emitter*.

### Capstones (Tier V · Choose 1) & Late-Game Ascension

Reaching Tier V also grants **Iron Divinity** (+4 tech bonus to all six ability scores):

* **Aspect of Casandalee** (all three Tactical Neural Link protocols active simultaneously + *Divinity Overload Matrix*)
* **Overclocked Skymetal Forge** (doubles Skymetal Forging bonuses, DR, and damage + permanent DR & elemental resistance)
* **Singularity Implant Matrix** (unlimited daily Core OS bursts + doubled Numerian Augment synergy)
* **Late-Game Fork & Final Harmony**: Choose between high-risk **Abyssal Flesh Overclock** and drawback-free **Starship Steady Calibration**, then unify and purge drawbacks in **Astral-Abyssal Harmony** (50% Force conversion + Astral Force kill blast).

### Numerian Tech Augments (6 Permanent Passives · 12 Stackable Manuals)

* **Fiber Muscles** · **Augmented Heart** · **Force Shield** · **Stainless Skin** · **Upgraded Neural System** · **Eye Implant** (base T1 manuals and doubled T2 overclocked tomes, feeding into Mechanical Ascension synergy).

---

## Compatibility

* **WeaponFocusPlus**: Automatically detected during `BlueprintsCache.Init`; reuses its `groups.json` read-only and yields full control. When absent, an optional lightweight built-in weapon-group matcher handles weapon feats.
* **VisualAdjustments2**: Automatically repositions the `VISUAL` button cleanly into a second top-right row so top-bar tabs never overflow.
* **TabletopTweaks-Core / Base**: Physical DR uses native `AddDamageResistancePhysical` (`IsStackable = true`) for seamless stacking compatibility.
* **WorldCrawl / DarkCodex / MorePartySlots**: Soft-integrated with fallback components when optional mods are not present.

---

## Configuration & Building from Source

<details>
<summary>Settings.xml options</summary>

Toggleable in UMM (`Ctrl + F10`) or `Mods/DCE/Settings.xml`:

| Setting | Default | Description |
| --- | --- | --- |
| `EnableMechAscension` | `true` | Enable the Mechanical Ascension module |
| `EnableNumerianAugments` | `true` | Enable Numerian Tech Augment manuals and passives |
| `EnableMechServiceTab` | `true` | Add the native parchment Augmentation tab to the top service bar |
| `EnableMechRightAxisDisplay` | `true` | Display the Mechanical Ascension axis on the Mythic Path screen |
| `EnableMechSubAxisDisplay` | `true` | Expand Skymetal and Implant sub-axes on the Mythic Path screen |
| `EnableMechForCompanions` | `true` | Enable Mechanical Ascension progression for companions |
| `EnableMechLootInjection` | `true` | Inject progression firmware and relics across campaign exploration points |
| `EnableBuiltInWeaponGroups` | `true` | Enable built-in weapon-group matching when `WeaponFocusPlus` is not installed |
| `AllowFreeSurgeryCheat` | `false` | Testing/convenience toggle to bypass surgery checks and gold costs |

</details>

<details>
<summary>Building from source</summary>

```powershell
dotnet build src\DCE.csproj -c Release -p:GameDir="<Path to Wrath of the Righteous>"
```

</details>
