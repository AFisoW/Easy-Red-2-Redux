# Using the plugins

## Redux Control Center

**Redux Control Center** is the plugin shown as **Redux Configurator** in Updater 1.1.0 and **Universal Mod Configuration & Control Center** in game through 0.6.11. Install one copy of `Redux.ModConfigurator.dll`.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/latest) before updating Redux Control Center. Older builds expect the former ZIP name.

Press F11 from the menu or a mission. Use Ctrl+F to search. Select a value to edit it. Ctrl+Z restores the last changed setting in this session. Close with F11 or use Escape to back out of active editors first. The Hotkeys view offers QWERTZ and QWERTY layouts, conflict indicators and native game bindings.

LIVE settings apply immediately or on the next relevant action. AUTO RELOAD depends on the target plugin. NEXT MISSION and RESTART REQUIRED describe deferred changes. UNVERIFIED means timing is unknown. A personal timing label only records an observation.

## Game Settings

Press **F11 → Game Settings**. Select **Gameplay**, **Graphics**, **Sound** or **General**. General includes language, microphone, fullscreen, sensitivity, vertical field of view, color correction and sensitive content. ER2 supplies the current values. Opening this screen applies no presets.

Click a value to type or drag the slider. **Apply** or **Enter** saves the change. **Esc** or **Cancel** discards the edit. The + and − buttons save immediately. To revert a game setting, change it back manually. Mod undo and mod defaults apply only to mods.

**Returning to your last view.** During the same session, F11 remembers the mod filter, search, section and page, hotkey selection or game settings category. Closing discards unsaved edits. The color correction list opens on the page containing the active filter.

**If a value says raw**, open the matching tab in ER2’s original options once, then return to F11. Use Settings for sensitivity and vertical FOV, Gameplay for vehicle camera distance and Graphics for furniture density and gun position. Unverified ranges stay read-only.

Control Center stores verified limits, scale and step information in `BepInEx/config/ReduxSliderRanges.txt`. It reads player values from ER2. A different game build or interop module invalidates the cache. Without a usable build ID or writable cache, ranges can still be learned for the session. To reset the cache, close ER2 and rename the file.

**Additional controls.** Open an original Gameplay or Graphics tab and press F11 while it is active. Recognized controls appear at the end of the matching category. These extra rows use English labels and require the original tab to stay active. Other languages may show fewer rows. Use the original menu for presets, special actions and any missing controls. The dedicated Hotkeys page handles keyboard bindings.

**Color correction** uses the game’s list of loaded LUTs, including installed Workshop filters. Search by name, select a row and click **Apply**. Numbers indicate positions in the current list and can change when packs load. To return to your previous filter, select it again and apply. If the game list is unavailable, the fallback uses full filter names and combines identical keys. If your current filter is missing, let Workshop content finish loading, then reopen the list. No filter packs are bundled or downloaded.

## Redux Combat Feed

Install one copy of `ER2.ReduxCombatFeed.dll`. The top-left feed shows six events by default (1–12). Personal cards show up to three enemy kills (1–3). Configure them independently in F11 or `BepInEx/config/er2.reduxcombatfeed.cfg`. Disable overlapping feed mods to avoid duplicate HUDs.

The game can report a victim without an identifiable shooter or item. A generic cause or a victim-only line may remain. Distance is estimated at impact. Similar distance and timing alone do not prove a personal kill.

Combat Feed 0.2.4 can use [Player Names](#player-names) from QoL 0.2.0. Update both plugins for this integration. The feed also works without QoL.

## Personal Modpack QoL

Install `ER2_PersonalModpack_QoL.dll` once. The plugin includes an adapted Rockfix. Avoid loading a second standalone Rockfix or duplicate targeting filters. In Redux Control Center, choose **Quality of Life → 03 - Vehicle MG**. Both settings apply on the next relevant check. Restart the game after changing `RockTraversalEnabled` or `RockTraversalFastStart`.

Cassino confirmed the map-prop callback. A targeted vehicle test on the new Iwo Jima rocks is still pending.

### Player Names

**Co-op testing is pending.** Remote player labels, rank visibility and soldier changes still need host and client testing. A follow-up update may be needed. In solo testing the local player had no rank in the feed, even with replacement off.

Open **F11 → Quality of Life → 04 - Player Names** or edit `BepInEx/config/er2.personalmodpack.qol.cfg`. Changes apply during play. The game supplies the nickname. No separate Steam account lookup is performed.

| Setting | Default | Effect |
|---|---|---|
| EnablePlayerNames | On | Turn off to restore the usual game display and names in future events. |
| ReplaceSoldierNamesWithSteamNames | On | Use the nickname for the main human label and new Combat Feed events. |
| ShowSoldierNameLabels | On | Show the main name. Recognized rank tags can remain even when hidden. |
| ShowSteamNameLabels | Off | Keep the extra co-op line where the game draws it. Both lines can show the same nickname. |

The two visibility switches affect overhead labels only. Existing feed events keep their captured names. If a nickname is missing or the label cannot be matched reliably, the original text may remain. Battle Hardened supplies its own tags. The plugins do not invent missing ranks or modify the roster, soldier data or network identities.

## Minimap

With Redux Control Center installed, use F11 → Minimap. Otherwise, exit the game and edit er2.reduxminimap.cfg. Automatic terrain selection and the day/night palette operate independently. For a live check, change the display range and undo it.

Battle Hardened is optional. Its HQ overlay must be enabled to supply tactical routes. Under Battle Hardened, enable the HQ overlay, squad overlay and arrows. Enable **Flank routes** to follow the staging point and **Waypoint markers** to mark the turn. **Highlight own squad** colors your route gold. **Own flank without radio** keeps the active local flank visible during NO SIGNAL while other HQ routes disappear.

## Troubleshooting
With the game closed, check BepInEx/LogOutput.log for loading messages and duplicate plugin IDs. A keyboard guard count below 10/10 indicates skipped filters. Test search, Escape, remapping and normal controls after closing. For map problems follow the [cache checks](map-data.md). Redact personal paths and player names before sharing log excerpts.
