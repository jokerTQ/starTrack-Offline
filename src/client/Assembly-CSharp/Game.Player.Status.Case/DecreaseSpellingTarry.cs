namespace Game.Player.Status.Case
{
	public class DecreaseSpellingTarry : IncreaseOrDecreaseSpellingTarry
	{
		public DecreaseSpellingTarry(Status status)
			: base(status, addition: false)
		{
		}
	}
}
