namespace Game.Player.Status.Case
{
	public class IncreaseSkillTarry : IncreaseOrDecreaseSkillTarry
	{
		public IncreaseSkillTarry(Status status)
			: base(status, addition: true)
		{
		}
	}
}
