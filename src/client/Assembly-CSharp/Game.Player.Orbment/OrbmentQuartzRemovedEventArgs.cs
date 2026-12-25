namespace Game.Player.Orbment
{
	public sealed class OrbmentQuartzRemovedEventArgs : OrbmentEventArgs
	{
		public int Slot { get; set; }

		public Quartz RemovedQuartz { get; set; }
	}
}
