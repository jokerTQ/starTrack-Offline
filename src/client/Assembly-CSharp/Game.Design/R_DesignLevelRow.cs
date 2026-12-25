using System;
using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignLevelRow : IDesignRTRow
	{
		private int _lvMin;

		private int _lvMax;

		private int _ivalIdStart;

		private int _ivalIdEnd;

		private int _id;

		private Dictionary<int, R_DesignLevelIvalRow> _ivalRowLookup;

		private bool _mbIsAvailable;

		public int LvMin => _lvMin;

		public int LvMax => _lvMax;

		public int Id => _id;

		public R_DesignLevelRow(byte[] aryBys, ref int iPos)
		{
			_lvMin = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lvMax = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ivalIdStart = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ivalIdEnd = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ivalRowLookup = null;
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public int GetXpCap(int lv)
		{
			return _ivalRowLookup.ContainsKey(lv) ? _ivalRowLookup[lv].XpCap : 0;
		}

		public bool GetLvAutoUpdate(int lv)
		{
			return _ivalRowLookup.ContainsKey(lv) && _ivalRowLookup[lv].LvAutoUpdate;
		}

		public void OnParsed()
		{
			if (_lvMax < _lvMin)
			{
				throw new Exception("Field _lvMax must be larger than field _lvMin");
			}
			if (_ivalIdEnd < _ivalIdStart)
			{
				throw new Exception("Field _ivalIdEnd must be larger than field _ivalIdStart");
			}
			if (_ivalIdEnd - _ivalIdStart < _lvMax - _lvMin)
			{
				throw new Exception("Invalid number of intervals detected");
			}
			int num = _ivalIdStart;
			_ivalRowLookup = new Dictionary<int, R_DesignLevelIvalRow>();
			for (int i = _lvMin; i <= _lvMax; i++)
			{
				if (!RTDesignUtil.LevelIvalForm.HasRow(num))
				{
					throw new Exception(string.Format("ID '{0}' not found in form '{1}'", num, "R_DesignLevelIvalForm"));
				}
				_ivalRowLookup[i] = RTDesignUtil.LevelIvalForm.GetRow(num);
				num++;
			}
		}

		public void Dispose()
		{
			if (_ivalRowLookup != null && _ivalRowLookup.Count > 0)
			{
				_ivalRowLookup.Clear();
			}
			_ivalRowLookup = null;
		}
	}
}
