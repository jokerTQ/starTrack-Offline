namespace Game.Player.Dungeon
{
	public class SalvageFinishEvent : PlayerDungeonEvent
	{
		public SalvageResult SalvageResult { get; set; }

		public SalvageFinishEvent(SalvageResult result)
		{
			SalvageResult = result;
		}
	}
}
