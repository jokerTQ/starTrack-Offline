namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamageBySkillType : Basic
	{
		public SkillDamageType DamageType => (SkillDamageType)status.GetCaseParam(1);

		public SkillType SkillType => (SkillType)status.GetCaseParam(2);

		public int MinValue => status.GetCaseParam(3);

		public int MaxValue => status.GetCaseParam(4);

		public IncreaseTotalDamageBySkillType(Status status)
			: base(status)
		{
		}
	}
}
