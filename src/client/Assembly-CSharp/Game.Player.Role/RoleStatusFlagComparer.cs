using System.Collections.Generic;

namespace Game.Player.Role
{
	public class RoleStatusFlagComparer : IEqualityComparer<RoleStatusFlag>
	{
		private static RoleStatusFlagComparer _inst;

		public static RoleStatusFlagComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new RoleStatusFlagComparer();
				}
				return _inst;
			}
		}

		public bool Equals(RoleStatusFlag x, RoleStatusFlag y)
		{
			return x == y;
		}

		public int GetHashCode(RoleStatusFlag x)
		{
			return (byte)x;
		}
	}
}
