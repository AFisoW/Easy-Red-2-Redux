# Easy Red 2 Redux
**GobbyLab** · Two independently versioned plugins for Easy Red 2 on Windows.

[Release downloads](https://github.com/AFisoW/Easy-Red-2-Redux/releases) · [Build from source](docs/build.md) · [Installation and controls](docs/usage.md)

Choose the ZIP for the plugin you want. New minimap users without an existing cache also need the separate map data pack. The two plugins can be updated independently.

| Component | Version | Function |
|---|---|---|
| [Redux Minimap](components/minimap/map) | 0.6.10 | Rotating map, compass, orders, objectives, supplies and optional Battle Hardened routes |
| [Universal Mod Configuration & Control Center](components/configurator/config) | 0.6.10 | In-game configuration, search, undo and keyboard bindings |

## Getting started

Install the IL2CPP build of BepInEx used by your Easy Red 2 installation. Run the game once to generate the interop assemblies, then exit. Build the plugins using the [build guide](docs/build.md) or download the release packages. Install each DLL only once under BepInEx/plugins. Back up existing copies outside the plugin directory before replacing them.

- **Minimap** requires local [map data](docs/map-data.md). Use a compatible Immersive HUD cache or the separate data pack. No tactical AI plugin is required.
- **Control Center** opens with F11. It works independently of the minimap. See [using the plugins](docs/usage.md).

[Changes](CHANGELOG.md) · [Contributing](CONTRIBUTING.md) · [Credits and license scope](NOTICE.md)
