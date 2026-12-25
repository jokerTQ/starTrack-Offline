namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamageByIncreaseHp : Basic
	{
		public int IncreaseRate => status.GetCaseParam(1);

		public SkillDamageType DamageType => (SkillDamageType)status.GetCaseParam(2);

		public int DamageRate => status.GetCaseParam(3);

		public IncreaseTotalDamageByIncreaseHp(Status status)
			: base(status)
		{
		}
	}
}
