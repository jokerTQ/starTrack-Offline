using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Util
{
	public static class Vector3Util
	{
		public static Vector3 GetMassCenter(List<Vector3> points)
		{
			Vector3 zero = Vector3.zero;
			if (points == null)
			{
				return zero;
			}
			for (int i = 0; i < points.Count; i++)
			{
				Vector3 vector = points[i];
				zero += vector;
			}
			return zero / points.Count;
		}

		public static float Distance(Vector3 x, Vector3 y)
		{
			Vector3 vector = y - x;
			return Mathf.Pow(vector.x, 2f) + Mathf.Pow(vector.y, 2f) + Mathf.Pow(vector.z, 2f);
		}
	}
}
