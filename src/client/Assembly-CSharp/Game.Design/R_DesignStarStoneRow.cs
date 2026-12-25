using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignStarStoneRow : IDesignRTRow
	{
		private int _slotElementType;

		private int _element1;

		private int _element2;

		private int _element3;

		private int _element4;

		private int _element5;

		private int _element6;

		private int _element7;

		private int _insertGroup;

		private int _levelGroup;

		private int _upgradePrice;

		private int _expGroup;

		private int _id;

		private List<int> _elementList;

		private bool _mbIsAvailable;

		public int SlotElementType => _slotElementType;

		public int LevelGroup => _levelGroup;

		public int UpgradePrice => _upgradePrice;

		public int ExpGroup => _expGroup;

		public int Id => _id;

		public int InserGroup => _insertGroup;

		public List<int> ElementList => _elementList;

		public R_DesignStarStoneRow(byte[] aryBys, ref int iPos)
		{
			_slotElementType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element7 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_insertGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_levelGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradePrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_expGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_elementList = null;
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
			_elementList = new List<int> { _element1, _element2, _element3, _element4, _element5, _element6, _element7 };
		}

		public void Dispose()
		{
		}
	}
}
