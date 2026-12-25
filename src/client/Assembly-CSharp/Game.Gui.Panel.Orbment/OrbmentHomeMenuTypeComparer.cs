using System.Collections.Generic;

namespace Game.Gui.Panel.Orbment
{
	public class OrbmentHomeMenuTypeComparer : IEqualityComparer<OrbmentHomeMenuType>
	{
		private static OrbmentHomeMenuTypeComparer _Inst;

		public static OrbmentHomeMenuTypeComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new OrbmentHomeMenuTypeComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(OrbmentHomeMenuType x, OrbmentHomeMenuType y)
		{
			return x == y;
		}

		public int GetHashCode(OrbmentHomeMenuType x)
		{
			return (int)x;
		}
	}
}
