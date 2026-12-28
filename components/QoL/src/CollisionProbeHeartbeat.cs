using System;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// R4.2 read-only heartbeat. No callback subscription or physics state writes.
/// Uses the existing Harmony pulse and Unity Update with a single time gate.
/// </summary>
internal static class CollisionProbeHeartbeat
{
    private static float _nextProbeTime;
    private static float _nextWarningTime;
    private static bool _firstPulseLogged;

    internal static void TryPulse()
    {
        if (!Plugin.CollisionDiagnosticsEnabled.Value ||
            !Plugin.IndependentRockDiagnosticEnabled.Value)
            return;

        // Fail closed on a stale R3 config: no audit while master is enabled.
        if (Plugin.CollisionEnabled.Value)
        {
            if (Time.unscaledTime >= _nextWarningTime)
            {
                _nextWarningTime = Time.unscaledTime + 15f;
                Plugin.Logger.LogWarning("R4.2 audit REFUSED: [02] Enabled must be false. Physics changes=0.");
            }
            return;
        }

        try
        {
            float now = Time.unscaledTime;
            if (!_firstPulseLogged)
            {
                _firstPulseLogged = true;
                Plugin.Logger.LogInfo("R4.2 independent audit heartbeat ACTIVE (READ-ONLY). No IgnoreCollision, meshes, or ContactModifyEvent.");
            }
            if (now < _nextProbeTime) return;
            _nextProbeTime = now + Math.Clamp(Plugin.CollisionDiagnosticsInterval.Value, 3f, 30f);
            VehicleCollisionRunner.ProbeNearbyObstacleColliders();
        }
        catch (Exception ex)
        {
            float now = Time.unscaledTime;
            if (now >= _nextWarningTime)
            {
                _nextWarningTime = now + 15f;
                Plugin.Logger.LogWarning("R4.2 diagnostic failed safely: " + ex.Message + "; physics changes=0");
            }
        }
    }
}
