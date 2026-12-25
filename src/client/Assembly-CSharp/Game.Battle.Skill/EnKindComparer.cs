using System.Collections.Generic;

namespace Game.Battle.Skill
{
	public class EnKindComparer : IEqualityComparer<EnKind>
	{
		private static EnKindComparer _inst;

		public static EnKindComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnKindComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnKind x, EnKind y)
		{
			return x == y;
		}

		public int GetHashCode(EnKind x)
		{
			return (int)x;
		}
	}
}
