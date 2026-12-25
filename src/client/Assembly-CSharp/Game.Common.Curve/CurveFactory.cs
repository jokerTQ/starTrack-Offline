using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Curve
{
	public static class CurveFactory
	{
		public static CurveBase Create(CurveBase.CurveType type, IList<Vector3> nodes)
		{
			return Create(type, CurveUtil.ToVector4Nodes(nodes), constantSpeed: true);
		}

		public static CurveBase Create(CurveBase.CurveType type, IList<Vector4> nodes, bool constantSpeed = false)
		{
			switch (type)
			{
			case CurveBase.CurveType.Linear:
				return new LinearCurve(nodes, constantSpeed);
			case CurveBase.CurveType.Spline:
				return new SplineCurve(nodes, constantSpeed);
			default:
				return null;
			}
		}
	}
}
