namespace Game.Player.Status.Case
{
	public class SepithBonus : Basic
	{
		public override int TickCounterCap => -1;

		public SepithBonus(Status status)
			: base(status)
		{
		}
	}
}
