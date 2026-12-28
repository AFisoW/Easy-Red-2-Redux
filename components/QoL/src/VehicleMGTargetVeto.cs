using System;
using HarmonyLib;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

// Vehicle MG target filter: filter a concrete armored-tank candidate during turret AI
// sight evaluation. Never changes the shooter, global soldier AI or triggers.
// Fail open on any uncertainty. Does NOT claim to prioritize infantry yet.
[HarmonyPatch(typeof(TurretAI), nameof(TurretAI.CanSee))]
internal static class VehicleMGTargetVeto
{
    private static float _nextVetoLog;
    private static float _nextErrorLog;

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void AfterCanSee(TurretAI __instance, Spottable seeTarget, ref bool __result)
    {
        if (!Plugin.VehicleMGEnabled.Value || !__result || __instance == null || seeTarget == null)
            return;

        try
        {
            Turret turret = __instance.turret;
            if (turret == null || turret.rootVehicle == null || turret.TryCast<TurretMG>() == null)
                return;

            Soldier gunner = turret.GetSittedUnit();
            if (gunner == null || !gunner.IsAI() || PlayerController.CharacterIsPlayer(gunner))
                return;

            // Only VehicleTank. Wheels, trucks, half-tracks and infantry stay eligible.
            if (seeTarget.TryCast<VehicleTank>() == null)
                return;

            // Early candidate veto, NOT a gun-trigger override.
            __result = false;
            if (Plugin.VehicleMGDebug.Value && Time.time >= _nextVetoLog)
            {
                _nextVetoLog = Time.time + 4f;
                Plugin.Logger.LogInfo("[VehicleMG] CanSee veto: AI gunner, vehicle TurretMG, armored VehicleTank. Tank candidate excluded.");
            }
        }
        catch (Exception ex)
        {
            if (Time.time >= _nextErrorLog)
            {
                _nextErrorLog = Time.time + 8f;
                Plugin.Logger.LogWarning("[VehicleMG] CanSee filter failed open: " + ex.Message);
            }
        }
    }
}

// Same battle, same test: observe the selector's actual output; no mutation.
[HarmonyPatch(typeof(TurretAI), nameof(TurretAI.FindBestTarget))]
internal static class VehicleMGSelectionDiagnostic
{
    private static float _nextMGLog;
    private static float _nextOtherLog;
    private static float _nextErrorLog;

    [HarmonyPostfix]
    private static void AfterFindBestTarget(TurretAI __instance)
    {
        if (!Plugin.VehicleMGEnabled.Value || !Plugin.VehicleMGDebug.Value || __instance == null)
            return;
        try
        {
            Turret turret = __instance.turret;
            if (turret == null || turret.rootVehicle == null) return;
            Soldier gunner = turret.GetSittedUnit();
            if (gunner == null || !gunner.IsAI() || PlayerController.CharacterIsPlayer(gunner)) return;

            bool isMG = turret.TryCast<TurretMG>() != null;
            if (isMG)
            {
                if (Time.time < _nextMGLog) return;
                _nextMGLog = Time.time + 8f;
            }
            else
            {
                if (Time.time < _nextOtherLog) return;
                _nextOtherLog = Time.time + 15f;
            }

            Spottable target = __instance.CurrentVisibleTarget;
            string targetClass = "none";
            if (target != null)
            {
                if (target.TryCast<VehicleTank>() != null) targetClass = "tank";
                else if (target.IsWheeledVehicleOrTank()) targetClass = "other vehicle";
                else if (target.IsAirVehicle()) targetClass = "air";
                else targetClass = "infantry/other";
            }
            Plugin.Logger.LogInfo("[VehicleMG] selector: vehicleTurretMG=" + isMG +
                                  "; targetsEnum=" + __instance.targets + "; selected=" + targetClass);
        }
        catch (Exception ex)
        {
            if (Time.time >= _nextErrorLog)
            {
                _nextErrorLog = Time.time + 10f;
                Plugin.Logger.LogWarning("[VehicleMG] selection diagnostic failed open: " + ex.Message);
            }
        }
    }
}