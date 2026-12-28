using System;
using UnityEngine;

namespace ER2RockTraversal;

internal static class ObstacleBounds
{
	internal static bool TryGet(Collider c, out Bounds world)
	{
		world = default(Bounds);
		if (!TryLocal(c, out var local))
		{
			return false;
		}
		world = World(c.transform, local);
		return Valid(world);
	}

	internal static bool TryLocal(Collider c, out Bounds local)
	{
		local = default(Bounds);
		MeshCollider meshCollider = c.TryCast<MeshCollider>();
		if ((object)meshCollider != null && meshCollider.sharedMesh != null)
		{
			local = meshCollider.sharedMesh.bounds;
		}
		else
		{
			BoxCollider boxCollider = c.TryCast<BoxCollider>();
			if ((object)boxCollider != null)
			{
				local = new Bounds(boxCollider.center, boxCollider.size);
			}
			else
			{
				SphereCollider sphereCollider = c.TryCast<SphereCollider>();
				if ((object)sphereCollider != null)
				{
					local = new Bounds(sphereCollider.center, Vector3.one * (sphereCollider.radius * 2f));
				}
				else
				{
					CapsuleCollider capsuleCollider = c.TryCast<CapsuleCollider>();
					if ((object)capsuleCollider == null)
					{
						return false;
					}
					Vector3 size = Vector3.one * (capsuleCollider.radius * 2f);
					size[capsuleCollider.direction] = Math.Max(capsuleCollider.height, capsuleCollider.radius * 2f);
					local = new Bounds(capsuleCollider.center, size);
				}
			}
		}
		return true;
	}

	internal static Bounds World(Transform t, Bounds local)
	{
		Vector3 extents = local.extents;
		Vector3 vector = t.TransformVector(new Vector3(extents.x, 0f, 0f));
		Vector3 vector2 = t.TransformVector(new Vector3(0f, extents.y, 0f));
		Vector3 vector3 = t.TransformVector(new Vector3(0f, 0f, extents.z));
		Vector3 size = new Vector3(Math.Abs(vector.x) + Math.Abs(vector2.x) + Math.Abs(vector3.x), Math.Abs(vector.y) + Math.Abs(vector2.y) + Math.Abs(vector3.y), Math.Abs(vector.z) + Math.Abs(vector2.z) + Math.Abs(vector3.z)) * 2f;
		return new Bounds(t.TransformPoint(local.center), size);
	}

	private static bool Valid(Bounds b)
	{
		if (float.IsFinite(b.center.x) && float.IsFinite(b.center.y) && float.IsFinite(b.center.z) && float.IsFinite(b.size.sqrMagnitude))
		{
			return b.size.sqrMagnitude > 0f;
		}
		return false;
	}
}
