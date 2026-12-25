using System.Collections.Generic;

namespace Game.AirshipSimulation
{
	public class BonusTypeComparer : IEqualityComparer<BonusType>
	{
		private static BonusTypeComparer _inst;

		public static BonusTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new BonusTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(BonusType x, BonusType y)
		{
			return x == y;
		}

		public int GetHashCode(BonusType x)
		{
			return (int)x;
		}
	}
}
