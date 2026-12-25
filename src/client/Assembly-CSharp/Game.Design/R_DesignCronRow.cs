using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCronRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__INTARGS = 4;

		private const byte C_FIELD_LEN__STRARGS = 4;

		private BytesString _year;

		private BytesString _month;

		private BytesString _day;

		private BytesString _hour;

		private BytesString _minute;

		private BytesString _wday;

		private int _repeattimes;

		private int _action;

		private int[] _intargs;

		private BytesString[] _strargs;

		private int _id;

		public Dictionary<int, int> IntArgs;

		public Dictionary<int, List<string>> StrArgs;

		private bool _mbIsAvailable;

		public string Year => _year.ToString();

		public string Month => _month.ToString();

		public string Day => _day.ToString();

		public string Hour => _hour.ToString();

		public string Minute => _minute.ToString();

		public string Wday => _wday.ToString();

		public int Repeattimes => _repeattimes;

		public int Action => _action;

		public int Id => _id;

		public R_DesignCronRow(byte[] aryBys, ref int iPos)
		{
			_year = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_month = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_day = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_hour = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_minute = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_wday = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_repeattimes = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_action = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_intargs = new int[4];
			for (int i = 0; i < _intargs.Length; i++)
			{
				_intargs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_strargs = new BytesString[4];
			for (int j = 0; j < _strargs.Length; j++)
			{
				ref BytesString reference = ref _strargs[j];
				reference = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			IntArgs = new Dictionary<int, int>();
			StrArgs = new Dictionary<int, List<string>>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 4; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 4; j++)
			{
				DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			for (int i = 0; i < _intargs.Length; i++)
			{
				IntArgs.Add(i + 1, _intargs[i]);
			}
			for (int j = 0; j < _strargs.Length; j++)
			{
				if (_strargs[j].IsNullOrEmpty())
				{
					continue;
				}
				List<string> list = new List<string>();
				string[] array = _strargs[j].ToString().Split(',');
				for (int k = 0; k < array.Length; k++)
				{
					if (!string.IsNullOrEmpty(array[k]))
					{
						list.Add(array[k]);
					}
				}
				if (list.Count > 0)
				{
					StrArgs.Add(j + 1, list);
				}
			}
		}

		public void Dispose()
		{
			if (IntArgs != null && IntArgs.Count > 0)
			{
				IntArgs.Clear();
			}
			IntArgs = null;
			_intargs = null;
			if (StrArgs != null && StrArgs.Count > 0)
			{
				StrArgs.Clear();
			}
			StrArgs = null;
			_strargs = null;
		}
	}
}
