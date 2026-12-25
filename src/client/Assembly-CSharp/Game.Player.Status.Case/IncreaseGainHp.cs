namespace Game.Player.Status.Case
{
	public class IncreaseGainHp : IncreaseOrDecreaseGainHp
	{
		public IncreaseGainHp(Status status)
			: base(status, addition: true)
		{
		}
	}
}
