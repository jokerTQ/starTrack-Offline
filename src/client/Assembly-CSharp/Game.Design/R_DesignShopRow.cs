using Defines;
using Game.Core.Design;
using Game.Shop;

namespace Game.Design
{
	public struct R_DesignShopRow : IDesignRTRow
	{
		private const int DEFAULT_PROPORTION = 10000;

		private int _shopId;

		private int _dateTz;

		private BytesString _startTime;

		private int _duration;

		private int _productType;

		private int _proportion;

		private int _itemType;

		private int _order;

		private int _itemObjType;

		private int _itemId;

		private int _itemCount;

		private int _amount;

		private int _cost;

		private int _id;

		public ProductData ProductData;

		private bool _mbIsAvailable;

		public int ShopId => _shopId;

		public int DateTz => _dateTz;

		public string StartTime => _startTime.ToString();

		public int Duration => _duration;

		public int ProductType => _productType;

		public int ItemType => _itemType;

		public int Order => _order;

		public int ItemObjType => _itemObjType;

		public int ItemId => _itemId;

		public int ItemCount => _itemCount;

		public int Amount => _amount;

		public int Cost => _cost;

		public int Id => _id;

		public float Proportion => (float)_proportion / 10000f;

		public R_DesignShopRow(byte[] aryBys, ref int iPos)
		{
			_shopId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dateTz = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_startTime = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_duration = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_productType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_proportion = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemObjType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_amount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cost = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ProductData = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ProductData = new ProductData(this);
		}

		public void Dispose()
		{
			ProductData = null;
		}
	}
}
