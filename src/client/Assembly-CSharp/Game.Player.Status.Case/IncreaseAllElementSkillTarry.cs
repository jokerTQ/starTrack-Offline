namespace Game.Player.Status.Case
{
	public class IncreaseAllElementSkillTarry : IncreaseOrDecreaseAllElementSkillTarry
	{
		public IncreaseAllElementSkillTarry(Status status)
			: base(status, addition: true)
		{
		}
	}
}
