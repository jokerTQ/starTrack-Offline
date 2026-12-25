using Game.Core.Common.Type;
using UnityEngine;

namespace Game.Core.Extension
{
	public static class Vector2Extension
	{
		public static Vector2 Project(this Vector2 v, Vector2 u)
		{
			Vector2 normalized = u.normalized;
			return Vector2.Dot(v, normalized) * normalized;
		}

		public static Vector2 FlattenX(this Vector2 v)
		{
			return new Vector2(0f, v.y);
		}

		public static Vector2 FlattenY(this Vector2 v)
		{
			return new Vector2(v.x, 0f);
		}

		public static IntVector2 ToIntVector2(this Vector2 v)
		{
			return new IntVector2(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
		}
	}
}
