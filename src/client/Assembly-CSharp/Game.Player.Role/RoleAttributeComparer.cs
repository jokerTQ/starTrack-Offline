using System.Collections.Generic;

namespace Game.Player.Role
{
	public class RoleAttributeComparer : IEqualityComparer<RoleAttribute>
	{
		private static RoleAttributeComparer _inst;

		public static RoleAttributeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new RoleAttributeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(RoleAttribute x, RoleAttribute y)
		{
			return x == y;
		}

		public int GetHashCode(RoleAttribute x)
		{
			return (byte)x;
		}
	}
}
