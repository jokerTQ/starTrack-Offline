namespace Game.Player.Status.Case
{
	public class DecreaseAllElementAdd : IncreaseOrDecreaseAllElementAdd
	{
		public DecreaseAllElementAdd(Status status)
			: base(status, addition: false)
		{
		}
	}
}
