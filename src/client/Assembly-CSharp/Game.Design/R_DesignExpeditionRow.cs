using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignExpeditionRow : IDesignRTRow
	{
		private int _worldID;

		private int _sectionID;

		private int _nameID;

		private int _sectionLV;

		private int _lockCLV;

		private int _costTime;

		private BytesString _costMira;

		private BytesString _costItem;

		private int _lockMode;

		private int _getExp;

		private int _getID1;

		private int _getCount1;

		private int _getLimit1;

		private int _getID2;

		private int _getCount2;

		private int _getLimit2;

		private int _dropID;

		private int _id;

		public int costMiraCount;

		public int miraLuck;

		public int costItemID;

		public int costItemCount;

		public int itemLuck;

		public List<RollItem> certainList;

		private bool _mbIsAvailable;

		public int WorldID => _worldID;

		public int SectionID => _sectionID;

		public int NameID => _nameID;

		public int SectionLV => _sectionLV;

		public int CostTime => _costTime;

		public int LockMode => _lockMode;

		public int DropID => _dropID;

		public int Id => _id;

		public int LockCabinLv => _lockCLV;

		public R_DesignExpeditionRow(byte[] aryBys, ref int iPos)
		{
			_worldID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sectionID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nameID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sectionLV = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lockCLV = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costTime = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costMira = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_costItem = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_lockMode = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getExp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getID1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getCount1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getLimit1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getID2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getCount2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_getLimit2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dropID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			costMiraCount = 0;
			miraLuck = 0;
			costItemID = 0;
			costItemCount = 0;
			itemLuck = 0;
			certainList = new List<RollItem>();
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			string[] array = _costMira.ToString().Split(',');
			if (array.Length == 2)
			{
				costMiraCount = int.Parse(array[0]);
				miraLuck = int.Parse(array[1]);
			}
			else
			{
				costMiraCount = 0;
				miraLuck = 0;
			}
			string[] array2 = _costItem.ToString().Split(',');
			if (array2.Length == 3)
			{
				costItemID = int.Parse(array2[0]);
				costItemCount = int.Parse(array2[1]);
				itemLuck = int.Parse(array2[2]);
			}
			else
			{
				costItemID = 0;
				costItemCount = 0;
				itemLuck = 0;
			}
			if (certainList == null)
			{
				certainList = new List<RollItem>();
			}
			certainList.Add(new RollItem
			{
				ID = _getID1,
				Count = _getCount1,
				Limit = _getLimit1
			});
			certainList.Add(new RollItem
			{
				ID = _getID2,
				Count = _getCount2,
				Limit = _getLimit2
			});
		}

		public void Dispose()
		{
			if (certainList != null && certainList.Count > 0)
			{
				certainList.Clear();
			}
			certainList = null;
			_costMira.Dispose();
			_costItem.Dispose();
		}
	}
}
