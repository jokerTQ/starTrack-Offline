namespace Game.Player.Status
{
	public sealed class StatusClearedEventArgs
	{
		public string Uid { get; set; }

		public Status[] Statuses { get; set; }
	}
}
