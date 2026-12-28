# Using the plugins

## Redux Control Center

**Redux Control Center** is the plugin shown as **Redux Configurator** in Updater 1.1.0 and **Universal Mod Configuration & Control Center** in game through 0.6.11. Install one copy of `Redux.ModConfigurator.dll`.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/latest) before updating Redux Control Center. Older builds expect the former ZIP name.

Press F11 from the menu or a mission. Use Ctrl+F to search. Select a value to edit it. Ctrl+Z restores the last changed setting in this session. Close with F11 or use Escape to back out of active editors first. The Hotkeys view offers QWERTZ and QWERTY layouts, conflict indicators and native game bindings.

LIVE settings apply immediately or on the next relevant action. AUTO RELOAD depends on the target plugin. NEXT MISSION and RESTART REQUIRED describe deferred changes. UNVERIFIED means timing is unknown. A personal timing label only records an observation.

## Personal Modpack QoL

Install `ER2_PersonalModpack_QoL.dll` once. The plugin includes an adapted Rockfix. Avoid loading a second standalone Rockfix or duplicate targeting filters. In Redux Control Center, choose **Quality of Life → 03 - Vehicle MG**. Both settings apply on the next relevant check. Restart the game after changing `RockTraversalEnabled` or `RockTraversalFastStart`.

Cassino confirmed the map-prop callback. A targeted vehicle test on the new Iwo Jima rocks is still pending.

## Minimap

With Redux Control Center installed, use F11 → Minimap. Otherwise, exit the game and edit er2.reduxminimap.cfg. Automatic terrain selection and the day/night palette operate independently. For a live check, change the display range and undo it.

Battle Hardened is optional. Its HQ overlay must be enabled to supply tactical routes. Under Battle Hardened, enable the HQ overlay, squad overlay and arrows. Enable **Flank routes** to follow the staging point and **Waypoint markers** to mark the turn. **Highlight own squad** colors your route gold. **Own flank without radio** keeps the active local flank visible during NO SIGNAL while other HQ routes disappear.

## Troubleshooting
With the game closed, check BepInEx/LogOutput.log for loading messages and duplicate plugin IDs. A keyboard guard count below 10/10 indicates skipped filters. Test search, Escape, remapping and normal controls after closing. For map problems follow the [cache checks](map-data.md). Redact personal paths and player names before sharing log excerpts.
