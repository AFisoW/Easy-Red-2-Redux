using System;
using HarmonyLib;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// Experimental, fail-open selection-result filter. RO also patches
/// Soldier.GetBestVisibleEnemy(out float); this late postfix intentionally
/// observes RO's eventual result, with no RO assembly dependency.
///
/// IMPORTANT: Nulling the *best* result does not guarantee that the native AI
/// will immediately choose a second-best infantry target. This needs playtests.
/// Never manipulates current target fields, movement intent or gun triggers.
/// </summary>
[HarmonyPatch(typeof(Soldier), nameof(Soldier.GetBestVisibleEnemy))]
internal static class TargetSelectionFilter
{
    private static float _nextLogTime;

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void AfterBestVisibleEnemy(Soldier __instance, ref Spottable __result)
    {
        // Reuse this *verified working* Harmony callback only as a clock for
        // read-only collision diagnostics. Does not touch __result or AI state.
        // Called even when the infantry filter itself is disabled.
        CollisionProbeHeartbeat.TryPulse();
        if (!Plugin.InfantryEnabled.Value || !Plugin.TargetSelectionEnabled.Value ||
            __instance == null || __result == null)
            return;

        try
        {
            if (!__instance.IsAI() || PlayerController.CharacterIsPlayer(__instance))
                return;
            if (__instance.IsATUnit() || __instance.IsOnVehicle())
                return;

            var target = __result;
            if (target.IsAirVehicle()) return;

            bool tank = target.TryCast<VehicleTank>() != null;
            bool wheeled = Plugin.AlsoSuppressWheeled.Value && target.IsWheeledVehicleOrTank();
            if (!tank && !wheeled) return;

            // At the SELECTION boundary, not at the firing boundary.
            // Prefer a null result over retaining an unsuitable combat target.
            // Do not mutate SoldierAI.visibleTarget/CurrentVisibleTarget here:
            // RO and the base game own those state transitions.
            __result = null!;

            if (Plugin.LogSelectionRejections.Value && Time.time >= _nextLogTime)
            {
                _nextLogTime = Time.time + 5f;
                Plugin.Logger.LogInfo("Target selection vetoed: " +
                                      (tank ? "tank" : "wheeled vehicle") +
                                      "; result=null (experimental)");
            }
        }
        catch (Exception ex)
        {
            if (Time.time >= _nextLogTime)
            {
                _nextLogTime = Time.time + 10f;
                Plugin.Logger.LogWarning("Target selection filter failed open: " + ex.Message);
            }
        }
    }
}
