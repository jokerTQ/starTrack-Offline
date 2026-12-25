namespace Game.Player.Status.Case
{
	public class IncreaseDropRoll : Basic
	{
		public int RollCount => status.GetCaseParam(1);

		public IncreaseDropRoll(Status status)
			: base(status)
		{
		}
	}
}
