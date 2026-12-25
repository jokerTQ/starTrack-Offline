namespace Game.Player.Status.Case
{
	public class DecreaseGainHp : IncreaseOrDecreaseGainHp
	{
		public DecreaseGainHp(Status status)
			: base(status, addition: true)
		{
		}
	}
}
