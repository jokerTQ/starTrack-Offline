using Game.Core.Util;

namespace Dungeon2
{
	public class DungeonRank
	{
		public static readonly DungeonRank S = new DungeonRank("S", 100, 100);

		public static readonly DungeonRank A = new DungeonRank("A", 30, 4);

		public static readonly DungeonRank B = new DungeonRank("B", 20, 3);

		public static readonly DungeonRank C = new DungeonRank("C", 10, 2);

		public static readonly DungeonRank D = new DungeonRank("D", 1, 1);

		private static DungeonRank[] _ranks;

		public static DungeonRank[] RANKS
		{
			get
			{
				if (_ranks == null)
				{
					_ranks = ReflectionUtil.GetPublicConstOrStaticReadOnlyFieldValues<DungeonRank>(typeof(DungeonRank));
				}
				return _ranks;
			}
		}

		public string Value { get; private set; }

		public int Priority { get; private set; }

		public int Id { get; private set; }

		public DungeonRank(string value, int priority, int id)
		{
			Value = value;
			Priority = priority;
			Id = id;
		}

		public static DungeonRank GetRankById(int id)
		{
			for (int i = 0; i < RANKS.Length; i++)
			{
				if (RANKS[i].Id == id)
				{
					return RANKS[i];
				}
			}
			return null;
		}

		public static DungeonRank GetRankByValue(string score)
		{
			for (int i = 0; i < RANKS.Length; i++)
			{
				if (RANKS[i].Value == score)
				{
					return RANKS[i];
				}
			}
			return null;
		}
	}
}
