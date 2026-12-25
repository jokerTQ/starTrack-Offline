using UnityEngine;

namespace Game.Core.Extension
{
	public static class Vector3Extension
	{
		public static Vector3 FlattenX(this Vector3 v)
		{
			return new Vector3(0f, v.y, v.z);
		}

		public static Vector3 FlattenY(this Vector3 v)
		{
			return new Vector3(v.x, 0f, v.z);
		}

		public static Vector3 FlattenZ(this Vector3 v)
		{
			return new Vector3(v.x, v.y, 0f);
		}

		public static Vector3 RotateAroundPivot(this Vector3 v, Vector3 pivot, Vector3 angles)
		{
			Vector3 vector = v - pivot;
			vector = Quaternion.Euler(angles) * vector;
			return vector + pivot;
		}

		public static Vector3 Lerp(this Vector3 v, Vector3 end, float percent)
		{
			return v + Mathf.Clamp01(percent) * (end - v);
		}

		public static Vector3 LerpByDistance(this Vector3 v, Vector3 end, float distance)
		{
			return v + distance * (end - v).normalized;
		}

		public static Vector3 Round(this Vector3 v)
		{
			return new Vector3(Mathf.Round(v.x), Mathf.Round(v.y), Mathf.Round(v.z));
		}

		public static Vector3 RoundToInt(this Vector3 v)
		{
			return new Vector3(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}
	}
}
