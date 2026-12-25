namespace Game.Player.Orbment
{
	public sealed class OrbmentQuartzInsertedEventArgs : OrbmentEventArgs
	{
		public int Slot { get; set; }

		public Quartz Quartz { get; set; }
	}
}
