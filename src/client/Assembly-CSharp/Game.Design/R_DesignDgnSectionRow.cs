using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public struct R_DesignDgnSectionRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__WIPE_OUT_TICKETS = 2;

		private int _secType;

		private int _secFmt;

		private int _secNameId;

		private int _secDescribeId;

		private bool _enableTip;

		private int _musicId;

		private int _notifyId;

		private int _dgnType;

		private int _difficulty;

		private BytesString _suggestPower;

		private int _baseMorale;

		private int _tickMorale;

		private int _ap_ticket;

		private int _withdrawRate;

		private int _resultId;

		private int _defalutCP;

		private BytesString _campingScenes;

		private bool _moraleEnable;

		private int _expValue;

		private int _explorationType;

		private int[] _wipe_out_tickets;

		private int _id;

		private string _musicExt;

		private string _music;

		public string SecName;

		public string SecDescribe;

		public string SecFmt;

		public List<int> WipeOutTickets;

		private bool _mbIsAvailable;

		public static readonly R_DesignDgnSectionRow Empty = default(R_DesignDgnSectionRow);

		public bool EnableTip => _enableTip;

		public int MusicId => _musicId;

		public int NotifyId => _notifyId;

		public int DgnType => _dgnType;

		public int Difficulty => _difficulty;

		public string SuggestPower => _suggestPower.ToString();

		public int BaseMorale => _baseMorale;

		public int TickMorale => _tickMorale;

		public int WithdrawRate => _withdrawRate;

		public int ResultId => _resultId;

		public string CampingScenes => _campingScenes.ToString();

		public bool MoraleEnable => _moraleEnable;

		public int ExplorationType => _explorationType;

		public int Id => _id;

		public int DefaultCP => _defalutCP;

		public int SectionType => _secType;

		public int ApTicket => _ap_ticket;

		public string Music => _music;

		public string MusicExtension => _musicExt;

		public int Exp => _expValue;

		public R_DesignDgnSectionRow(byte[] aryBys, ref int iPos)
		{
			_secType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_secFmt = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_secNameId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_secDescribeId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_enableTip = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_musicId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_notifyId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dgnType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_difficulty = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_suggestPower = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_baseMorale = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_tickMorale = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ap_ticket = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_withdrawRate = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_resultId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_defalutCP = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_campingScenes = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_moraleEnable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_expValue = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_explorationType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_wipe_out_tickets = new int[2];
			for (int i = 0; i < _wipe_out_tickets.Length; i++)
			{
				_wipe_out_tickets[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_musicExt = null;
			_music = null;
			SecName = null;
			SecDescribe = null;
			SecFmt = null;
			WipeOutTickets = null;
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 2; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ParseBgm();
			ParseTicket();
		}

		public void Dispose()
		{
			_wipe_out_tickets = null;
			_musicExt = null;
			_music = null;
		}

		private void ParseBgm()
		{
			R_DesignTextForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignTextForm>();
			SecName = binForm.GetText(_secNameId);
			SecDescribe = binForm.GetText(_secDescribeId);
			SecFmt = binForm.GetText(_secFmt);
			if (!SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignBgmForm>().HasRow(MusicId))
			{
				return;
			}
			R_DesignBgmRow row = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignBgmForm>().GetRow(MusicId);
			if (!(row.BgmName == string.Empty))
			{
				string[] array = row.BgmName.Split('.');
				if (array.Length == 2)
				{
					_music = array[0];
					_musicExt = array[1];
				}
				else
				{
					Debug.LogError($"music format error :{row.BgmName}");
				}
			}
		}

		private void ParseTicket()
		{
			WipeOutTickets = new List<int>();
			int num = 0;
			for (int i = 0; i < _wipe_out_tickets.Length; i++)
			{
				num = _wipe_out_tickets[i];
				if (num != 0)
				{
					if (WipeOutTickets.Contains(num))
					{
						throw new Exception($"the ticket id = {num} is exsit, in row id = {Id} ");
					}
					WipeOutTickets.Add(num);
				}
			}
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			return obj is R_DesignDgnSectionRow && Equals((R_DesignDgnSectionRow)obj);
		}

		public bool Equals(R_DesignDgnSectionRow other)
		{
			return Id == other.Id;
		}

		public static bool operator ==(R_DesignDgnSectionRow lhs, R_DesignDgnSectionRow rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(R_DesignDgnSectionRow lhs, R_DesignDgnSectionRow rhs)
		{
			return !lhs.Equals(rhs);
		}
	}
}
