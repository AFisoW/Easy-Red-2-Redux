using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace ER2RockTraversal;

internal static class RampGeometry
{
	internal sealed record Surface(Vector3[] Vertices, int[] Triangles);

	[CompilerGenerated]
	private sealed class _003CCreateSteps_003Ed__6 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private float[] ground;

		public float[] _003C_003E3__ground;

		private Vector3[] samples;

		public Vector3[] _003C_003E3__samples;

		private float rise;

		public float _003C_003E3__rise;

		private float? heightCap;

		public float? _003C_003E3__heightCap;

		private float halfX;

		public float _003C_003E3__halfX;

		private float halfZ;

		public float _003C_003E3__halfZ;

		private Action<Surface> complete;

		public Action<Surface> _003C_003E3__complete;

		private float _003Csx_003E5__2;

		private float _003Csz_003E5__3;

		private int _003Cnx_003E5__4;

		private int _003Cnz_003E5__5;

		private Vector3[] _003Cvertices_003E5__6;

		private int _003Cz_003E5__7;

		private int _003Cx_003E5__8;

		int IEnumerator<int>.Current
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
		public _003CCreateSteps_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cvertices_003E5__6 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_03ea;
			}
			_003C_003E1__state = -1;
			if (ground.Length != 4 || samples.Length == 0 || !float.IsFinite(rise) || rise < 0.12f || rise > 2f)
			{
				throw new ArgumentException("Invalid rock geometry.");
			}
			if (ground.Any((float y) => !float.IsFinite(y) || MathF.Abs(y) > 2.4f) || samples.Any((Vector3 p) => !float.IsFinite(p.X) || !float.IsFinite(p.Y) || !float.IsFinite(p.Z)))
			{
				throw new ArgumentException("Invalid terrain or sample heights.");
			}
			if (heightCap.HasValue)
			{
				float valueOrDefault = heightCap.GetValueOrDefault();
				if (!float.IsFinite(valueOrDefault) || valueOrDefault <= 0f || valueOrDefault > 0.3f)
				{
					throw new ArgumentException("Invalid vehicle collision height.");
				}
			}
			_003Csx_003E5__2 = halfX + Run(heightCap.GetValueOrDefault(rise));
			_003Csz_003E5__3 = halfZ + Run(heightCap.GetValueOrDefault(rise));
			_003Cnx_003E5__4 = Math.Clamp((int)MathF.Ceiling(_003Csx_003E5__2 * 2f / 0.5f), 4, 24);
			_003Cnz_003E5__5 = Math.Clamp((int)MathF.Ceiling(_003Csz_003E5__3 * 2f / 0.5f), 4, 24);
			_003Cvertices_003E5__6 = new Vector3[(_003Cnx_003E5__4 + 1) * (_003Cnz_003E5__5 + 1)];
			_003Cz_003E5__7 = 0;
			goto IL_041f;
			IL_041f:
			if (_003Cz_003E5__7 <= _003Cnz_003E5__5)
			{
				_003Cx_003E5__8 = 0;
				goto IL_03fc;
			}
			int[] array = new int[_003Cnx_003E5__4 * _003Cnz_003E5__5 * 6];
			int num2 = 0;
			for (int i = 0; i < _003Cnz_003E5__5; i++)
			{
				for (int j = 0; j < _003Cnx_003E5__4; j++)
				{
					int num3 = i * (_003Cnx_003E5__4 + 1) + j;
					int num4 = num3 + 1;
					int num5 = num3 + _003Cnx_003E5__4 + 1;
					int num6 = num5 + 1;
					array[num2++] = num3;
					array[num2++] = num5;
					array[num2++] = num4;
					array[num2++] = num4;
					array[num2++] = num5;
					array[num2++] = num6;
				}
			}
			complete(new Surface(_003Cvertices_003E5__6, array));
			return false;
			IL_03fc:
			if (_003Cx_003E5__8 <= _003Cnx_003E5__4)
			{
				float num7 = (float)_003Cx_003E5__8 / (float)_003Cnx_003E5__4;
				float num8 = (float)_003Cz_003E5__7 / (float)_003Cnz_003E5__5;
				float num9 = (num7 * 2f - 1f) * _003Csx_003E5__2;
				float num10 = (num8 * 2f - 1f) * _003Csz_003E5__3;
				float num11 = ground[0] * (1f - num7) + ground[1] * num7;
				float num12 = ground[3] * (1f - num7) + ground[2] * num7;
				float num13 = num11 * (1f - num8) + num12 * num8;
				float num14 = (ground[0] + ground[1] + ground[2] + ground[3]) * 0.25f;
				num13 -= num14 * 16f * num7 * (1f - num7) * num8 * (1f - num8);
				float num15 = num13 - 0.06f;
				Vector3[] array2 = samples;
				for (int k = 0; k < array2.Length; k++)
				{
					Vector3 vector = array2[k];
					float num16 = num9 - vector.X;
					float num17 = num10 - vector.Z;
					float num18 = MathF.Sqrt(num16 * num16 + num17 * num17 + 0.04f) - 0.2f;
					num15 = MathF.Max(num15, vector.Y + 0.03f - 0.7f * num18);
				}
				float num19 = MathF.Min(_003Csx_003E5__2 - MathF.Abs(num9), _003Csz_003E5__3 - MathF.Abs(num10));
				if (num19 < 0.25f)
				{
					num15 = num13 - 0.06f + (num15 - num13 + 0.06f) * Math.Clamp(num19 / 0.25f, 0f, 1f);
				}
				_003Cvertices_003E5__6[_003Cz_003E5__7 * (_003Cnx_003E5__4 + 1) + _003Cx_003E5__8] = new Vector3(num9, num15, num10);
				if ((_003Cz_003E5__7 * (_003Cnx_003E5__4 + 1) + _003Cx_003E5__8) % 8 == 7)
				{
					_003C_003E2__current = 0;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_03ea;
			}
			_003Cz_003E5__7++;
			goto IL_041f;
			IL_03ea:
			_003Cx_003E5__8++;
			goto IL_03fc;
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
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			_003CCreateSteps_003Ed__6 _003CCreateSteps_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CCreateSteps_003Ed__ = this;
			}
			else
			{
				_003CCreateSteps_003Ed__ = new _003CCreateSteps_003Ed__6(0);
			}
			_003CCreateSteps_003Ed__.halfX = _003C_003E3__halfX;
			_003CCreateSteps_003Ed__.halfZ = _003C_003E3__halfZ;
			_003CCreateSteps_003Ed__.rise = _003C_003E3__rise;
			_003CCreateSteps_003Ed__.ground = _003C_003E3__ground;
			_003CCreateSteps_003Ed__.samples = _003C_003E3__samples;
			_003CCreateSteps_003Ed__.heightCap = _003C_003E3__heightCap;
			_003CCreateSteps_003Ed__.complete = _003C_003E3__complete;
			return _003CCreateSteps_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<int>)this).GetEnumerator();
		}
	}

	internal const float Slope = 0.7f;

	internal const float VehicleHeight = 0.15f;

	internal static float Run(float rise)
	{
		return MathF.Max(0.65f, (rise + 0.03f) / 0.7f + 0.35f);
	}

	internal static (float X, float Z) Corner(int i)
	{
		bool flag = ((i == 0 || i == 3) ? true : false);
		return (X: (!flag) ? 1 : (-1), Z: (i >= 2) ? 1 : (-1));
	}

	internal static Surface Create(float halfX, float halfZ, float rise, float[] ground, Vector3[] samples, float? heightCap = null)
	{
		Surface result = null;
		foreach (int item in CreateSteps(halfX, halfZ, rise, ground, samples, heightCap, delegate(Surface s)
		{
			result = s;
		}))
		{
			_ = item;
		}
		return result;
	}

	[IteratorStateMachine(typeof(_003CCreateSteps_003Ed__6))]
	internal static IEnumerable<int> CreateSteps(float halfX, float halfZ, float rise, float[] ground, Vector3[] samples, float? heightCap, Action<Surface> complete)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreateSteps_003Ed__6(-2)
		{
			_003C_003E3__halfX = halfX,
			_003C_003E3__halfZ = halfZ,
			_003C_003E3__rise = rise,
			_003C_003E3__ground = ground,
			_003C_003E3__samples = samples,
			_003C_003E3__heightCap = heightCap,
			_003C_003E3__complete = complete
		};
	}

	internal static Surface ClipToGround(Surface source, float[] terrain, float cap)
	{
		if (terrain.Length != source.Vertices.Length || terrain.Any((float y) => !float.IsFinite(y)) || !float.IsFinite(cap) || cap <= 0f || cap > 0.3f)
		{
			throw new ArgumentException("Invalid ground clipping data.");
		}
		float num = source.Vertices.Max((Vector3 v) => MathF.Abs(v.X));
		float num2 = source.Vertices.Max((Vector3 v) => MathF.Abs(v.Z));
		Vector3[] array = new Vector3[source.Vertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = source.Vertices[i];
			float num3 = terrain[i] - 0.06f;
			float num4 = Math.Clamp(vector.Y, num3, terrain[i] + cap);
			float num5 = Math.Clamp(MathF.Min(num - MathF.Abs(vector.X), num2 - MathF.Abs(vector.Z)) / 0.4f, 0f, 1f);
			array[i] = new Vector3(vector.X, num3 + (num4 - num3) * num5, vector.Z);
		}
		return new Surface(array, source.Triangles);
	}
}
