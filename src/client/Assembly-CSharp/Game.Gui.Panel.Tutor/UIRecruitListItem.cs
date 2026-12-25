using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.RewardReport;
using Game.Player.General;
using Game.Player.Referee;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UIRecruitListItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _playerName;

		[SerializeField]
		private UILabel _playerLevel;

		[SerializeField]
		private GameObject _nextLevelTital;

		[SerializeField]
		private UILabel _nextLevel;

		[SerializeField]
		private UILabel _timestemp;

		[SerializeField]
		private UIClick _btnRemove;

		[SerializeField]
		private GameObject _finishTag;

		[SerializeField]
		private UIRewardReportItem _rewardItem;

		[SerializeField]
		private UISprite _headShot;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _oid;

		private RefereeInfo _refereeInfo;

		public Action<RefereeInfo> OnRemove { get; set; }

		public void SetInfo(RefereeInfo info)
		{
			_refereeInfo = info;
			_playerName.text = info.PlayerInfo.playername;
			_playerLevel.text = info.PlayerInfo.alv.ToString();
			if (_refereeInfo.PlayerInfo.alv >= RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				_nextLevel.text = string.Empty;
				_nextLevelTital.SetGoActive(bActive: false);
			}
			else
			{
				_nextLevel.text = RefereeUtil.GetNextRewardLevel(_refereeInfo, _refereeInfo.PlayerInfo.alv).ToString();
				_nextLevelTital.SetGoActive(bActive: true);
			}
			_timestemp.text = string.Format(CommonUtil.GetText(140), CommonUtil.ParseLoginTimeToHour(info.PlayerInfo.updatetime));
			_rarity.SetRarity(0, 0);
			_oid.text = CommonUtil.PName(info.PlayerInfo.otype, info.PlayerInfo.oid);
			UpdateRewardContent();
			UpdateFinishTag();
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(info.PlayerInfo.icon, _headShot);
		}

		private void OnEnable()
		{
			_btnRemove.Event.AddNotExistListener(1, OnRemoveClick);
		}

		private void OnDisable()
		{
			_btnRemove.Event.RemoveExistListener(1, OnRemoveClick);
		}

		private void OnDestroy()
		{
			OnRemove = null;
		}

		private void OnRemoveClick(UIClickEvent evt)
		{
			Log.Info("---------- remove");
			OnRemove.SafeInvoke(_refereeInfo);
		}

		private void UpdateRewardContent()
		{
			int result = 0;
			if (!int.TryParse(_nextLevel.text, out result))
			{
				result = RTDesignUtil.TutorForm.HighestRewardLevel;
			}
			if (result >= RTDesignUtil.TutorForm.HighestRewardLevel)
			{
				_rewardItem.Clear();
				return;
			}
			List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(RTDesignUtil.TutorForm.GetTutorReward(result).GTutor);
			if (giftBoxReward.Count <= 0)
			{
				_rewardItem.Clear();
				return;
			}
			RRewardReport rRewardReport = giftBoxReward[0];
			_rewardItem.SetInfo(rRewardReport.Type, rRewardReport.ID, rRewardReport.Amount, 1f);
		}

		private void UpdateFinishTag()
		{
			bool flag = RTDesignUtil.TutorForm.HighestRewardLevel <= _refereeInfo.PlayerInfo.alv;
			_finishTag.SetGoActive(flag && _refereeInfo.state.Equals(_refereeInfo.PlayerInfo.alv.ToString()));
		}
	}
}
