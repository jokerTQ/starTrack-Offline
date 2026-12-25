using System.Collections.Generic;

namespace Game.Player.Level
{
	public class LevelTypeComparer : IEqualityComparer<LevelType>
	{
		private static LevelTypeComparer _Inst;

		public static LevelTypeComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new LevelTypeComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(LevelType x, LevelType y)
		{
			return x == y;
		}

		public int GetHashCode(LevelType x)
		{
			return (int)x;
		}
	}
}
