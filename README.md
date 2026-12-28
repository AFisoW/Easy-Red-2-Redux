# Easy Red 2 Redux
**GobbyLab** · Three independently versioned plugins for Easy Red 2 on Windows.

## Downloads

[![Download Redux Minimap](https://img.shields.io/badge/Download-Redux%20Minimap-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/minimap-v0.6.10/GobbyLab-Redux-Minimap-v0.6.10.zip)
[![Download Redux Configurator](https://img.shields.io/badge/Download-Redux%20Configurator-185b94?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/configurator-v0.6.11/GobbyLab-Redux-Configurator-v0.6.11.zip)
[![Download QoL](https://img.shields.io/badge/Download-QoL-146c53?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/qol-v0.1.22/GobbyLab-Redux-QoL-v0.1.22.zip)<br>
[![Download Map Data Pack](https://img.shields.io/badge/Download-Map%20Data%20Pack-735319?style=for-the-badge)](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip)
[![Download GobbyLab Plugin Updater](https://img.shields.io/badge/Download-Plugin%20Updater-7543ad?style=for-the-badge)](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/download/v1.1.0/GobbyLab.Plugin.Updater-1.1.0.zip)

Each button downloads a separate ZIP. You can install each plugin on its own and update them independently.

**Already have plugins installed?** Close Easy Red 2 and run the [GobbyLab Plugin Updater](https://github.com/AFisoW/GobbyLab-Plugin-Updater) outside the game folder to check for updates. For a first installation, use the individual plugin downloads above.

**Using the Minimap for the first time?** Download the [Map Data Pack](https://github.com/AFisoW/Easy-Red-2-Redux/releases/download/mapdata-v2026.12.27/GobbyLab-Redux-MapData-v2026.12.27.zip) (413 MiB) if you don’t already have a compatible Immersive HUD map cache. The Configurator works without map data.

[All releases](https://github.com/AFisoW/Easy-Red-2-Redux/releases) · [Installation and controls](docs/usage.md) · [Map data setup](docs/map-data.md) · [Build from source](docs/build.md)

| Component | Version | Function |
|---|---|---|
| [Redux Minimap](components/minimap/map) | 0.6.10 | Rotating map, compass, orders, objectives, supplies and optional Battle Hardened routes |
| [Redux Configurator](components/configurator/config) (Universal Mod Configuration & Control Center) | 0.6.11 | In-game configuration, search, undo and keyboard bindings |
| [Personal Modpack QoL](components/QoL) | 0.1.22 | Rock traversal and AI targeting filters. New Iwo Jima stones await a targeted vehicle test |

## Getting started

Install the IL2CPP build of BepInEx used by your Easy Red 2 installation. Run the game once to generate the interop assemblies, then exit. Build the plugins using the [build guide](docs/build.md) or download the release packages. Install each DLL only once under BepInEx/plugins. Back up existing copies outside the plugin directory before replacing them.

- **Minimap** requires local [map data](docs/map-data.md). Use a compatible Immersive HUD cache or the separate data pack. No tactical AI plugin is required.
- **Control Center** opens with F11. It works independently of the minimap. See [using the plugins](docs/usage.md).

[Changes](CHANGELOG.md) · [Contributing](CONTRIBUTING.md) · [Credits and license scope](NOTICE.md)
