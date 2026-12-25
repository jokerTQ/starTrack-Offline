namespace Game.Player.Status.Case
{
	public class IncreaseSpellingTarry : IncreaseOrDecreaseSpellingTarry
	{
		public IncreaseSpellingTarry(Status status)
			: base(status, addition: true)
		{
		}
	}
}
