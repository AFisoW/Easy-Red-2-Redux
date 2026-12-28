using System;
using System.Collections.Generic;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// Independently authored read-only observation of small obstacle candidates.
/// Uses only public Unity physics queries and the locally audited Sherman body.
/// No reference-DLL geometry data, no shape creation, no collision writes.
/// Distances and ray samples are diagnostic, NOT proof of safe bypass.
/// </summary>
internal static class IndependentRockAudit
{
    private const int MaxRecordedObstacles = 3;
    private const int MaxScans = 128;
    private const float RayLengthMeters = 120f;
    private const float SampleClearanceMeters = 4f;
    private const float DesiredPassableRiseMeters = 0.15f; // Diagnostic target, not a physics decision.

    private sealed class Candidate
    {
        internal Collider Collider = null!;
        internal float DistanceSq;
    }

    internal static void Inspect(Vehicle vehicle)
    {
        if (vehicle == null || Plugin.CollisionEnabled.Value ||
            !Plugin.CollisionDiagnosticsEnabled.Value ||
            !Plugin.IndependentRockDiagnosticEnabled.Value)
            return;

        if (!R3VehicleColliderSelector.TrySelect(vehicle, out var bodyColliders, out string reason))
        {
            Plugin.Logger.LogInfo("R4.2 ROCK AUDIT REFUSED: " + Short(reason) + "; physics changes=0");
            return;
        }

        var vehiclePos = vehicle.transform.position;
        float radius = Math.Clamp(Plugin.CollisionRadius.Value, 2f, 15f);
        var overlaps = Physics.OverlapSphere(vehiclePos, radius);
        var candidates = new List<Candidate>();
        int scanned = 0, rejectedDynamic = 0, rejectedTrigger = 0, rejectedName = 0;

        foreach (var obstacle in overlaps)
        {
            if (++scanned > MaxScans) break;
            if (obstacle == null || obstacle.transform.IsChildOf(vehicle.transform)) continue;
            if (!obstacle.enabled || !obstacle.gameObject.activeInHierarchy || obstacle.isTrigger)
            {
                rejectedTrigger++;
                continue;
            }
            if (obstacle.attachedRigidbody != null)
            {
                rejectedDynamic++;
                continue;
            }
            if (!HasRockLikeName(obstacle.transform))
            {
                rejectedName++;
                continue;
            }
            var b = obstacle.bounds;
            Vector3 nearest = b.ClosestPoint(vehiclePos);
            float dx = nearest.x - vehiclePos.x;
            float dz = nearest.z - vehiclePos.z;
            candidates.Add(new Candidate { Collider = obstacle, DistanceSq = dx * dx + dz * dz });
        }

        candidates.Sort((a,b) => a.DistanceSq.CompareTo(b.DistanceSq));
        Plugin.Logger.LogInfo("R4.2 ROCK AUDIT (READ-ONLY): vehicle='" + Short(vehicle.gameObject.name) +
            "'; bodyCount=" + bodyColliders.Count + "; overlaps=" + overlaps.Length +
            "; scanLimit=" + MaxScans + "; inspected=" + Math.Min(scanned, MaxScans) +
            "; rockLikeStatic=" + candidates.Count +
            "; rejectedTriggersOrInactive=" + rejectedTrigger +
            "; rejectedDynamic=" + rejectedDynamic + "; rejectedNames=" + rejectedName +
            "; candidateReports=" + Math.Min(candidates.Count, MaxRecordedObstacles) +
            "; physicsChanges=0; allPairDecisions=NONE");

        for (int i = 0; i < Math.Min(candidates.Count, MaxRecordedObstacles); ++i)
        {
            try { LogCandidate(i + 1, vehicle, candidates[i].Collider, bodyColliders); }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning("R4.2 candidate " + (i + 1) +
                    " audit failed safely: " + Short(ex.Message) + "; physicsChanges=0");
            }
        }
    }

    private static bool HasRockLikeName(Transform node)
    {
        Transform? current = node;
        for (int depth = 0; current != null && depth < 4; depth++)
        {
            string s = current.gameObject.name.ToLowerInvariant();
            if (s.Contains("rock") || s.Contains("boulder") ||
                s.Contains("stone") || s.Contains("stump")) return true;
            current = current.parent;
        }
        return false;
    }

    private static void LogCandidate(int ordinal, Vehicle vehicle, Collider rock, List<Collider> bodies)
    {
        Bounds b = rock.bounds;
        Vector3 vehiclePos = vehicle.transform.position;
        int bodyAabbOverlaps = 0;
        float closestBodyMetres = float.PositiveInfinity;
        foreach (var body in bodies)
        {
            if (body == null) continue;
            Bounds bb = body.bounds;
            if (bb.Intersects(b)) bodyAabbOverlaps++;
            Vector3 pa = bb.ClosestPoint(b.center);
            Vector3 pb = b.ClosestPoint(pa);
            float d = Vector3.Distance(pa, pb);
            if (d < closestBodyMetres) closestBodyMetres = d;
        }

        // Three sample points: nearest AABB point, centre, and near the tank's
        // projected forward direction. These are only hints, never eligible pairs.
        Vector3 near = b.ClosestPoint(vehiclePos);
        Vector3 ahead = vehiclePos + vehicle.transform.forward * 2.5f;
        ahead = b.ClosestPoint(ahead);
        var samplePoints = new Vector3[] { near, b.center, ahead };
        var samples = new List<string>(3);
        int verifiedTerrain = 0, provisionalGround = 0, noGround = 0;
        for (int j = 0; j < samplePoints.Length; j++)
        {
            Vector3 point = samplePoints[j];
            Vector3 origin = new Vector3(point.x, b.max.y + SampleClearanceMeters, point.z);
            Ray ray = new Ray(origin, Vector3.down);
            RaycastHit rockHit;
            bool hasRock = rock.Raycast(ray, out rockHit, RayLengthMeters);
            float explicitY = float.NegativeInfinity, provisionalY = float.NegativeInfinity;
            foreach (var hit in Physics.RaycastAll(origin, Vector3.down, RayLengthMeters))
            {
                var c = hit.collider;
                if (c == null || c.GetInstanceID() == rock.GetInstanceID()) continue;
                string n = c.gameObject.name.Trim().ToLowerInvariant();
                if (n == "terrain" || n.StartsWith("terrain_") || n.StartsWith("terrain("))
                    explicitY = Math.Max(explicitY, hit.point.y);
                else if (n == "base" || n == "ground" || n == "landscape")
                    provisionalY = Math.Max(provisionalY, hit.point.y);
            }
            float ground = !float.IsNegativeInfinity(explicitY) ? explicitY : provisionalY;
            string groundType = !float.IsNegativeInfinity(explicitY) ? "terrain" :
                !float.IsNegativeInfinity(provisionalY) ? "provisional" : "none";
            if (groundType == "terrain") verifiedTerrain++;
            else if (groundType == "provisional") provisionalGround++;
            else noGround++;

            string rise = hasRock && !float.IsNegativeInfinity(ground)
                ? (rockHit.point.y - ground).ToString("F3") + "m"
                : "unknown";
            samples.Add(j + ":" + groundType + "/rockHit=" + hasRock + "/rise=" + rise);
        }

        Plugin.Logger.LogInfo("R4.2 ROCK CANDIDATE #" + ordinal + " (READ-ONLY): name='" +
            Short(rock.gameObject.name) + "'; colliderId=" + rock.GetInstanceID() +
            "; layer=" + rock.gameObject.layer +
            "; sizeXYZ=" + VectorString(b.size) +
            "; vehicleDistanceXZ=" + DistanceXZ(vehiclePos, b.ClosestPoint(vehiclePos)).ToString("F2") + "m" +
            "; bodyAabbOverlap=" + bodyAabbOverlaps + "/" + bodies.Count +
            "; nearestBodyAabbGap=" + closestBodyMetres.ToString("F2") + "m" +
            "; desiredRise=" + DesiredPassableRiseMeters.ToString("F2") + "m (diagnostic only)" +
            "; terrainSamples=" + verifiedTerrain + "; provisional=" + provisionalGround +
            "; missingGround=" + noGround + "; samples=" + string.Join("|", samples) +
            "; NOTICE=AABB_IS_NOT_COLLISION_CONTACT; pairDecision=NONE; physicsChanges=0");
    }

    private static float DistanceXZ(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x, dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    private static string VectorString(Vector3 v) =>
        v.x.ToString("F2") + "x" + v.y.ToString("F2") + "x" + v.z.ToString("F2");
    private static string Short(string s) =>
        string.IsNullOrEmpty(s) ? "<empty>" : s.Length <= 95 ? s : s.Substring(0, 95);
}
