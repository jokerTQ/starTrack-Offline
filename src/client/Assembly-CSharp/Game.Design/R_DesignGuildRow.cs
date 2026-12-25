using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignGuildRow : IDesignRTRow
	{
		private int _group;

		private int _sort;

		private int _level;

		private BytesString _icon;

		private int _nameID;

		private int _lockLV;

		private int _needXP;

		private int _Count1;

		private int _XP1;

		private int _Count16;

		private int _XP16;

		private int _Count32;

		private int _XP32;

		private int _Count33;

		private int _XP33;

		private int _Count34;

		private int _XP34;

		private int _Count35;

		private int _XP35;

		private int _Count36;

		private int _XP36;

		private int _Count37;

		private int _XP37;

		private int _Count38;

		private int _XP38;

		private int _skillID;

		private int _param;

		private int _id;

		public Dictionary<int, int[]> CurrencyToXP;

		private bool _mbIsAvailable;

		public int group => _group;

		public int sort => _sort;

		public int level => _level;

		public string icon => _icon.ToString();

		public int nameID => _nameID;

		public int lockLV => _lockLV;

		public int needXP => _needXP;

		public int skillID => _skillID;

		public int param => _param;

		public int Id => _id;

		public R_DesignGuildRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_nameID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lockLV = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_needXP = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count16 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP16 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count32 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP32 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count33 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP33 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count34 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP34 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count35 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP35 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count36 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP36 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count37 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP37 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_Count38 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_XP38 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			CurrencyToXP = new Dictionary<int, int[]>();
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
			if (CurrencyToXP == null)
			{
				CurrencyToXP = new Dictionary<int, int[]>();
			}
			CurrencyToXP.Add(1, new int[2] { _Count1, _XP1 });
			CurrencyToXP.Add(16, new int[2] { _Count16, _XP16 });
			CurrencyToXP.Add(32, new int[2] { _Count32, _XP32 });
			CurrencyToXP.Add(33, new int[2] { _Count33, _XP33 });
			CurrencyToXP.Add(34, new int[2] { _Count34, _XP34 });
			CurrencyToXP.Add(35, new int[2] { _Count35, _XP35 });
			CurrencyToXP.Add(36, new int[2] { _Count36, _XP36 });
			CurrencyToXP.Add(37, new int[2] { _Count37, _XP37 });
			CurrencyToXP.Add(38, new int[2] { _Count38, _XP38 });
		}

		public void Dispose()
		{
			if (CurrencyToXP != null && CurrencyToXP.Count > 0)
			{
				for (int i = 0; i < CurrencyToXP.Count; i++)
				{
					CurrencyToXP[i] = null;
				}
				CurrencyToXP.Clear();
			}
			CurrencyToXP = null;
		}
	}
}
