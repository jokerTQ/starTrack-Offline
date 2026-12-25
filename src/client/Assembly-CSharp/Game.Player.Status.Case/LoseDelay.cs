namespace Game.Player.Status.Case
{
	public class LoseDelay : GainOrLoseDelay
	{
		public LoseDelay(Status status)
			: base(status, addition: false)
		{
		}
	}
}
