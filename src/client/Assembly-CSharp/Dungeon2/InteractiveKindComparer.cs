using System.Collections.Generic;

namespace Dungeon2
{
	public class InteractiveKindComparer : IEqualityComparer<InteractiveKind>
	{
		private static InteractiveKindComparer _inst;

		public static InteractiveKindComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new InteractiveKindComparer();
				}
				return _inst;
			}
		}

		public bool Equals(InteractiveKind x, InteractiveKind y)
		{
			return x == y;
		}

		public int GetHashCode(InteractiveKind x)
		{
			return (int)x;
		}
	}
}
