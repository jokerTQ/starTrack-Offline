using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Common;
using Game.Core.Common.FSM;

namespace Game.Battle.SelectStrategy
{
	public class SelectMap : SelectBase
	{
		public SelectMap(StateUserData userData)
			: base(userData)
		{
		}

		protected override SelectAnswer OnGetAnser()
		{
			float rng = base.NowUnit.Property.Mov + base.NowUnit.CurrRng;
			if (base.NowUnit.CurrRng == 0f)
			{
				return GetRngZeroAnser(rng);
			}
			return GetRngAnser(rng);
		}

		private SelectAnswer GetRngZeroAnser(float rng)
		{
			List<BattleUnit> unselectUnit = GetUnselectUnit();
			List<MapTile> moveRange = _mapManager.GetMoveRange(base.NowUnit, rng);
			MapTile closestBestTile = GetClosestBestTile(moveRange);
			return new SelectAnswer(moveRange, unselectUnit, closestBestTile);
		}

		private SelectAnswer GetRngAnser(float rng)
		{
			List<BattleUnit> unselectUnit = GetUnselectUnit();
			List<MapTile> range = GetRange(base.NowUnit.Deployment.Center, rng);
			MapTile closestBestTile = GetClosestBestTile(range);
			return new SelectAnswer(range, unselectUnit, closestBestTile);
		}

		private List<MapTile> GetRange(Point start, float rng)
		{
			int num = (int)rng;
			Point point = new Point(0, 0);
			List<MapTile> list = new List<MapTile>();
			for (int i = start.x - num; i <= start.x + num; i++)
			{
				for (int j = start.y - num; j <= start.y + num; j++)
				{
					point.x = i;
					point.y = j;
					if (!RangeTool.IsOverflow(point, _mapManager.MapSize) && !(Point.Distance(start, point) > (float)num))
					{
						list.Add(_mapManager.GetTile(point));
					}
				}
			}
			return list;
		}
	}
}
