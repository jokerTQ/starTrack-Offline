namespace Game.Player.Level
{
	public class LevelUpdatedEventArgs
	{
		public Level OldLevel { get; set; }

		public Level NewLevel { get; set; }

		public int RoleLevelUpTime { get; set; }
	}
}
