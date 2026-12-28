using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ER2RockTraversal;

internal static class ClusterRemainder
{
	private sealed record Entry(Vector3[] Vertices, int[] Triangles, byte[] Groups, int Count);

	private static readonly Dictionary<int, Entry> Data = Load();

	internal static void Prewarm()
	{
		_ = Data.Count;
	}

	private static Dictionary<int, Entry> Load()
	{
		using Stream input = typeof(ClusterRemainder).Assembly.GetManifestResourceStream("RockTraversal.ClusterCollision") ?? throw new InvalidOperationException("Rock collision catalogue missing");
		using BinaryReader binaryReader = new BinaryReader(input);
		if (binaryReader.ReadInt32() != 1380926283)
		{
			throw new InvalidDataException("Rock collision catalogue header");
		}
		Dictionary<int, Entry> dictionary = new Dictionary<int, Entry>();
		int num = binaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int nv = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			int groups = binaryReader.ReadInt32();
			Vector3[] array = new Vector3[nv];
			int[] array2 = new int[num2];
			for (int j = 0; j < nv; j++)
			{
				array[j] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			}
			for (int k = 0; k < num2; k++)
			{
				array2[k] = binaryReader.ReadInt32();
			}
			byte[] array3 = binaryReader.ReadBytes(num2 / 3);
			if (array3.Length != num2 / 3 || array3.Any((byte x) => x >= groups) || array2.Any((int x) => x < 0 || x >= nv))
			{
				throw new InvalidDataException("Rock collision catalogue indices");
			}
			dictionary.Add(nv, new Entry(array, array2, array3, groups));
		}
		return dictionary;
	}

	internal static Mesh? Create(MeshCollider source, HashSet<int> replaced)
	{
		if (!Data.TryGetValue(source.sharedMesh.vertexCount, out Entry value))
		{
			throw new InvalidOperationException("Unknown rock remainder mesh");
		}
		List<int> list = new List<int>();
		for (int i = 0; i < value.Groups.Length; i++)
		{
			if (!replaced.Contains(value.Groups[i]))
			{
				list.AddRange(new int[3]
				{
					value.Triangles[i * 3],
					value.Triangles[i * 3 + 1],
					value.Triangles[i * 3 + 2]
				});
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		Transform transform = source.transform;
		Vector3[] array = value.Vertices.Select((Vector3 p) => transform.TransformPoint(p)).ToArray();
		Vector3 lossyScale = transform.lossyScale;
		if (lossyScale.x * lossyScale.y * lossyScale.z < 0f)
		{
			for (int j = 0; j < list.Count; j += 3)
			{
				List<int> list2 = list;
				int index = j + 1;
				int index2 = j + 2;
				int value2 = list[j + 2];
				int value3 = list[j + 1];
				list2[index] = value2;
				list[index2] = value3;
			}
		}
		Mesh mesh = new Mesh();
		try
		{
			mesh.vertices = array;
			mesh.triangles = list.ToArray();
			mesh.RecalculateBounds();
			return mesh;
		}
		catch
		{
			UnityEngine.Object.Destroy(mesh);
			throw;
		}
	}
}
