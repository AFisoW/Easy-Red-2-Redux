using HarmonyLib;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// Independent, fail-open implementation: when the target classification cannot be
/// established, retain vanilla behavior. Never modifies the target marker/selection.
/// </summary>
[HarmonyPatch(typeof(Soldier), "SetGunTriggerPressed")]
internal static class InfantryFireControl
{
    private static float _nextLogTime;

    [HarmonyPrefix]
    private static void BeforeSoldierTrigger(Soldier __instance, ref bool __0)
    {
        if (!__0 || !Plugin.InfantryEnabled.Value || !Plugin.LegacyTriggerFallback.Value || __instance == null)
            return;

        try
        {
            var soldier = __instance;
            if (!soldier.IsAI() || PlayerController.CharacterIsPlayer(soldier)) return;
            if (soldier.IsATUnit()) return;

            // Vehicle-mounted weapons may use a different trigger path. Do NOT
            // accidentally disable a tank's primary weapon in this first version.
            if (soldier.IsOnVehicle()) return;

            var target = soldier.aiController?.visibleTarget;
            if (target == null) target = soldier.CurrentVisibleTarget;
            if (target == null || target.IsAirVehicle()) return;

            bool tank = target.TryCast<VehicleTank>() != null;
            bool wheeled = Plugin.AlsoSuppressWheeled.Value && target.IsWheeledVehicleOrTank();
            if (!tank && !wheeled) return;

            // Pass 'false' into the game's ORIGINAL trigger handler. We deliberately
            // do not skip it: a previously pressed trigger must be released correctly.
            __0 = false;

            if (Plugin.LogSuppressedShots.Value && Time.time >= _nextLogTime)
            {
                _nextLogTime = Time.time + 5f;
                Plugin.Logger.LogInfo("AI trigger suppressed against " + (tank ? "tank" : "wheeled vehicle"));
            }
        }
        catch (Exception ex)
        {
            // Fail open: never let a diagnostic failure break AI gameplay.
            if (Time.time >= _nextLogTime)
            {
                _nextLogTime = Time.time + 10f;
                Plugin.Logger.LogWarning("Infantry filter skipped because of an exception: " + ex.Message);
            }
        }
    }
}
