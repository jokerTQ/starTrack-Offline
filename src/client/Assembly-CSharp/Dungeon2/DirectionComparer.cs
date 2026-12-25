using System.Collections.Generic;

namespace Dungeon2
{
	public class DirectionComparer : IEqualityComparer<Direction>
	{
		private static DirectionComparer _inst;

		public static DirectionComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new DirectionComparer();
				}
				return _inst;
			}
		}

		public bool Equals(Direction x, Direction y)
		{
			return x == y;
		}

		public int GetHashCode(Direction x)
		{
			return (int)x;
		}
	}
}
