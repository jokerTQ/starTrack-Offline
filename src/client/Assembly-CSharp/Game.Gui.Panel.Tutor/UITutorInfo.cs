using System.Collections.Generic;
using Game.Common;
using Game.Common.Checker;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.RewardReport;
using Game.Player.Level;
using Game.Player.Referee;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UITutorInfo : MonoBehaviour
	{
		private const string _REWARD_WAIT = "_REWARD_WAIT";

		[SerializeField]
		private UIRewardReportItem _reportItem;

		[SerializeField]
		private UITutor _tutor;

		[SerializeField]
		private UILabel _nextRewradLevel;

		[SerializeField]
		private GameObject _finishTag;

		[SerializeField]
		private UIClick _getAllRewardBtn;

		private RefereeInfo _referral;

		private int _rewardLevel;

		private UIButton _rewardBtn;

		private void OnEnable()
		{
			AddEvents();
			InitUI();
		}

		private void OnDisable()
		{
			RemoveEvents();
		}

		private void InitUI()
		{
			_rewardBtn = _getAllRewardBtn.GetComponent<UIButton>();
			_referral = SingletonBase<PlayerReferee>.Instance.referral;
			_tutor.Show(_referral, showRemoveOption: true);
			_finishTag.SetGoActive(bActive: false);
			UpdateRewardInfo();
		}

		private void AddEvents()
		{
			SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(2, OnLvChange);
			_getAllRewardBtn.Event.AddNotExistListener(1, OnGetAllClick);
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(3, OnSync);
			_tutor.OnRemoveBtnClick = RemoveReferral;
		}

		private void RemoveEvents()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerLevel>.Instance.Event.RemoveExistListener(2, OnLvChange);
				_getAllRewardBtn.Event.RemoveExistListener(1, OnGetAllClick);
				SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(3, OnSync);
				_tutor.OnRemoveBtnClick = null;
			}
		}

		private void OnLvChange(LevelEvent e)
		{
			InitUI();
		}

		private void OnGetAllClick(UIClickEvent obj)
		{
			Log.Info("====***** Get All Collect");
			CheckerArgs checkerArgs = new CheckerArgs();
			checkerArgs.AddCheckMailFull();
			if (CheckerUtil.Check(checkerArgs))
			{
				BR.GPanelMgr.RegPureNeedShow("_REWARD_WAIT");
				SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(4, OnRewardReply);
				SingletonBase<PlayerReferee>.Instance.RequestServerRefereeRewards();
			}
		}

		private void RemoveReferral()
		{
			SingletonBase<PlayerReferee>.Instance.RequestServerRefereeRemove(_referral.PlayerInfo.uid);
		}

		private void UpdateRewardInfo()
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			_rewardLevel = RefereeUtil.GetNextRewardLevel(_referral, uniqueLevel.Lv);
			CheckIsHighestLevelAndRewardFinish();
			SetRewardContent();
			CheckBtnShow();
		}

		private void CheckIsHighestLevelAndRewardFinish()
		{
			if (_rewardLevel > RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				_finishTag.SetGoActive(bActive: true);
				return;
			}
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			int num = int.Parse(_referral.state);
			_finishTag.SetGoActive(num >= RTDesignUtil.TutorForm.HighestRewardLevel && num == uniqueLevel.Lv);
		}

		private void SetRewardContent()
		{
			int num = _rewardLevel;
			if (_rewardLevel > RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				num = RTDesignUtil.TutorForm.HighestRewardLevel;
			}
			_nextRewradLevel.text = num.ToString();
			R_DesignTutorRow tutorReward = RTDesignUtil.TutorForm.GetTutorReward(num);
			if (!tutorReward.IsAvailable())
			{
				Log.Error("can not get reward info lv:{0}", num);
				return;
			}
			if (!RTDesignUtil.GiftboxForm.GetRow(tutorReward.GRecruit).IsAvailable())
			{
				Log.Error("can not find gift id :{0}", tutorReward.GRecruit);
				return;
			}
			List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(tutorReward.GRecruit);
			if (giftBoxReward.Count == 0)
			{
				_reportItem.Clear();
				return;
			}
			RRewardReport rRewardReport = giftBoxReward[0];
			_reportItem.SetInfo(rRewardReport.Type, rRewardReport.ID, rRewardReport.Amount, 1f);
		}

		private void CheckBtnShow()
		{
			if (_rewardLevel > RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				_rewardBtn.isEnabled = false;
				return;
			}
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			int num = int.Parse(_referral.state);
			if (num == uniqueLevel.Lv)
			{
				_rewardBtn.isEnabled = false;
			}
			else if (_rewardLevel > uniqueLevel.Lv)
			{
				_rewardBtn.isEnabled = false;
			}
			else
			{
				_rewardBtn.isEnabled = uniqueLevel.Lv >= _rewardLevel;
			}
		}

		private void OnRewardReply(RefereeEvent obj)
		{
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(4, OnRewardReply);
			BR.GPanelMgr.UnRegPureNeedShow("_REWARD_WAIT");
			BR.GSceneMgr.ShowConfirmMsg(2001401, null);
			_rewardBtn.isEnabled = false;
		}

		private void OnSync(RefereeEvent e)
		{
			InitUI();
		}
	}
}
