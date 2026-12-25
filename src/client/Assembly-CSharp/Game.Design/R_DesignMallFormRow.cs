using System;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignMallFormRow : IDesignRTRow
	{
		private int _tab;

		private int _sort;

		private int _time_zone;

		private BytesString _start_time;

		private BytesString _end_time;

		private int _times_limited;

		private int _reset_type;

		private BytesString _name;

		private int _goods_box;

		private int _currency_type;

		private int _price;

		private BytesString _registration_id;

		private int _bonus_mail_id;

		private BytesString _tag_text;

		private int _icon;

		private BytesString _desc;

		private BytesString _banner;

		private int _banner_ver;

		private int _trigger_id;

		private int _holding_time;

		private int _id;

		private bool _mbIsAvailable;

		public int Tab => _tab;

		public int Sort => _sort;

		public string Name => _name.ToString();

		public int Price => _price;

		public int Icon => _icon;

		public string Desc => _desc.ToString();

		public string Banner => _banner.ToString();

		public int Id => _id;

		public int TimeZone => _time_zone;

		public string StartTime => _start_time.ToString();

		public string EndTime => _end_time.ToString();

		public int TimesLimited => _times_limited;

		public int ResetType => _reset_type;

		public int GoodsBox => _goods_box;

		public int CurrencyType => _currency_type;

		public string RegistrationId => _registration_id.ToString();

		public int BonusMailId => _bonus_mail_id;

		public string TagText => _tag_text.ToString();

		public int BannerVer => _banner_ver;

		public int TriggerId => _trigger_id;

		public int HoldingTime => _holding_time;

		public R_DesignMallFormRow(byte[] aryBys, ref int iPos)
		{
			_tab = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_time_zone = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_start_time = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_end_time = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_times_limited = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_reset_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_name = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_goods_box = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_currency_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_registration_id = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_bonus_mail_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_tag_text = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_desc = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_banner = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_banner_ver = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_trigger_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_holding_time = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_price < 0)
			{
				throw new Exception($"Field '{_price}' must be larger than 0");
			}
			if (_tab != 99 && !Enum.IsDefined(typeof(MallPageType), _tab))
			{
				throw new Exception($"Field '{_tab}' is not in MallPageType");
			}
		}

		public void Dispose()
		{
		}
	}
}
