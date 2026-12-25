using System.Collections.Generic;

namespace Game.Player.Currency
{
	public class CurrencyTypeComparer : IEqualityComparer<CurrencyType>
	{
		private static CurrencyTypeComparer _Inst;

		public static CurrencyTypeComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new CurrencyTypeComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(CurrencyType x, CurrencyType y)
		{
			return x == y;
		}

		public int GetHashCode(CurrencyType x)
		{
			return (int)x;
		}
	}
}
