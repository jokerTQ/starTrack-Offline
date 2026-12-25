using System.Collections.Generic;

namespace Game.Res
{
	public class ResTypeComparer : IEqualityComparer<ResType>
	{
		private static ResTypeComparer _inst;

		public static ResTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new ResTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(ResType x, ResType y)
		{
			return x == y;
		}

		public int GetHashCode(ResType x)
		{
			return (int)x;
		}
	}
}
