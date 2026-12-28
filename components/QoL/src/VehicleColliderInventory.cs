using System;
using System.Collections.Generic;
using System.Text;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

/// <summary>
/// R2: audit the hierarchy and ownership of ALL colliders underneath the
/// locally controlled vehicle. READ-ONLY, one snapshot per vehicle instance.
/// Names / parent paths provide clues, NOT a safety-approved body selection.
/// This component never calls IgnoreCollision, sets hasModifiableContacts,
/// changes a collider/Rigidbody, or subscribes to ContactModifyEvent.
/// </summary>
internal static class VehicleColliderInventory
{
    private static int _lastLoggedVehicleId;

    internal static void TryLog(Vehicle vehicle)
    {
        if (vehicle == null) return;
        int vehicleId = vehicle.GetInstanceID();
        if (_lastLoggedVehicleId == vehicleId) return;

        try
        {
            var root = vehicle.transform;
            var rootRb = vehicle.GetComponent<Rigidbody>();
            int rootRbId = rootRb != null ? rootRb.GetInstanceID() : 0;
            var all = vehicle.GetComponentsInChildren<Collider>(true);
            int enabledSolid = 0, activeWheels = 0, enabledTriggers = 0, disabled = 0;
            int rbRoot = 0, rbOther = 0, rbNone = 0;
            var types = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var owners = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var report = new StringBuilder(12000);

            for (int i = 0; i < all.Length; i++)
            {
                Collider c = all[i];
                if (c == null) continue;
                try
                {
                    string kind = ColliderKind(c);
                    bool enabled = c.enabled;
                    bool trigger = c.isTrigger;
                    bool wheel = kind == "WheelCollider";
                    if (!enabled) disabled++;
                    else if (trigger) enabledTriggers++;
                    else if (wheel) activeWheels++;
                    else enabledSolid++;
                    Increment(types, kind);

                    Rigidbody rb = c.attachedRigidbody;
                    string owner;
                    if (rb == null)
                    {
                        owner = "none";
                        rbNone++;
                    }
                    else
                    {
                        int id = rb.GetInstanceID();
                        if (rootRbId != 0 && id == rootRbId)
                        {
                            owner = "root#" + id;
                            rbRoot++;
                        }
                        else
                        {
                            owner = "other#" + id + ":" + Trim(rb.gameObject.name, 42);
                            rbOther++;
                        }
                    }
                    Increment(owners, owner);
                    Bounds b = c.bounds;
                    string dimensions = b.size.x.ToString("F2") + "x" +
                                        b.size.y.ToString("F2") + "x" +
                                        b.size.z.ToString("F2");
                    string meshExtra = "";
                    if (kind == "MeshCollider")
                    {
                        var mesh = c.TryCast<MeshCollider>();
                        if (mesh != null)
                            meshExtra = ";convex=" + mesh.convex +
                                        ";meshVerts=" + (mesh.sharedMesh != null ? mesh.sharedMesh.vertexCount.ToString() : "none");
                    }
                    report.Append("R2 COLLIDER [")
                        .Append(i.ToString("D2")).Append("] id=").Append(c.GetInstanceID())
                        .Append(";shape=").Append(kind)
                        .Append(";enabled=").Append(enabled)
                        .Append(";trigger=").Append(trigger)
                        .Append(";activeGO=").Append(c.gameObject.activeInHierarchy)
                        .Append(";ownerRB=").Append(owner)
                        .Append(";layer=").Append(c.gameObject.layer)
                        .Append(";boundsXYZ=").Append(dimensions)
                        .Append(";path=").Append(GetRelativePath(root, c.transform))
                        .Append(meshExtra)
                        .AppendLine();
                }
                catch (Exception ex)
                {
                    report.Append("R2 COLLIDER [").Append(i.ToString("D2"))
                        .Append("] inspectFailed=").Append(Trim(ex.Message, 140)).AppendLine();
                }
            }

            Plugin.Logger.LogWarning("R2 COLLIDER INVENTORY START (READ-ONLY): vehicle='" +
                Trim(vehicle.gameObject.name, 75) + "'; vehicleId=" + vehicleId +
                "; hierarchyEntries=" + all.Length +
                "; r1CountEligible=" + enabledSolid +
                "; enabledWheels=" + activeWheels +
                "; enabledTriggers=" + enabledTriggers +
                "; disabled=" + disabled +
                "; rootRigidbody=" + (rootRbId == 0 ? "none" : rootRbId.ToString()) +
                "; rootOwned=" + rbRoot + "; otherRBOwned=" + rbOther +
                "; noRigidbody=" + rbNone +
                "; types=" + Counts(types) +
                "; owners=" + Counts(owners) +
                "; contactChanges=0; contactSubscription=DISABLED");

            // Consolidate into one log event: 55 lines are not emitted 55 times.
            Plugin.Logger.LogInfo(report.ToString().TrimEnd());
            Plugin.Logger.LogWarning("R2 COLLIDER INVENTORY END (READ-ONLY): r1Limit=32; " +
                "R1 >32 rejection explained by inactive crew; no physics changed during inventory");
            if (R3VehicleColliderSelector.TrySelect(vehicle, out var selected, out string reason))
                Plugin.Logger.LogWarning("R3 BODY SELECTOR DRY-RUN PASS (READ-ONLY): " + reason +
                    "; selected=" + selected.Count + "; contactsChanged=0; subscription=NONE");
            else
                Plugin.Logger.LogWarning("R3 BODY SELECTOR DRY-RUN REFUSED (READ-ONLY): " + reason +
                    "; contactsChanged=0; subscription=NONE");
            _lastLoggedVehicleId = vehicleId;
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning("R2 COLLIDER INVENTORY failed safely: " + Trim(ex.Message, 200) +
                "; contactChanges=0");
        }
    }

    private static string ColliderKind(Collider c)
    {
        // IL2CPP TryCast can throw for some wrapped types; each test is isolated
        // so one missing cast does not invalidate the full collider inventory.
        try { if (c.TryCast<WheelCollider>() != null) return "WheelCollider"; } catch { }
        try { if (c.TryCast<BoxCollider>() != null) return "BoxCollider"; } catch { }
        try { if (c.TryCast<CapsuleCollider>() != null) return "CapsuleCollider"; } catch { }
        try { if (c.TryCast<SphereCollider>() != null) return "SphereCollider"; } catch { }
        try { if (c.TryCast<MeshCollider>() != null) return "MeshCollider"; } catch { }
        // TerrainCollider intentionally not referenced by this local build.
        return c.GetType().Name;
    }

    private static string GetRelativePath(Transform root, Transform node)
    {
        var parts = new List<string>(12);
        Transform? current = node;
        for (int i = 0; current != null && i < 18; i++)
        {
            parts.Add(Trim(current.gameObject.name, 50));
            if (current.GetInstanceID() == root.GetInstanceID()) break;
            current = current.parent;
        }
        parts.Reverse();
        return string.Join("/", parts);
    }

    private static void Increment(SortedDictionary<string, int> d, string key)
    {
        d.TryGetValue(key, out int count);
        d[key] = count + 1;
    }

    private static string Counts(SortedDictionary<string, int> d)
    {
        var list = new List<string>();
        foreach (var pair in d) list.Add(pair.Key + ":" + pair.Value);
        return string.Join("|", list);
    }

    private static string Trim(string s, int max) =>
        string.IsNullOrEmpty(s) ? "<empty>" : s.Length <= max ? s : s.Substring(0, max);
}
