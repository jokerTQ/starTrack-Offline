using System.Collections.Generic;

namespace Game.Player.Backpack
{
	public class BackpackTypeComparer : IEqualityComparer<BackpackType>
	{
		private static BackpackTypeComparer _inst;

		public static BackpackTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new BackpackTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(BackpackType x, BackpackType y)
		{
			return x == y;
		}

		public int GetHashCode(BackpackType x)
		{
			return (int)x;
		}
	}
}
