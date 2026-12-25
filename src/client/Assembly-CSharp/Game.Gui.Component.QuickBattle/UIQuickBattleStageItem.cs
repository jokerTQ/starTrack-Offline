using System;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Achievement;
using Game.Player.Common;
using Game.Player.TrainingEvent;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleStageItem : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] _goBackgrounds;

		[SerializeField]
		private UISprite _spCharIcon;

		[SerializeField]
		private GameObject _goOpen;

		[SerializeField]
		private GameObject _goLock;

		[SerializeField]
		private GameObject _goBattleInfo;

		[SerializeField]
		private UIButton _btnStage;

		[SerializeField]
		private UIButton _btnReward;

		[SerializeField]
		private UILabel _lbUnlockHint;

		[SerializeField]
		private UILabel _lbQuestName;

		[SerializeField]
		private UILabel _lbCostAP;

		[SerializeField]
		private UILabel _lbCount;

		[SerializeField]
		private UIButton _btnReset;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private UISprite _spTreasureBoxClosed;

		[SerializeField]
		private UISprite _spTreasureBoxOpened;

		[SerializeField]
		private GameObject _goStatusNew;

		[SerializeField]
		private GameObject _goStatusClear;

		[SerializeField]
		private GameObject _goRatingStarMenu;

		[SerializeField]
		private UISprite[] _spRatingStar;

		private readonly string _SPNAME_TREASUREBOX_COMMON_CLOSED = "DailyBonus_box1_close";

		private readonly string _SPNAME_TREASUREBOX_COMMON_OPENED = "DailyBonus_box1_open";

		private readonly string _SPNAME_TREASUREBOX_MEDIUM_CLOSED = "DailyBonus_box2_close";

		private readonly string _SPNAME_TREASUREBOX_MEDIUM_OPENED = "DailyBonus_box2_open";

		private readonly string _SPNAME_TREASUREBOX_HIGH_CLOSED = "DailyBonus_box3_close";

		private readonly string _SPNAME_TREASUREBOX_HIGH_OPENED = "DailyBonus_box3_open";

		private readonly string _SPNAME_RATING_ACHV_ACHIEVED = "ui_gacha_info_star";

		private readonly string _SPNAME_RATING_ACHV_PROCEEDING = "ui_gacha_info_star_empty";

		private readonly string _COUNT_UNLIMITED_TEXT = "- / -";

		private readonly int _COUNT_UNLIMITED_NUMBER = -1;

		private int _miDesignTrainingEventRowId;

		private Action<UIQuickBattleStageItem> _stageOnClickAction;

		private Action<UIQuickBattleStageItem> _rewardOnClickAction;

		private Action<UIQuickBattleStageItem> _resetOnClickAction;

		public R_DesignTrainingEventRow RowInfo => RTDesignUtil.TrainingEventForm.GetRow(_miDesignTrainingEventRowId);

		public bool IsRemainCountEnough { get; private set; }

		private void OnEnable()
		{
			_spCharIcon.spriteName = string.Empty;
			AddEvent();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		private void OnDestroy()
		{
			_stageOnClickAction = null;
			_rewardOnClickAction = null;
			_resetOnClickAction = null;
		}

		public void SetRowInfo(R_DesignTrainingEventRow teRow)
		{
			_miDesignTrainingEventRowId = teRow.Id;
			RefreshInfo();
		}

		public void SetStageOnClickAction(Action<UIQuickBattleStageItem> action)
		{
			_stageOnClickAction = action;
		}

		public void SetRewardOnClickAction(Action<UIQuickBattleStageItem> action)
		{
			_rewardOnClickAction = action;
		}

		public void SetResetOnClickAction(Action<UIQuickBattleStageItem> action)
		{
			_resetOnClickAction = action;
		}

		public void Refresh()
		{
			RefreshInfo();
		}

		public void ButtonStageOnClick()
		{
			if (_stageOnClickAction != null && RowInfo.IsAvailable())
			{
				_stageOnClickAction(this);
			}
		}

		public void ButtonRewardOnClick()
		{
			if (_rewardOnClickAction != null && RowInfo.IsAvailable())
			{
				_rewardOnClickAction(this);
			}
		}

		public void ButtonResetOnClick()
		{
			if (_resetOnClickAction != null && RowInfo.IsAvailable())
			{
				_resetOnClickAction(this);
			}
		}

		private void AchievementConditionChanged(AchievementEvent evt)
		{
			SetRatingInfo();
		}

		private void RefreshInfo()
		{
			if (!RowInfo.IsAvailable())
			{
				return;
			}
			if (!TrainingEventUtil.IsStageBrowsable(_miDesignTrainingEventRowId))
			{
				Log.Warn("Training event ID {0} is not browsable", _miDesignTrainingEventRowId);
				return;
			}
			bool flag = TrainingEventUtil.IsStageStartable(_miDesignTrainingEventRowId);
			SetBackground(flag);
			SetQuestTitleLable();
			SetTreasureBoxIcon();
			if (flag)
			{
				ShowOpenContent();
			}
			else
			{
				ShowLockContent();
			}
		}

		private void SetBackground(bool isOpen)
		{
			for (int i = 0; i < _goBackgrounds.Length; i++)
			{
				_goBackgrounds[i].SetGoActive(bActive: false);
			}
			if (isOpen)
			{
				if (Enum.IsDefined(typeof(TrainingEventStageType), RowInfo.Type))
				{
					_goBackgrounds[RowInfo.Type].SetGoActive(bActive: true);
					return;
				}
				Log.Warn("Unknown stage type {0}", RowInfo.Type);
			}
		}

		private void SetQuestTitleLable()
		{
			_lbQuestName.text = RowInfo.Name;
		}

		private void SetTreasureBoxIcon()
		{
			int grade = RowInfo.Grade;
			if (!Enum.IsDefined(typeof(PanelQuickBattle.GradeType), (PanelQuickBattle.GradeType)grade))
			{
				_btnReward.gameObject.SetGoActive(bActive: false);
				return;
			}
			_btnReward.gameObject.SetGoActive(bActive: true);
			bool flag = TrainingEventUtil.IsStageCleared(_miDesignTrainingEventRowId);
			_spTreasureBoxClosed.gameObject.SetGoActive(!flag);
			_spTreasureBoxOpened.gameObject.SetGoActive(flag);
			_spTreasureBoxClosed.spriteName = GetTreasureBoxClosedSpriteName(grade);
			_spTreasureBoxOpened.spriteName = GetTreasureBoxOpenedSpriteName(grade);
		}

		private void ShowOpenContent()
		{
			_goOpen.SetGoActive(bActive: true);
			_goLock.SetGoActive(bActive: false);
			_goBattleInfo.SetGoActive(bActive: false);
			_btnStage.enabled = RowInfo.Type != 3;
			SetStageIsExecutable();
			SetStatusIcon();
			SetCountLabel();
			SetBattleInfo();
		}

		private void ShowLockContent()
		{
			_goOpen.SetGoActive(bActive: false);
			_goLock.SetGoActive(bActive: true);
			_goBattleInfo.SetGoActive(bActive: false);
			_btnStage.enabled = false;
			SetUnlockHintLabel();
		}

		private void SetStageIsExecutable()
		{
			int dailyTimes = RowInfo.DailyTimes;
			if (dailyTimes == _COUNT_UNLIMITED_NUMBER)
			{
				IsRemainCountEnough = true;
				return;
			}
			int enteredCount = GetEnteredCount(_miDesignTrainingEventRowId);
			int num = dailyTimes - enteredCount;
			IsRemainCountEnough = ((num > 0) ? true : false);
		}

		private void SetStatusIcon()
		{
			bool flag = TrainingEventUtil.IsStageCleared(_miDesignTrainingEventRowId);
			_goStatusNew.SetGoActive(!flag);
			_goStatusClear.SetGoActive(flag);
		}

		private void SetCountLabel()
		{
			int dailyTimes = RowInfo.DailyTimes;
			bool flag = dailyTimes == _COUNT_UNLIMITED_NUMBER;
			bool flag2 = RowInfo.ExtraResetType != 0;
			bool flag3 = RowInfo.Type == 1;
			string text = _COUNT_UNLIMITED_TEXT;
			bool bActive = false;
			bool bActive2 = false;
			if (flag3)
			{
				if (!flag)
				{
					int enteredCount = GetEnteredCount(_miDesignTrainingEventRowId);
					int num = dailyTimes - enteredCount;
					text = string.Format(CommonUtil.GetText(2805), num, dailyTimes);
					if (flag2 && num <= 0)
					{
						bActive2 = true;
					}
					else
					{
						bActive = true;
					}
				}
				else
				{
					bActive = true;
				}
			}
			_lbCount.text = text;
			_lbCount.gameObject.SetGoActive(bActive);
			_btnReset.gameObject.SetGoActive(bActive2);
		}

		private void SetBattleInfo()
		{
			if (RowInfo.Type == 1 || RowInfo.Type == 3)
			{
				_goBattleInfo.SetGoActive(bActive: true);
				SetCharIcon();
				SetCostAPLabel();
				SetElementIcon();
				SetRatingInfo();
			}
		}

		private void SetCharIcon()
		{
			AtlasUtil.LoadAtlas(RowInfo.Icon, _spCharIcon);
		}

		private void SetCostAPLabel()
		{
			if (RowInfo.AP > 0)
			{
				_lbCostAP.gameObject.SetGoActive(bActive: true);
				_lbCostAP.text = $"{RowInfo.AP}";
			}
			else
			{
				_lbCostAP.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetElementIcon()
		{
			CommonUtil.SetElementSprite(_spElement, (ElementType)RowInfo.Attribute);
		}

		private void SetRatingInfo()
		{
			int[] stageAchv = RowInfo.StageAchv;
			bool flag = false;
			for (int i = 0; i < stageAchv.Length; i++)
			{
				if (stageAchv[i] != 0)
				{
					flag = true;
					break;
				}
			}
			_goRatingStarMenu.SetGoActive(flag);
			if (!flag)
			{
				return;
			}
			for (int j = 0; j < stageAchv.Length; j++)
			{
				if (j < _spRatingStar.Length)
				{
					int num = stageAchv[j];
					if (num == 0)
					{
						_spRatingStar[j].gameObject.SetGoActive(bActive: false);
						continue;
					}
					_spRatingStar[j].gameObject.SetGoActive(bActive: true);
					Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(num);
					_spRatingStar[j].spriteName = ((achievement == null || !achievement.IsAchieved) ? _SPNAME_RATING_ACHV_PROCEEDING : _SPNAME_RATING_ACHV_ACHIEVED);
				}
			}
		}

		private void SetUnlockHintLabel()
		{
			_lbUnlockHint.text = RowInfo.UnlockHint;
		}

		private bool IsResetGroupValid(int group)
		{
			return Enum.IsDefined(typeof(TrainingEventPurchaseGroup), group);
		}

		private int GetEnteredCount(int trainigEventID)
		{
			int result = 0;
			if (SingletonBase<PlayerTrainingEvent>.Instance.EntranceData.ContainsKey(trainigEventID))
			{
				result = SingletonBase<PlayerTrainingEvent>.Instance.EntranceData[trainigEventID];
			}
			return result;
		}

		private string GetTreasureBoxClosedSpriteName(int grade)
		{
			string result = string.Empty;
			switch (grade)
			{
			case 0:
				result = _SPNAME_TREASUREBOX_COMMON_CLOSED;
				break;
			case 1:
				result = _SPNAME_TREASUREBOX_MEDIUM_CLOSED;
				break;
			case 2:
				result = _SPNAME_TREASUREBOX_HIGH_CLOSED;
				break;
			}
			return result;
		}

		private string GetTreasureBoxOpenedSpriteName(int grade)
		{
			string result = string.Empty;
			switch (grade)
			{
			case 0:
				result = _SPNAME_TREASUREBOX_COMMON_OPENED;
				break;
			case 1:
				result = _SPNAME_TREASUREBOX_MEDIUM_OPENED;
				break;
			case 2:
				result = _SPNAME_TREASUREBOX_HIGH_OPENED;
				break;
			}
			return result;
		}

		private void AddEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, AchievementConditionChanged);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, AchievementConditionChanged);
		}
	}
}
