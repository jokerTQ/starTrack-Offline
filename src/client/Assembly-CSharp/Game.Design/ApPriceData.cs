namespace Game.Design
{
	public class ApPriceData
	{
		public int Price { get; private set; }

		public string PriceText { get; private set; }

		public bool Discount { get; private set; }

		public bool CanBuy { get; private set; }

		public ApPriceData()
		{
			Price = 0;
			PriceText = "－";
			Discount = false;
			CanBuy = false;
		}

		public ApPriceData(int price, int discount)
		{
			Price = ((discount != 0) ? discount : price);
			PriceText = Price.ToString();
			Discount = discount != 0;
			CanBuy = true;
		}
	}
}
