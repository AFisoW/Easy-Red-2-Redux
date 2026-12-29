# Easy Red 2 Redux
**GobbyLab** · Three independently versioned plugins for Easy Red 2 on Windows.

**Development preview** · [Redux Combat Feed and Game Settings](docs/usage.md#game-settings) are in testing. The downloads below are the stable builds.

## Downloads

[![Download Redux Minimap](https://img.shields.io/badge/Download-Redux%20Minimap-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/minimap-v0.6.10/GobbyLab-Redux-Minimap-v0.6.10.zip)
[![Download Redux Control Center](https://img.shields.io/badge/Download-Redux%20Control%20Center-185b94?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/configurator-v0.6.12/Redux-Control-Center-v0.6.12.zip)
[![Download Personal Modpack QoL](https://img.shields.io/badge/Download-Personal%20Modpack%20QoL-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/qol-v0.1.22/GobbyLab-Redux-QoL-v0.1.22.zip)<br>
[![Download Map Data Pack](https://img.shields.io/badge/Download-Map%20Data%20Pack-735319?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip)
[![Download GobbyLab Plugin Updater](https://img.shields.io/badge/Download-Plugin%20Updater-7543ad?style=for-the-badge)](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/download/v1.2.0/GobbyLab.Plugin.Updater-1.2.0.zip)

**Choose the ZIP for the component you want.** Each plugin has its own version. GitHub’s “Latest” label applies to just one release. The buttons above point to the current downloads for each component.

**Only the GobbyLab Plugin Updater updates itself automatically.** Starting with 1.2.0, it checks for a newer stable build at startup, verifies the signed ZIP and restarts before showing the window. It checks plugin versions but **never installs a plugin update until you click Update on that plugin’s row**.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/download/v1.2.0/GobbyLab.Plugin.Updater-1.2.0.zip) before updating Redux Control Center. Older builds expect the former ZIP name.

Close Easy Red 2 before updating plugins. Run the updater from a writable folder outside the game. For first-time plugin installations, use the individual downloads above.

**Using the Minimap for the first time?** Download the [Map Data Pack](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip) (413 MiB) if you don’t already have a compatible Immersive HUD map cache. Control Center and QoL work without map data.

[All releases](https://github.com/AFisoW/Easy-Red-2-Redux/releases) · [Installation and controls](docs/usage.md) · [Map data setup](docs/map-data.md) · [Build from source](docs/build.md)

| Component | Version | Function |
|---|---|---|
| [Redux Minimap](components/minimap/map) | 0.6.10 | Rotating map, compass, orders, objectives, supplies and optional Battle Hardened routes |
| [Redux Control Center](components/configurator/config) | 0.6.12 | In-game configuration, search, undo and keyboard bindings |
| [Personal Modpack QoL](components/QoL) | 0.1.22 | Rock traversal and AI targeting filters. New Iwo Jima stones await a targeted vehicle test |

## Getting started

Install the IL2CPP build of BepInEx used by your Easy Red 2 installation. Run the game once to generate the interop assemblies, then exit. Build the plugins using the [build guide](docs/build.md) or download the release packages. Install each DLL only once under BepInEx/plugins. Back up existing copies outside the plugin directory before replacing them.

- **Redux Minimap** requires local [map data](docs/map-data.md). Use a compatible Immersive HUD cache or the separate data pack. No tactical AI plugin is required.
- **Redux Control Center** opens with F11. Older updater versions and ZIPs use **Redux Configurator**. The plugin file remains `Redux.ModConfigurator.dll`. Install it only once.
- **Personal Modpack QoL** includes rock traversal and AI targeting filters. See [settings and compatibility](docs/usage.md#personal-modpack-qol).

[Changes](CHANGELOG.md) · [Contributing](CONTRIBUTING.md) · [Credits and license scope](NOTICE.md)
