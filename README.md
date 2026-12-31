# Easy Red 2 Redux
**GobbyLab** · Four independently versioned plugins for Easy Red 2 on Windows.

## Downloads

[![Download Redux Minimap](https://img.shields.io/badge/Download-Redux%20Minimap-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/minimap-v0.6.10/GobbyLab-Redux-Minimap-v0.6.10.zip)
[![Download Redux Control Center](https://img.shields.io/badge/Download-Redux%20Control%20Center-185b94?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/configurator-v0.8.0/Redux-Control-Center-v0.8.0.zip)
[![Download Personal Modpack QoL](https://img.shields.io/badge/Download-Personal%20Modpack%20QoL-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/qol-v0.2.1/GobbyLab-Redux-QoL-v0.2.1.zip)<br>
[![Download Redux Combat Feed](https://img.shields.io/badge/Download-Redux%20Combat%20Feed-92463f?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/combatfeed-v0.2.4/Redux-Combat-Feed-v0.2.4.zip)
[![Download Map Data Pack](https://img.shields.io/badge/Download-Map%20Data%20Pack-735319?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip)
[![Download GobbyLab Plugin Updater](https://img.shields.io/badge/Download-Plugin%20Updater-7543ad?style=for-the-badge)](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/download/v1.4.0/GobbyLab.Plugin.Updater-1.4.0.zip)

**Choose the ZIP for the component you want.** Each plugin has its own version. GitHub’s “Latest” label applies to just one release. The buttons above point to the current downloads for each component.

**Only the GobbyLab Plugin Updater updates itself automatically.** Starting with 1.2.0, it checks for a newer stable build at startup, verifies the signed ZIP and restarts before showing the window. **Plugin updates always require a click.** Choose **Update** for one installed plugin or **Update All** for all available upgrades.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/download/v1.4.0/GobbyLab.Plugin.Updater-1.4.0.zip) before updating Redux Control Center. Older builds expect the former ZIP name.

Close Easy Red 2 before updating plugins. Run the updater from a writable folder outside the game. For first-time plugin installations, use the individual downloads above.

**Using the Minimap for the first time?** Download the [Map Data Pack](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip) (413 MiB) if you don’t already have a compatible Immersive HUD map cache. Control Center, Combat Feed and QoL work without map data.

[All releases](https://github.com/AFisoW/Easy-Red-2-Redux/releases) · [Installation and controls](docs/usage.md) · [Map data setup](docs/map-data.md) · [Build from source](docs/build.md)

| Component | Version | Function |
|---|---|---|
| [Redux Minimap](components/minimap/map) | 0.6.10 | Rotating map, compass, orders, objectives, supplies and optional Battle Hardened routes |
| [Redux Control Center](components/configurator/config) | 0.8.0 | F11 mod settings, search, undo, hotkeys and game settings including Workshop LUT selection, plus [backup restore and cleanup](docs/usage.md#configuration-backups) |
| [Redux Combat Feed](components/combatfeed/src) | 0.2.4 | Battlefield feed and personal kill cards with optional QoL nicknames |
| [Personal Modpack QoL](components/QoL) | 0.2.1 | Redeploy, Player Names, rock traversal and AI targeting filters. New Iwo Jima stones await a targeted vehicle test |

### [Player Names](docs/usage.md#player-names)

QoL 0.2.1 uses the player nickname by default. Update Combat Feed to 0.2.4 as well for nicknames in the feed and cards. Both plugins work independently.

**Co-op tested on Saint-Lô and Pointe du Hoc.** Both players could see each other’s Steam names and switch the options during play. Battle Hardened ranks were visible above teammates but may be missing from individual Combat Feed entries.

## Getting started

Install the IL2CPP build of BepInEx used by your Easy Red 2 installation. Run the game once to generate the interop assemblies, then exit. Build the plugins using the [build guide](docs/build.md) or download the release packages. Install each DLL only once under BepInEx/plugins. Back up existing copies outside the plugin directory before replacing them.

- **Redux Minimap** requires local [map data](docs/map-data.md). Use a compatible Immersive HUD cache or the separate data pack. No tactical AI plugin is required.
- **Redux Control Center** opens with F11 and remembers your last view during the session. For read-only game sliders, [learn their ranges once](docs/usage.md#game-settings). Older updater versions and ZIPs use **Redux Configurator**. The plugin file remains `Redux.ModConfigurator.dll`. Install it only once.
- **Redux Combat Feed** has separate [feed and card settings](docs/usage.md#redux-combat-feed). For game options see [Game Settings](docs/usage.md#game-settings).
- **Personal Modpack QoL** includes [Redeploy](docs/usage.md#redeploy), rock traversal and AI targeting filters. See [settings and compatibility](docs/usage.md#personal-modpack-qol).

[Changes](CHANGELOG.md) · [Contributing](CONTRIBUTING.md) · [Credits and license scope](NOTICE.md)

**Make your OWN experience. We just make it easier.**

---

*All I wanted was a minimap. With a black circle.*
