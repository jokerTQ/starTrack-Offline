using System.Collections.Generic;

namespace Game.Battle.TargetHandler
{
	public class EnHandlerComparer : IEqualityComparer<EnHandler>
	{
		private static EnHandlerComparer _inst;

		public static EnHandlerComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnHandlerComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnHandler x, EnHandler y)
		{
			return x == y;
		}

		public int GetHashCode(EnHandler x)
		{
			return (int)x;
		}
	}
}
