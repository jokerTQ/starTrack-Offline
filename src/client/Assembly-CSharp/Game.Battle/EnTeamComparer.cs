using System.Collections.Generic;

namespace Game.Battle
{
	public class EnTeamComparer : IEqualityComparer<EnTeam>
	{
		private static EnTeamComparer _inst;

		public static EnTeamComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnTeamComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnTeam x, EnTeam y)
		{
			return x == y;
		}

		public int GetHashCode(EnTeam x)
		{
			return (int)x;
		}
	}
}
