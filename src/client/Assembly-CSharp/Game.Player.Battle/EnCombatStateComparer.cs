using System.Collections.Generic;

namespace Game.Player.Battle
{
	public class EnCombatStateComparer : IEqualityComparer<EnCombatState>
	{
		private static EnCombatStateComparer _inst;

		public static EnCombatStateComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnCombatStateComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnCombatState x, EnCombatState y)
		{
			return x == y;
		}

		public int GetHashCode(EnCombatState x)
		{
			return (int)x;
		}
	}
}
