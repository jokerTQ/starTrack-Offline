namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamageByDecreaseHp : Basic
	{
		public int DecreaseRate => status.GetCaseParam(1);

		public SkillDamageType DamageType => (SkillDamageType)status.GetCaseParam(2);

		public int DamageRate => status.GetCaseParam(3);

		public IncreaseTotalDamageByDecreaseHp(Status status)
			: base(status)
		{
		}
	}
}
