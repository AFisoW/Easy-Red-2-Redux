using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// R3 EXACT M4A2 1943 Sherman body selection, derived from the user's 84-entry
/// R2 runtime inventory. Fail-closed on extra/changed body, inactive objects,
/// crew, wheels, triggers, changed layer, changed rigidbody, or wrong type.
/// This function is READ-ONLY and is shared by the R3 dry-run and opt-in trial.
/// </summary>
internal static class R3VehicleColliderSelector
{
    internal const int RequiredCount = 5;
    private static readonly Dictionary<string, string> Expected = new(StringComparer.Ordinal)
    {
        ["TurretData/TurretY"] = "MeshCollider",
        ["TurretData/TurretY/TurretX"] = "CapsuleCollider",
        ["TurretData/TurretY/armour turret"] = "MeshCollider",
        ["hull m4a1.014"] = "MeshCollider",
        ["frontalArmor"] = "MeshCollider"
    };

    internal static bool TrySelect(Vehicle vehicle, out List<Collider> chosen, out string reason)
    {
        chosen = new List<Collider>(RequiredCount);
        reason = "not evaluated";
        try
        {
            if (vehicle == null || vehicle.gameObject.name != "M4A2 1943 Sherman")
            {
                reason = "not the exact audited M4A2 1943 Sherman";
                return false;
            }
            var root = vehicle.transform;
            var rootRb = vehicle.GetComponent<Rigidbody>();
            if (rootRb == null) { reason = "root Rigidbody missing"; return false; }
            int rootId = rootRb.GetInstanceID();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int unexpectedSolidRoot = 0;
            int allEntries = 0;
            int excludedInactive = 0;
            int excludedCrew = 0;
            foreach (var c in vehicle.GetComponentsInChildren<Collider>(true))
            {
                if (c == null) continue;
                allEntries++;
                if (!c.enabled || !c.gameObject.activeInHierarchy)
                {
                    excludedInactive++;
                    continue;
                }
                if (c.isTrigger) continue;
                try { if (c.TryCast<WheelCollider>() != null) continue; }
                catch { reason = "WheelCollider classification failed"; return false; }
                var rb = c.attachedRigidbody;
                if (rb == null) { excludedCrew++; continue; }
                if (rb.GetInstanceID() != rootId)
                {
                    reason = "active solid collider owned by a different Rigidbody";
                    return false;
                }
                string rel = RelativePath(root, c.transform);
                if (!Expected.TryGetValue(rel, out string expectedKind))
                {
                    unexpectedSolidRoot++;
                    continue;
                }
                if (c.gameObject.layer != 12)
                {
                    reason = "unexpected layer on " + rel;
                    return false;
                }
                bool rightShape;
                if (expectedKind == "CapsuleCollider")
                {
                    try { rightShape = c.TryCast<CapsuleCollider>() != null; }
                    catch { rightShape = false; }
                }
                else
                {
                    try
                    {
                        var mesh = c.TryCast<MeshCollider>();
                        rightShape = mesh != null && mesh.convex;
                    }
                    catch { rightShape = false; }
                }
                if (!rightShape || !seen.Add(rel))
                {
                    reason = "wrong/duplicate shape for " + rel;
                    return false;
                }
                chosen.Add(c);
            }
            if (unexpectedSolidRoot != 0 || chosen.Count != RequiredCount || seen.Count != Expected.Count)
            {
                reason = "expected five exact active body colliders; found=" + chosen.Count +
                         "; unexpectedSolidRoot=" + unexpectedSolidRoot;
                chosen.Clear();
                return false;
            }
            reason = "M4A2 exact signature verified; rootRb=" + rootId +
                     "; hierarchy=" + allEntries + "; inactiveExcluded=" + excludedInactive +
                     "; unownedExcluded=" + excludedCrew +
                     "; bodyPaths=TurretY,TurretX,armour turret,hull m4a1.014,frontalArmor";
            return true;
        }
        catch (Exception ex)
        {
            chosen.Clear();
            reason = "selection exception: " + ex.GetType().Name + " " + ex.Message;
            return false;
        }
    }

    private static string RelativePath(Transform root, Transform node)
    {
        var names = new List<string>(8);
        Transform? cursor = node;
        int guard = 0;
        while (cursor != null && cursor.GetInstanceID() != root.GetInstanceID() && guard++ < 16)
        {
            names.Add(cursor.gameObject.name);
            cursor = cursor.parent;
        }
        if (cursor == null || guard >= 16) return "<invalid>";
        names.Reverse();
        return string.Join("/", names);
    }
}
