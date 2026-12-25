namespace Game.Player.Orbment
{
	public sealed class OrbmentQuartzUpgradedEventArgs : OrbmentEventArgs
	{
		public int Slot { get; set; }

		public Quartz Quartz { get; set; }
	}
}
