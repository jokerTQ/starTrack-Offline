namespace Game.Player.Status
{
	public sealed class StatusRefreshedEventArgs
	{
		public string Uid { get; set; }

		public Status[] Statuses { get; set; }
	}
}
