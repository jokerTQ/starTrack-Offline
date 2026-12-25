namespace Game.Player.Status.Case
{
	public class IncreaseElementBeingDamaged : IncreaseOrDecreaseElementBeingDamaged
	{
		public IncreaseElementBeingDamaged(Status status)
			: base(status, addition: true)
		{
		}
	}
}
