using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MapPropManager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ER2RockTraversal;

public sealed class Runner : MonoBehaviour
{
	private sealed class IndexShape
	{
		internal Collider Source;

		internal Transform Node;

		internal UnityEngine.Vector3 LocalCenter;

		internal UnityEngine.Vector3 Position;

		internal UnityEngine.Vector3 Scale;

		internal UnityEngine.Quaternion Rotation;

		internal float NextCheck;
	}

	private sealed class Rock
	{
		public IntPtr Id;

		public Collider Source;

		public GameObject Go;

		public readonly System.Collections.Generic.List<Mesh> Meshes = new System.Collections.Generic.List<Mesh>();

		public bool IgnoreOriginal;

		public bool Wood;

		public UnityEngine.Quaternion Rotation;

		public UnityEngine.Vector3 Position;

		public UnityEngine.Vector3 Size;

		public float LastNear;

		public readonly System.Collections.Generic.List<Collider> Proxies = new System.Collections.Generic.List<Collider>();

		public readonly HashSet<IntPtr> Lowered = new HashSet<IntPtr>();

		public readonly System.Collections.Generic.List<Bounds> Footprints = new System.Collections.Generic.List<Bounds>();

		public readonly HashSet<IntPtr> EscapeCars = new HashSet<IntPtr>();

		public readonly HashSet<IntPtr> BoundCars = new HashSet<IntPtr>();
	}

	private sealed class Car
	{
		public IntPtr Id;

		public VehicleWithWheels Owner;

		public readonly System.Collections.Generic.List<(Collider C, int Include, int Exclude, int Priority)> Parts = new System.Collections.Generic.List<(Collider, int, int, int)>();
	}

	private sealed class TreeRoot
	{
		internal Collider Source;

		internal DestructibleBuildingPhased Owner;

		internal int LastPhase;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public Runner _003C_003E4__this;

		public Rock row;

		public GameObject go;

		internal void _003CBuildSteps_003Eb__1()
		{
			if (go != null)
			{
				go.SetActive(value: false);
				UnityEngine.Object.Destroy(go);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_1
	{
		public RampGeometry.Surface surface;



		internal void _003CBuildSteps_003Eb__4(RampGeometry.Surface s)
		{
			surface = s;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_2
	{
		public (Collider C, int Include, int Exclude, int Priority) part;

		public _003C_003Ec__DisplayClass74_0 CS_0024_003C_003E8__locals1;

		internal void _003CBuildSteps_003Eb__6()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.RestorePair(CS_0024_003C_003E8__locals1.row, part.C);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_3
	{
		public Mesh mesh;

		internal void _003CBuildSteps_003Eb__7()
		{
			if (mesh != null)
			{
				UnityEngine.Object.Destroy(mesh);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CBuildSteps_003Ed__74 : System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		public Runner _003C_003E4__this;

		public Collider c;

		public bool wood;

		private _003C_003Ec__DisplayClass74_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass74_0 _003C_003E8__2;

		private Bounds _003CsourceBounds_003E5__2;

		private Bounds[] _003Cparts_003E5__3;

		private bool _003Ccluster_003E5__4;

		private System.Collections.Generic.List<(int Part, Bounds B, float Floor, UnityEngine.Vector3[] Vertices, int[] Triangles)> _003Cplans_003E5__5;

		private int _003Cpiece_003E5__6;

		private Bounds _003Cb_003E5__7;

		private float _003Cfloor_003E5__8;

		private float _003Crise_003E5__9;

		private float _003Crun_003E5__10;

		private float[] _003Cground_003E5__11;

		private bool _003Cmissing_003E5__12;

		private System.Collections.Generic.List<System.Numerics.Vector3> _003Csamples_003E5__13;

		private int _003CsampleCount_003E5__14;

		private float[] _003Cterrain_003E5__15;

		private int _003Ci_003E5__16;

		private int _003Cix_003E5__17;

		private System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap17;

		private System.Collections.Generic.List<(int Part, Bounds B, float Floor, UnityEngine.Vector3[] Vertices, int[] Triangles)>.Enumerator _003C_003E7__wrap18;

		private (int Part, Bounds B, float Floor, UnityEngine.Vector3[] Vertices, int[] Triangles) _003Cplan_003E5__20;

		private Mesh _003Cmesh_003E5__21;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CBuildSteps_003Ed__74(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -3:
			case 3:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
				break;
			case -5:
			case -4:
			case 5:
			case 6:
			case 7:
				try
				{
					if (num == -5 || (uint)(num - 5) <= 1u)
					{
						try
						{
						}
						finally
						{
							_003C_003Em__Finally3();
						}
					}
				}
				finally
				{
					_003C_003Em__Finally2();
				}
				break;
			}
			_003C_003E8__1 = null;
			_003C_003E8__2 = null;
			_003Cparts_003E5__3 = null;
			_003Cplans_003E5__5 = null;
			_003Cground_003E5__11 = null;
			_003Csamples_003E5__13 = null;
			_003Cterrain_003E5__15 = null;
			_003C_003E7__wrap17 = null;
			_003C_003E7__wrap18 = default(System.Collections.Generic.List<(int, Bounds, float, UnityEngine.Vector3[], int[])>.Enumerator);
			_003Cplan_003E5__20 = default((int, Bounds, float, UnityEngine.Vector3[], int[]));
			_003Cmesh_003E5__21 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				int current;
				System.Numerics.Vector3 vector;
				float y2;
				float num2;
				float num3;
				Ray ray;
				RaycastHit hitInfo;
				(float X, float Z) tuple;
				float item4;
				float item5;
				UnityEngine.Vector3 at;
				float y3;
				switch (num)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
				{
					_003C_003E1__state = -1;
					_003C_003E8__2 = new _003C_003Ec__DisplayClass74_0();
					_003C_003E8__2._003C_003E4__this = _003C_003E4__this;
					_003CsourceBounds_003E5__2 = c.bounds;
					MeshCollider meshCollider3 = c.TryCast<MeshCollider>();
					_003Cparts_003E5__3 = (((object)meshCollider3 != null) ? ClusterGeometry.Parts(meshCollider3) : null);
					_003Ccluster_003E5__4 = _003Cparts_003E5__3 != null;
					if (_003Cparts_003E5__3 == null)
					{
						_003Cparts_003E5__3 = new Bounds[1] { _003CsourceBounds_003E5__2 };
					}
					_003Cplans_003E5__5 = new System.Collections.Generic.List<(int, Bounds, float, UnityEngine.Vector3[], int[])>();
					_003Cpiece_003E5__6 = 0;
					goto IL_083f;
				}
				case 1:
					_003C_003E1__state = -1;
					_003Ci_003E5__16++;
					goto IL_0307;
				case 2:
					_003C_003E1__state = -1;
					goto IL_0505;
				case 3:
					_003C_003E1__state = -3;
					goto IL_0657;
				case 4:
					_003C_003E1__state = -1;
					goto IL_074c;
				case 5:
				{
					_003C_003E1__state = -5;
					GameObject gameObject2 = new GameObject("RockTraversal_LoweredSurface");
					gameObject2.transform.SetParent(_003C_003E8__2.go.transform, worldPositionStays: false);
					gameObject2.layer = 2;
					Transform transform = gameObject2.transform;
					Bounds item = _003Cplan_003E5__20.B;
					float x = item.center.x;
					float item2 = _003Cplan_003E5__20.Floor;
					item = _003Cplan_003E5__20.B;
					transform.position = new UnityEngine.Vector3(x, item2, item.center.z);
					MeshCollider meshCollider2 = gameObject2.AddComponent<MeshCollider>();
					meshCollider2.sharedMesh = _003Cmesh_003E5__21;
					_003C_003E8__2.row.Proxies.Add(meshCollider2);
					_003C_003E8__2.row.Lowered.Add(meshCollider2.Pointer);
					System.Collections.Generic.List<Bounds> footprints = _003C_003E8__2.row.Footprints;
					item = _003Cplan_003E5__20.B;
					float x2 = item.center.x;
					float item3 = _003Cplan_003E5__20.Floor;
					item = _003Cplan_003E5__20.B;
					UnityEngine.Vector3 center = new UnityEngine.Vector3(x2, item3, item.center.z);
					item = _003Cplan_003E5__20.B;
					float x3 = item.size.x + 2f * RampGeometry.Run(0.15f) + 0.5f;
					item = _003Cplan_003E5__20.B;
					footprints.Add(new Bounds(center, new UnityEngine.Vector3(x3, 8f, item.size.z + 2f * RampGeometry.Run(0.15f) + 0.5f)));
					meshCollider2.convex = false;
					meshCollider2.excludeLayers = -1;
					meshCollider2.layerOverridePriority = 0;
					_003C_003E2__current = 0;
					_003C_003E1__state = 6;
					result = true;
					goto end_IL_0000;
				}
				case 6:
					_003C_003E1__state = -5;
					_003Cmesh_003E5__21 = null;
					_003Cplan_003E5__20 = default((int, Bounds, float, UnityEngine.Vector3[], int[]));
					goto IL_0c22;
				case 7:
					{
						_003C_003E1__state = -4;
						GameObject gameObject = new GameObject("RockTraversal_OriginalRemainder");
						gameObject.transform.SetParent(_003C_003E8__2.go.transform, worldPositionStays: false);
						gameObject.layer = 2;
						MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
						meshCollider.sharedMesh = _003Cmesh_003E5__21;
						_003C_003E8__2.row.Proxies.Add(meshCollider);
						meshCollider.convex = false;
						meshCollider.excludeLayers = -1;
						meshCollider.layerOverridePriority = 0;
						goto IL_0d76;
					}
					IL_0505:
					_003Cix_003E5__17++;
					goto IL_0517;
					IL_053a:
					if (_003Ci_003E5__16 < _003CsampleCount_003E5__14)
					{
						_003Cix_003E5__17 = 0;
						goto IL_0517;
					}
					if (_003Csamples_003E5__13.Count >= 3 && !_003Cground_003E5__11.Any((float y) => !float.IsFinite(y) || Math.Abs(y) > 2.4f))
					{
						_003C_003E8__1.surface = null;
						_003C_003E7__wrap17 = RampGeometry.CreateSteps(_003Cb_003E5__7.extents.x, _003Cb_003E5__7.extents.z, Math.Min(_003Crise_003E5__9, 2f), _003Cground_003E5__11, _003Csamples_003E5__13.ToArray(), 0.15f, delegate(RampGeometry.Surface s)
						{
							_003C_003E8__1.surface = s;
						}).GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_0657;
					}
					goto IL_082d;
					IL_0657:
					if (!_003C_003E7__wrap17.MoveNext())
					{
						_003C_003Em__Finally1();
						_003C_003E7__wrap17 = null;
						if (_003C_003E8__1.surface == null) goto IL_082d;
						_003Cterrain_003E5__15 = new float[_003C_003E8__1.surface.Vertices.Length];
						_003Ci_003E5__16 = 0;
						goto IL_075e;
					}
					current = _003C_003E7__wrap17.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 3;
					result = true;
					goto end_IL_0000;
					IL_075e:
					if (_003Ci_003E5__16 >= _003Cterrain_003E5__15.Length)
					{
						goto IL_0771;
					}
					vector = _003C_003E8__1.surface.Vertices[_003Ci_003E5__16];
					if (!runner.Ground(new UnityEngine.Vector3(_003Cb_003E5__7.center.x + vector.X, _003Cb_003E5__7.center.y, _003Cb_003E5__7.center.z + vector.Z), out y2))
					{
						_003Cmissing_003E5__12 = true;
						goto IL_0771;
					}
					_003Cterrain_003E5__15[_003Ci_003E5__16] = y2 - _003Cfloor_003E5__8;
					if (_003Ci_003E5__16 % 8 != 7)
					{
						goto IL_074c;
					}
					_003C_003E2__current = 0;
					_003C_003E1__state = 4;
					result = true;
					goto end_IL_0000;
					IL_0517:
					if (_003Cix_003E5__17 >= _003CsampleCount_003E5__14)
					{
						_003Ci_003E5__16++;
						goto IL_053a;
					}
					num2 = _003Cb_003E5__7.min.x + _003Cb_003E5__7.size.x * (float)_003Cix_003E5__17 / (float)(_003CsampleCount_003E5__14 - 1);
					num3 = _003Cb_003E5__7.min.z + _003Cb_003E5__7.size.z * (float)_003Ci_003E5__16 / (float)(_003CsampleCount_003E5__14 - 1);
					ray = new Ray(new UnityEngine.Vector3(num2, _003CsourceBounds_003E5__2.max.y + 1f, num3), UnityEngine.Vector3.down);
					if (c.Raycast(ray, out hitInfo, _003CsourceBounds_003E5__2.size.y + 2f) && hitInfo.point.y <= _003Cb_003E5__7.max.y + 0.05f && hitInfo.point.y >= _003Cb_003E5__7.min.y - 0.05f)
					{
						_003Csamples_003E5__13.Add(new System.Numerics.Vector3(num2 - _003Cb_003E5__7.center.x, hitInfo.point.y - _003Cfloor_003E5__8, num3 - _003Cb_003E5__7.center.z));
					}
					if ((_003Ci_003E5__16 * _003CsampleCount_003E5__14 + _003Cix_003E5__17) % 8 != 7)
					{
						goto IL_0505;
					}
					_003C_003E2__current = 0;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
					IL_083f:
					if (_003Cpiece_003E5__6 < _003Cparts_003E5__3.Length)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass74_1();
						_003Cb_003E5__7 = _003Cparts_003E5__3[_003Cpiece_003E5__6];
						float num4 = (wood ? 24 : 6);
						float num5 = (wood ? 0.08f : 0.25f);
						if (!(_003Cb_003E5__7.size.x > num4) && !(_003Cb_003E5__7.size.z > num4) && !(_003Cb_003E5__7.size.x < num5) && !(_003Cb_003E5__7.size.z < num5) && runner.Ground(_003Cb_003E5__7.center, out _003Cfloor_003E5__8))
						{
							_003Crise_003E5__9 = _003Cb_003E5__7.max.y - _003Cfloor_003E5__8;
							float num6 = (wood ? 3f : RockRules.Height(Plugin.Height.Value));
							if (!(_003Crise_003E5__9 < 0.12f) && !(_003Crise_003E5__9 > num6))
							{
								_003Crun_003E5__10 = RampGeometry.Run(0.15f);
								_003Cground_003E5__11 = new float[4];
								_003Cmissing_003E5__12 = false;
								_003Ci_003E5__16 = 0;
								goto IL_0307;
							}
						}
						goto IL_082d;
					}
					if (_003Cplans_003E5__5.Count == 0)
					{
						result = false;
					}
					else
					{
						if (runner.rocks.Values.Sum((Rock r) => r.Meshes.Count) + _003Cplans_003E5__5.Count + 1 <= 144)
						{
							_003C_003E8__2.go = null;
							_003C_003E8__2.row = new Rock
							{
								Id = c.Pointer,
								Source = c,
								Position = _003CsourceBounds_003E5__2.center,
								Size = _003CsourceBounds_003E5__2.size,
								IgnoreOriginal = true,
								Wood = wood,
								Rotation = c.transform.rotation,
								LastNear = Time.unscaledTime
							};
							_003C_003E1__state = -4;
							_003C_003E8__2.go = new GameObject("RockTraversal_VehicleRamps");
							_003C_003E8__2.go.SetActive(value: false);
							_003C_003E8__2.row.Go = _003C_003E8__2.go;
							_003C_003E7__wrap18 = _003Cplans_003E5__5.GetEnumerator();
							_003C_003E1__state = -5;
							goto IL_0c22;
						}
						result = false;
					}
					goto end_IL_0000;
					IL_0d76:
					_003Cmesh_003E5__21 = null;
					break;
					IL_082d:
					_003Cpiece_003E5__6++;
					goto IL_083f;
					IL_074c:
					_003Ci_003E5__16++;
					goto IL_075e;
					IL_0307:
					if (_003Ci_003E5__16 >= 4)
					{
						goto IL_0313;
					}
					tuple = RampGeometry.Corner(_003Ci_003E5__16);
					item4 = tuple.X;
					item5 = tuple.Z;
					at = new UnityEngine.Vector3(_003Cb_003E5__7.center.x + item4 * (_003Cb_003E5__7.extents.x + _003Crun_003E5__10), _003Cb_003E5__7.center.y, _003Cb_003E5__7.center.z + item5 * (_003Cb_003E5__7.extents.z + _003Crun_003E5__10));
					if (!runner.Ground(at, out y3))
					{
						_003Cmissing_003E5__12 = true;
						goto IL_0313;
					}
					_003Cground_003E5__11[_003Ci_003E5__16] = y3 - _003Cfloor_003E5__8;
					_003C_003E2__current = 0;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_0313:
					if (!_003Cmissing_003E5__12)
					{
						_003Csamples_003E5__13 = new System.Collections.Generic.List<System.Numerics.Vector3>();
						_003CsampleCount_003E5__14 = ((wood && Math.Max(_003Cb_003E5__7.size.x, _003Cb_003E5__7.size.z) > 6f) ? 25 : 7);
						_003Ci_003E5__16 = 0;
						goto IL_053a;
					}
					goto IL_082d;
					IL_0771:
					if (!_003Cmissing_003E5__12)
					{
						_003C_003E8__1.surface = RampGeometry.ClipToGround(_003C_003E8__1.surface, _003Cterrain_003E5__15, 0.15f);
						UnityEngine.Vector3[] item6 = _003C_003E8__1.surface.Vertices.Select((System.Numerics.Vector3 p) => new UnityEngine.Vector3(p.X, p.Y, p.Z)).ToArray();
						_003Cplans_003E5__5.Add((_003Cpiece_003E5__6, _003Cb_003E5__7, _003Cfloor_003E5__8, item6, _003C_003E8__1.surface.Triangles));
						_003C_003E8__1 = null;
						_003Cground_003E5__11 = null;
						_003Csamples_003E5__13 = null;
						_003Cterrain_003E5__15 = null;
					}
					goto IL_082d;
					IL_0c22:
					if (_003C_003E7__wrap18.MoveNext())
					{
						_003Cplan_003E5__20 = _003C_003E7__wrap18.Current;
						_003Cmesh_003E5__21 = new Mesh();
						_003C_003E8__2.row.Meshes.Add(_003Cmesh_003E5__21);
						_003Cmesh_003E5__21.vertices = _003Cplan_003E5__20.Vertices;
						_003Cmesh_003E5__21.triangles = _003Cplan_003E5__20.Triangles;
						_003Cmesh_003E5__21.RecalculateBounds();
						Physics.BakeMesh(_003Cmesh_003E5__21.GetInstanceID(), convex: false);
						_003C_003E2__current = 0;
						_003C_003E1__state = 5;
						result = true;
					}
					else
					{
						_003C_003Em__Finally3();
						_003C_003E7__wrap18 = default(System.Collections.Generic.List<(int, Bounds, float, UnityEngine.Vector3[], int[])>.Enumerator);
						if (!_003Ccluster_003E5__4)
						{
							break;
						}
						_003Cmesh_003E5__21 = ClusterRemainder.Create(c.Cast<MeshCollider>(), _003Cplans_003E5__5.Select<(int, Bounds, float, UnityEngine.Vector3[], int[]), int>(((int Part, Bounds B, float Floor, UnityEngine.Vector3[] Vertices, int[] Triangles) p) => p.Part).ToHashSet());
						if (!(_003Cmesh_003E5__21 != null))
						{
							goto IL_0d76;
						}
						_003C_003E8__2.row.Meshes.Add(_003Cmesh_003E5__21);
						_ = _003Cmesh_003E5__21.triangles.Length / 3;
						Physics.BakeMesh(_003Cmesh_003E5__21.GetInstanceID(), convex: false);
						_003C_003E2__current = 0;
						_003C_003E1__state = 7;
						result = true;
					}
					goto end_IL_0000;
				}
				foreach (var item7 in _003Cplans_003E5__5)
				{
					Bounds item = item7.B;
					if (runner.Ground(item.center, out var y4) && !(Math.Abs(y4 - item7.Floor) > 0.03f))
					{
						continue;
					}
					result = false;
					goto IL_104a;
				}
				if (!runner.BuildValid())
				{
					result = false;
					goto IL_104a;
				}
				runner.rocks.Add(c.Pointer, _003C_003E8__2.row);
				foreach (Car value in runner.cars.Values)
				{
					if (InsideFootprint(value, _003C_003E8__2.row))
					{
						_003C_003E8__2.row.EscapeCars.Add(value.Id);
					}
				}
				foreach (Car value2 in runner.cars.Values)
				{
					runner.BindContacts(value2, _003C_003E8__2.row);
				}
				_003C_003E8__2.go.SetActive(value: true);
				foreach (Car value3 in runner.cars.Values)
				{
					foreach (var part in value3.Parts)
					{
						if (!(part.C != null))
						{
							continue;
						}
						if (runner.pairs.ContainsKey((_003C_003E8__2.row.Id, part.C.Pointer)))
						{
							Physics.IgnoreCollision(_003C_003E8__2.row.Source, part.C, ignore: true);
						}
						if (!_003C_003E8__2.row.EscapeCars.Contains(value3.Id))
						{
							continue;
						}
						foreach (Collider proxy in _003C_003E8__2.row.Proxies)
						{
							if (_003C_003E8__2.row.Lowered.Contains(proxy.Pointer))
							{
								Physics.IgnoreCollision(proxy, part.C, ignore: true);
							}
						}
					}
				}
				runner.buildCommitted = true;
				runner.made++;
				_003C_003Em__Finally2();
				result = false;
				goto end_IL_0000;
				IL_104a:
				_003C_003Em__Finally2();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap17 != null)
			{
				_003C_003E7__wrap17.Dispose();
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			Runner runner = _003C_003E4__this;
			if (runner.buildCommitted)
			{
				return;
			}
			foreach (Car value in runner.cars.Values)
			{
				using System.Collections.Generic.List<(Collider, int, int, int)>.Enumerator enumerator2 = value.Parts.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					TryCleanup(new _003C_003Ec__DisplayClass74_2
					{
						CS_0024_003C_003E8__locals1 = _003C_003E8__2,
						part = enumerator2.Current
					}._003CBuildSteps_003Eb__6);
				}
			}
			runner.rocks.Remove(_003C_003E8__2.row.Id);
			TryCleanup(delegate
			{
				if (_003C_003E8__2.go != null)
				{
					_003C_003E8__2.go.SetActive(value: false);
					UnityEngine.Object.Destroy(_003C_003E8__2.go);
				}
			});
			using System.Collections.Generic.List<Mesh>.Enumerator enumerator3 = _003C_003E8__2.row.Meshes.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				TryCleanup(new _003C_003Ec__DisplayClass74_3
				{
					mesh = enumerator3.Current
				}._003CBuildSteps_003Eb__7);
			}
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -4;
			((IDisposable)_003C_003E7__wrap18).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCompleteMapPreload_003Ed__123 : System.Collections.Generic.IEnumerable<int>, IEnumerable, System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Runner _003C_003E4__this;

		private PropsInstancesManager _003Cmap_003E5__2;

		private int _003Ccount_003E5__3;

		private System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap3;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CCompleteMapPreload_003Ed__123(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 3)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003Cmap_003E5__2 = null;
			_003C_003E7__wrap3 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					_003Cmap_003E5__2 = MapPropDatabase.map;
					Il2CppSystem.Collections.Generic.List<MapPropReference> list = _003Cmap_003E5__2?.props;
					if (_003Cmap_003E5__2 == null || list == null || list.Count == 0)
					{
						return false;
					}
					_003Ccount_003E5__3 = list.Count;
					goto IL_00b6;
				}
				case 1:
					_003C_003E1__state = -1;
					goto IL_00b6;
				case 2:
					_003C_003E1__state = -1;
					goto IL_010f;
				case 3:
					{
						_003C_003E1__state = -3;
						goto IL_0197;
					}
					IL_00b6:
					if (StreamedProps.PassHookReady && !StreamedProps.PassFinished(_003Cmap_003E5__2.Pointer, _003Ccount_003E5__3, runner.preloadStartedFrame))
					{
						runner.PumpStreamedObstacles(Stopwatch.GetTimestamp(), 1.3);
						runner.preloadPassWaitFrames++;
						_003C_003E2__current = 1;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_010f;
					IL_010f:
					if (runner.activeProp != null || runner.pendingMapProps.Count > 0)
					{
						runner.StepStreamedObstacle(allowRegistry: false);
						runner.preloadDrained++;
						_003C_003E2__current = 0;
						_003C_003E1__state = 2;
						return true;
					}
					if (!Anchor(out runner.center))
					{
						break;
					}
					runner.radius = RockRules.Radius(Plugin.Radius.Value);
					_003C_003E7__wrap3 = runner.WarmIndexedNearby().GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0197;
					IL_0197:
					if (_003C_003E7__wrap3.MoveNext())
					{
						int current = _003C_003E7__wrap3.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap3 = null;
					runner.loadingWarmups++;
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator()
		{
			_003CCompleteMapPreload_003Ed__123 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CCompleteMapPreload_003Ed__123(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CMaintainIndex_003Ed__6 : System.Collections.Generic.IEnumerable<int>, IEnumerable, System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Runner _003C_003E4__this;

		private int _003Ccount_003E5__2;

		private int _003Ci_003E5__3;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CMaintainIndex_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			Runner runner = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (Time.unscaledTime < runner.nextIndexMaintenance)
				{
					return false;
				}
				runner.nextIndexMaintenance = Time.unscaledTime + 0.5f;
				_003Ccount_003E5__2 = Math.Min(16, runner.indexMaintenance.Count);
				_003Ci_003E5__3 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__3++;
				break;
			}
			if (_003Ci_003E5__3 < _003Ccount_003E5__2)
			{
				Collider collider = runner.indexMaintenance.Dequeue();
				IntPtr pointer = collider.Pointer;
				if (runner.indexedPositions.ContainsKey(pointer))
				{
					runner.RefreshIndexedTransform(pointer);
					if (runner.indexedPositions.ContainsKey(pointer))
					{
						runner.indexMaintenance.Enqueue(collider);
					}
				}
				_003C_003E2__current = 0;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator()
		{
			_003CMaintainIndex_003Ed__6 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CMaintainIndex_003Ed__6(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CMaintenanceSteps_003Ed__55 : System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		public Runner _003C_003E4__this;

		private int _003Cn_003E5__2;

		private int _003CcellX_003E5__3;

		private int _003CcellZ_003E5__4;

		private int _003Cspan_003E5__5;

		private System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap5;

		private System.Collections.Generic.List<Rock>.Enumerator _003C_003E7__wrap6;

		private int _003Ci_003E5__8;

		private int _003Cz_003E5__9;

		private System.Collections.Generic.List<Collider> _003Ccell_003E5__10;

		private int _003Ci_003E5__11;

		private System.Collections.Generic.List<Car>.Enumerator _003C_003E7__wrap11;

		private Car _003Ccar_003E5__13;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CMaintenanceSteps_003Ed__55(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			switch (num)
			{
			case -3:
			case 1:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
				break;
			case -4:
			case 2:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
				break;
			case -5:
			case 3:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally3();
				}
				break;
			case -7:
			case -6:
			case 7:
				try
				{
					if (num == -7 || num == 7)
					{
						try
						{
						}
						finally
						{
							_003C_003Em__Finally5();
						}
					}
				}
				finally
				{
					_003C_003Em__Finally4();
				}
				break;
			}
			_003C_003E7__wrap5 = null;
			_003C_003E7__wrap6 = default(System.Collections.Generic.List<Rock>.Enumerator);
			_003Ccell_003E5__10 = null;
			_003C_003E7__wrap11 = default(System.Collections.Generic.List<Car>.Enumerator);
			_003Ccar_003E5__13 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap5 = runner.MaintainIndex().GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0086;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0086;
				case 2:
					_003C_003E1__state = -4;
					goto IL_00f8;
				case 3:
					_003C_003E1__state = -5;
					goto IL_0180;
				case 4:
					_003C_003E1__state = -1;
					_003Ci_003E5__8++;
					goto IL_0216;
				case 5:
					_003C_003E1__state = -1;
					_003Ci_003E5__8++;
					goto IL_02bd;
				case 6:
					_003C_003E1__state = -1;
					_003Ci_003E5__11++;
					goto IL_0400;
				case 7:
					{
						_003C_003E1__state = -7;
						goto IL_0525;
					}
					IL_0086:
					if (_003C_003E7__wrap5.MoveNext())
					{
						int current = _003C_003E7__wrap5.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap5 = null;
					_003C_003E7__wrap5 = runner.RefreshCarsSteps(runner.center, runner.radius + 20f).GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00f8;
					IL_054b:
					if (_003C_003E7__wrap11.MoveNext())
					{
						_003Ccar_003E5__13 = _003C_003E7__wrap11.Current;
						_003C_003E7__wrap6 = runner.rockSnapshot.GetEnumerator();
						_003C_003E1__state = -7;
						goto IL_0525;
					}
					_003C_003Em__Finally4();
					_003C_003E7__wrap11 = default(System.Collections.Generic.List<Car>.Enumerator);
					if (runner.rejected.Count > 8192)
					{
						runner.rejected.Clear();
					}
					return false;
					IL_00f8:
					if (_003C_003E7__wrap5.MoveNext())
					{
						int current2 = _003C_003E7__wrap5.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 2;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap5 = null;
					runner.rockSnapshot.Clear();
					runner.rockSnapshot.AddRange(runner.rocks.Values);
					_003C_003E7__wrap6 = runner.rockSnapshot.GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_0180;
					IL_042f:
					if (_003Cz_003E5__9 <= _003CcellZ_003E5__4 + _003Cspan_003E5__5)
					{
						if (runner.sceneObstacles.TryGetValue((_003Ci_003E5__8, _003Cz_003E5__9), out _003Ccell_003E5__10))
						{
							_003Ci_003E5__11 = 0;
							goto IL_0400;
						}
						goto IL_0416;
					}
					_003Ci_003E5__8++;
					goto IL_0459;
					IL_0180:
					if (_003C_003E7__wrap6.MoveNext())
					{
						Rock current3 = _003C_003E7__wrap6.Current;
						runner.MaintainRock(current3);
						_003C_003E2__current = 0;
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003Em__Finally3();
					_003C_003E7__wrap6 = default(System.Collections.Generic.List<Rock>.Enumerator);
					_003Cn_003E5__2 = runner.QueryNearby(10f);
					_003Ci_003E5__8 = 0;
					goto IL_0216;
					IL_0416:
					_003Ccell_003E5__10 = null;
					_003Cz_003E5__9++;
					goto IL_042f;
					IL_0216:
					if (runner.nearby != null && _003Ci_003E5__8 < _003Cn_003E5__2)
					{
						runner.IndexObstacle(runner.nearby[_003Ci_003E5__8]);
						runner.Consider(runner.nearby[_003Ci_003E5__8]);
						_003C_003E2__current = 0;
						_003C_003E1__state = 4;
						return true;
					}
					if (Time.unscaledTime >= runner.nextOuterQuery)
					{
						runner.nextOuterQuery = Time.unscaledTime + 1f;
						_003Cn_003E5__2 = runner.QueryNearby(runner.radius);
						_003Ci_003E5__8 = 0;
						goto IL_02bd;
					}
					goto IL_02cb;
					IL_0525:
					if (_003C_003E7__wrap6.MoveNext())
					{
						Rock current4 = _003C_003E7__wrap6.Current;
						if (runner.rocks.ContainsKey(current4.Id))
						{
							runner.BindContacts(_003Ccar_003E5__13, current4);
						}
						_003C_003E2__current = 0;
						_003C_003E1__state = 7;
						return true;
					}
					_003C_003Em__Finally5();
					_003C_003E7__wrap6 = default(System.Collections.Generic.List<Rock>.Enumerator);
					_003Ccar_003E5__13 = null;
					goto IL_054b;
					IL_0400:
					if (_003Ci_003E5__11 < _003Ccell_003E5__10.Count)
					{
						Collider collider = _003Ccell_003E5__10[_003Ci_003E5__11];
						if (collider != null && (runner.IndexedCenter(collider) - runner.center).sqrMagnitude <= runner.radius * runner.radius)
						{
							runner.Consider(collider);
						}
						_003C_003E2__current = 0;
						_003C_003E1__state = 6;
						return true;
					}
					goto IL_0416;
					IL_02bd:
					if (runner.nearby != null && _003Ci_003E5__8 < _003Cn_003E5__2)
					{
						runner.IndexObstacle(runner.nearby[_003Ci_003E5__8]);
						runner.Consider(runner.nearby[_003Ci_003E5__8]);
						_003C_003E2__current = 0;
						_003C_003E1__state = 5;
						return true;
					}
					goto IL_02cb;
					IL_02cb:
					_003CcellX_003E5__3 = (int)Math.Floor(runner.center.x / 32f);
					_003CcellZ_003E5__4 = (int)Math.Floor(runner.center.z / 32f);
					_003Cspan_003E5__5 = (int)Math.Ceiling(runner.radius / 32f) + 1;
					_003Ci_003E5__8 = _003CcellX_003E5__3 - _003Cspan_003E5__5;
					goto IL_0459;
					IL_0459:
					if (_003Ci_003E5__8 <= _003CcellX_003E5__3 + _003Cspan_003E5__5)
					{
						_003Cz_003E5__9 = _003CcellZ_003E5__4 - _003Cspan_003E5__5;
						goto IL_042f;
					}
					runner.carSnapshot.Clear();
					runner.carSnapshot.AddRange(runner.cars.Values);
					_003C_003E7__wrap11 = runner.carSnapshot.GetEnumerator();
					_003C_003E1__state = -6;
					goto IL_054b;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap5 != null)
			{
				_003C_003E7__wrap5.Dispose();
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap5 != null)
			{
				_003C_003E7__wrap5.Dispose();
			}
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap6).Dispose();
		}

		private void _003C_003Em__Finally4()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap11).Dispose();
		}

		private void _003C_003Em__Finally5()
		{
			_003C_003E1__state = -6;
			((IDisposable)_003C_003E7__wrap6).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CPreloadScene_003Ed__64 : System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		public Runner _003C_003E4__this;

		public Scene scene;

		private int _003Cvisited_003E5__2;

		private int _003Cobstacles_003E5__3;

		private System.Collections.Generic.Stack<(Transform Node, int Child)> _003Cstack_003E5__4;

		private System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap4;

		private System.Collections.Generic.List<MappedZone>.Enumerator _003C_003E7__wrap5;

		private Il2CppSystem.Collections.Generic.List<Collider> _003Ccolliders_003E5__7;

		private int _003Ci_003E5__8;

		private Transform _003Cnode_003E5__9;

		private System.Collections.Generic.IEnumerator<Collider> _003C_003E7__wrap9;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CPreloadScene_003Ed__64(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -7) <= 4u || (uint)(num - 1) <= 4u)
			{
				try
				{
					switch (num)
					{
					case -4:
					case 1:
						try
						{
						}
						finally
						{
							_003C_003Em__Finally2();
						}
						break;
					case -5:
					case 2:
						try
						{
						}
						finally
						{
							_003C_003Em__Finally3();
						}
						break;
					case -6:
					case 3:
						try
						{
						}
						finally
						{
							_003C_003Em__Finally4();
						}
						break;
					case -7:
					case 5:
						try
						{
						}
						finally
						{
							_003C_003Em__Finally5();
						}
						break;
					case -3:
					case -2:
					case -1:
					case 0:
					case 4:
						break;
					}
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003Cstack_003E5__4 = null;
			_003C_003E7__wrap4 = null;
			_003C_003E7__wrap5 = default(System.Collections.Generic.List<MappedZone>.Enumerator);
			_003Ccolliders_003E5__7 = null;
			_003Cnode_003E5__9 = null;
			_003C_003E7__wrap9 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				(Transform, int) tuple = default((Transform, int));
				Collider current3;
				int current6;
				switch (num)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					if (runner.failed || !Plugin.Enabled)
					{
						result = false;
					}
					else
					{
						if (scene.isLoaded)
						{
							runner.Clear();
							runner.indexScene = scene.handle;
							runner.indexedScene = scene;
							runner.preloading = true;
							runner.preloadStartedFrame = Time.frameCount;
							_003Cvisited_003E5__2 = 0;
							_003Cobstacles_003E5__3 = 0;
							_003C_003E1__state = -3;
							ClusterRemainder.Prewarm();
							runner.Initialize();
							_003C_003E7__wrap4 = runner.ScanMapRegistry().GetEnumerator();
							_003C_003E1__state = -4;
							goto IL_0105;
						}
						result = false;
					}
					goto end_IL_0000;
				case 1:
					_003C_003E1__state = -4;
					goto IL_0105;
				case 2:
					_003C_003E1__state = -5;
					_003Ci_003E5__8++;
					goto IL_0240;
				case 3:
					_003C_003E1__state = -6;
					goto IL_03a6;
				case 4:
					_003C_003E1__state = -3;
					_003Cnode_003E5__9 = null;
					goto IL_0442;
				case 5:
					{
						_003C_003E1__state = -7;
						break;
					}
					IL_025a:
					if (_003C_003E7__wrap5.MoveNext())
					{
						MappedZone current = _003C_003E7__wrap5.Current;
						_003Ccolliders_003E5__7 = current.colliders;
						if (_003Ccolliders_003E5__7 != null)
						{
							_003Ci_003E5__8 = 0;
							goto IL_0240;
						}
						goto IL_0253;
					}
					_003C_003Em__Finally3();
					_003C_003E7__wrap5 = default(System.Collections.Generic.List<MappedZone>.Enumerator);
					_003Cstack_003E5__4 = new System.Collections.Generic.Stack<(Transform, int)>();
					foreach (GameObject rootGameObject in scene.GetRootGameObjects())
					{
						_003Cstack_003E5__4.Push((rootGameObject.transform, -1));
					}
					goto IL_0442;
					IL_03a6:
					if (!_003C_003E7__wrap9.MoveNext())
					{
						_003C_003Em__Finally4();
						_003C_003E7__wrap9 = null;
						tuple.Item2 = 0;
						goto IL_03c8;
					}
					current3 = _003C_003E7__wrap9.Current;
					if (runner.IndexObstacle(current3))
					{
						_003Cobstacles_003E5__3++;
					}
					_003C_003E2__current = 0;
					_003C_003E1__state = 3;
					result = true;
					goto end_IL_0000;
					IL_0442:
					while (_003Cstack_003E5__4.Count > 0)
					{
						if (scene.isLoaded && Plugin.Enabled)
						{
							tuple = _003Cstack_003E5__4.Pop();
							(_003Cnode_003E5__9, _) = tuple;
							if (_003Cnode_003E5__9 == null)
							{
								continue;
							}
							goto IL_0321;
						}
						result = false;
						_003C_003Em__Finally1();
						goto end_IL_0000;
					}
					runner.sceneIndexed = runner.indexedPositions.Count > 0 && runner.indexedPositions.Count < 32768 && scene.isLoaded;
					_003C_003E7__wrap4 = runner.CompleteMapPreload().GetEnumerator();
					_003C_003E1__state = -7;
					break;
					IL_0105:
					if (!_003C_003E7__wrap4.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap4 = null;
						System.Collections.Generic.List<MappedZone> list = new System.Collections.Generic.List<MappedZone>();
						ZoneAutoMapper instance = ZoneAutoMapper.instance;
						if (instance != null && instance.mapped_zones != null)
						{
							Il2CppSystem.Collections.Generic.Dictionary<int, Il2CppSystem.Collections.Generic.Dictionary<int, MappedZone>>.Enumerator enumerator2 = instance.mapped_zones.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								Il2CppSystem.Collections.Generic.KeyValuePair<int, Il2CppSystem.Collections.Generic.Dictionary<int, MappedZone>> current4 = enumerator2.Current;
								if (current4.Value == null)
								{
									continue;
								}
								Il2CppSystem.Collections.Generic.Dictionary<int, MappedZone>.Enumerator enumerator3 = current4.Value.GetEnumerator();
								while (enumerator3.MoveNext())
								{
									Il2CppSystem.Collections.Generic.KeyValuePair<int, MappedZone> current5 = enumerator3.Current;
									if (current5.Value != null)
									{
										list.Add(current5.Value);
									}
								}
							}
						}
						_003C_003E7__wrap5 = list.GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_025a;
					}
					current6 = _003C_003E7__wrap4.Current;
					_003C_003E2__current = current6;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_0253:
					_003Ccolliders_003E5__7 = null;
					goto IL_025a;
					IL_03c8:
					if (tuple.Item2 < _003Cnode_003E5__9.childCount)
					{
						_003Cstack_003E5__4.Push((_003Cnode_003E5__9, tuple.Item2 + 1));
						_003Cstack_003E5__4.Push((_003Cnode_003E5__9.GetChild(tuple.Item2), -1));
					}
					_003C_003E2__current = 0;
					_003C_003E1__state = 4;
					result = true;
					goto end_IL_0000;
					IL_0321:
					if (tuple.Item2 < 0)
					{
						_003Cvisited_003E5__2++;
						_003C_003E7__wrap9 = _003Cnode_003E5__9.GetComponents<Collider>().GetEnumerator();
						_003C_003E1__state = -6;
						goto IL_03a6;
					}
					goto IL_03c8;
					IL_0240:
					if (_003Ci_003E5__8 >= _003Ccolliders_003E5__7.Count)
					{
						goto IL_0253;
					}
					if (runner.IndexObstacle(_003Ccolliders_003E5__7[_003Ci_003E5__8]))
					{
						_003Cobstacles_003E5__3++;
					}
					_003C_003E2__current = 0;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				}
				if (_003C_003E7__wrap4.MoveNext())
				{
					int current7 = _003C_003E7__wrap4.Current;
					_003C_003E2__current = current7;
					_003C_003E1__state = 5;
					result = true;
				}
				else
				{
					_003C_003Em__Finally5();
					_003C_003E7__wrap4 = null;
					runner.sceneIndexed = runner.indexedPositions.Count > 0 && scene.isLoaded;
					_003Cstack_003E5__4 = null;
					_003C_003Em__Finally1();
					result = false;
				}
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			Runner runner = _003C_003E4__this;
			runner.CancelBuild();
			runner.preloading = false;
			Plugin.Info($"ROCK PRELOAD: scene={scene.name}; nodes={_003Cvisited_003E5__2}; obstacles={runner.indexedPositions.Count}; registryRefs={runner.mapReferenceCount}; uninstantiated={runner.mapUninstantiated}; registryAdds={runner.mapIndexAdded}; pending={runner.pendingMapProps.Count}; nativePasses={StreamedProps.NativePasses}; passWaitFrames={runner.preloadPassWaitFrames}; warmups={runner.loadingWarmups}; drained={runner.preloadDrained}; dormant={runner.preloadedDisabled.Count}; indexed={runner.sceneIndexed}; nearby={runner.rocks.Count}; outer fallback retained.");
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -3;
			((IDisposable)_003C_003E7__wrap5).Dispose();
		}

		private void _003C_003Em__Finally4()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap9 != null)
			{
				_003C_003E7__wrap9.Dispose();
			}
		}

		private void _003C_003Em__Finally5()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CRefreshCarsSteps_003Ed__75 : System.Collections.Generic.IEnumerable<int>, IEnumerable, System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Runner _003C_003E4__this;

		private UnityEngine.Vector3 center;

		public UnityEngine.Vector3 _003C_003E3__center;

		private float radius;

		public float _003C_003E3__radius;

		private int _003Cselected_003E5__2;

		private int _003Cvi_003E5__3;

		private Vehicle _003Cv_003E5__4;

		private System.Collections.Generic.List<Car>.Enumerator _003C_003E7__wrap4;

		private VehicleWithWheels _003Ccar_003E5__6;

		private Car _003Crow_003E5__7;

		private System.Collections.Generic.IEnumerator<Collider> _003C_003E7__wrap7;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CRefreshCarsSteps_003Ed__75(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 3:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
				break;
			case -4:
			case 4:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
				break;
			}
			_003Cv_003E5__4 = null;
			_003C_003E7__wrap4 = default(System.Collections.Generic.List<Car>.Enumerator);
			_003Ccar_003E5__6 = null;
			_003Crow_003E5__7 = null;
			_003C_003E7__wrap7 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					runner.candidates.Clear();
					if (Vehicle.allVehicles != null)
					{
						_003Cvi_003E5__3 = 0;
						goto IL_013e;
					}
					goto IL_0153;
				case 1:
					_003C_003E1__state = -1;
					if (!(_003Cv_003E5__4 == null))
					{
						VehicleWithWheels vehicleWithWheels = _003Cv_003E5__4.TryCast<VehicleWithWheels>();
						if ((object)vehicleWithWheels != null && !(_003Cv_003E5__4.TryCast<VehiclePlane>() != null))
						{
							float sqrMagnitude = (_003Cv_003E5__4.transform.position - center).sqrMagnitude;
							if (sqrMagnitude <= radius * radius)
							{
								runner.candidates.Add((vehicleWithWheels, sqrMagnitude));
							}
							_003C_003E2__current = 0;
							_003C_003E1__state = 2;
							return true;
						}
					}
					goto IL_012c;
				case 2:
					_003C_003E1__state = -1;
					_003Cv_003E5__4 = null;
					goto IL_012c;
				case 3:
					_003C_003E1__state = -3;
					goto IL_0296;
				case 4:
					{
						_003C_003E1__state = -4;
						goto IL_03d2;
					}
					IL_0153:
					runner.candidates.Sort(((VehicleWithWheels V, float Distance) a, (VehicleWithWheels V, float Distance) b) => a.Distance.CompareTo(b.Distance));
					_003Cselected_003E5__2 = Math.Min(12, runner.candidates.Count);
					runner.selectedCars.Clear();
					for (int i = 0; i < _003Cselected_003E5__2; i++)
					{
						runner.selectedCars.Add(runner.candidates[i].V.Pointer);
					}
					runner.removeCars.Clear();
					foreach (Car value in runner.cars.Values)
					{
						if (value.Owner == null || !runner.selectedCars.Contains(value.Id))
						{
							runner.removeCars.Add(value);
						}
					}
					_003C_003E7__wrap4 = runner.removeCars.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0296;
					IL_0561:
					_003Cvi_003E5__3++;
					goto IL_0573;
					IL_0573:
					if (_003Cvi_003E5__3 >= _003Cselected_003E5__2)
					{
						return false;
					}
					(_003Ccar_003E5__6, _) = runner.candidates[_003Cvi_003E5__3];
					if (!runner.cars.ContainsKey(_003Ccar_003E5__6.Pointer))
					{
						_003Crow_003E5__7 = new Car
						{
							Id = _003Ccar_003E5__6.Pointer,
							Owner = _003Ccar_003E5__6
						};
						_003C_003E7__wrap7 = _003Ccar_003E5__6.GetComponentsInChildren<Collider>(includeInactive: true).GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_03d2;
					}
					goto IL_0561;
					IL_0296:
					if (_003C_003E7__wrap4.MoveNext())
					{
						Car current2 = _003C_003E7__wrap4.Current;
						runner.RemoveCar(current2);
						_003C_003E2__current = 0;
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap4 = default(System.Collections.Generic.List<Car>.Enumerator);
					_003Cvi_003E5__3 = 0;
					goto IL_0573;
					IL_012c:
					_003Cvi_003E5__3++;
					goto IL_013e;
					IL_03d2:
					while (_003C_003E7__wrap7.MoveNext())
					{
						Collider current3 = _003C_003E7__wrap7.Current;
						if (!(current3 == null) && !current3.isTrigger && !(current3.GetComponentInParent<Soldier>() != null))
						{
							_003Crow_003E5__7.Parts.Add((current3, current3.includeLayers.value, current3.excludeLayers.value, current3.layerOverridePriority));
							_003C_003E2__current = 0;
							_003C_003E1__state = 4;
							return true;
						}
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap7 = null;
					if (!(_003Ccar_003E5__6 == null))
					{
						runner.cars.Add(_003Ccar_003E5__6.Pointer, _003Crow_003E5__7);
						foreach (Rock value2 in runner.rocks.Values)
						{
							if (InsideFootprint(_003Crow_003E5__7, value2))
							{
								value2.EscapeCars.Add(_003Crow_003E5__7.Id);
							}
						}
						foreach (Rock value3 in runner.rocks.Values)
						{
							runner.BindContacts(_003Crow_003E5__7, value3);
						}
						foreach (var part in _003Crow_003E5__7.Parts)
						{
							Collider item = part.C;
							if (!(item == null))
							{
								item.excludeLayers = item.excludeLayers.value & -5;
								item.includeLayers = item.includeLayers.value | 4;
								item.layerOverridePriority = Math.Max(item.layerOverridePriority, 1);
							}
						}
						_003Ccar_003E5__6 = null;
						_003Crow_003E5__7 = null;
					}
					goto IL_0561;
					IL_013e:
					if (_003Cvi_003E5__3 < Vehicle.allVehicles.Count)
					{
						_003Cv_003E5__4 = Vehicle.allVehicles[_003Cvi_003E5__3];
						_003C_003E2__current = 0;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_0153;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap4).Dispose();
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap7 != null)
			{
				_003C_003E7__wrap7.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator()
		{
			_003CRefreshCarsSteps_003Ed__75 _003CRefreshCarsSteps_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CRefreshCarsSteps_003Ed__ = this;
			}
			else
			{
				_003CRefreshCarsSteps_003Ed__ = new _003CRefreshCarsSteps_003Ed__75(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CRefreshCarsSteps_003Ed__.center = _003C_003E3__center;
			_003CRefreshCarsSteps_003Ed__.radius = _003C_003E3__radius;
			return _003CRefreshCarsSteps_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CScanMapRegistry_003Ed__121 : System.Collections.Generic.IEnumerable<int>, IEnumerable, System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Runner _003C_003E4__this;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CScanMapRegistry_003Ed__121(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			Runner runner = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				runner.BeginRegistryScan();
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (runner.registryActive || runner.activeProp != null || runner.pendingMapProps.Count > 0)
			{
				runner.StepStreamedObstacle(allowRegistry: true);
				_003C_003E2__current = 0;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator()
		{
			_003CScanMapRegistry_003Ed__121 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CScanMapRegistry_003Ed__121(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CWarmIndexedNearby_003Ed__127 : System.Collections.Generic.IEnumerable<int>, IEnumerable, System.Collections.Generic.IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Runner _003C_003E4__this;

		private int _003Ccx_003E5__2;

		private int _003Ccz_003E5__3;

		private int _003Cspan_003E5__4;

		private System.Collections.Generic.IEnumerator<int> _003C_003E7__wrap4;

		private int _003Cx_003E5__6;

		private int _003Cz_003E5__7;

		private System.Collections.Generic.List<Collider> _003Ccell_003E5__8;

		private int _003Ci_003E5__9;

		int System.Collections.Generic.IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CWarmIndexedNearby_003Ed__127(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) <= 1u || (uint)(num - 1) <= 2u)
			{
				try
				{
					if (num == -4 || num == 1)
					{
						try
						{
						}
						finally
						{
							_003C_003Em__Finally2();
						}
					}
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E7__wrap4 = null;
			_003Ccell_003E5__8 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Runner runner = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E1__state = -3;
					_003C_003E7__wrap4 = runner.RefreshCarsSteps(runner.center, runner.radius + 20f).GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0090;
				case 1:
					_003C_003E1__state = -4;
					goto IL_0090;
				case 2:
					_003C_003E1__state = -3;
					goto IL_01e7;
				case 3:
					{
						_003C_003E1__state = -3;
						_003Ci_003E5__9++;
						goto IL_021e;
					}
					IL_0090:
					if (_003C_003E7__wrap4.MoveNext())
					{
						int current = _003C_003E7__wrap4.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap4 = null;
					_003Ccx_003E5__2 = (int)Math.Floor(runner.center.x / 32f);
					_003Ccz_003E5__3 = (int)Math.Floor(runner.center.z / 32f);
					_003Cspan_003E5__4 = (int)Math.Ceiling(runner.radius / 32f) + 1;
					_003Cx_003E5__6 = _003Ccx_003E5__2 - _003Cspan_003E5__4;
					goto IL_0277;
					IL_0277:
					if (_003Cx_003E5__6 <= _003Ccx_003E5__2 + _003Cspan_003E5__4)
					{
						_003Cz_003E5__7 = _003Ccz_003E5__3 - _003Cspan_003E5__4;
						goto IL_024d;
					}
					_003C_003Em__Finally1();
					return false;
					IL_01ef:
					_003C_003E2__current = 0;
					_003C_003E1__state = 3;
					return true;
					IL_0234:
					_003Ccell_003E5__8 = null;
					_003Cz_003E5__7++;
					goto IL_024d;
					IL_024d:
					if (_003Cz_003E5__7 <= _003Ccz_003E5__3 + _003Cspan_003E5__4)
					{
						if (runner.sceneObstacles.TryGetValue((_003Cx_003E5__6, _003Cz_003E5__7), out _003Ccell_003E5__8))
						{
							_003Ci_003E5__9 = 0;
							goto IL_021e;
						}
						goto IL_0234;
					}
					_003Cx_003E5__6++;
					goto IL_0277;
					IL_021e:
					if (_003Ci_003E5__9 < _003Ccell_003E5__8.Count)
					{
						Collider collider = _003Ccell_003E5__8[_003Ci_003E5__9];
						if (collider != null && (runner.IndexedCenter(collider) - runner.center).sqrMagnitude <= runner.radius * runner.radius)
						{
							runner.Consider(collider);
							goto IL_01e7;
						}
						goto IL_01ef;
					}
					goto IL_0234;
					IL_01e7:
					if (runner.build != null)
					{
						runner.AdvanceBuild(Stopwatch.GetTimestamp(), 0.4);
						_003C_003E2__current = 0;
						_003C_003E1__state = 2;
						return true;
					}
					goto IL_01ef;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			_003C_003E4__this.CancelBuild();
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<int>.GetEnumerator()
		{
			_003CWarmIndexedNearby_003Ed__127 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CWarmIndexedNearby_003Ed__127(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
		}
	}

	private readonly System.Collections.Generic.Dictionary<IntPtr, IndexShape> indexShapes = new System.Collections.Generic.Dictionary<IntPtr, IndexShape>();

	private const int Layer = 2;

	private const int Bit = 4;

	private readonly System.Collections.Generic.Dictionary<IntPtr, Rock> rocks = new System.Collections.Generic.Dictionary<IntPtr, Rock>();

	private readonly System.Collections.Generic.Dictionary<IntPtr, Car> cars = new System.Collections.Generic.Dictionary<IntPtr, Car>();

	private readonly System.Collections.Generic.Dictionary<IntPtr, float> rejected = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private readonly System.Collections.Generic.Dictionary<(IntPtr, IntPtr), bool> pairs = new System.Collections.Generic.Dictionary<(IntPtr, IntPtr), bool>();

	private Il2CppReferenceArray<Collider>? nearby;

	private Il2CppStructArray<RaycastHit>? groundHits;

	private System.Collections.Generic.IEnumerator<int>? build;

	private Collider? building;

	private Bounds buildBounds;

	private UnityEngine.Quaternion buildRotation;

	private UnityEngine.Vector3 buildScale;

	private int buildScene;

	private bool buildCommitted;

	private readonly System.Collections.Generic.List<Rock> removeRocks = new System.Collections.Generic.List<Rock>();

	private readonly System.Collections.Generic.List<Car> removeCars = new System.Collections.Generic.List<Car>();

	private readonly System.Collections.Generic.List<(VehicleWithWheels V, float Distance)> candidates = new System.Collections.Generic.List<(VehicleWithWheels, float)>();

	private readonly HashSet<IntPtr> selectedCars = new HashSet<IntPtr>();

	[HideFromIl2Cpp]
	private bool MatchesRock(string id, Transform node)
	{
		if (id != "cliff_rock_1b") return RockRules.Standard(id);
		var scene = node.gameObject.scene;
		return RockRules.Iwo(scene.name, indexScene != 0 && indexedScene.isLoaded ? indexedScene.name : null);
	}

	private float next;

	private bool initialized;

	private bool failed;

	private int made;

	private int skipped;

	private System.Collections.Generic.IEnumerator<int>? maintenance;

	private UnityEngine.Vector3 center;

	private UnityEngine.Vector3 lastCenter;

	private float radius;

	private float nextOuterQuery;

	private bool preloading;

	private bool sceneIndexed;

	private bool hadAnchor;

	private int indexScene;

	private Scene indexedScene;

	private readonly System.Collections.Generic.Dictionary<IntPtr, (Collider Source, bool Wood)> classified = new System.Collections.Generic.Dictionary<IntPtr, (Collider, bool)>();

	private readonly System.Collections.Generic.Dictionary<(IntPtr, IntPtr), bool> proxyPairs = new System.Collections.Generic.Dictionary<(IntPtr, IntPtr), bool>();

	private readonly System.Collections.Generic.List<Rock> rockSnapshot = new System.Collections.Generic.List<Rock>();

	private readonly System.Collections.Generic.List<Car> carSnapshot = new System.Collections.Generic.List<Car>();

	private readonly System.Collections.Generic.Dictionary<(int, int), System.Collections.Generic.List<Collider>> sceneObstacles = new System.Collections.Generic.Dictionary<(int, int), System.Collections.Generic.List<Collider>>();

	private readonly System.Collections.Generic.Dictionary<IntPtr, UnityEngine.Vector3> indexedPositions = new System.Collections.Generic.Dictionary<IntPtr, UnityEngine.Vector3>();

	private readonly HashSet<IntPtr> preloadedDisabled = new HashSet<IntPtr>();

	private readonly System.Collections.Generic.Queue<MapPropReference> pendingMapProps = new System.Collections.Generic.Queue<MapPropReference>();

	private readonly HashSet<IntPtr> queuedMapProps = new HashSet<IntPtr>();

	private readonly System.Collections.Generic.Dictionary<IntPtr, (IntPtr Instance, IntPtr Colliders, UnityEngine.Vector3 Position)> scannedMapProps = new System.Collections.Generic.Dictionary<IntPtr, (IntPtr, IntPtr, UnityEngine.Vector3)>();

	private readonly System.Collections.Generic.Queue<Collider> indexMaintenance = new System.Collections.Generic.Queue<Collider>();

	private System.Collections.Generic.IEnumerator<int>? loadingWarmup;

	private IntPtr registryOwner;

	private Il2CppSystem.Collections.Generic.List<MapPropReference>? registryProps;

	private int registryCursor;

	private int registryLimit;

	private bool registryActive;

	private MapPropReference? activeProp;

	private GameObject? activePropObject;

	private Il2CppReferenceArray<MapPropReference.ColliderInfo>? activeColliders;

	private int colliderCursor;

	private (IntPtr Instance, IntPtr Colliders, UnityEngine.Vector3 Position) activeSignature;

	private float nextRegistryScan;

	private float nextLoadingWarmup;

	private float nextIndexMaintenance;

	private bool streamFailed;

	private bool loadingPreparation;

	private int mapReferenceCount;

	private int mapReferencesVisited;

	private int mapUninstantiated;

	private int mapInstancesScanned;

	private int mapIndexAdded;

	private int streamNotifications;

	private int streamQueueOverflows;

	private int registryPasses;

	private int loadingWarmups;

	private int loadingIndexAdds;

	private int runtimeIndexAdds;

	private int preloadPassWaitFrames;

	private int preloadDrained;

	private int streamSteps;

	private int preloadStartedFrame;

	private readonly System.Collections.Generic.Dictionary<IntPtr, TreeRoot> treeRoots = new System.Collections.Generic.Dictionary<IntPtr, TreeRoot>();

	private readonly System.Collections.Generic.Dictionary<IntPtr, float> classificationMisses = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private int treeRootCandidates;

	private int treeRootChecks;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private IndexShape? ReadIndexShape(Collider c)
	{
		if (!ObstacleBounds.TryLocal(c, out var local))
		{
			return null;
		}
		Transform transform = c.transform;
		return new IndexShape
		{
			Source = c,
			Node = transform,
			LocalCenter = local.center,
			Position = transform.position,
			Rotation = transform.rotation,
			Scale = transform.lossyScale
		};
	}

	[HideFromIl2Cpp]
	private void RemoveIndexCell(IntPtr id, UnityEngine.Vector3 old)
	{
		(int, int) key = ((int)Math.Floor(old.x / 32f), (int)Math.Floor(old.z / 32f));
		if (!sceneObstacles.TryGetValue(key, out System.Collections.Generic.List<Collider> value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value[num].Pointer == id)
			{
				value.RemoveAt(num);
			}
		}
		if (value.Count == 0)
		{
			sceneObstacles.Remove(key);
		}
	}

	[HideFromIl2Cpp]
	private void RetireIndexEntry(IntPtr id, UnityEngine.Vector3 old)
	{
		RemoveIndexCell(id, old);
		indexedPositions.Remove(id);
		indexShapes.Remove(id);
		preloadedDisabled.Remove(id);
		classified.Remove(id);
		treeRoots.Remove(id);
		classificationMisses.Remove(id);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void RefreshIndexedTransform(IntPtr id)
	{
		if (!indexShapes.TryGetValue(id, out IndexShape value) || Time.unscaledTime < value.NextCheck)
		{
			return;
		}
		value.NextCheck = Time.unscaledTime + 0.5f;
		if (value.Source == null || value.Node == null)
		{
			RetireIndexEntry(id, indexedPositions[id]);
			return;
		}
		Transform node = value.Node;
		UnityEngine.Vector3 position = node.position;
		UnityEngine.Quaternion rotation = node.rotation;
		UnityEngine.Vector3 lossyScale = node.lossyScale;
		if (position == value.Position && rotation == value.Rotation && lossyScale == value.Scale)
		{
			return;
		}
		value.Position = position;
		value.Rotation = rotation;
		value.Scale = lossyScale;
		UnityEngine.Vector3 vector = node.TransformPoint(value.LocalCenter);
		if (!float.IsFinite(vector.x) || !float.IsFinite(vector.y) || !float.IsFinite(vector.z))
		{
			return;
		}
		UnityEngine.Vector3 vector2 = indexedPositions[id];
		if (!((vector2 - vector).sqrMagnitude <= 0.0001f))
		{
			RemoveIndexCell(id, vector2);
			indexedPositions[id] = vector;
			(int, int) key = ((int)Math.Floor(vector.x / 32f), (int)Math.Floor(vector.z / 32f));
			if (!sceneObstacles.TryGetValue(key, out System.Collections.Generic.List<Collider> value2))
			{
				value2 = (sceneObstacles[key] = new System.Collections.Generic.List<Collider>());
			}
			value2.Add(value.Source);
		}
	}

	[IteratorStateMachine(typeof(_003CMaintainIndex_003Ed__6))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerable<int> MaintainIndex()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CMaintainIndex_003Ed__6(-2)
		{
			_003C_003E4__this = this
		};
	}

	public Runner(IntPtr p)
		: base(p)
	{
	}

	public void Update()
	{
		try
		{
			CampaignPreload.CheckLifetime();
			if (failed || preloading)
			{
				return;
			}
			if (!Plugin.Enabled || ResourcesManager.IsMainMenu)
			{
				if (initialized || maintenance != null || build != null)
				{
					Clear();
				}
				return;
			}
			if (ResourcesManager.isLoadingScene)
			{
				if (indexScene != 0 && indexedScene.isLoaded)
				{
					long timestamp = Stopwatch.GetTimestamp();
					PumpStreamedObstacles(timestamp, 0.35);
					PumpLoadingWarmup(timestamp);
				}
				return;
			}
			EndLoadingWarmup();
			if (indexScene != 0 && !indexedScene.isLoaded)
			{
				Clear();
			}
			if (!Anchor(out center))
			{
				return;
			}
			// No mission-start PreloadScene in FastStart mode: explicitly track the
			// player's live scene so the normal scene-unload Clear() still works.
			if (Plugin.FastStart)
			{
				TrackFastStartScene();
			}
			if (hadAnchor && (center - lastCenter).sqrMagnitude > 100f)
			{
				maintenance?.Dispose();
				maintenance = null;
				CancelBuild();
				next = 0f;
			}
			lastCenter = center;
			hadAnchor = true;
			radius = RockRules.Radius(Plugin.Radius.Value);
			if (!initialized)
			{
				Initialize();
			}
			long timestamp2 = Stopwatch.GetTimestamp();
			PumpStreamedObstacles(timestamp2, 0.2);
			if (maintenance == null && Time.unscaledTime >= next)
			{
				maintenance = MaintenanceSteps();
				next = Time.unscaledTime + 0.12f;
			}
			for (int i = 0; i < 512; i++)
			{
				if (maintenance == null)
				{
					break;
				}
				if (!(Elapsed(timestamp2) < 0.65))
				{
					break;
				}
				if (!maintenance.MoveNext())
				{
					maintenance.Dispose();
					maintenance = null;
					break;
				}
				if (Elapsed(timestamp2) >= 0.65)
				{
					break;
				}
			}
			if (Elapsed(timestamp2) < 1.0)
			{
				AdvanceBuild(timestamp2, 1.0);
			}
		}
		catch (Exception ex)
		{
			failed = true;
			Plugin.Warn("Rock traversal stopped; restoring original contacts: " + ex);
			Clear();
		}
	}

	// FastStart does not call PreloadScene(), so it cannot rely on that method
	// to initialize indexScene/indexedScene. Track an actual game entity only;
	// never use the BepInEx manager's persistent scene for this decision.
	[HideFromIl2Cpp]
	private void TrackFastStartScene()
	{
		PlayerController pc = PlayerController.currentController;
		if (pc == null) return;
		Soldier soldier = pc.ControlledCharacter;
		Vehicle vehicle = soldier != null ? soldier.GetCurrentVehicle() : pc.ControlledVehicle;
		Transform tr = soldier != null ? soldier.transform : vehicle?.transform;
		if (tr == null) return;
		Scene scene = tr.gameObject.scene;
		if (!scene.isLoaded || scene.handle == 0 || scene.name == LoadingScreen2.Scene_MainMenu ||
			scene.name == LoadingScreen2.Scene_Loading || scene.name == LoadingScreen2.Scene_MapEditor)
			return;
		if (indexScene == scene.handle) return;
		Clear(); // restores any contacts/ramp proxies from the previous scene
		indexScene = scene.handle;
		indexedScene = scene;
		Plugin.Info("ROCK FASTSTART: live scene=" + scene.name + "; using nearby incremental indexing; no blocking world scan.");
	}

	private static double Elapsed(long start)
	{
		return (double)(Stopwatch.GetTimestamp() - start) * 1000.0 / (double)Stopwatch.Frequency;
	}

	private static bool Anchor(out UnityEngine.Vector3 position)
	{
		PlayerController currentController = PlayerController.currentController;
		Soldier soldier = currentController?.ControlledCharacter;
		Vehicle vehicle = ((soldier != null) ? soldier.GetCurrentVehicle() : currentController?.ControlledVehicle);
		Transform transform = ((vehicle != null) ? vehicle.transform : ((soldier != null) ? soldier.transform : (ResourcesManager.mainCamera ?? Camera.main)?.transform));
		position = ((transform != null) ? transform.position : UnityEngine.Vector3.zero);
		return transform != null;
	}

	[IteratorStateMachine(typeof(_003CMaintenanceSteps_003Ed__55))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerator<int> MaintenanceSteps()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CMaintenanceSteps_003Ed__55(0)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void MaintainRock(Rock r)
	{
		if (r.Source == null || (treeRoots.TryGetValue(r.Id, out TreeRoot value) && !TreeDestroyed(value)) || !r.Source.enabled || !r.Source.gameObject.activeInHierarchy || (r.Source.bounds.center - r.Position).sqrMagnitude > 0.01f || (r.Source.bounds.size - r.Size).sqrMagnitude > 0.01f || (r.Wood && (!Settled(r.Source) || UnityEngine.Quaternion.Angle(r.Rotation, r.Source.transform.rotation) > 1f)))
		{
			RemoveRock(r);
		}
		else if ((r.Position - center).sqrMagnitude <= (radius + 15f) * (radius + 15f))
		{
			r.LastNear = Time.unscaledTime;
		}
		else if (Time.unscaledTime - r.LastNear > 60f)
		{
			RemoveRock(r);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private int QueryNearby(float range)
	{
		if (nearby == null)
		{
			nearby = new Il2CppReferenceArray<Collider>(4096L);
		}
		return Physics.OverlapSphereNonAlloc(center, range, nearby, -5, QueryTriggerInteraction.Ignore);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private bool Classify(Collider c, out bool wood)
	{
		IntPtr pointer = c.Pointer;
		if (treeRoots.TryGetValue(pointer, out TreeRoot value))
		{
			wood = TreeDestroyed(value);
			return wood;
		}
		if (classified.TryGetValue(pointer, out (Collider, bool) value2) && value2.Item1 == c)
		{
			wood = value2.Item2;
			return true;
		}
		wood = false;
		if (classificationMisses.TryGetValue(pointer, out var value3) && Time.unscaledTime < value3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		Transform parent = c.transform;
		while (parent != null)
		{
			string text = parent.name;
			if (ObstacleNames.IsWood(text))
			{
				wood = true;
				break;
			}
			string text2;
			if (!text.EndsWith("(Clone)", StringComparison.Ordinal))
			{
				text2 = text;
			}
			else
			{
				string text3 = text;
				text2 = text3.Substring(0, text3.Length - 7).TrimEnd();
			}
			string text4 = text2;
			if (MatchesRock(text4, parent))
			{
				flag = true;
				break;
			}
			if (++num >= 5)
			{
				break;
			}
			parent = parent.parent;
		}
		if (!wood && !flag)
		{
			if (FindTreeRoot(c, out wood))
			{
				return wood;
			}
			if (classificationMisses.Count < 65536)
			{
				classificationMisses[pointer] = Time.unscaledTime + 30f;
			}
			return false;
		}
		if (classified.Count < 32768)
		{
			classified[pointer] = (c, wood);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void Consider(Collider? c)
	{
		if (build != null || c == null || !c.enabled || !c.gameObject.activeInHierarchy || c.isTrigger || rocks.ContainsKey(c.Pointer) || (!treeRoots.ContainsKey(c.Pointer) && rejected.TryGetValue(c.Pointer, out var value) && value > Time.unscaledTime) || !Classify(c, out var wood) || (wood ? (!Settled(c)) : (c.attachedRigidbody != null)))
		{
			return;
		}
		if (rocks.Count >= 72 || rocks.Values.Sum((Rock r) => r.Meshes.Count) >= 128)
		{
			Rock rock = null;
			float num = 0f;
			foreach (Rock value2 in rocks.Values)
			{
				float sqrMagnitude = (value2.Position - center).sqrMagnitude;
				if (sqrMagnitude > num && sqrMagnitude > (radius + 15f) * (radius + 15f))
				{
					rock = value2;
					num = sqrMagnitude;
				}
			}
			if (rock == null)
			{
				return;
			}
			RemoveRock(rock);
		}
		building = c;
		buildBounds = c.bounds;
		buildRotation = c.transform.rotation;
		buildScale = c.transform.lossyScale;
		buildScene = c.gameObject.scene.handle;
		buildCommitted = false;
		build = BuildSteps(c, wood);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void BindContacts(Car car, Rock rock)
	{
		if (car.Owner == null || rock.Source == null)
		{
			return;
		}
		bool flag = (car.Owner.transform.position - rock.Position).sqrMagnitude <= 1225f;
		bool flag2 = rock.EscapeCars.Contains(car.Id);
		if (!flag2 && rock.BoundCars.Contains(car.Id))
		{
			return;
		}
		if (flag2 && !InsideFootprint(car, rock))
		{
			rock.EscapeCars.Remove(car.Id);
			flag2 = false;
		}
		if (!flag && !flag2)
		{
			return;
		}
		foreach (var part in car.Parts)
		{
			if (part.C == null)
			{
				continue;
			}
			(IntPtr, IntPtr) key = (rock.Id, part.C.Pointer);
			if (flag && rock.IgnoreOriginal && !pairs.ContainsKey(key))
			{
				pairs[key] = Physics.GetIgnoreCollision(rock.Source, part.C);
				Physics.IgnoreCollision(rock.Source, part.C, ignore: true);
			}
			foreach (Collider proxy in rock.Proxies)
			{
				(IntPtr, IntPtr) key2 = (proxy.Pointer, part.C.Pointer);
				bool value;
				if (flag2 && rock.Lowered.Contains(proxy.Pointer) && !proxyPairs.ContainsKey(key2))
				{
					proxyPairs[key2] = Physics.GetIgnoreCollision(proxy, part.C);
					Physics.IgnoreCollision(proxy, part.C, ignore: true);
				}
				else if (!flag2 && proxyPairs.Remove(key2, out value))
				{
					Physics.IgnoreCollision(proxy, part.C, value);
				}
			}
		}
		if (flag)
		{
			rock.BoundCars.Add(car.Id);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private static bool InsideFootprint(Car car, Rock rock)
	{
		foreach (Bounds footprint in rock.Footprints)
		{
			foreach (var part in car.Parts)
			{
				if (part.C != null && part.C.enabled && footprint.Intersects(part.C.bounds))
				{
					return true;
				}
			}
		}
		return false;
	}

	private UnityEngine.Vector3 IndexedCenter(Collider c)
	{
		if (!indexedPositions.TryGetValue(c.Pointer, out var value))
		{
			return c.transform.position;
		}
		return value;
	}

	[HideFromIl2Cpp]
	private bool IndexObstacle(Collider? c)
	{
		if (c == null)
		{
			return false;
		}
		if (indexedPositions.ContainsKey(c.Pointer))
		{
			RefreshIndexedTransform(c.Pointer);
			return false;
		}
		if (indexedPositions.Count >= 32768 || c.isTrigger)
		{
			return false;
		}
		if (!Classify(c, out var _) && !treeRoots.ContainsKey(c.Pointer))
		{
			return false;
		}
		IndexShape indexShape = ReadIndexShape(c);
		if (indexShape == null)
		{
			return false;
		}
		UnityEngine.Vector3 value = indexShape.Node.TransformPoint(indexShape.LocalCenter);
		if (!float.IsFinite(value.x) || !float.IsFinite(value.y) || !float.IsFinite(value.z))
		{
			return false;
		}
		(int, int) key = ((int)Math.Floor(value.x / 32f), (int)Math.Floor(value.z / 32f));
		if (!sceneObstacles.TryGetValue(key, out System.Collections.Generic.List<Collider> value2))
		{
			value2 = (sceneObstacles[key] = new System.Collections.Generic.List<Collider>());
		}
		if (preloading || ResourcesManager.isLoadingScene)
		{
			loadingIndexAdds++;
		}
		else
		{
			runtimeIndexAdds++;
		}
		value2.Add(c);
		indexedPositions.Add(c.Pointer, value);
		indexShapes.Add(c.Pointer, indexShape);
		indexMaintenance.Enqueue(c);
		if (!preloading)
		{
			sceneIndexed = true;
		}
		if (!c.enabled || !c.gameObject.activeInHierarchy)
		{
			preloadedDisabled.Add(c.Pointer);
		}
		return true;
	}

	[IteratorStateMachine(typeof(_003CPreloadScene_003Ed__64))]
	[HideFromIl2Cpp]
	internal System.Collections.Generic.IEnumerator<int> PreloadScene(Scene scene)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CPreloadScene_003Ed__64(0)
		{
			_003C_003E4__this = this,
			scene = scene
		};
	}

	[HideFromIl2Cpp]
	private bool BuildValid()
	{
		Collider collider = building;
		if (!Plugin.Enabled || ResourcesManager.IsMainMenu || (ResourcesManager.isLoadingScene && !preloading && !loadingPreparation) || collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy || collider.gameObject.scene.handle != buildScene)
		{
			return false;
		}
		if (treeRoots.TryGetValue(collider.Pointer, out TreeRoot value) && !TreeDestroyed(value))
		{
			return false;
		}
		Bounds bounds = collider.bounds;
		Transform transform = collider.transform;
		if ((bounds.center - buildBounds.center).sqrMagnitude > 1E-06f || (bounds.size - buildBounds.size).sqrMagnitude > 1E-06f || UnityEngine.Quaternion.Angle(transform.rotation, buildRotation) > 0.05f || (transform.lossyScale - buildScale).sqrMagnitude > 1E-06f || !Settled(collider))
		{
			return false;
		}
		float num = RockRules.Radius(Plugin.Radius.Value);
		if (Anchor(out var position))
		{
			return (position - bounds.center).sqrMagnitude <= num * num;
		}
		return false;
	}

	[HideFromIl2Cpp]
	private void CancelBuild()
	{
		System.Collections.Generic.IEnumerator<int> enumerator = build;
		build = null;
		try
		{
			enumerator?.Dispose();
		}
		finally
		{
			building = null;
		}
	}

	[HideFromIl2Cpp]
	private void AdvanceBuild(long start, double budget)
	{
		if (build == null || failed)
		{
			return;
		}
		try
		{
			if (!BuildValid())
			{
				CancelBuild();
				return;
			}
			for (int i = 0; i < 16; i++)
			{
				if (!build.MoveNext())
				{
					if (!buildCommitted && building != null)
					{
						rejected[building.Pointer] = Time.unscaledTime + 2f;
						skipped++;
					}
					CancelBuild();
					break;
				}
				if ((double)(Stopwatch.GetTimestamp() - start) * 1000.0 / (double)Stopwatch.Frequency >= budget)
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			failed = true;
			Plugin.Warn("Rock build stopped; original contacts retained: " + ex);
			Clear();
		}
	}

	private void Initialize()
	{
		if (((uint)ResourcesManager.bulletMask.value & 4u) != 0 || ((uint)ResourcesManager.visionMask.value & 4u) != 0)
		{
			throw new InvalidOperationException("Game bullet/vision mask includes Ignore Raycast layer; trial stopped to preserve cover.");
		}
		initialized = true;
		Plugin.Info("ROCK RAMPS: Ignore Raycast surfaces; per-collider contact overrides allow nearby vehicles only; game query masks untouched; lowered 0.15m rock surfaces; clusters split into disconnected mesh islands.");
	}

	[HideFromIl2Cpp]
	private bool IsRock(Transform t)
	{
		int num = 0;
		while (t != null && num < 5)
		{
			string text = t.name.Replace("(Clone)", "").Trim();
			if (MatchesRock(text, t))
			{
				return true;
			}
			num++;
			t = t.parent;
		}
		return false;
	}

	private static bool IsWood(Transform t)
	{
		int num = 0;
		while (t != null && num < 5)
		{
			if (ObstacleNames.IsWood(t.name))
			{
				return true;
			}
			num++;
			t = t.parent;
		}
		return false;
	}

	private static bool MayBecomeWood(Transform t)
	{
		int num = 0;
		while (t != null && num < 5)
		{
			string text = t.name;
			if (text.Contains("tree", StringComparison.OrdinalIgnoreCase) || text.Contains("stump", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			num++;
			t = t.parent;
		}
		return false;
	}

	private static bool Settled(Collider c)
	{
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic)
		{
			return attachedRigidbody.IsSleeping();
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Ground(UnityEngine.Vector3 at, out float y)
	{
		y = 0f;
		if (groundHits == null)
		{
			groundHits = new Il2CppStructArray<RaycastHit>(32L);
		}
		int layerMask = ResourcesManager.terrainOnlyMask.value & -5;
		int num;
		while (true)
		{
			num = Physics.RaycastNonAlloc(at + UnityEngine.Vector3.up * 20f, UnityEngine.Vector3.down, groundHits, 50f, layerMask, QueryTriggerInteraction.Ignore);
			if (num < groundHits.Length || groundHits.Length >= 256)
			{
				break;
			}
			groundHits = new Il2CppStructArray<RaycastHit>(groundHits.Length * 2);
		}
		Il2CppStructArray<RaycastHit> il2CppStructArray = ((num == groundHits.Length) ? Physics.RaycastAll(at + UnityEngine.Vector3.up * 20f, UnityEngine.Vector3.down, 50f, layerMask, QueryTriggerInteraction.Ignore) : null);
		if (il2CppStructArray != null)
		{
			num = il2CppStructArray.Length;
		}
		float num2 = float.MaxValue;
		Collider collider = null;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = il2CppStructArray?[i] ?? groundHits[i];
			Collider collider2 = raycastHit.collider;
			if (float.IsFinite(raycastHit.distance) && float.IsFinite(raycastHit.point.y) && float.IsFinite(raycastHit.normal.y) && !(collider2 == null) && !(collider2.attachedRigidbody != null) && !(raycastHit.distance >= num2) && !(raycastHit.normal.y <= 0.25f) && !IsRock(collider2.transform) && !IsWood(collider2.transform))
			{
				num2 = raycastHit.distance;
				y = raycastHit.point.y;
				collider = collider2;
			}
		}
		return collider != null;
	}

	[IteratorStateMachine(typeof(_003CBuildSteps_003Ed__74))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerator<int> BuildSteps(Collider c, bool wood)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuildSteps_003Ed__74(0)
		{
			_003C_003E4__this = this,
			c = c,
			wood = wood
		};
	}

	[IteratorStateMachine(typeof(_003CRefreshCarsSteps_003Ed__75))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerable<int> RefreshCarsSteps(UnityEngine.Vector3 center, float radius)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRefreshCarsSteps_003Ed__75(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__center = center,
			_003C_003E3__radius = radius
		};
	}

	[HideFromIl2Cpp]
	private void RestorePair(Rock rock, Collider part)
	{
		if (part == null)
		{
			return;
		}
		foreach (Collider proxy in rock.Proxies)
		{
			if (proxy != null && proxyPairs.Remove((proxy.Pointer, part.Pointer), out var value))
			{
				Physics.IgnoreCollision(proxy, part, value);
			}
		}
		if (pairs.Remove((rock.Id, part.Pointer), out var value2) && rock.Source != null && part != null)
		{
			Physics.IgnoreCollision(rock.Source, part, value2);
		}
	}

	[HideFromIl2Cpp]
	private void RemoveCar(Car row)
	{
		foreach (var p in row.Parts)
		{
			foreach (Rock r in rocks.Values)
			{
				TryCleanup(delegate
				{
					RestorePair(r, p.C);
				});
			}
			TryCleanup(delegate
			{
				if (!(p.C == null))
				{
					p.C.includeLayers = (p.C.includeLayers.value & -5) | (p.Include & 4);
					p.C.excludeLayers = (p.C.excludeLayers.value & -5) | (p.Exclude & 4);
					if (p.C.layerOverridePriority == Math.Max(p.Priority, 1))
					{
						p.C.layerOverridePriority = p.Priority;
					}
				}
			});
		}
		foreach (Rock value in rocks.Values)
		{
			value.BoundCars.Remove(row.Id);
			value.EscapeCars.Remove(row.Id);
		}
		cars.Remove(row.Id);
	}

	[HideFromIl2Cpp]
	private void RemoveRock(Rock r)
	{
		Rock r2 = r;
		foreach (Car value in cars.Values)
		{
			foreach (var p in value.Parts)
			{
				TryCleanup(delegate
				{
					RestorePair(r2, p.C);
				});
			}
		}
		rocks.Remove(r2.Id);
		TryCleanup(delegate
		{
			if (r2.Go != null)
			{
				r2.Go.SetActive(value: false);
				UnityEngine.Object.Destroy(r2.Go);
			}
		});
		foreach (Mesh mesh in r2.Meshes)
		{
			TryCleanup(delegate
			{
				if (mesh != null)
				{
					UnityEngine.Object.Destroy(mesh);
				}
			});
		}
	}

	public void Clear()
	{
		maintenance?.Dispose();
		maintenance = null;
		ClearStreamedObstacles();
		ClearTreeRemnants();
		TryCleanup(CancelBuild);
		foreach (Rock r2 in rocks.Values)
		{
			TryCleanup(delegate
			{
				if (r2.Go != null)
				{
					r2.Go.SetActive(value: false);
				}
			});
		}
		Car[] array = cars.Values.ToArray();
		foreach (Car row in array)
		{
			TryCleanup(delegate
			{
				RemoveCar(row);
			});
		}
		Rock[] array2 = rocks.Values.ToArray();
		foreach (Rock r in array2)
		{
			TryCleanup(delegate
			{
				RemoveRock(r);
			});
		}
		cars.Clear();
		rocks.Clear();
		pairs.Clear();
		rejected.Clear();
		proxyPairs.Clear();
		classified.Clear();
		sceneObstacles.Clear();
		indexedPositions.Clear();
		preloadedDisabled.Clear();
		sceneIndexed = false;
		indexScene = 0;
		nextOuterQuery = 0f;
		preloading = false;
		hadAnchor = false;
		initialized = false;
	}

	private static void TryCleanup(Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			Plugin.Warn("ROCK RAMPS cleanup: " + ex.Message);
		}
	}

	public void OnDestroy()
	{
		Clear();
	}

	[HideFromIl2Cpp]
	internal void QueueMapProp(MapPropReference prop)
	{
		if (prop == null || failed || streamFailed)
		{
			return;
		}
		streamNotifications++;
		if (!queuedMapProps.Contains(prop.Pointer))
		{
			if (pendingMapProps.Count >= 8192)
			{
				streamQueueOverflows++;
				nextRegistryScan = 0f;
			}
			else
			{
				queuedMapProps.Add(prop.Pointer);
				pendingMapProps.Enqueue(prop);
			}
		}
	}

	[HideFromIl2Cpp]
	private void BeginMapProp(MapPropReference prop)
	{
		if (prop == null || prop.removed)
		{
			return;
		}
		GameObject prop_instance = prop.prop_instance;
		Il2CppReferenceArray<MapPropReference.ColliderInfo> colliders = prop.colliders;
		if (prop_instance == null || colliders == null)
		{
			return;
		}
		(IntPtr, IntPtr, UnityEngine.Vector3) tuple = (prop_instance.Pointer, colliders.Pointer, prop.position);
		if (scannedMapProps.TryGetValue(prop.Pointer, out (IntPtr, IntPtr, UnityEngine.Vector3) value))
		{
			(IntPtr, IntPtr, UnityEngine.Vector3) tuple2 = value;
			(IntPtr, IntPtr, UnityEngine.Vector3) tuple3 = tuple;
			if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2 && tuple2.Item3 == tuple3.Item3)
			{
				return;
			}
		}
		activeProp = prop;
		activePropObject = prop_instance;
		activeColliders = colliders;
		activeSignature = tuple;
		colliderCursor = 0;
		mapInstancesScanned++;
	}

	[HideFromIl2Cpp]
	private void BeginRegistryScan()
	{
		PropsInstancesManager map = MapPropDatabase.map;
		if (map == null)
		{
			nextRegistryScan = Time.unscaledTime + 5f;
			return;
		}
		if (registryOwner != map.Pointer)
		{
			scannedMapProps.Clear();
			registryOwner = map.Pointer;
		}
		registryProps = map.props;
		if (registryProps != null)
		{
			registryLimit = registryProps.Count;
			registryCursor = 0;
			registryActive = true;
			mapReferenceCount = registryLimit;
			mapReferencesVisited = (mapUninstantiated = 0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private bool StepStreamedObstacle(bool allowRegistry)
	{
		streamSteps++;
		if (activeProp != null)
		{
			if (activePropObject != null && activeColliders != null && colliderCursor < activeColliders.Length)
			{
				MapPropReference.ColliderInfo colliderInfo = activeColliders[colliderCursor++];
				if (colliderInfo != null && IndexObstacle(colliderInfo.collider))
				{
					mapIndexAdded++;
				}
				return true;
			}
			if (activePropObject != null && scannedMapProps.Count < 65536)
			{
				scannedMapProps[activeProp.Pointer] = activeSignature;
			}
			activeProp = null;
			activePropObject = null;
			activeColliders = null;
			return true;
		}
		if (pendingMapProps.Count > 0)
		{
			MapPropReference mapPropReference = pendingMapProps.Dequeue();
			queuedMapProps.Remove(mapPropReference.Pointer);
			BeginMapProp(mapPropReference);
			return true;
		}
		if (!allowRegistry || !registryActive)
		{
			return false;
		}
		if (registryProps == null || registryCursor >= registryLimit || registryCursor >= registryProps.Count)
		{
			registryActive = false;
			registryProps = null;
			registryPasses++;
			nextRegistryScan = Time.unscaledTime + (float)(StreamedProps.EventsReady ? 120 : 15);
			return false;
		}
		MapPropReference mapPropReference2 = registryProps[registryCursor++];
		mapReferencesVisited++;
		if (mapPropReference2 != null && !mapPropReference2.removed)
		{
			if (mapPropReference2.prop_instance == null)
			{
				mapUninstantiated++;
			}
			else
			{
				BeginMapProp(mapPropReference2);
			}
		}
		return true;
	}

	[IteratorStateMachine(typeof(_003CScanMapRegistry_003Ed__121))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerable<int> ScanMapRegistry()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CScanMapRegistry_003Ed__121(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void PumpStreamedObstacles(long frameStart, double budget)
	{
		if (streamFailed)
		{
			return;
		}
		try
		{
			if (!registryActive && Time.unscaledTime >= nextRegistryScan)
			{
				BeginRegistryScan();
			}
			int num = ((preloading || ResourcesManager.isLoadingScene) ? 256 : 32);
			for (int i = 0; i < num; i++)
			{
				if (!(Elapsed(frameStart) < budget))
				{
					break;
				}
				if (!StepStreamedObstacle(allowRegistry: true))
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			activeProp = null;
			activePropObject = null;
			activeColliders = null;
			registryProps = null;
			registryActive = false;
			streamFailed = true;
			pendingMapProps.Clear();
			queuedMapProps.Clear();
			Plugin.Warn("Map-prop index paused; nearby fallback retained: " + ex.Message);
		}
	}

	[IteratorStateMachine(typeof(_003CCompleteMapPreload_003Ed__123))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerable<int> CompleteMapPreload()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCompleteMapPreload_003Ed__123(-2)
		{
			_003C_003E4__this = this
		};
	}

	[HideFromIl2Cpp]
	private void ClearStreamedObstacles()
	{
		EndLoadingWarmup();
		activeProp = null;
		activePropObject = null;
		activeColliders = null;
		registryProps = null;
		registryActive = false;
		pendingMapProps.Clear();
		queuedMapProps.Clear();
		scannedMapProps.Clear();
		indexMaintenance.Clear();
		indexShapes.Clear();
		registryOwner = IntPtr.Zero;
		nextRegistryScan = (nextLoadingWarmup = (nextIndexMaintenance = 0f));
		streamFailed = false;
		mapReferenceCount = (mapReferencesVisited = (mapUninstantiated = (mapInstancesScanned = (mapIndexAdded = (streamNotifications = (streamQueueOverflows = (registryPasses = (loadingWarmups = (loadingIndexAdds = (runtimeIndexAdds = (preloadPassWaitFrames = (preloadDrained = (streamSteps = 0)))))))))))));
	}

	[HideFromIl2Cpp]
	private void EndLoadingWarmup()
	{
		loadingWarmup?.Dispose();
		loadingWarmup = null;
		loadingPreparation = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private void PumpLoadingWarmup(long frameStart)
	{
		if (!initialized || indexedPositions.Count == 0)
		{
			return;
		}
		if (loadingWarmup == null)
		{
			if (Time.unscaledTime < nextLoadingWarmup || !Anchor(out center))
			{
				return;
			}
			radius = RockRules.Radius(Plugin.Radius.Value);
			loadingWarmup = WarmIndexedNearby().GetEnumerator();
		}
		loadingPreparation = true;
		try
		{
			for (int i = 0; i < 128; i++)
			{
				if (!(Elapsed(frameStart) < 1.0))
				{
					break;
				}
				if (!loadingWarmup.MoveNext())
				{
					EndLoadingWarmup();
					nextLoadingWarmup = Time.unscaledTime + 0.25f;
					loadingWarmups++;
					break;
				}
			}
		}
		finally
		{
			loadingPreparation = false;
		}
	}

	[IteratorStateMachine(typeof(_003CWarmIndexedNearby_003Ed__127))]
	[HideFromIl2Cpp]
	private System.Collections.Generic.IEnumerable<int> WarmIndexedNearby()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CWarmIndexedNearby_003Ed__127(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[HideFromIl2Cpp]
	private bool TreeDestroyed(TreeRoot entry)
	{
		treeRootChecks++;
		if (entry.Source != null && entry.Owner != null && entry.LastPhase > 0)
		{
			return entry.Owner.phase >= entry.LastPhase;
		}
		return false;
	}

	[HideFromIl2Cpp]
	private bool FindTreeRoot(Collider c, out bool wood)
	{
		wood = false;
		DestructibleBuildingPhased componentInParent = c.GetComponentInParent<DestructibleBuildingPhased>();
		if (componentInParent == null || !ObstacleNames.IsWood(componentInParent.onPhaseChangeEffect ?? ""))
		{
			return false;
		}
		Il2CppReferenceArray<BuildingStatus> statusPhases = componentInParent.statusPhases;
		if (statusPhases == null || statusPhases.Length < 2)
		{
			return false;
		}
		TreeRoot treeRoot = new TreeRoot
		{
			Source = c,
			Owner = componentInParent,
			LastPhase = statusPhases.Length - 1
		};
		if (treeRoots.Count < 32768)
		{
			treeRoots[c.Pointer] = treeRoot;
			treeRootCandidates++;
		}
		wood = TreeDestroyed(treeRoot);
		return true;
	}

	[HideFromIl2Cpp]
	private void ClearTreeRemnants()
	{
		treeRoots.Clear();
		classificationMisses.Clear();
		treeRootCandidates = (treeRootChecks = 0);
	}
}
