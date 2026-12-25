using System.Collections.Generic;

namespace Game.Battle.Board
{
	public class BbLayerKindComparer : IEqualityComparer<BbLayerKind>
	{
		private static BbLayerKindComparer _inst;

		public static BbLayerKindComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new BbLayerKindComparer();
				}
				return _inst;
			}
		}

		public bool Equals(BbLayerKind x, BbLayerKind y)
		{
			return x == y;
		}

		public int GetHashCode(BbLayerKind x)
		{
			return (int)x;
		}
	}
}
