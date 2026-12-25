using System;
using System.Collections.Generic;
using System.Text;
using Defines;
using Game.Common;
using Game.Core.Design;
using Game.Gui.Component.RewardReport;
using Game.Player.TrainingEvent;

namespace Game.Design
{
	public struct R_DesignTrainingEventRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__REWARDTYPE = 3;

		private const byte C_FIELD_LEN__REWARDID = 3;

		private const byte C_FIELD_LEN__REWARDAMOUNT = 3;

		private const byte C_FIELD_LEN__STAGEACHV = 3;

		private const int MAX_ITEM_NUMBER = 3;

		private const int MAX_STAGE_ACHV_NUMBER = 3;

		private const int DIFFICULTY_STR_START = 19051;

		private int _book;

		private int _bookStr;

		private int _chapter;

		private int _chapterStr;

		private int _section;

		private int _sectionStr;

		private int _sort;

		private int _difficulty;

		private int _quest;

		private int _type;

		private int _icon;

		private int _attribute;

		private int _battleScore;

		private int _ap;

		private int _dailyTimes;

		private int _trigger;

		private int _action;

		private int _grade;

		private int _rewardExp;

		private int[] _rewardType;

		private int[] _rewardId;

		private int[] _rewardAmount;

		private int _rewardText;

		private int _chapterAchvGroup;

		private int[] _stageAchv;

		private int _bcPurchaseGroup;

		private int _rushGift;

		private bool _closeRush;

		private int _cTrigger;

		private int _cStage;

		private BytesString _weekday;

		private int _dateTimeZone;

		private BytesString _dateStart;

		private BytesString _dateEnd;

		private int _closeType;

		private int _closeParam;

		private int _extraResetType;

		private int _extraResetParam;

		private int _clearGift;

		private int _newName;

		private int _newDesc;

		private bool _noticeEnable;

		private int _noticeStage;

		private int _noticeNote;

		private int _consumItem;

		private int _id;

		private string _questName;

		private string _questDescription;

		private string _questDescOnQualify;

		public List<RRewardReport> RewardReportItemList;

		public List<int> Weekdays;

		public DateTime DateStart;

		public DateTime DateEnd;

		private bool _mbIsAvailable;

		public int Book => _book;

		public int Chapter => _chapter;

		public int Section => _section;

		public int Sort => _sort;

		public int Difficulty => _difficulty;

		public int Quest => _quest;

		public int Type => _type;

		public int Icon => _icon;

		public int Attribute => _attribute;

		public int BattleScore => _battleScore;

		public int DailyTimes => _dailyTimes;

		public int Trigger => _trigger;

		public int Action => _action;

		public int Grade => _grade;

		public int ChapterAchvGroup => _chapterAchvGroup;

		public int[] StageAchv => _stageAchv;

		public int RushGift => _rushGift;

		public bool CloseRush => _closeRush;

		public int CTrigger => _cTrigger;

		public int CStage => _cStage;

		public int CloseType => _closeType;

		public int CloseParam => _closeParam;

		public int ExtraResetType => _extraResetType;

		public int ExtraResetParam => _extraResetParam;

		public int ClearGift => _clearGift;

		public bool NoticeEnable => _noticeEnable;

		public int NoticeStage => _noticeStage;

		public int ConsumItem => _consumItem;

		public int Id => _id;

		public int AP => _ap;

		public int RewardTextID => _rewardText;

		public int BCPurchaseGroup => _bcPurchaseGroup;

		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(_questName))
				{
					return _questName;
				}
				return GetText(_newName);
			}
		}

		public string BookStr => GetText(_bookStr);

		public string ChapterStr => GetText(_chapterStr);

		public string SectionStr => GetText(_sectionStr);

		public string difficultyStr => GetText(_difficulty + 19051);

		public string Description
		{
			get
			{
				if (!string.IsNullOrEmpty(_questDescription))
				{
					return _questDescription;
				}
				return GetText(_newDesc);
			}
		}

		public string UnlockHint
		{
			get
			{
				if (!string.IsNullOrEmpty(_questDescOnQualify))
				{
					return _questDescOnQualify;
				}
				return GetText(_noticeNote);
			}
		}

		public int TimeZone => _dateTimeZone;

		public R_DesignTrainingEventRow(byte[] aryBys, ref int iPos)
		{
			_book = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_bookStr = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chapter = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chapterStr = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_section = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sectionStr = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_difficulty = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_quest = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attribute = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_battleScore = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_ap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dailyTimes = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_trigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_action = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_grade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardExp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardType = new int[3];
			for (int i = 0; i < _rewardType.Length; i++)
			{
				_rewardType[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_rewardId = new int[3];
			for (int j = 0; j < _rewardId.Length; j++)
			{
				_rewardId[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_rewardAmount = new int[3];
			for (int k = 0; k < _rewardAmount.Length; k++)
			{
				_rewardAmount[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_rewardText = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chapterAchvGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stageAchv = new int[3];
			for (int l = 0; l < _stageAchv.Length; l++)
			{
				_stageAchv[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_bcPurchaseGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rushGift = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_closeRush = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cTrigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cStage = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_weekday = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_dateTimeZone = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dateStart = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_dateEnd = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_closeType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_closeParam = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_extraResetType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_extraResetParam = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_clearGift = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_newName = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_newDesc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_noticeEnable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_noticeStage = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_noticeNote = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_consumItem = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_questName = null;
			_questDescription = null;
			_questDescOnQualify = null;
			RewardReportItemList = null;
			Weekdays = null;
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
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 3; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 3; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int l = 0; l < 3; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			RewardReportItemList = new List<RRewardReport>();
			if (_rewardExp != 0)
			{
				RewardReportItemList.Add(new RRewardReport(RewardReportItemType.Level, 1, _rewardExp));
			}
			if (Type == 1 || Type == 3)
			{
				List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(RushGift, withoutAccumulate: true);
				for (int i = 0; i < giftBoxReward.Count; i++)
				{
					RRewardReport rRewardReport = giftBoxReward[i];
					RewardReportItemList.Add(new RRewardReport(rRewardReport.Type, rRewardReport.ID, rRewardReport.Amount));
				}
			}
			if (RTDesignUtil.QuestForm.HasRow(_quest))
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(_quest);
				_questName = row.Name;
				_questDescription = row.DescOnPending;
				_questDescOnQualify = row.DescOnQualify;
			}
			if (_bcPurchaseGroup != 0)
			{
				_extraResetType = 1;
				_extraResetParam = _bcPurchaseGroup;
			}
			Weekdays = new List<int>();
			if (!_weekday.IsNullOrEmpty())
			{
				string[] array = _weekday.ToString().Split(',');
				for (int j = 0; j < array.Length; j++)
				{
					Weekdays.Add(int.Parse(array[j]));
				}
			}
			DateStart = ((!_dateStart.IsNullOrEmpty()) ? TrainingEventUtil.ToUtcDate(_dateStart.ToString(), _dateTimeZone) : new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
			DateEnd = ((!_dateEnd.IsNullOrEmpty()) ? TrainingEventUtil.ToUtcDate(_dateEnd.ToString(), _dateTimeZone) : new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
			if (DateStart >= DateEnd)
			{
				throw new Exception("Start date should not later than end date");
			}
		}

		public void Dispose()
		{
			_rewardType = null;
			_rewardId = null;
			_rewardAmount = null;
			_stageAchv = null;
			if (RewardReportItemList != null && RewardReportItemList.Count > 0)
			{
				RewardReportItemList.Clear();
			}
			RewardReportItemList = null;
		}

		private string GetText(int id)
		{
			if (id == 0)
			{
				return string.Empty;
			}
			return RTDesignUtil.TextForm.GetText(id);
		}

		public string GetDropSourceName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Book == 0 || Book == 1)
			{
				stringBuilder.Append(difficultyStr);
				stringBuilder.Append("-");
				stringBuilder.Append(ChapterStr);
			}
			else if (Book == 2 || Book == 3)
			{
				stringBuilder.Append(ChapterStr);
			}
			return stringBuilder.ToString();
		}
	}
}
