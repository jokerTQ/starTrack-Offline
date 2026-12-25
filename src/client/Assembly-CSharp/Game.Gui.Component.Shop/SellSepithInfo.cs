using System;
using Game.Player.Currency;

namespace Game.Gui.Component.Shop
{
	[Serializable]
	public class SellSepithInfo
	{
		public CurrencyType currType;

		public int productId;

		public int now;

		public int sell;

		public int mira;

		public SellSepithInfo()
		{
			currType = CurrencyType.SepithEarth;
			productId = 0;
			now = 0;
			sell = 0;
			mira = 0;
		}

		public SellSepithInfo(SellSepithInfo info)
		{
			currType = info.currType;
			productId = info.productId;
			now = info.now;
			sell = info.sell;
			mira = info.mira;
		}

		public SellSepithInfo Clone()
		{
			return new SellSepithInfo(this);
		}
	}
}
