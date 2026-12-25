using System.Collections.Generic;

namespace Game.Gui.Component.Common.Remote
{
	public class RemoteKeyComparer : IEqualityComparer<RemoteKey>
	{
		private static RemoteKeyComparer _inst;

		public static RemoteKeyComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new RemoteKeyComparer();
				}
				return _inst;
			}
		}

		public bool Equals(RemoteKey x, RemoteKey y)
		{
			return x == y;
		}

		public int GetHashCode(RemoteKey x)
		{
			return (int)x;
		}
	}
}
