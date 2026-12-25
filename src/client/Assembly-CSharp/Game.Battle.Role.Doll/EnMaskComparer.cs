using System.Collections.Generic;

namespace Game.Battle.Role.Doll
{
	internal class EnMaskComparer : IEqualityComparer<EnMask>
	{
		private static EnMaskComparer _inst;

		public static EnMaskComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new EnMaskComparer();
				}
				return _inst;
			}
		}

		public bool Equals(EnMask x, EnMask y)
		{
			return x == y;
		}

		public int GetHashCode(EnMask x)
		{
			return (int)x;
		}
	}
}
