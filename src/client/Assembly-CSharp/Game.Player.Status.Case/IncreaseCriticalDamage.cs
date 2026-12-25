namespace Game.Player.Status.Case
{
	public class IncreaseCriticalDamage : Basic
	{
		public int IncreaseRate => status.GetCaseParam(1);

		public IncreaseCriticalDamage(Status status)
			: base(status)
		{
		}
	}
}
