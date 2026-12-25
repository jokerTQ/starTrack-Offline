using Game.Core.Util;
using UnityEngine;

namespace Game.Common
{
	public static class MapUtil
	{
		private static readonly float _UNIT_RANGE = 1f;

		private static readonly float _UNIT_RANGE_NORMALIZED = NormalizeFloatingPoint(_UNIT_RANGE);

		private static readonly float _DIAGONAL_RANGE = Mathf.Sqrt(2f);

		private static readonly float _DIAGONAL_RANGE_NORMALIZED = NormalizeFloatingPoint(_DIAGONAL_RANGE);

		public static bool BevelThrough(IMovableMap map, RoleDeployment from, RoleDeployment to, BevelThroughType throughType)
		{
			if (RoleDeployment.GetDistance(from, to) > _DIAGONAL_RANGE)
			{
				return false;
			}
			if (RoleDeployment.GetDistance(from, to) <= 1f)
			{
				return true;
			}
			bool result = false;
			switch (throughType)
			{
			case BevelThroughType.Always:
				result = true;
				break;
			case BevelThroughType.Never:
				result = false;
				break;
			case BevelThroughType.OneSideBlockedCantThrough:
				result = map[from.Center.x, to.Center.y] && map[to.Center.x, from.Center.y];
				break;
			case BevelThroughType.BothSidesBlockedCantThrough:
				result = map[from.Center.x, to.Center.y] || map[to.Center.x, from.Center.y];
				break;
			}
			return result;
		}

		public static bool BevelThrough(IMovableMap map, Point from, Point to, BevelThroughType throughType)
		{
			if (Point.Distance(from, to) > _DIAGONAL_RANGE)
			{
				return false;
			}
			if (Point.Distance(from, to) <= 1f)
			{
				return true;
			}
			bool result = false;
			switch (throughType)
			{
			case BevelThroughType.Always:
				result = true;
				break;
			case BevelThroughType.Never:
				result = false;
				break;
			case BevelThroughType.OneSideBlockedCantThrough:
				result = map[from.x, to.y] && map[to.x, from.y];
				break;
			case BevelThroughType.BothSidesBlockedCantThrough:
				result = map[from.x, to.y] || map[to.x, from.y];
				break;
			}
			return result;
		}

		public static float AttackRange(float v)
		{
			if (v == _UNIT_RANGE)
			{
				v = _DIAGONAL_RANGE;
			}
			return v;
		}

		public static float NormalizeAttackRange(float v)
		{
			v = NormalizeFloatingPoint(v);
			if (v == _UNIT_RANGE_NORMALIZED)
			{
				v = _DIAGONAL_RANGE_NORMALIZED;
			}
			return v;
		}

		public static float NormalizeMoveRange(float v)
		{
			return NormalizeFloatingPoint(v);
		}

		public static int NormalizeFloatingPoint(float v)
		{
			int num = (int)MathUtil.SafeFloor(v * 100f, 1);
			return (!((float)num < v)) ? num : int.MaxValue;
		}
	}
}
