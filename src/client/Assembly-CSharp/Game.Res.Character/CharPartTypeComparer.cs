using System.Collections.Generic;

namespace Game.Res.Character
{
	public class CharPartTypeComparer : IEqualityComparer<CharPartType>
	{
		private static CharPartTypeComparer _inst;

		public static CharPartTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new CharPartTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(CharPartType x, CharPartType y)
		{
			return x == y;
		}

		public int GetHashCode(CharPartType x)
		{
			return (int)x;
		}
	}
}
