# Mechanical Augmentation Ascension (v0.7.0)

[简体中文](README.md) | English

[![Game Version](https://img.shields.io/badge/WotR-2.7.0x-blue.svg)](https://store.steampowered.com/app/1184370/Pathfinder_Wrath_of_the_Righteous/)
[![Mod Loader](https://img.shields.io/badge/Loader-UMM%20%2B%20Harmony-orange.svg)](https://www.nexusmods.com/site/mods/21)
[![Latest Release](https://img.shields.io/github/v/release/cccccjjjjoker/wotr-mechanical-augmentation-ascension?label=Release&color=brightgreen)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/latest)
[![Total Downloads](https://img.shields.io/github/downloads/cccccjjjjoker/wotr-mechanical-augmentation-ascension/total?label=Downloads&color=informational)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)
[![Download Zip](https://img.shields.io/badge/Download-ZIP-2ea44f.svg)](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.7.0/MechanicalAugmentationAscension-v0.7.0.zip)
[![Languages](https://img.shields.io/badge/Lang-%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87%20%2F%20EN-lightgrey.svg)](README.md)

[Release notes](CHANGELOG.md) · [All Releases](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases)

A standalone Unity Mod Manager (UMM) mod for *Pathfinder: Wrath of the Righteous* (`2.7.0x`) introducing the **Mechanical Ascension** secondary mythic path alongside **Numerian Tech Augments**. It ships with Simplified Chinese and English localization, 48 custom vanilla-styled icons, and a native parchment **Augmentation** tab integrated into the top service bar.

> [!NOTE]
> **Back up your saves and `Settings.xml` before installing or updating.** Once a game is saved with this mod enabled, keep it installed to load that save. The internal mod `Id` and assembly remain `DCE` / `DCE.dll` with stable blueprint GUIDs across releases.

---

## Augmentation traits and book drops in 0.7.0

Studying any augmentation book or installing the Cybernetic Implant System unlocks one trait. Additional augmentations do not stack the trait.

- **Undead** gain twice the ability score bonuses from augmentations. Augmented Heart still targets Constitution and respects the game's disabled Constitution rules. AC, Fortification, skill bonuses and other effects keep their original values.
- **Living creatures** receive double morale bonuses. This replaces the previous percentage increases in Acts 4 and 5. The Ring of Triumphant Advance adds the original morale bonus separately.
- **36 books in total**. Each base manual and overclocked tome has three copies. One remains in its original chest and two drop from elite or optional enemies. [See all 24 drops, including English enemy names (spoilers)](docs/MechAscension_v070_Requirements.md#新增掉落映射).

> [!IMPORTANT]
> If you missed a drop on an existing save, use the book recovery controls in UMM. Recovery counts books already studied and uses up all remaining copies of that title and tier, including future chest and enemy drops.

## Noqual Forging in 0.6.3

Automatic dispels now skip allied control spells such as Overwhelming Presence, including effects cast by allied summons. Existing saves need no respec.

## Service menu in 0.6.2

DCE works on its own. With [WotR Service Bar](https://github.com/cccccjjjjoker/wotr-service-bar) 0.2.0 enabled, Augments moves to the second row. Use a single copy of each mod and restart the game after changing the setup. No changes to CotW are required.

The standalone tab selects an unused window ID. Hosted mode uses the framework’s page lifecycle, character refresh and navigation. In-game testing is pending.

---

## 📊 Module Overview

Exact scaling, tier evolutions, synergies, and late-game revelations are intentionally left for you to discover in-game:

| Module | Scope / Slots | Access & Workflow | Highlights |
| :--- | :---: | :--- | :--- |
| **Native Augmentation Tab** | Full Party | Top Service Bar / Terminal Item / `Ctrl + F10` | Vanilla parchment styling, fixed three-column layout, UI sounds, `VisualAdjustments2` top-bar coexistence |
| **Mythic Path Right Axis** | MC & Companions | Right edge of Mythic Path screen | Coexists alongside your main mythic path without replacing it |
| **5-Tier Lossless Surgery** | Tier 0 → Tier V | Campaign firmware + 3 surgery channels | Scholar check, Divine companion surgery, or safe camp-physician gold fee; failures never destroy items |
| **Tactical Neural Link** | 3-Mode Toggle | Free-action action bar switch | Offense / Defense / Compute protocols applied party-wide without range limits |
| **Core Operating Systems** | Choose 1 of 3 | Unlocked at Tier I · Reconfigurable | Defines core combat archetype and free-action burst ability |
| **Skymetal Forgings** | Choose 4 of 8 | Unlocked Tiers I–IV · Reconfigurable | Permanent passives that scale automatically with ascension tier |
| **Cybernetic Implants** | 17 Options | Tiers II–V (4 MC / 2 Companion slots) | Reuses vanilla mythic abilities/feats with permanent redundancy compensation for duplicates |
| **Capstones & Late-Game** | Choose 1 + Evolutions | Unlocked as campaign progresses | Tier-V Capstones plus late-game choices and evolutions to uncover in-game |
| **Numerian Tech Augments** | 6 Permanent Passives | Base & Overclocked stackable manuals | Permanent study upgrades that also feed Mechanical Ascension synergy |

> [!TIP]
> Standard installed modules can be individually removed and swapped out of combat for a gold fee, so you can freely experiment with builds.

---

## ⚙️ Module Directory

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
  * Includes 3 Tier-V Capstones plus late-game choices and evolutions left for in-game discovery.
* **Numerian Tech Augments (6 Permanent Passives · 12 Titles · 36 Copies)**
  * Fiber Muscles · Augmented Heart · Force Shield · Stainless Skin · Upgraded Neural System · Eye Implant

---

## 📦 Installation, Updating & Rollback

**Requirement**: [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21).

1. **Back up your saves**: `%UserProfile%\AppData\LocalLow\Owlcat Games\Pathfinder Wrath Of The Righteous\Saved Games`
2. Exit the game and download the [v0.7.0 ZIP](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/download/v0.7.0/MechanicalAugmentationAscension-v0.7.0.zip).
3. Drop the zip into UMM’s Mods tab, or extract it into `<GameDirectory>/Mods/` so that `Mods/DCE/` contains `Info.json` and `DCE.dll`.
4. Launch the game and press `Ctrl + F10` to confirm the mod is enabled.

> [!WARNING]
> The archived [v0.6.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.6.0) build has a known startup crash. Skip it and install or update directly to [v0.7.0 or later](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/latest).

<details>
<summary>Updating from older versions & rollback</summary>

- **Updating**: Overwrite `Mods/DCE/` with `v0.7.0` while keeping your existing `Settings.xml` and saves. Legacy saves can also use the maintenance tools inside the Augmentation tab if needed.
- **Rollback**: Exit the game, remove `Mods/DCE/`, and restore your previously backed-up mod folder (e.g. [v0.5.0](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/releases/tag/v0.5.0)), `Settings.xml`, and saves.

</details>

---

## 🔌 Compatibility

- **Save Compatibility & Performance**: `v0.5.0`–`v0.7.0` keep mod ID `DCE` and all blueprint GUIDs stable, with a 100% event-driven architecture (zero per-frame polling).
- **WeaponFocusPlus**: Detected during `BlueprintsCache.Init`; reads `groups.json` read-only and yields full control. When absent, an optional built-in lightweight matcher is enabled by default.
- **VisualAdjustments2** — DCE leaves its button alone. Service Bar 0.2.0 can group it with other mod tabs.
- **TabletopTweaks-Core / Base**: Physical DR uses native stackable `AddDamageResistancePhysical`.
- **WorldCrawl / DarkCodex / MorePartySlots**: Soft-integrated with built-in fallbacks and no hard external mod dependencies.

---

## 🛠️ Configuration, Building & Bug Reporting

<details>
<summary>Settings.xml options</summary>

Toggleable in UMM (`Ctrl + F10`) or `Mods/DCE/Settings.xml`:

| Setting | Default | Description |
| :--- | :---: | :--- |
| `EnableMechAscension` | `true` | Enable the Mechanical Ascension module |
| `EnableNumerianAugments` | `true` | Enable Numerian Tech Augments |
| `InjectBooksIntoChests` | `true` | Place books in the original chests and on 24 elite or optional enemies. Restart after changing this setting. |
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

- **Bug Reports**: Please include your game version, mod version, reproduction steps, active mod list, and relevant excerpts from `Player.log` when opening an [issue](https://github.com/cccccjjjjoker/wotr-mechanical-augmentation-ascension/issues).
