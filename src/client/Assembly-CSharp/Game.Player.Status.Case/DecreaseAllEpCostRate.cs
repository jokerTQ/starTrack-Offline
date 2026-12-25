namespace Game.Player.Status.Case
{
	public class DecreaseAllEpCostRate : IncreaseOrDecreaseAllEpCostRate
	{
		public DecreaseAllEpCostRate(Status status)
			: base(status, addition: false)
		{
		}
	}
}
