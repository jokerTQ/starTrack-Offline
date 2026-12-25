namespace Game.Player.Status.Case
{
	public class IncreaseAllElementAdd : IncreaseOrDecreaseAllElementAdd
	{
		public IncreaseAllElementAdd(Status status)
			: base(status, addition: true)
		{
		}
	}
}
