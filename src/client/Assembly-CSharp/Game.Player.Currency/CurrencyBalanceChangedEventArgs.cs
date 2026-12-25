namespace Game.Player.Currency
{
	public class CurrencyBalanceChangedEventArgs
	{
		public CurrencyType Type { get; set; }

		public long Delta { get; set; }

		public long NewBC { get; set; }
	}
}
