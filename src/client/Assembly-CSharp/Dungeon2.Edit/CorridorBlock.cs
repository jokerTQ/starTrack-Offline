using Game.Core.Util;

namespace Dungeon2.Edit
{
	public class CorridorBlock : BlockBase
	{
		public const int CORRIDOR_COUNT = 8;

		public const int NORMAL_CORRIDOR_START = 0;

		public const int NORMAL_CORRIDOR_END = 5;

		public const int GOAL_CORRIDOR_START = 6;

		public const int GOAL_CORRIDOR_END = 7;

		private static CorridorBlock[] _corridorList;

		private static readonly CorridorBlock _emptyCorridor = new CorridorBlock(-1, EntranceType.None, EntranceType.None);

		public static readonly CorridorBlock CORRIDOR_1 = new CorridorBlock(1, EntranceType.Entrance0, EntranceType.Entrance1);

		public static readonly CorridorBlock CORRIDOR_2 = new CorridorBlock(2, EntranceType.Entrance1, EntranceType.Entrance0);

		public static readonly CorridorBlock CORRIDOR_3 = new CorridorBlock(3, EntranceType.Entrance0, EntranceType.Entrance0);

		public static readonly CorridorBlock CORRIDOR_4 = new CorridorBlock(4, EntranceType.Entrance1, EntranceType.Entrance1);

		public static readonly CorridorBlock CORRIDOR_5 = new CorridorBlock(5, EntranceType.None, EntranceType.Entrance1);

		public static readonly CorridorBlock CORRIDOR_6 = new CorridorBlock(6, EntranceType.None, EntranceType.Entrance0);

		public static readonly CorridorBlock CORRIDOR_7 = new CorridorBlock(7, EntranceType.None, EntranceType.Entrance1);

		public static readonly CorridorBlock CORRIDOR_8 = new CorridorBlock(8, EntranceType.None, EntranceType.Entrance0);

		public int CorridorId { get; private set; }

		public static CorridorBlock[] CorridorList
		{
			get
			{
				if (_corridorList == null)
				{
					_corridorList = ReflectionUtil.GetPublicConstOrStaticReadOnlyFieldValues<CorridorBlock>(typeof(CorridorBlock));
				}
				return _corridorList;
			}
		}

		public static CorridorBlock CORRIDOR_EMPTY => _emptyCorridor;

		public CorridorBlock(int id, EntranceType rightEntrance, EntranceType leftEntrance)
			: base(EntranceType.None, rightEntrance, EntranceType.None, leftEntrance)
		{
			CorridorId = id;
		}
	}
}
