namespace Game.Player.Status
{
	public sealed class StatusUpdatedEventArgs
	{
		public StatusUpdateType Type { get; set; }

		public string Uid { get; set; }

		public Status Status { get; set; }
	}
}
