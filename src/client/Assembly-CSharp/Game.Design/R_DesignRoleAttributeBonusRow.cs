using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignRoleAttributeBonusRow : IDesignRTRow
	{
		private int _diceCount;

		private int _attrID_1;

		private int _point_1;

		private int _attrID_2;

		private int _point_2;

		private int _attrID_3;

		private int _point_3;

		private int _attrID_4;

		private int _point_4;

		private int _attrID_5;

		private int _point_5;

		private int _attrID_6;

		private int _point_6;

		private int _attrID_7;

		private int _point_7;

		private int _attrID_8;

		private int _point_8;

		private int _attrID_9;

		private int _point_9;

		private int _attrID_10;

		private int _point_10;

		private int _id;

		private Dictionary<int, int> _attrBonus;

		private List<int> _attrIDs;

		private bool _mbIsAvailable;

		public int DiceCount => _diceCount;

		public int Id => _id;

		public List<int> AttrIDs => _attrIDs;

		public Dictionary<int, int> AttrBonus => _attrBonus;

		public R_DesignRoleAttributeBonusRow(byte[] aryBys, ref int iPos)
		{
			_diceCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_7 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_7 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_8 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_8 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_9 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_9 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrID_10 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_point_10 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrBonus = null;
			_attrIDs = null;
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
			int[] array = new int[10] { _attrID_1, _attrID_2, _attrID_3, _attrID_4, _attrID_5, _attrID_6, _attrID_7, _attrID_8, _attrID_9, _attrID_10 };
			int[] array2 = new int[10] { _point_1, _point_2, _point_3, _point_4, _point_5, _point_6, _point_7, _point_8, _point_9, _point_10 };
			_attrBonus = new Dictionary<int, int>();
			_attrIDs = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				int num2 = array2[i];
				if (num > 0 && num2 > 0)
				{
					_attrBonus.Add(num, num2);
					_attrIDs.Add(num);
				}
			}
		}

		public void Dispose()
		{
		}
	}
}
