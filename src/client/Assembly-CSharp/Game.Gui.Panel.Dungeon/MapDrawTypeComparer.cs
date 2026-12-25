using System.Collections.Generic;

namespace Game.Gui.Panel.Dungeon
{
	public class MapDrawTypeComparer : IEqualityComparer<MapDrawType>
	{
		private static MapDrawTypeComparer _inst;

		public static MapDrawTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new MapDrawTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(MapDrawType x, MapDrawType y)
		{
			return x == y;
		}

		public int GetHashCode(MapDrawType x)
		{
			return (int)x;
		}
	}
}
