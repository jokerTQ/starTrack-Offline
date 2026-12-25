using System;
using Game.Design;
using UnityEngine;

namespace Game.Shop
{
	[Serializable]
	public class ProductData
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private int _shopId;

		[SerializeField]
		private int _productType;

		[SerializeField]
		private int _itemType;

		[SerializeField]
		private int _order;

		[SerializeField]
		private int _itemId;

		[SerializeField]
		private int _amount;

		[SerializeField]
		private int _costId;

		[SerializeField]
		private int _itemObjType;

		[SerializeField]
		private int _itemCount;

		public int Id => _id;

		public int ShopId => _shopId;

		public int ProductType => _productType;

		public int ItemType => _itemType;

		public int Order => _order;

		public int ItemId => _itemId;

		public int ItemObjType => _itemObjType;

		public int ItemCount => _itemCount;

		public int Amount
		{
			get
			{
				return _amount;
			}
			set
			{
				_amount = value;
			}
		}

		public int CostId => _costId;

		public ProductData(R_DesignShopRow data)
		{
			_id = data.Id;
			_shopId = data.ShopId;
			_productType = data.ProductType;
			_itemType = data.ItemType;
			_order = data.Order;
			_itemId = data.ItemId;
			_amount = data.Amount;
			_costId = data.Cost;
			_itemObjType = data.ItemObjType;
			_itemCount = data.ItemCount;
		}

		public ProductData(ProductData data)
		{
			_id = data.Id;
			_shopId = data.ShopId;
			_productType = data.ProductType;
			_itemType = data.ItemType;
			_order = data.Order;
			_itemId = data.ItemId;
			_amount = data.Amount;
			_costId = data.CostId;
			_itemObjType = data.ItemObjType;
			_itemCount = data.ItemCount;
		}

		public ProductData Clone()
		{
			return new ProductData(this);
		}
	}
}
