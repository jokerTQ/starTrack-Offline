namespace Game.Player.Status.Case
{
	public class GainDelay : GainOrLoseDelay
	{
		public GainDelay(Status status)
			: base(status, addition: true)
		{
		}
	}
}
