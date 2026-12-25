using System.Collections.Generic;

namespace Game.Player.Common
{
	public class ValueTypeComparer : IEqualityComparer<ValueType>
	{
		private static ValueTypeComparer _Inst;

		public static ValueTypeComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new ValueTypeComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(ValueType x, ValueType y)
		{
			return x == y;
		}

		public int GetHashCode(ValueType x)
		{
			return (int)x;
		}
	}
}
