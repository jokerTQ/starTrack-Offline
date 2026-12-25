namespace Game.Player.Status.Case
{
	public class DecreaseSkillHealingAmount : IncreaseOrDecreaseSkillHealingAmount
	{
		public DecreaseSkillHealingAmount(Status status)
			: base(status, addition: false)
		{
		}
	}
}
