namespace Game.Player.Status.Case
{
	public class IncreaseRetreatRate : IncreaseOrDecreaseRetreatRate
	{
		public IncreaseRetreatRate(Status status)
			: base(status, addition: true)
		{
		}
	}
}
