using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Achievement;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.TutorialAchievement
{
	public class UITutorialAchievement : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptReward;

		[SerializeField]
		private UIPlayTween _ptRefresh;

		[SerializeField]
		private UILabel _lbAchvTitle;

		[SerializeField]
		private UILabel _lbRewardName;

		[SerializeField]
		private UILabel _lbRewardAmount;

		[SerializeField]
		private UILabel _lbAchvPercentage;

		[SerializeField]
		private UISprite _spRewardIcon;

		[SerializeField]
		private UISprite _spRewardNotifier;

		[SerializeField]
		private UIButton _btnRewardReceive;

		[SerializeField]
		private UIButton _btnExit;

		private readonly string _DEFAULT_ATLAS_PATH = "item/atlas_icon_item";

		private readonly string _DEFAULT_SPRITE_NAME = "ui_icon_artifact";

		private int _targetAchvID;

		private bool _sendingRewardRpc;

		private void Start()
		{
			_btnRewardReceive.gameObject.GetOrAddComponent<UIEventListener>().onClick = RewardButtonOnClick;
			_btnExit.gameObject.GetOrAddComponent<UIEventListener>().onClick = ExitButtonOnClick;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, OnRewardSuccessReceived);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(5, OnRewardFailureReceived);
			ShowContent();
			_ptEnter.Play(forward: true);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_sendingRewardRpc = false;
				SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, OnRewardSuccessReceived);
				SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(5, OnRewardFailureReceived);
			}
		}

		public void RewardPlayTweenOnFinished()
		{
			if (SingletonBase<PlayerAchievement>.Instance.HasAnyTutorialProceeding())
			{
				_ptRefresh.Play(forward: true);
				ShowContent();
			}
			else
			{
				EventDelegate.Add(_ptEnter.onFinished, CloseUI, oneShot: true);
				_ptEnter.Play(forward: false);
			}
			_sendingRewardRpc = false;
		}

		private void RewardButtonOnClick(GameObject go)
		{
			if (!_sendingRewardRpc)
			{
				SendRewardRpc();
			}
		}

		private void ExitButtonOnClick(GameObject go)
		{
			if (!_sendingRewardRpc)
			{
				EventDelegate.Add(_ptEnter.onFinished, CloseUI, oneShot: true);
				_ptEnter.Play(forward: false);
			}
		}

		private void SendRewardRpc()
		{
			_sendingRewardRpc = true;
			OpenLoadingMinor();
			SingletonBase<PlayerAchievement>.Instance.ReceiveReward(_targetAchvID, 0f);
		}

		private void OnRewardSuccessReceived(AchievementEvent evt)
		{
			_sendingRewardRpc = false;
			CloseLoadingMinor();
			_btnRewardReceive.isEnabled = false;
			_ptReward.Play(forward: true);
		}

		private void OnRewardFailureReceived(AchievementEvent evt)
		{
			Log.Warn("Reward receiving of achievement {0} failed", _targetAchvID);
			BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			_sendingRewardRpc = false;
			CloseLoadingMinor();
		}

		public void RefreshContent()
		{
			if (!_sendingRewardRpc)
			{
				ShowContent();
			}
		}

		private void ShowContent()
		{
			List<int> tutorialList = RTDesignUtil.AchievementForm.TutorialList;
			for (int i = 0; i < tutorialList.Count; i++)
			{
				int achvID = tutorialList[i];
				Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvID);
				if (!achievement.IsAchieved)
				{
					AchievementInProceeding(achievement);
					ActivateRewardNotifier(active: false);
					return;
				}
				if (achievement.IsUnrewarded)
				{
					AchievementInProceeding(achievement);
					ActivateRewardNotifier(active: true);
					return;
				}
			}
			AllAchievementComplete();
			ActivateRewardNotifier(active: false);
		}

		private void AchievementInProceeding(Achievement achv)
		{
			_targetAchvID = achv.ID;
			_lbAchvTitle.text = achv.Name;
			SetAchievementRewardName(_lbRewardName, achv);
			_lbRewardAmount.text = $"{achv.Design.RewardAmount}";
			_lbAchvPercentage.text = $"{achv.Percentage}%";
			SetAchievementRewardIcon(_spRewardIcon, achv);
			_btnRewardReceive.isEnabled = achv.IsUnrewarded;
		}

		private void AllAchievementComplete()
		{
			_targetAchvID = -1;
			_lbAchvTitle.text = CommonUtil.GetText(99994);
			_lbRewardName.text = "-";
			_lbRewardAmount.text = "-";
			_lbAchvPercentage.text = "-";
			AtlasUtil.LoadAtlas(_DEFAULT_ATLAS_PATH, _DEFAULT_SPRITE_NAME, _spRewardIcon, LoadAtlasOptions.MakePixelPerfect);
			_btnRewardReceive.isEnabled = false;
		}

		private void ActivateRewardNotifier(bool active)
		{
			_spRewardNotifier.gameObject.SetGoActive(active);
		}

		private void SetAchievementRewardName(UILabel uiLabel, Achievement achv)
		{
			uiLabel.text = achv.RewardName;
		}

		private void SetAchievementRewardIcon(UISprite uiSprite, Achievement achv)
		{
			AtlasUtil.LoadAtlas(achv.RewardSpriteID, uiSprite, LoadAtlasOptions.MakePixelPerfect, null, 40);
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("TutorialAchievement");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("TutorialAchievement");
		}

		private void CloseUI()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
