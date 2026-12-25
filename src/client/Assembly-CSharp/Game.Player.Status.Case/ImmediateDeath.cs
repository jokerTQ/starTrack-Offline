namespace Game.Player.Status.Case
{
	public class ImmediateDeath : Basic
	{
		public override int TickCounterCap => -1;

		public ImmediateDeath(Status status)
			: base(status)
		{
		}
	}
}
