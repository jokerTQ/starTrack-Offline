using System.Collections.Generic;

namespace Game.Player.Common
{
	public class ElementTypeComparer : IEqualityComparer<ElementType>
	{
		private static ElementTypeComparer _inst;

		public static ElementTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new ElementTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(ElementType x, ElementType y)
		{
			return x == y;
		}

		public int GetHashCode(ElementType x)
		{
			return (int)x;
		}
	}
}
