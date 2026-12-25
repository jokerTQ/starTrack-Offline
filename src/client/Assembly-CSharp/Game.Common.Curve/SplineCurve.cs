using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Curve
{
	public sealed class SplineCurve : CurveBase
	{
		private static readonly int _SAMPLING_FACTOR = 60;

		private Vector3[] _controlNodes;

		public SplineCurve(IList<Vector3> nodes)
			: base(nodes)
		{
		}

		public SplineCurve(IList<Vector4> nodes, bool constantSpeed)
			: base(nodes, constantSpeed)
		{
		}

		protected override void OnCreate()
		{
			InitControlNodes();
		}

		protected override Vector3 InterpToNextNode(int from, float t)
		{
			Vector3 c = _controlNodes[from];
			Vector3 c2 = _controlNodes[from + 1];
			Vector3 c3 = _controlNodes[from + 2];
			Vector3 c4 = _controlNodes[from + 3];
			return Interp(c, c2, c3, c4, t);
		}

		protected override float DistanceToNextNode(int from)
		{
			float num = 0f;
			Vector3 c = _controlNodes[from];
			Vector3 vector = _controlNodes[from + 1];
			Vector3 c2 = _controlNodes[from + 2];
			Vector3 c3 = _controlNodes[from + 3];
			Vector3 a = vector;
			for (int i = 0; i <= _SAMPLING_FACTOR; i++)
			{
				float t = (float)i / (float)_SAMPLING_FACTOR;
				Vector3 vector2 = Interp(c, vector, c2, c3, t);
				num += Vector3.Distance(a, vector2);
				a = vector2;
			}
			return num;
		}

		private static Vector3 Interp(Vector3 c1, Vector3 c2, Vector3 c3, Vector3 c4, float t)
		{
			return 0.5f * ((-c1 + 3f * c2 - 3f * c3 + c4) * (t * t * t) + (2f * c1 - 5f * c2 + 4f * c3 - c4) * (t * t) + (-c1 + c3) * t + 2f * c2);
		}

		private void InitControlNodes()
		{
			if (base.NumNodes != 0)
			{
				bool flag = GetOrderedNode(0) == GetOrderedNode(base.NumNodes - 1);
				Vector3[] array = new Vector3[base.NumNodes + 2];
				for (int i = 1; i < array.Length - 1; i++)
				{
					ref Vector3 reference = ref array[i];
					reference = GetOrderedNode(i - 1);
				}
				ref Vector3 reference2 = ref array[0];
				reference2 = ((!flag) ? (array[1] + (array[1] - array[2])) : array[array.Length - 3]);
				ref Vector3 reference3 = ref array[array.Length - 1];
				reference3 = ((!flag) ? (array[array.Length - 2] + (array[array.Length - 2] - array[array.Length - 3])) : array[2]);
				_controlNodes = array;
			}
		}
	}
}
