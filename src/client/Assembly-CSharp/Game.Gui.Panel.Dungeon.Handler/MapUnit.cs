using Dungeon2;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Handler
{
	public class MapUnit
	{
		public IDungeonDoll baseData;

		public int x => Mathf.FloorToInt(baseData.GetPosition().x);

		public int y => Mathf.FloorToInt(baseData.GetPosition().z);

		public MapUnit(IDungeonDoll data)
		{
			baseData = data;
		}
	}
}
