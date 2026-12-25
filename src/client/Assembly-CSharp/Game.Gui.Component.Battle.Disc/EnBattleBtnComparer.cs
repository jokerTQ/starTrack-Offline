using System.Collections.Generic;

namespace Game.Gui.Component.Battle.Disc
{
	public class EnBattleBtnComparer : IEqualityComparer<EnBattleBtn>
	{
		private static EnBattleBtnComparer _Inst;

		public static EnBattleBtnComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new EnBattleBtnComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(EnBattleBtn x, EnBattleBtn y)
		{
			return x == y;
		}

		public int GetHashCode(EnBattleBtn x)
		{
			return (int)x;
		}
	}
}
