using System;
using System.Collections.Generic;
using System.Globalization;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignGachaBoxRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__GACHATARGET = 5;

		private const byte C_FIELD_LEN__GACHATARGETPIC = 5;

		private const byte C_FIELD_LEN__GACHATARGETINFO = 5;

		private int _order;

		private int _gachaType;

		private int _gachaMethod;

		private int _gachaMethod2;

		private int _dailyGachaMethod;

		private int _fastGacha;

		private int _pregachaVersion;

		private int _mallId;

		private int _spTicket4;

		private int _spTicket5;

		private int _spTicket6;

		private int _progressPrice;

		private int _gachaGroupId;

		private int _boxType;

		private int resetCost;

		private int _dailyLimited;

		private int _boxLimited;

		private int _unlockNotify;

		private int _dateTz;

		private BytesString _startTime;

		private BytesString _endTime;

		private int _boxCover;

		private int[] _gachaTarget;

		private int[] _gachaTargetPic;

		private int[] _gachaTargetInfo;

		private int _lastOne;

		private int _n_ratio;

		private int _hn_ratio;

		private int _r_ratio;

		private int _sr_ratio;

		private int _ssr_ratio;

		private int _ur_ratio;

		private int _le_ratio;

		private int _id;

		public List<float> RarityRatio;

		public Dictionary<int, int> SpTicketMap;

		public DateTime UtcDateStart;

		public DateTime UtcDateEnd;

		private bool _mbIsAvailable;

		public int Order => _order;

		public int GachaType => _gachaType;

		public int GachaMethod => _gachaMethod;

		public int GachaMethod2 => _gachaMethod2;

		public int DailyGachaMethod => _dailyGachaMethod;

		public int FastGacha => _fastGacha;

		public int PregachaVersion => _pregachaVersion;

		public int MallId => _mallId;

		public int SpTicket4 => _spTicket4;

		public int SpTicket5 => _spTicket5;

		public int SpTicket6 => _spTicket6;

		public int ProgressPrice => _progressPrice;

		public int GachaGroupId => _gachaGroupId;

		public int BoxType => _boxType;

		public int ResetCost => resetCost;

		public int DailyLimited => _dailyLimited;

		public int BoxLimited => _boxLimited;

		public int UnlockNotify => _unlockNotify;

		public int DateTz => _dateTz;

		public string StartTime => _startTime.ToString();

		public string EndTime => _endTime.ToString();

		public int BoxCover => _boxCover;

		public int[] GachaTarget => _gachaTarget;

		public int[] GachaTargetPic => _gachaTargetPic;

		public int[] GachaTargetInfo => _gachaTargetInfo;

		public int LastOne => _lastOne;

		public int Id => _id;

		public int NRatio => _n_ratio;

		public int HNRatio => _hn_ratio;

		public int RRatio => _r_ratio;

		public int SRRatio => _sr_ratio;

		public int SSRRatio => _ssr_ratio;

		public int URRatio => _ur_ratio;

		public int LERatio => _le_ratio;

		public R_DesignGachaBoxRow(byte[] aryBys, ref int iPos)
		{
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaMethod = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaMethod2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dailyGachaMethod = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fastGacha = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_pregachaVersion = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mallId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_spTicket4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_spTicket5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_spTicket6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_progressPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaGroupId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boxType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			resetCost = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dailyLimited = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boxLimited = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockNotify = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dateTz = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_startTime = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_endTime = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_boxCover = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaTarget = new int[5];
			for (int i = 0; i < _gachaTarget.Length; i++)
			{
				_gachaTarget[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_gachaTargetPic = new int[5];
			for (int j = 0; j < _gachaTargetPic.Length; j++)
			{
				_gachaTargetPic[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_gachaTargetInfo = new int[5];
			for (int k = 0; k < _gachaTargetInfo.Length; k++)
			{
				_gachaTargetInfo[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_lastOne = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_n_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_hn_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_r_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sr_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ssr_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ur_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_le_ratio = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			RarityRatio = new List<float>();
			SpTicketMap = new Dictionary<int, int>();
			UtcDateStart = default(DateTime);
			UtcDateEnd = default(DateTime);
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 5; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 5; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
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
			UtcDateStart = ToUtcDate(_startTime.ToString(), _dateTz);
			UtcDateEnd = ToUtcDate(_endTime.ToString(), _dateTz);
			if (UtcDateStart >= UtcDateEnd)
			{
				throw new Exception("Start date should not later than end date");
			}
			SetRarityRatio();
			SpTicketMap = new Dictionary<int, int>();
			if (_spTicket4 != 0)
			{
				SpTicketMap[1] = _spTicket4;
			}
			if (_spTicket5 != 0)
			{
				SpTicketMap[2] = _spTicket5;
			}
			if (_spTicket6 != 0)
			{
				SpTicketMap[3] = _spTicket6;
			}
		}

		public void Dispose()
		{
			_gachaTarget = null;
			_gachaTargetPic = null;
			_gachaTargetInfo = null;
			if (RarityRatio != null && RarityRatio.Count > 0)
			{
				RarityRatio.Clear();
			}
			RarityRatio = null;
			if (SpTicketMap != null && SpTicketMap.Count > 0)
			{
				SpTicketMap.Clear();
			}
			SpTicketMap = null;
			_startTime.Dispose();
			_endTime.Dispose();
		}

		private DateTime ToUtcDate(string rawDate, int tz)
		{
			DateTime value = DateTime.ParseExact(rawDate, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
			value -= new TimeSpan(tz, 0, 0);
			return DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}

		private void SetRarityRatio()
		{
			int num = 0;
			if (RarityRatio == null)
			{
				RarityRatio = new List<float>();
			}
			num = NRatio + HNRatio + RRatio + SRRatio + SSRRatio + URRatio + LERatio;
			RarityRatio.Add(0f);
			RarityRatio.Add((float)NRatio / (float)num);
			RarityRatio.Add((float)HNRatio / (float)num);
			RarityRatio.Add((float)RRatio / (float)num);
			RarityRatio.Add((float)SRRatio / (float)num);
			RarityRatio.Add((float)SSRRatio / (float)num);
			RarityRatio.Add((float)URRatio / (float)num);
			RarityRatio.Add((float)LERatio / (float)num);
		}
	}
}
