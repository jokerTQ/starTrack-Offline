namespace Game.Player.Status.Case
{
	public class IncreaseAllEpCostRate : IncreaseOrDecreaseAllEpCostRate
	{
		public IncreaseAllEpCostRate(Status status)
			: base(status, addition: true)
		{
		}
	}
}
