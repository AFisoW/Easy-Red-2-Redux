# Using the plugins

## Redux Control Center

**Redux Control Center** is the plugin shown as **Redux Configurator** in Updater 1.1.0 and **Universal Mod Configuration & Control Center** in game through 0.6.11. Install one copy of `Redux.ModConfigurator.dll`.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/latest) before updating Redux Control Center. Older builds expect the former ZIP name.

Press F11 from the menu or a mission. Use Ctrl+F to search. Select a value to edit it. Ctrl+Z restores the last changed setting in this session. Close with F11 or use Escape to back out of active editors first. The Hotkeys view offers QWERTZ and QWERTY layouts, conflict indicators and native game bindings.

LIVE settings apply immediately or on the next relevant action. AUTO RELOAD depends on the target plugin. NEXT MISSION and RESTART REQUIRED describe deferred changes. UNVERIFIED means timing is unknown. A personal timing label only records an observation.

## Game Settings

Press F11, choose **Game Settings** beside Hotkeys and select Gameplay, Graphics or Sound on the left. The right pane reads the current game profile. Click a percentage to type or drag the slider. Apply or Enter saves it, Esc or Cancel discards it. The plus and minus buttons save immediately. Change a value back manually to revert it. Mod undo and mod defaults do not apply here.

**Game menu** provides language, microphone, fullscreen, color correction and sensitive content controls. Choices depend on the active game profile, installed filters and available devices. Sensitivity and vertical FOV are shown as raw read-only values until the original game creates the corresponding sliders and their bounds can be verified. Open the original Settings once per session, then return to the main menu and reopen F11. Unresolved controls remain available through the game.

**Color correction** uses the game’s list of loaded LUTs, including installed Workshop filters. Search by name, select a row and click **Apply**. Numbers indicate positions in the current list and can change when packs load. To return to your previous filter, select it again and apply. If the game list is unavailable, the fallback uses full filter names and combines identical keys. If your current filter is missing, let Workshop content finish loading, then reopen the list. No filter packs are bundled or downloaded.

**Game menu** always starts on the player profile, even during a mission. Click Color correction to open the searchable list. When the original settings are already open, **Mirror controls** shows supported active sliders, toggles and drop-downs from the original settings screen. Select **< General** to return. Empty panels fall back to the profile. **Return to pause** leaves a mission paused. Only **Use original menu** opens that screen from the main menu. If unavailable, open Settings in the game first and then press F11. The original menu handles presets, device selection, special actions and saving for these native controls. Use the original menu if a row is missing or looks wrong.

## Redux Combat Feed

Install one copy of `ER2.ReduxCombatFeed.dll`. The top-left feed shows six events by default (1–12). Personal cards show up to three enemy kills (1–3). Configure them independently in F11 or `BepInEx/config/er2.reduxcombatfeed.cfg`. Disable overlapping feed mods to avoid duplicate HUDs.

The game can report a victim without an identifiable shooter or item. A generic cause or a victim-only line may remain. Distance is estimated at impact. Similar distance and timing alone do not prove a personal kill.

## Personal Modpack QoL

Install `ER2_PersonalModpack_QoL.dll` once. The plugin includes an adapted Rockfix. Avoid loading a second standalone Rockfix or duplicate targeting filters. In Redux Control Center, choose **Quality of Life → 03 - Vehicle MG**. Both settings apply on the next relevant check. Restart the game after changing `RockTraversalEnabled` or `RockTraversalFastStart`.

Cassino confirmed the map-prop callback. A targeted vehicle test on the new Iwo Jima rocks is still pending.

## Minimap

With Redux Control Center installed, use F11 → Minimap. Otherwise, exit the game and edit er2.reduxminimap.cfg. Automatic terrain selection and the day/night palette operate independently. For a live check, change the display range and undo it.

Battle Hardened is optional. Its HQ overlay must be enabled to supply tactical routes. Under Battle Hardened, enable the HQ overlay, squad overlay and arrows. Enable **Flank routes** to follow the staging point and **Waypoint markers** to mark the turn. **Highlight own squad** colors your route gold. **Own flank without radio** keeps the active local flank visible during NO SIGNAL while other HQ routes disappear.

## Troubleshooting
With the game closed, check BepInEx/LogOutput.log for loading messages and duplicate plugin IDs. A keyboard guard count below 10/10 indicates skipped filters. Test search, Escape, remapping and normal controls after closing. For map problems follow the [cache checks](map-data.md). Redact personal paths and player names before sharing log excerpts.
