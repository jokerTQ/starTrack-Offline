using System.Collections.Generic;

namespace Game.Battle.Skill.Cinematic
{
	public class BscTrackKindComparer : IEqualityComparer<BscTrackKind>
	{
		private static BscTrackKindComparer _inst;

		public static BscTrackKindComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new BscTrackKindComparer();
				}
				return _inst;
			}
		}

		public bool Equals(BscTrackKind x, BscTrackKind y)
		{
			return x == y;
		}

		public int GetHashCode(BscTrackKind x)
		{
			return (int)x;
		}
	}
}
