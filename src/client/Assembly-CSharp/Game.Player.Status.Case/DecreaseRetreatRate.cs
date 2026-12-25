namespace Game.Player.Status.Case
{
	public class DecreaseRetreatRate : IncreaseOrDecreaseRetreatRate
	{
		public DecreaseRetreatRate(Status status)
			: base(status, addition: false)
		{
		}
	}
}
