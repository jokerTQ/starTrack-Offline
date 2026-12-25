using Game.Design;

namespace Game.Shop
{
	public class ShopData
	{
		public int Id { get; private set; }

		public int ShopId { get; private set; }

		public int ProductType { get; private set; }

		public int ItemType { get; private set; }

		public int Order { get; private set; }

		public int ItemId { get; private set; }

		public int Amount { get; set; }

		public int Cost { get; private set; }

		public ShopData(R_DesignShopRow data)
		{
			Id = data.Id;
			ShopId = data.ShopId;
			ProductType = data.ProductType;
			ItemType = data.ItemType;
			Order = data.Order;
			ItemId = data.ItemId;
			Amount = data.Amount;
			Cost = data.Cost;
		}

		public ShopData(ShopData data)
		{
			Id = data.Id;
			ShopId = data.ShopId;
			ProductType = data.ProductType;
			ItemType = data.ItemType;
			Order = data.Order;
			ItemId = data.ItemId;
			Amount = data.Amount;
			Cost = data.Cost;
		}

		public ShopData Clone()
		{
			return new ShopData(this);
		}
	}
}
