using System.Collections.Generic;
using Game.Battle.Role;
using Game.Common;

namespace Game.Battle.Map.Area
{
	public abstract class MapAreaBase
	{
		public static readonly float HALF_TILE_SIZE = 0.5f;

		public bool Contains(IEnumerable<BattleUnit> units)
		{
			IEnumerator<BattleUnit> enumerator = units.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!Contains(enumerator.Current))
				{
					return false;
				}
			}
			return true;
		}

		public bool Contains(BattleUnit unit)
		{
			for (int i = 0; i < unit.Deployment.LocalLoctions.Length; i++)
			{
				Point b = unit.Deployment.LocalLoctions[i];
				if (Contains(Point.Plus(unit.Deployment.Center, b)))
				{
					return true;
				}
			}
			return false;
		}

		public abstract bool Contains(Point point);
	}
}
