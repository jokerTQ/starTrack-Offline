namespace Game.Player.Status.Case
{
	public class IncreaseSkillHealingAmount : IncreaseOrDecreaseSkillHealingAmount
	{
		public IncreaseSkillHealingAmount(Status status)
			: base(status, addition: true)
		{
		}
	}
}
