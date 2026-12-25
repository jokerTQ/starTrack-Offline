namespace Game.Player.Status.Case
{
	public class DecreaseAllElementSkillTarry : IncreaseOrDecreaseAllElementSkillTarry
	{
		public DecreaseAllElementSkillTarry(Status status)
			: base(status, addition: false)
		{
		}
	}
}
