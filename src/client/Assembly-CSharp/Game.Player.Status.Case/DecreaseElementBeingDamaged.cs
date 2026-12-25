namespace Game.Player.Status.Case
{
	public class DecreaseElementBeingDamaged : IncreaseOrDecreaseElementBeingDamaged
	{
		public DecreaseElementBeingDamaged(Status status)
			: base(status, addition: false)
		{
		}
	}
}
