namespace Game.Player.Status.Case
{
	public class IncreaseAllElementSpellingTarry : IncreaseOrDecreaseAllElementSpellingTarry
	{
		public IncreaseAllElementSpellingTarry(Status status)
			: base(status, addition: true)
		{
		}
	}
}
