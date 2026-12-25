using System.Collections.Generic;

namespace Game.Battle.Skill
{
	public class EnSubTypeComparer : IEqualityComparer<EnSubType>
	{
		private static EnSubTypeComparer _inst;

		public static EnSubTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnSubTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnSubType x, EnSubType y)
		{
			return x == y;
		}

		public int GetHashCode(EnSubType x)
		{
			return (int)x;
		}
	}
}
