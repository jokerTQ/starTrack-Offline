using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;

namespace Game.Battle.SelectStrategy
{
	public class SelectAnswer
	{
		public List<MapTile> Selectable { get; private set; }

		public List<BattleUnit> SelectTargets
		{
			get
			{
				List<BattleUnit> list = new List<BattleUnit>();
				for (int i = 0; i < Selectable.Count; i++)
				{
					if (Selectable[i].Data.Unit != null && !list.Contains(Selectable[i].Data.Unit))
					{
						list.Add(Selectable[i].Data.Unit);
					}
				}
				return list;
			}
		}

		public List<BattleUnit> Unselectables { get; private set; }

		public MapTile ClosestTile { get; set; }

		public SelectAnswer(List<MapTile> selectable, List<BattleUnit> unselectable, MapTile closestTile)
		{
			Selectable = selectable;
			Unselectables = unselectable;
			ClosestTile = closestTile;
		}

		public bool IsValidSelection(MapTile tile)
		{
			return Selectable.Contains(tile);
		}
	}
}
