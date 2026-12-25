namespace Game.Player.Status.Case
{
	public class DecreaseAllElementSpellingTarry : IncreaseOrDecreaseAllElementSpellingTarry
	{
		public DecreaseAllElementSpellingTarry(Status status)
			: base(status, addition: false)
		{
		}
	}
}
