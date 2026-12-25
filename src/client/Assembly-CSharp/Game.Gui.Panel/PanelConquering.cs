using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.Conquering;
using Game.Gui.Component.RewardReport;
using Game.Player.Backpack;
using Game.Player.Conquering;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelConquering : PanelBase
	{
		private const int c_unset_team_id = -1;

		[SerializeField]
		private int _openingTrigger;

		[SerializeField]
		private UIPlayTween _ptMenuEnter;

		[SerializeField]
		private UIPlayTween _ptTeamEnter;

		[SerializeField]
		private UIPlayTween _ptTeamSelectEnter;

		[SerializeField]
		private UIButton _btnShop;

		[SerializeField]
		private UIButton _btnRestart;

		[SerializeField]
		private UIButton _btnTeamEdit;

		[SerializeField]
		private UIButton _btnTutorial;

		[SerializeField]
		private GameObject _tutorialObj;

		[SerializeField]
		private GameObject _recoomendObj;

		[SerializeField]
		private UILabel _lbStageProgress;

		[SerializeField]
		private UILabel _lbRemainCount;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UIConqueringStageItem _stageItem;

		[SerializeField]
		private UIConqueringRewardItem _rewardItem;

		[SerializeField]
		private UIConqueringRivalMenu _rivalMenu;

		[SerializeField]
		private UISlider _sliderBar;

		[SerializeField]
		private UISprite _spriteBarForeground;

		[SerializeField]
		private UISprite _spriteBarBackground;

		[SerializeField]
		private UIConqueringEditTeam _editTeam;

		[SerializeField]
		private UIConqueringTeamSelectMenu _teamSelectMenu;

		[SerializeField]
		private UIRemoteCtrl _stageRemoteCtrl;

		private int _stageID;

		private int _rewardID;

		private List<UIConqueringStageItem> _stageItemList = new List<UIConqueringStageItem>();

		private List<UIConqueringRewardItem> _rewardItemList = new List<UIConqueringRewardItem>();

		public static bool isEnteredBattle;

		private int _miConfirmSendStartBattleTeamID = -1;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public void OpenPanel()
		{
		}

		protected override void OnPanelAwake()
		{
			_btnShop.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonShopOnClick;
			_btnRestart.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonRestartOnClick;
			_btnTeamEdit.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonTeamEditOnClick;
			_btnTutorial.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonTutorialOnClick;
			_editTeam.ConfirmOnClick = TeamEditConfirmOnClickAction;
			_rivalMenu.ConfirmOnClick = RivalMenuOnClickAction;
			_rivalMenu.RecommendOnClick = RivaMenuOnClickRecoomend;
			_teamSelectMenu.ConfirmOnClick = TeamSelectConfirmOnClickAction;
			_teamSelectMenu.CancelOnClick = TeamSelectCancelOnClickAction;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (!CheckOpeningTrigger())
			{
				ClosePanel();
				return;
			}
			BR.GPanelMgr.AddPanelAliveRef("panel_conquering", BR.GPanelMgr);
			_ptMenuEnter.Play(forward: true);
			InitUI();
			SetEvent();
			SendSyncRPC();
			isEnteredBattle = false;
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void SetEvent()
		{
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(1, ConqueringDataSync);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(2, ConqueringNewRound);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(3, ConqueringBattleStart);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(4, ConqueringBattleEnd);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(5, ConqueringReward);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(6, ConqueringRestart);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(7, ConqueringTeamEdit);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(8, ConqueringCreditUpdate);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(9, ConqueringRecommendUpdate);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(1, ConqueringDataSync);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(2, ConqueringNewRound);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(3, ConqueringBattleStart);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(4, ConqueringBattleEnd);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(5, ConqueringReward);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(6, ConqueringRestart);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(7, ConqueringTeamEdit);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(8, ConqueringCreditUpdate);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(9, ConqueringRecommendUpdate);
		}

		private void ConqueringDataSync(ConqueringEvent evt)
		{
			ConqueringSyncEventArgs conqueringSyncEventArgs = (ConqueringSyncEventArgs)evt.EventArgs;
			if (!conqueringSyncEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
			if (!SingletonBase<PlayerConquering>.Instance.InPeriod)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1046, OnConqueringSyncConfirmDo);
				return;
			}
			RefreshUI();
			if (conqueringSyncEventArgs.Success && (SingletonBase<PlayerConquering>.Instance.EnemyData == null || SingletonBase<PlayerConquering>.Instance.EnemyData.Count <= 0))
			{
				SendNewRoundRPC();
			}
		}

		private void OnConqueringSyncConfirmDo(UnitSettingOption[] settingOption)
		{
			ClosePanel();
		}

		private void ConqueringNewRound(ConqueringEvent evt)
		{
			ConqueringNewRoundEventArgs conqueringNewRoundEventArgs = (ConqueringNewRoundEventArgs)evt.EventArgs;
			if (!conqueringNewRoundEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			RefreshUI();
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringBattleStart(ConqueringEvent evt)
		{
			ConqueringBattleStartEventArgs conqueringBattleStartEventArgs = (ConqueringBattleStartEventArgs)evt.EventArgs;
			if (!conqueringBattleStartEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			isEnteredBattle = true;
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringBattleEnd(ConqueringEvent evt)
		{
			ConqueringBattleEndEventArgs conqueringBattleEndEventArgs = (ConqueringBattleEndEventArgs)evt.EventArgs;
			if (!conqueringBattleEndEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringReward(ConqueringEvent evt)
		{
			ConqueringRewardEventArgs conqueringRewardEventArgs = (ConqueringRewardEventArgs)evt.EventArgs;
			if (conqueringRewardEventArgs.Success)
			{
				for (int i = 0; i < _rewardItemList.Count; i++)
				{
					if (_rewardItemList[i].RewardID == conqueringRewardEventArgs.RewardID)
					{
						_rewardItemList[i].Received = true;
						break;
					}
				}
				RewardUtil.ShowGiftBoxRewardContent(ConqueringUtil.GetRewardGiftBoxID(conqueringRewardEventArgs.RewardID), string.Empty, ReportType.Conquering);
				RefreshUI();
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringRestart(ConqueringEvent evt)
		{
			ConqueringRestartEventArgs conqueringRestartEventArgs = (ConqueringRestartEventArgs)evt.EventArgs;
			if (!conqueringRestartEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			RefreshUI();
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringTeamEdit(ConqueringEvent evt)
		{
			ConqueringTeamEditEventArgs conqueringTeamEditEventArgs = (ConqueringTeamEditEventArgs)evt.EventArgs;
			if (conqueringTeamEditEventArgs.Success)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1024, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
			}
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
		}

		private void ConqueringCreditUpdate(ConqueringEvent evt)
		{
			ConqueringCreditUpdateEventArgs conqueringCreditUpdateEventArgs = (ConqueringCreditUpdateEventArgs)evt.EventArgs;
			if (conqueringCreditUpdateEventArgs.Success)
			{
				UpdateCredit();
			}
		}

		private void ConqueringRecommendUpdate(ConqueringEvent evt)
		{
			BR.GPanelMgr.UnRegPureNeedShow("Conquering");
			ConqueringRecommendEventArgs conqueringRecommendEventArgs = (ConqueringRecommendEventArgs)evt.EventArgs;
			if (conqueringRecommendEventArgs.Success)
			{
				if (SingletonBase<PlayerConquering>.Instance.RecommendData.teamData.Count == 0)
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(200010171, null);
				}
				else
				{
					_recoomendObj.SetGoActive(bActive: true);
				}
			}
		}

		private void SendSyncRPC()
		{
			SingletonBase<PlayerConquering>.Instance.SendSyncReq(0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendNewRoundRPC()
		{
			SingletonBase<PlayerConquering>.Instance.SendNewRoundReq(0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendBattleStartRPC(int stageID, int teamID)
		{
			SingletonBase<PlayerConquering>.Instance.SendBattleStartReq(stageID, teamID, 0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendRewardRPC(int rewardID)
		{
			SingletonBase<PlayerConquering>.Instance.SendRewardReq(rewardID, 0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendRestartRPC()
		{
			if (SingletonBase<PlayerConquering>.Instance.CurCredit <= 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(3, null);
				return;
			}
			SingletonBase<PlayerConquering>.Instance.SendRestartReq(0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendBCRestartRPC()
		{
			if ((int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) < SingletonBase<PlayerConquering>.Instance.GetRefreshPrice())
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(200010008, null);
				return;
			}
			SingletonBase<PlayerConquering>.Instance.SendBCRestartReq(0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void SendTeamEditRPC(List<string> roleUIDs)
		{
			SingletonBase<PlayerConquering>.Instance.SendTeamEdit(roleUIDs, 0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void ButtonShopOnClick(GameObject go)
		{
			OpenPanelShop();
		}

		private void OnConfirmRestartDo(UnitSettingOption[] settingOption)
		{
			SendRestartRPC();
		}

		private void OnConfirmBCRestartDo(UnitSettingOption[] settingOption)
		{
			SendBCRestartRPC();
		}

		private void ButtonRestartOnClick(GameObject go)
		{
			if (SingletonBase<PlayerConquering>.Instance.CurCredit > 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2001390, OnConfirmRestartDo, null);
				return;
			}
			string strMsg = string.Format(CommonUtil.GetText(200010007), SingletonBase<PlayerConquering>.Instance.GetRefreshPrice().ToString());
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(strMsg, OnConfirmBCRestartDo, null);
		}

		private void ButtonTeamEditOnClick(GameObject go)
		{
			OpenConqueringTeamEdit();
			BR.GPanelMgr.PushReturnEvent(TeamEditCloseOnClickAction, _editTeam);
		}

		private void ButtonTutorialOnClick(GameObject go)
		{
			OpenToturial();
			BR.GPanelMgr.PushReturnEvent(CloseToturial, _tutorialObj);
		}

		private void ButtonCancelOnClick(GameObject go)
		{
			ClosePanel();
		}

		private void SetStageAndRewardItems()
		{
			DisableAllStageItemAndRewardItem();
			int nowWaveStageCount = ConqueringUtil.GetNowWaveStageCount();
			for (int i = 0; i < nowWaveStageCount; i++)
			{
				SetStageItem(i, i + 1);
				SetRewardItem(i, i + 1);
			}
			int num = nowWaveStageCount * 2 - 1;
			if (num > 0)
			{
				_spriteBarBackground.width = (int)(_grid.cellWidth * (float)num);
				_spriteBarForeground.width = (int)(_grid.cellWidth * (float)num);
			}
		}

		private void DisableAllStageItemAndRewardItem()
		{
			for (int i = 0; i < _stageItemList.Count; i++)
			{
				_stageItemList[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < _rewardItemList.Count; j++)
			{
				_rewardItemList[j].gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetStageItem(int index, int stageID)
		{
			if (index >= _stageItemList.Count)
			{
				GameObject gameObject = _grid.gameObject.AddChild(_stageItem.gameObject);
				UIConqueringStageItem component = gameObject.GetComponent<UIConqueringStageItem>();
				_stageItemList.Add(component);
			}
			_stageItemList[index].gameObject.SetGoActive(bActive: true);
			_stageItemList[index].Cleared = ConqueringUtil.IsStageCleared(stageID);
			_stageItemList[index].StageID = stageID;
			_stageItemList[index].StageIconID = ConqueringUtil.GetStageIconID(stageID);
			_stageItemList[index].OnClick = StageItemOnClickAction;
		}

		private void StageItemOnClickAction(UIConqueringStageItem stageItem)
		{
			StageSelected(stageItem.StageID);
			BR.GPanelMgr.PushReturnEvent(CloseStageInfo, _rivalMenu);
			_rivalMenu.SetRivalInfo(ConqueringUtil.GetStageRivalInfo(stageItem.StageID));
			_rivalMenu.gameObject.SetGoActive(bActive: true);
			ConqueringMobType stageMobType = ConqueringUtil.GetStageMobType(stageItem.StageID);
			_rivalMenu.SetCombatTipVisiable(stageMobType == ConqueringMobType.PlayerData);
		}

		private void StageSelected(int stageID)
		{
			_stageID = stageID;
			_rewardID = 0;
			UpdateRemoteCtrlIndexByStageID(stageID);
		}

		private void SetRewardItem(int index, int rewardID)
		{
			if (index >= _rewardItemList.Count)
			{
				GameObject gameObject = _grid.gameObject.AddChild(_rewardItem.gameObject);
				UIConqueringRewardItem component = gameObject.GetComponent<UIConqueringRewardItem>();
				_rewardItemList.Add(component);
			}
			_rewardItemList[index].gameObject.SetGoActive(bActive: true);
			_rewardItemList[index].RewardID = rewardID;
			_rewardItemList[index].Received = ConqueringUtil.IsRewardReceived(rewardID);
			_rewardItemList[index].OnClick = RewardItemOnClickAction;
		}

		private void RewardItemOnClickAction(UIConqueringRewardItem rewardItem)
		{
			RewardSelected(rewardItem.RewardID);
			_rivalMenu.gameObject.SetGoActive(bActive: false);
		}

		private void RewardSelected(int rewardID)
		{
			_stageID = 0;
			_rewardID = rewardID;
			UpdateRemoteCtrlIndexByRewardID(rewardID);
			if (ConqueringUtil.IsRewardReceivable(_rewardID))
			{
				if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(2))
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(7624, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					SendRewardRPC(_rewardID);
				}
			}
			else
			{
				RewardUtil.ShowGiftBoxRewardContent(ConqueringUtil.GetRewardGiftBoxID(_rewardID), string.Empty, ReportType.Conquering);
			}
		}

		private void OpenConqueringTeamEdit()
		{
			_editTeam.gameObject.SetGoActive(bActive: true);
			_ptTeamEnter.Play(forward: true);
		}

		private void OpenToturial()
		{
			SetTutorialShow(isShow: true);
		}

		private void TeamEditConfirmOnClickAction(UIConqueringEditTeam editTeam)
		{
			IEnumerator<int> enumerator = editTeam.SelectedRoles.Keys.GetEnumerator();
			List<string> list = new List<string>();
			while (enumerator.MoveNext())
			{
				string text = string.Empty;
				for (int i = 0; i < editTeam.SelectedRoles[enumerator.Current].Count; i++)
				{
					text = ((i != 0) ? $"{text},{editTeam.SelectedRoles[enumerator.Current][i].uid}" : editTeam.SelectedRoles[enumerator.Current][i].uid);
				}
				list.Add(text);
			}
			SendTeamEditRPC(list);
		}

		private void OnEditCloseFinishDo()
		{
			_editTeam.gameObject.SetGoActive(bActive: false);
		}

		private void TeamEditCloseOnClickAction()
		{
			EventDelegate.Add(_ptTeamEnter.onFinished, OnEditCloseFinishDo, oneShot: true);
			_ptTeamEnter.Play(forward: false);
		}

		private void CloseTeamEdit()
		{
			_editTeam.gameObject.SetGoActive(bActive: false);
		}

		private void RivaMenuOnClickRecoomend()
		{
			SingletonBase<PlayerConquering>.Instance.SendRecommendTeamReq(_rivalMenu.stageID, 0f);
			BR.GPanelMgr.RegPureNeedShow("Conquering");
		}

		private void RivalMenuOnClickAction()
		{
			if (SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true))
			{
				return;
			}
			if (SingletonBase<PlayerBackpack>.Instance.IsAnyBackpackFull())
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(80, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (SingletonBase<PlayerConquering>.Instance.ChallengedCount <= 0)
			{
				for (int i = 0; i < 3; i++)
				{
					int key = i + 1;
					if (SingletonBase<PlayerConquering>.Instance.TeamData[key].curRoleUIDs.Count == 0)
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001386, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
						return;
					}
				}
			}
			OpenConqueringTeamSelectMenu();
		}

		private void OpenConqueringTeamSelectMenu()
		{
			BR.GPanelMgr.PushReturnEvent(CloseTeamSelectMenu, _teamSelectMenu);
			_teamSelectMenu.gameObject.SetGoActive(bActive: true);
			_ptTeamSelectEnter.Play(forward: true);
		}

		private void OnConfirmSendStartBattleDo(UnitSettingOption[] settingOption)
		{
			if (_miConfirmSendStartBattleTeamID != -1)
			{
				SendBattleStartRPC(_stageID, _miConfirmSendStartBattleTeamID);
				_miConfirmSendStartBattleTeamID = -1;
			}
		}

		private void TeamSelectConfirmOnClickAction(int teamID)
		{
			_miConfirmSendStartBattleTeamID = teamID;
			int contentID = 2001389;
			if (SingletonBase<PlayerConquering>.Instance.ChallengedCount <= 0)
			{
				contentID = 2001400;
			}
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(contentID, OnConfirmSendStartBattleDo, null);
		}

		private void OnTeamSelectCancelFinishDo()
		{
			_teamSelectMenu.gameObject.SetGoActive(bActive: false);
		}

		private void TeamSelectCancelOnClickAction()
		{
			EventDelegate.Add(_ptTeamSelectEnter.onFinished, OnTeamSelectCancelFinishDo, oneShot: true);
			_ptTeamSelectEnter.Play(forward: false);
		}

		private void UpdateRemoteCtrlIndexByStageID(int stageID)
		{
		}

		private void UpdateRemoteCtrlIndexByRewardID(int rewardID)
		{
		}

		private void UpdateStageProgress()
		{
			int nowWaveStageCount = ConqueringUtil.GetNowWaveStageCount();
			int num = ((SingletonBase<PlayerConquering>.Instance.Stage >= nowWaveStageCount) ? nowWaveStageCount : (SingletonBase<PlayerConquering>.Instance.Stage + 1));
			_lbStageProgress.text = $"{num}/{nowWaveStageCount}";
			_sliderBar.value = GetSliderBarValue();
			_scrollView.horizontalScrollBar.value = _sliderBar.value;
		}

		private void UpdateCredit()
		{
			_lbRemainCount.text = $"{SingletonBase<PlayerConquering>.Instance.CurCredit}/{SingletonBase<PlayerConquering>.Instance.MaxCredit}";
			_btnRestart.isEnabled = SingletonBase<PlayerConquering>.Instance.GetRefreshPrice() != 0 || SingletonBase<PlayerConquering>.Instance.CurCredit > 0;
		}

		private float GetSliderBarValue()
		{
			return (float)(SingletonBase<PlayerConquering>.Instance.Stage + SingletonBase<PlayerConquering>.Instance.Reward) / (float)(ConqueringUtil.GetNowWaveStageCount() * 2 - 1);
		}

		private void SetTutorialShow(bool isShow)
		{
			_tutorialObj.SetGoActive(isShow);
		}

		private bool CheckOpeningTrigger()
		{
			if (_openingTrigger == 0)
			{
				return true;
			}
			return TriggerUtil.IsTriggerable(_openingTrigger);
		}

		private void ClosePanel()
		{
			DoDisableCommBackground();
			BR.GPanelMgr.DelPanelAliveRef(BR.GPanelMgr);
			BR.GCorePanelMgr.ClosePanel("panel_conquering");
		}

		private void CloseToturial()
		{
			SetTutorialShow(isShow: false);
		}

		private void CloseStageInfo()
		{
			_rivalMenu.gameObject.SetGoActive(bActive: false);
		}

		private void CloseTeamSelectMenu()
		{
			_teamSelectMenu.gameObject.SetGoActive(bActive: false);
		}

		private void InitUI()
		{
			CloseStageInfo();
			_editTeam.gameObject.SetGoActive(bActive: false);
			_teamSelectMenu.gameObject.SetGoActive(bActive: false);
		}

		private void RefreshUI()
		{
			InitUI();
			SetStageAndRewardItems();
			_grid.Reposition();
			_scrollView.ResetPosition();
			AutoSelectStageOrReward();
			UpdateStageProgress();
			UpdateCredit();
		}

		private void AutoSelectStageOrReward()
		{
			int stage = SingletonBase<PlayerConquering>.Instance.Stage;
			int reward = SingletonBase<PlayerConquering>.Instance.Reward;
			if (stage == reward)
			{
				StageSelected(stage + 1);
			}
			else
			{
				RewardSelected(reward + 1);
			}
		}

		private void OpenPanelShop()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_shop", PanelAnchor.Center, OnPanelShopLoaded, PanelControlOption.ActivePanel);
		}

		private void OnPanelShopLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Log.Warn("Panel shop loading error");
			}
			else
			{
				BR.GCorePanelMgr.GetPanel<PanelShop>().ShopId = SingletonBase<PlayerConquering>.Instance.ShopId;
			}
		}

		private void ClosePanelShop()
		{
			BR.GCorePanelMgr.ClosePanel("panel_shop");
		}
	}
}
