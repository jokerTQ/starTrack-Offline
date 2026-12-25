namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamageIfOvercoming : Basic
	{
		public int DamageRate => status.GetCaseParam(1);

		public IncreaseTotalDamageIfOvercoming(Status status)
			: base(status)
		{
		}
	}
}
