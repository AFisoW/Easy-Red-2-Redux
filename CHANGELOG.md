# Component updates

## QoL 0.1.22

Retains the adapted sfg1145 Rockfix 0.1.12 integration and cluster catalogue. Adds a guarded fallback for renamed map-prop callbacks, checks for invalid terrain data and a narrow Iwo Jima cliff_rock_1b rule. Cassino confirmed an actual callback and local incremental indexing. **A targeted vehicle test on the new Iwo Jima rocks is still pending.**

The existing AI vehicle MG filter remains limited to vehicle-mounted TurretMG against VehicleTank. No new targeting or AT weapon logic. Live config reload retries failed reads. Restart for RockTraversalEnabled and RockTraversalFastStart. Avoid duplicate standalone filters or Rockfix. The tested DLL retains its local test 2 log label.

Close Easy Red 2. Install BepInEx IL2CPP and run once. Back up existing files outside plugins. Copy the contents of BepInEx/plugins into your plugin folder, replacing any existing copy in its current directory. Keep only one copy. Preserve your config.

[Tagged source](https://github.com/AFisoW/Easy-Red-2-Redux/tree/qol-v0.1.22)

## Control Center 0.6.11

F11 shows the QoL plugin version and marks both vehicle MG controls as LIVE for the supported build. Corrects display of the known older QoL version. The two rock traversal startup options still require a restart. No config reset needed.

Close Easy Red 2. Install BepInEx IL2CPP and run once. Back up existing files outside plugins. Copy the contents of BepInEx/plugins into your plugin folder, replacing any existing copy in its current directory. Keep only one copy. Preserve your config.

[Tagged source](https://github.com/AFisoW/Easy-Red-2-Redux/tree/configurator-v0.6.11)

# Component history

## Control Center 0.6.10
- Filter keyboard polling and keyboard-based game actions while the panel is open.
- Preserve shortcut capture and modifier detection. Suppress the closing key for the rest of the frame.
- Report hook registration and release without logging typed text in the guard.

## Minimap 0.6.10
- Remove the temporary Cassino material and shader diagnostic poll. Keep automatic terrain selection, Cassino tint and all existing settings unchanged.

## Minimap 0.6.9
- Follow Battle Hardened 1.3.16 flank waypoints with a marker at the turn and an arrow at the destination.
- Highlight the local squad and allow its active flank route during radio loss.
- Add four independent live controls and fall back to direct arrows for older snapshots.

## Map data 2026.12.27
- Separate optional baseline covering 19 maps. No Workshop entries.
