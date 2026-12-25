using System;
using System.Globalization;
using Defines;
using Game.Core.Design;
using TitanUtil;

namespace Game.Design
{
	public struct R_DesignBulletinRow : IDesignRTRow
	{
		private int _date_time_zone;

		private BytesString _date_start;

		private BytesString _date_end;

		private int _banner;

		private BytesString _desc;

		private int _order;

		private int _open_url_trigger;

		private int _open_panel_trigger;

		private int _id;

		public DateTime DateStart;

		public DateTime DateEnd;

		private bool _mbIsAvailable;

		public int Banner => _banner;

		public string Desc => _desc.ToString();

		public int Order => _order;

		public int Id => _id;

		public bool InDuration => DateTime.UtcNow >= DateStart && DateTime.UtcNow <= DateEnd;

		public int OpenUrlTrigger => _open_url_trigger;

		public int OpenPanelTrigger => _open_panel_trigger;

		public R_DesignBulletinRow(byte[] aryBys, ref int iPos)
		{
			_date_time_zone = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_date_start = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_date_end = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_banner = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_desc = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_open_url_trigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_open_panel_trigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			DateStart = default(DateTime);
			DateEnd = default(DateTime);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			DateStart = ((!_date_start.IsNullOrEmpty()) ? ToUtcDate(_date_start.ToString(), _date_time_zone) : GetDefaultStartDate());
			DateEnd = ((!_date_end.IsNullOrEmpty()) ? ToUtcDate(_date_end.ToString(), _date_time_zone) : GetDefaultEndDate());
			if (DateStart >= DateEnd)
			{
				Log.Error("Start date should not later than end date, row ID = {0}", Id);
			}
		}

		public void Dispose()
		{
			_date_start.Dispose();
			_date_end.Dispose();
			_desc.Dispose();
		}

		private DateTime GetDefaultStartDate()
		{
			return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		}

		private DateTime GetDefaultEndDate()
		{
			return new DateTime(2100, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		}

		private static DateTime ToUtcDate(string dateStr, int tz)
		{
			DateTime value = DateTime.ParseExact(dateStr, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
			value -= new TimeSpan(tz, 0, 0);
			return DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}
	}
}
