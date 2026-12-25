namespace Game.Player.Status.Case
{
	public class IgnoreShield : Basic
	{
		public SkillType SkillType => (SkillType)status.GetCaseParam(1);

		public int Probability => status.GetCaseParam(2);

		public IgnoreShield(Status status)
			: base(status)
		{
		}
	}
}
