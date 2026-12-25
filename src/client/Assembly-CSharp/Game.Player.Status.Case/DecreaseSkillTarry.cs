namespace Game.Player.Status.Case
{
	public class DecreaseSkillTarry : IncreaseOrDecreaseSkillTarry
	{
		public DecreaseSkillTarry(Status status)
			: base(status, addition: false)
		{
		}
	}
}
