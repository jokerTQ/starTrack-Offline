namespace Game.Player.Status.Case
{
	public class IncreaseElementDamage : IncreaseOrDecreaseElementDamage
	{
		public IncreaseElementDamage(Status status)
			: base(status, addition: true)
		{
		}
	}
}
