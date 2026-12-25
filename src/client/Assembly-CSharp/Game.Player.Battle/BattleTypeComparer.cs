using System.Collections.Generic;

namespace Game.Player.Battle
{
	public class BattleTypeComparer : IEqualityComparer<BattleType>
	{
		private static BattleTypeComparer _inst;

		public static BattleTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new BattleTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(BattleType x, BattleType y)
		{
			return x == y;
		}

		public int GetHashCode(BattleType x)
		{
			return (int)x;
		}
	}
}
