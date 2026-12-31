# Using the plugins

## Redux Control Center

**Redux Control Center** is the plugin shown as **Redux Configurator** in Updater 1.1.0 and **Universal Mod Configuration & Control Center** in game through 0.6.11. Install one copy of `Redux.ModConfigurator.dll`.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/latest) before updating Redux Control Center. Older builds expect the former ZIP name.

Press F11 from the menu or a mission. Use Ctrl+F to search. Select a value to edit it. Ctrl+Z restores the last changed setting in this session. Close with F11 or use Escape to back out of active editors first. The Hotkeys view offers QWERTZ and QWERTY layouts, conflict indicators and native game bindings.

LIVE settings apply immediately or on the next relevant action. AUTO RELOAD depends on the target plugin. NEXT MISSION and RESTART REQUIRED describe deferred changes. UNVERIFIED means timing is unknown. A personal timing label only records an observation.

### Configuration backups

Open **F11 → Backups** from the mod settings overview. Each changed save preserves the previous contents of an existing mod configuration.

Keep 1, 3, 5 (default), 10 or 20 backups per configuration. Selecting 1 keeps the newest backup of each file at the next confirmed cleanup. This saves the preference immediately in er2.reduxconfigurator.cfg under Backups / KeepLatest. Changing the preference also backs up that configuration if it already exists. No cleanup runs automatically.

Choose **Restore Configuration** to recover a complete file across sessions. Pick the mod and file, then a local time. Use the mouse wheel or Previous and Next on either list. Review the details and choose **Back Up and Restore**. This saves the current file first, so you can restore it later from the same list. Older backups may lack new settings, which can return to defaults. Restart Easy Red 2 to apply all changes. Undo history is cleared only for the restored file.

Select **Clean Up Backups**, review the count and choose **Move to Recycle Bin** or **Cancel**. Use **Refresh** to rescan. If Windows cannot recycle a file, there is no permanent delete fallback. Check failed counts and Windows Recycle Bin before repeating. Restore individual backups through Windows.

Only regular, nonempty backup files directly under BepInEx/config/ReduxBackups/yyyyMMdd-HHmmss-fff qualify. Names must match an existing .cfg file and its original path hash. Moved or missing configurations, unrecognized names, linked paths and empty folders are left alone. Backup order uses the timestamps in folder names. Newly eligible files are excluded until a new preview. Changes to live ER2 settings outside this config writer do not create mod configuration backups.

The desktop updater keeps plugin DLL backups separately. This page never processes them.

#### Restore preview

The review screen shows Current and After restore values side by side. Registered settings use the labels available in Control Center. Default marks a missing key that will use its registered default. File only identifies entries without a live binding. Their section and key come from the file. The mouse wheel and page buttons work on the preview too. Cancel leaves the files untouched. If an active setting changes during review, select the backup again.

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

Combat Feed 0.2.4 can use [Player Names](#player-names) from QoL 0.2.0 or later. Update both plugins for this integration. The feed also works without QoL.

## Personal Modpack QoL

Install `ER2_PersonalModpack_QoL.dll` once. The plugin includes an adapted Rockfix. Avoid loading a second standalone Rockfix or duplicate targeting filters. In Redux Control Center, choose **Quality of Life → 03 - Vehicle MG**. Both settings apply on the next relevant check. Restart the game after changing `RockTraversalEnabled` or `RockTraversalFastStart`.

Cassino confirmed the map-prop callback. A targeted vehicle test on the new Iwo Jima rocks is still pending.

### Redeploy

After death, choose **Leave current squad and redeploy** to return to squad and vehicle selection. Enabled by default. Toggle it during play under **Quality of Life → 05 - Respawn**. The button disappears once you choose a surviving squad member or redeploy. You can also set `ShowRedeployButton` in `BepInEx/config/er2.personalmodpack.qol.cfg`. ImmersiveHUD is optional.

### Player Names

**Co-op tested on Saint-Lô and Pointe du Hoc.** Both players could see each other’s Steam names and switch the options during play. Battle Hardened ranks were visible above teammates but may be missing from individual Combat Feed entries.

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
