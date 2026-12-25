namespace Game.Battle.Board
{
	public static class BbDefine
	{
		public const string ROOT_DATA_RES = "data/battle/board/data";

		public static readonly BbDirection[] DIRECTION_SET_NONE = new BbDirection[1];

		public static readonly BbDirection[] DIRECTION_SET_FRONT_BACK = new BbDirection[2]
		{
			BbDirection.Front,
			BbDirection.Back
		};

		public static readonly BbDirection[] DIRECTION_SET_RIGHT_LEFT = new BbDirection[2]
		{
			BbDirection.Right,
			BbDirection.Left
		};

		public static readonly BbDirection[] DIRECTION_SET_FOUR = new BbDirection[4]
		{
			BbDirection.Front,
			BbDirection.Right,
			BbDirection.Back,
			BbDirection.Left
		};

		public static readonly BbDirection[] DIRECTION_SET_EIGHT = new BbDirection[8]
		{
			BbDirection.Front,
			BbDirection.FrontRight,
			BbDirection.Right,
			BbDirection.BackRight,
			BbDirection.Back,
			BbDirection.BackLeft,
			BbDirection.Left,
			BbDirection.FrontLeft
		};

		public static readonly BbDirection[] DIRECTION_SET_ALL = new BbDirection[9]
		{
			BbDirection.None,
			BbDirection.Front,
			BbDirection.FrontRight,
			BbDirection.Right,
			BbDirection.BackRight,
			BbDirection.Back,
			BbDirection.BackLeft,
			BbDirection.Left,
			BbDirection.FrontLeft
		};
	}
}
