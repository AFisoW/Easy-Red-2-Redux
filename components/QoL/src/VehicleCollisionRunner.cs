using System;
using System.Collections.Generic;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// R4.2: isolated READ-ONLY collision diagnostics, no contact trial in this branch.
/// No Physics.IgnoreCollision or global collider mutation.
/// </summary>
public sealed class VehicleCollisionRunner : MonoBehaviour
{
    public VehicleCollisionRunner(IntPtr ptr) : base(ptr) { }

    private bool _firstUpdateLogged;
    private bool _blockedAssistLogged;

    public void Awake() => Plugin.Logger.LogInfo("COLLISION RUNNER Awake reached (R4.2 READ-ONLY)");
    public void OnEnable() => Plugin.Logger.LogInfo("COLLISION RUNNER OnEnable reached (R4.2 READ-ONLY)");
    public void Start() => Plugin.Logger.LogInfo("COLLISION RUNNER Start reached (R4.2 READ-ONLY)");

    public void OnGUI() => Redeploy.Draw();

    public void Update()
    {
        LiveConfig.Poll(Time.unscaledTime);
        PlayerNames.Tick(Time.unscaledTime);
        Redeploy.Tick(Time.unscaledTime);
        if (!_firstUpdateLogged)
        {
            _firstUpdateLogged = true;
            Plugin.Logger.LogInfo("COLLISION RUNNER first Update reached (R4.2 READ-ONLY)");
        }
        if (Plugin.CollisionEnabled.Value)
        {
            if (!_blockedAssistLogged)
            {
                _blockedAssistLogged = true;
                Plugin.Logger.LogWarning("R4.2 branch has NO collision modification capability. Set [02] Enabled=false; physics changes=0.");
            }
            return;
        }
        CollisionProbeHeartbeat.TryPulse();
    }

    internal static void ProbeNearbyObstacleColliders()
    {
        // Only invoked after both independent read-only opts and master-off check.
        var vehicle = FindLocallyControlledVehicle();
        if (vehicle == null)
        {
            Plugin.Logger.LogInfo("R4.2 ROCK AUDIT: locally controlled vehicle not found; physics changes=0");
            return;
        }
        if (Plugin.VehicleColliderInventoryEnabled.Value)
            VehicleColliderInventory.TryLog(vehicle);
        IndependentRockAudit.Inspect(vehicle);
    }

    private static Soldier? _cachedPlayerSoldier;

    internal static Vehicle? FindLocallyControlledVehicle()
    {
        // A full FindObjectsOfType<Soldier>() is expensive in large battles.
        // Revalidate the cached local-player soldier on each 8s pulse instead.
        // If dead/despawned/no longer controlled, fall back to the old path.
        if (_cachedPlayerSoldier != null)
        {
            try
            {
                if (PlayerController.CharacterIsPlayer(_cachedPlayerSoldier))
                    return _cachedPlayerSoldier.GetCurrentVehicle();
            }
            catch { /* invalid native wrapper after scene/respawn */ }
            _cachedPlayerSoldier = null;
        }

        // Known-working fallback from v0.1.4; co-op authority unverified.
        foreach (var soldier in UnityEngine.Object.FindObjectsOfType<Soldier>())
        {
            if (soldier == null) continue;
            try
            {
                if (!PlayerController.CharacterIsPlayer(soldier)) continue;
                _cachedPlayerSoldier = soldier;
                return soldier.GetCurrentVehicle();
            }
            catch { /* stale native wrapper, skip */ }
        }
        return null;
    }
}
