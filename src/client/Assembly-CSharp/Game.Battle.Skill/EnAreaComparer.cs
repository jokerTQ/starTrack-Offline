using System.Collections.Generic;

namespace Game.Battle.Skill
{
	public class EnAreaComparer : IEqualityComparer<EnArea>
	{
		private static EnAreaComparer _inst;

		public static EnAreaComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnAreaComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnArea x, EnArea y)
		{
			return x == y;
		}

		public int GetHashCode(EnArea x)
		{
			return (int)x;
		}
	}
}
