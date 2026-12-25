namespace Dungeon2
{
	public static class DungeonResourceType
	{
		[StageBuildModel(typeof(RoomBuildModel))]
		public const string Room = "Room";

		[StageBuildModel(typeof(EnemyBuildModel))]
		public const string Enemy = "Enemy";

		[StageBuildModel(typeof(BreakBoxBuildModel))]
		public const string BreakBox = "BreakBox";

		[StageBuildModel(typeof(EntranceBuildModel))]
		public const string Entrance = "Entrance";

		[StageBuildModel(typeof(GateBuildModel))]
		public const string Gate = "Gate";

		[StageBuildModel(typeof(RoleBuildModel))]
		public const string Role = "Role";

		[StageBuildModel(typeof(SalvageBuildModel))]
		public const string Salvage = "Salvage";
	}
}
