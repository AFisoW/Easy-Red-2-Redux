using UnityEngine;

namespace ER2RockTraversal;

internal static class ClusterGeometry
{
	internal static Bounds[]? Parts(MeshCollider collider)
	{
		Mesh sharedMesh = collider.sharedMesh;
		if (collider.convex || sharedMesh == null || sharedMesh.name != "rock_cluster_LOD2")
		{
			return null;
		}
		Bounds bounds = sharedMesh.bounds;
		if (sharedMesh.vertexCount == 188 && (bounds.center - new Vector3(0.041656733f, 0.26084542f, 0.9343482f)).sqrMagnitude < 1E-06f && (bounds.extents - new Vector3(7.0741196f, 5.5308456f, 1.7028459f)).sqrMagnitude < 1E-06f)
		{
			return new Bounds[4]
			{
				World(collider.transform, new Bounds(new Vector3(1.6590371f, -2.082433f, 1.1527629f), new Vector3(5.978446f, 6.375134f, 2.9688625f))),
				World(collider.transform, new Bounds(new Vector3(-3.388364f, 3.2405405f, 0.57652926f), new Vector3(5.681674f, 3.8806934f, 2.690054f))),
				World(collider.transform, new Bounds(new Vector3(4.546574f, 3.7592056f, 0.35084507f), new Vector3(5.1384044f, 4.0649705f, 1.850383f))),
				World(collider.transform, new Bounds(new Vector3(-5.1067386f, -2.009978f, 0.95227903f), new Vector3(3.8514493f, 4.8778243f, 2.672018f)))
			};
		}
		if (sharedMesh.vertexCount == 330 && (bounds.center - new Vector3(1.3531985f, 2.316415f, 1.0741658f)).sqrMagnitude < 1E-06f && (bounds.extents - new Vector3(11.890177f, 8.919516f, 1.8570251f)).sqrMagnitude < 1E-06f)
		{
			return new Bounds[7]
			{
				World(collider.transform, new Bounds(new Vector3(-0.5154543f, 2.466169f, 1.1527627f), new Vector3(6.357939f, 5.7986455f, 2.968862f))),
				World(collider.transform, new Bounds(new Vector3(2.371937f, -3.6468906f, 1.152763f), new Vector3(6.3280716f, 5.9124193f, 2.9688623f))),
				World(collider.transform, new Bounds(new Vector3(6.6877303f, 3.6436887f, 0.5765295f), new Vector3(2.7076402f, 5.588934f, 2.6900542f))),
				World(collider.transform, new Bounds(new Vector3(-2.2689188f, 9.673413f, 0.57652944f), new Vector3(5.585708f, 3.1250343f, 2.690054f))),
				World(collider.transform, new Bounds(new Vector3(-7.8036795f, 3.306438f, 0.35084492f), new Vector3(4.0649695f, 5.138404f, 1.8503834f))),
				World(collider.transform, new Bounds(new Vector3(11.346565f, -1.3793368f, 0.952279f), new Vector3(3.7936182f, 4.7180986f, 2.6720178f))),
				World(collider.transform, new Bounds(new Vector3(-7.105412f, -3.8001816f, 1.0741658f), new Vector3(6.863131f, 5.284498f, 3.71405f)))
			};
		}
		return null;
	}

	private static Bounds World(Transform t, Bounds b)
	{
		Bounds result = new Bounds(t.TransformPoint(b.min), Vector3.zero);
		for (int i = 0; i < 8; i++)
		{
			result.Encapsulate(t.TransformPoint(new Vector3(((i & 1) == 0) ? b.min.x : b.max.x, ((i & 2) == 0) ? b.min.y : b.max.y, ((i & 4) == 0) ? b.min.z : b.max.z)));
		}
		return result;
	}
}
