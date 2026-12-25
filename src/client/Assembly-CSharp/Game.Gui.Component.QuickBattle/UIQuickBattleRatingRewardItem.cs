using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.RewardReport;
using Game.Player.Achievement;
using Game.Player.Session;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleRatingRewardItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbGoal;

		[SerializeField]
		private UILabel _lbPercentage;

		[SerializeField]
		private UISprite _spPercentage;

		[SerializeField]
		private GameObject _goMark;

		[SerializeField]
		private GameObject _goNotify;

		[SerializeField]
		private UIPlayTween _ptReceived;

		private int _achvID;

		private bool _sendingRpc;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ReceiveRewardButtonOnClick;
		}

		private void OnEnable()
		{
			AddEvent();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		public void SetAchvID(int achvID)
		{
			_achvID = achvID;
			RefreshInfo();
		}

		private void RewardReceivingSuccess(AchievementEvent evt)
		{
			RewardReceivingSuccessEventArgs rewardReceivingSuccessEventArgs = (RewardReceivingSuccessEventArgs)evt.EventArgs;
			int achvID = rewardReceivingSuccessEventArgs.AchvID;
			if (achvID == _achvID)
			{
				CloseLoadingMinor();
				RefreshInfo();
				ShowRewardReceivedMessage(_achvID);
				_goMark.SetGoActive(bActive: true);
				_ptReceived.Play(forward: true);
			}
		}

		private void ReceiveRewardButtonOnClick(GameObject go)
		{
			Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(_achvID);
			if (achievement != null)
			{
				if (achievement.IsAchieved && achievement.IsUnrewarded)
				{
					SendReceiveRewardRpc();
				}
				else
				{
					ShowRewardInfo();
				}
			}
		}

		private void ShowRewardInfo()
		{
			RewardUtil.ShowAchievementRewardContent(_achvID, string.Empty, ReportType.QuickBattlePreview);
		}

		private void SendReceiveRewardRpc()
		{
			OpenLoadingMinor();
			SingletonBase<PlayerAchievement>.Instance.ReceiveReward(_achvID, 0f);
		}

		private void RefreshInfo()
		{
			Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(_achvID);
			base.gameObject.SetGoActive(achievement != null);
			if (achievement != null)
			{
				SetGoalCount(achievement.Design.CheckCount);
				SetPercentage(achievement.Percentage);
				SetRewardReceivedMark(achievement.IsAchieved && !achievement.IsUnrewarded);
				SetNotifyActive(achievement.IsAchieved && achievement.IsUnrewarded);
			}
		}

		private void SetGoalCount(int count)
		{
			_lbGoal.text = $"{count}";
		}

		private void SetPercentage(int percentage)
		{
			_spPercentage.fillAmount = 1f - (float)percentage / 100f;
			_spPercentage.gameObject.SetGoActive(bActive: true);
			_lbPercentage.text = $"{percentage}%";
			_lbPercentage.gameObject.SetGoActive(percentage != 100);
		}

		private void SetRewardReceivedMark(bool active)
		{
			_goMark.SetGoActive(active);
		}

		private void SetNotifyActive(bool active)
		{
			_goNotify.SetGoActive(active);
		}

		private void ShowRewardReceivedMessage(int achvID)
		{
			AchievementUtil.ShowAchievementReward(achvID);
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("QuickBattleRatingReward");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("QuickBattleRatingReward");
		}

		private void AddEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, RewardReceivingSuccess);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, RewardReceivingSuccess);
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			CloseLoadingMinor();
		}
	}
}
