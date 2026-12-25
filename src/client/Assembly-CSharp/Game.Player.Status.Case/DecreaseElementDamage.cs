namespace Game.Player.Status.Case
{
	public class DecreaseElementDamage : IncreaseOrDecreaseElementDamage
	{
		public DecreaseElementDamage(Status status)
			: base(status, addition: false)
		{
		}
	}
}
