namespace Game.Player.Conquering
{
	public sealed class ConqueringCreditUpdateEventArgs
	{
		public bool Success { get; set; }

		public int NewCurCredit { get; set; }
	}
}
