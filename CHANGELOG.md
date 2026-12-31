# Component history

[Current downloads](README.md#downloads) · [Installation and controls](docs/usage.md)

Older downloads and updater versions use the name Redux Configurator for Redux Control Center.

## Personal Modpack QoL 0.2.1

- After death, choose **Leave current squad and redeploy** to return to squad and vehicle selection. Enabled by default. Toggle it during play under **Quality of Life → 05 - Respawn**.

## Redux Control Center 0.8.0

- Open Backups from the F11 mod settings footer. Keep 1, 3, 5 (default), 10 or 20 backups per configuration.
- Review the number of eligible files and confirm before moving them to the Windows Recycle Bin. The result reports moved, skipped and failed files.
- Preserve the previous contents before every changed save to an existing mod configuration through the Control Center. Version 0.7.1 saved the first change per file per session.
- Restore an entire configuration by name and local time from Backups. Save a recovery copy before replacement, check for intervening edits and reload registered settings. Clear Undo for that configuration only.
- Use the mouse wheel or Previous and Next to page through configurations and saved versions.
- Preview changed settings by section and display name before confirming a full restore. Compare Current with After restore and review default and file-only values.

## Personal Modpack QoL 0.2.0

- Adds Player Names to QoL. By default, the game nickname replaces the soldier name for human players and the extra co-op line is hidden.
- Change replacement and both label switches independently during play. Disabling Player Names restores normal labels and names for new events.
- Keeps recognized Battle Hardened rank tags. Uncertain matches retain their original labels. No changes to network identities or Battle Hardened.

**Co-op tested on Saint-Lô and Pointe du Hoc.** Both players could see each other’s Steam names and switch the options during play. Battle Hardened ranks were visible above teammates but may be missing from individual Combat Feed entries.

## Redux Combat Feed 0.2.4

- Reads human nicknames for new feed entries and personal kill cards when QoL 0.2.0 has name replacement enabled. Hiding HUD labels does not hide event names.
- Shortens substituted names before recognized rank tags where space permits. Existing events keep their captured names.
- Still works independently. Team-kill rules, weapon icons and card limits are unchanged.

**Co-op tested on Saint-Lô and Pointe du Hoc.** Both players could see each other’s Steam names and switch the options during play. Battle Hardened ranks were visible above teammates but may be missing from individual Combat Feed entries.

## Redux Control Center 0.7.1

- Reopen F11 at your last mod, search, hotkey view or game settings page during the same session. The LUT picker returns to the active filter’s page. Unsaved edits are discarded.
- Find **General** beside Gameplay, Graphics and Sound. Supported controls from an open ER2 tab now appear in their category. The separate Mirror controls view is gone.
- Type a number or drag a slider for supported game values. Control Center remembers verified slider ranges across restarts for the same game build. Player values still come from ER2.
- Added support for Objective UI, plane controls, sight blur and the frame cap when ER2 supplies the choices. Camera distance, furniture density and gun position use verified ranges.
- Show the Control Center version in gold and render distance warnings in orange without markup.

## Redux Combat Feed 0.2.3

- Added the standalone battlefield feed and personal kill cards. Default limits remain six lines and three cards.
- Read the bomb carrier from the explosion, share vehicle names between both views and prefer game item names. Incomplete observations can preserve details from the same shooter. Missing attribution can still produce a victim-only line.
- Kept friendly kills out of personal cards. An aircraft name alone never awards a kill.

## Redux Control Center 0.7.0

- Game menu opens the player settings even in missions. Mirror controls is optional and uses a list for dropdowns. Empty panels return to the player settings.

- Color correction now uses the game’s filter list when available. Switch between built-in filters and installed Workshop LUTs during a mission. Numbered entries distinguish repeated labels. Apply rechecks the list before changing the filter.

- Added general settings directly in Game menu. The game's own screen only opens on request. Sensitivity and vertical FOV stay read-only until the game supplies verified slider metadata.

- Added **Game Settings** next to Hotkeys. Gameplay, Graphics and Sound use the current game profile. Opening the page does not apply a preset.
- Click percentages to type or drag a slider. Apply or Enter saves, Esc cancels. Both footer buttons stay visible above hover help.
- Added a view of supported controls in the active game menu. Only **Use original menu** opens it. Special actions remain in the original UI.
- Updated the Combat Feed profile while preserving its limits.

## Redux Control Center 0.6.12

- Renamed Redux Configurator to **Redux Control Center** in the F11 panel, hotkey list and plugin messages. The GobbyLab label stays visible.
- The download is now `Redux-Control-Center-v0.6.12.zip`. Keep your existing settings and replace the single `Redux.ModConfigurator.dll` in its existing folder. The plugin ID, F11 default and configuration file are unchanged.

**Only the GobbyLab Plugin Updater updates itself automatically.** Starting with 1.2.0, it checks for a newer stable build at startup, verifies the signed ZIP and restarts before showing the window. It checks plugin versions but **never installs a plugin update until you click Update on that plugin’s row**.

**Using Updater 1.1.0 or earlier?** [Upgrade the updater manually once](https://github.com/AFisoW/GobbyLab-Plugin-Updater/releases/latest) before updating Redux Control Center. Older builds expect the former ZIP name.

## Personal Modpack QoL 0.1.22

Retains the adapted sfg1145 Rockfix 0.1.12 integration and cluster catalogue. Adds a guarded fallback for renamed map-prop callbacks, checks for invalid terrain data and a narrow Iwo Jima cliff_rock_1b rule. Cassino confirmed an actual callback and local incremental indexing. **A targeted vehicle test on the new Iwo Jima rocks is still pending.**

The existing AI vehicle MG filter remains limited to vehicle-mounted TurretMG against VehicleTank. No new targeting or AT weapon logic. Live config reload retries failed reads. Restart for RockTraversalEnabled and RockTraversalFastStart. Avoid duplicate standalone filters or Rockfix. The tested DLL retains its local test 2 log label.

[Tagged source](https://github.com/AFisoW/Easy-Red-2-Redux/tree/qol-v0.1.22)

## Redux Control Center 0.6.11

F11 shows the QoL plugin version and marks both vehicle MG controls as LIVE for the supported build. Corrects display of the known older QoL version. The two rock traversal startup options still require a restart. No config reset needed.

[Tagged source](https://github.com/AFisoW/Easy-Red-2-Redux/tree/configurator-v0.6.11)

## Redux Control Center 0.6.10
- Filter keyboard polling and keyboard-based game actions while the panel is open.
- Preserve shortcut capture and modifier detection. Suppress the closing key for the rest of the frame.
- Report hook registration and release without logging typed text in the guard.

## Redux Minimap 0.6.10
- Remove the temporary Cassino material and shader diagnostic poll. Keep automatic terrain selection, Cassino tint and all existing settings unchanged.

## Redux Minimap 0.6.9
- Follow Battle Hardened 1.3.16 flank waypoints with a marker at the turn and an arrow at the destination.
- Highlight the local squad and allow its active flank route during radio loss.
- Add four independent live controls and fall back to direct arrows for older snapshots.

## Map Data Pack 2026.12.27
- Separate optional baseline covering 19 maps. No Workshop entries.
