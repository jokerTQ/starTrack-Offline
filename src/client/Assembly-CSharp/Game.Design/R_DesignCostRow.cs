using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCostRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__CURRTYPE = 8;

		private const byte C_FIELD_LEN__CURRAMOUNT = 8;

		private const byte C_FIELD_LEN__ITEMID = 8;

		private const byte C_FIELD_LEN__ITEMAMOUNT = 8;

		private int[] _currType;

		private int[] _currAmount;

		private int[] _itemId;

		private int[] _itemAmount;

		private int _id;

		private bool _mbIsAvailable;

		public int[] CurrType => _currType;

		public int[] CurrAmount => _currAmount;

		public int[] ItemId => _itemId;

		public int[] ItemAmount => _itemAmount;

		public int Id => _id;

		public R_DesignCostRow(byte[] aryBys, ref int iPos)
		{
			_currType = new int[8];
			for (int i = 0; i < _currType.Length; i++)
			{
				_currType[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_currAmount = new int[8];
			for (int j = 0; j < _currAmount.Length; j++)
			{
				_currAmount[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_itemId = new int[8];
			for (int k = 0; k < _itemId.Length; k++)
			{
				_itemId[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_itemAmount = new int[8];
			for (int l = 0; l < _itemAmount.Length; l++)
			{
				_itemAmount[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 8; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 8; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 8; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 8; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_currType = null;
			_currAmount = null;
			_itemId = null;
			_itemAmount = null;
		}
	}
}
