using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Curve
{
	public sealed class LinearCurve : CurveBase
	{
		public LinearCurve(IList<Vector3> nodes)
			: base(nodes)
		{
		}

		public LinearCurve(IList<Vector4> nodes, bool constantSpeed)
			: base(nodes, constantSpeed)
		{
		}

		protected override Vector3 InterpToNextNode(int from, float t)
		{
			return Vector3.Lerp(GetOrderedNode(from), GetOrderedNode(from + 1), t);
		}

		protected override float DistanceToNextNode(int from)
		{
			return Vector3.Distance(GetOrderedNode(from), GetOrderedNode(from + 1));
		}
	}
}
