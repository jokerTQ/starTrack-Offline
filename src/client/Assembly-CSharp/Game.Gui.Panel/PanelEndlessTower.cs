#define LOG_DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.QuickBattle;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel.EndlessTower;
using Game.Player.Backpack;
using Game.Player.Battle;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.EndlessTower;
using Game.Player.Energy;
using Game.Player.Friend;
using Game.Player.ProgressiveData;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.Trigger;
using Game.Res.Atlas;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelEndlessTower : PanelBase
	{
		private const int _FUNC_ACTIVE_TRIGGER_ID = 3100001;

		private const int _CREATE_STAGE_INFO_INTERAVAL = 2;

		private const int _RESET_FRIEND_INTERAVAL = 2;

		private const int _ENERGY_AUTO_FILL_IVAL = 900;

		private static int _openGroupID = -1;

		[SerializeField]
		private bool _desc = true;

		[SerializeField]
		private TowerStageInfo _infoPrefab;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UISlider _slider;

		[SerializeField]
		private UILabel _curKeyAmount;

		[SerializeField]
		private UILabel _maxKeyAmount;

		[SerializeField]
		private GameObject _cdTimeTitle;

		[SerializeField]
		private UILabel _cdTime;

		[SerializeField]
		private UILabel _stageName;

		[SerializeField]
		private UILabel _stageDescribe;

		[SerializeField]
		private UILabel _battleScore;

		[SerializeField]
		private UILabel _nowBattleScore;

		[SerializeField]
		private UILabel _keyCost;

		[SerializeField]
		private UILabel _wipeOutkeyCost;

		[SerializeField]
		private UISprite _bannerBg;

		[SerializeField]
		private UIClick _startBtn;

		[SerializeField]
		private UIClick _wipeOutBtn;

		[SerializeField]
		private UIButton _startBtnCtrl;

		[SerializeField]
		private UIButton _wipeOutBtnCtrl;

		[SerializeField]
		private UIClick _formationBtn;

		[SerializeField]
		private UIClick _infoBtn;

		[SerializeField]
		private UILabel _recommendTitle;

		[SerializeField]
		private UILabel _requireTitle;

		[SerializeField]
		private UIRemoteCtrl _remoteCtrl;

		private R_DesignEndlessTowerRow _topStage = default(R_DesignEndlessTowerRow);

		private R_DesignEndlessTowerRow _nowSelectStage = default(R_DesignEndlessTowerRow);

		private R_DesignEndlessTowerRow _preSelectStage = default(R_DesignEndlessTowerRow);

		private int _nowEnergyType;

		private string _nowEnergyAutofillShowStr = string.Empty;

		private int _nowProgressID;

		private IEnumerator<float> _asyncUpdateFriend;

		private List<TowerStageInfo> _groupDatas = new List<TowerStageInfo>();

		private Dictionary<int, TowerStageInfo> _groupLookup = new Dictionary<int, TowerStageInfo>();

		public static bool NeedCheckLimitType = false;

		public static int LimitType = 0;

		public static List<int> LimitParams = new List<int>();

		private int _buyTowerID = -1;

		private int _buyTotalPrice;

		private int _buyKeyCount;

		private bool _buyIsWipeOut;

		private bool _isStartBtnLocked;

		private int _nowBannerID = -1;

		public static int OpenGroupId => _openGroupID;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnBackBtnClick, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (!TriggerUtil.CheckAllConditions(3100001))
			{
				CloseTowerPanel();
				return;
			}
			BR.GPanelMgr.AddPanelAliveRef("panel_tower", BR.GPanelMgr);
			NeedCheckLimitType = true;
			Initialize();
			int group = _openGroupID;
			if (customParameters != null && customParameters.Length > 0)
			{
				group = (_openGroupID = (int)customParameters[0]);
				_nowEnergyType = (int)customParameters[1];
				_nowProgressID = (int)customParameters[2];
				LimitType = (int)customParameters[3];
				LimitParams.Clear();
				for (int i = 4; i < customParameters.Length; i++)
				{
					LimitParams.Add((int)customParameters[i]);
				}
				bool flag = false;
				List<string> list = new List<string>();
				List<RoleData> teamRoles = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoles();
				for (int j = 0; j < teamRoles.Count; j++)
				{
					if (IsPassLimitType(teamRoles[j]))
					{
						list.Add(teamRoles[j].uid);
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					SingletonBase<PlayerEndlessTower>.Instance.SendEditTeamReq(list, SingletonBase<PlayerEndlessTower>.Instance.GetTeamDeployments());
					BR.GPanelMgr.RegPureNeedShow("EditTeam");
				}
			}
			int energyAutofillType = EnergyDefine.GetEnergyAutofillType(_nowEnergyType);
			R_DesignEnergyRow row = RTDesignUtil.EnergyForm.GetRow(_nowEnergyType);
			switch (energyAutofillType)
			{
			case 1:
				_cdTimeTitle.SetGoActive(bActive: false);
				_nowEnergyAutofillShowStr = string.Format(CommonUtil.GetText(200011720), WeekShow(row.EnergyAutoFillParam));
				break;
			case 2:
				_cdTimeTitle.SetGoActive(bActive: false);
				_nowEnergyAutofillShowStr = string.Format(CommonUtil.GetText(200011721), row.EnergyAutoFillParam);
				break;
			default:
				_cdTimeTitle.SetGoActive(bActive: true);
				_nowEnergyAutofillShowStr = string.Empty;
				break;
			}
			CountAllAchv(group);
			Timing.RunCoroutine(SyncUpdateGroup(group), GetInstanceID());
			CheckQuestIsCompletedAndShowReward();
		}

		private string WeekShow(string weekStr)
		{
			string text = string.Empty;
			string[] array = weekStr.Split(',');
			int result = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					switch (result)
					{
					case 0:
						text = text + CommonUtil.GetText(200011709) + ",";
						break;
					case 1:
						text = text + CommonUtil.GetText(200011710) + ",";
						break;
					case 2:
						text = text + CommonUtil.GetText(200011711) + ",";
						break;
					case 3:
						text = text + CommonUtil.GetText(200011712) + ",";
						break;
					case 4:
						text = text + CommonUtil.GetText(200011713) + ",";
						break;
					case 5:
						text = text + CommonUtil.GetText(200011714) + ",";
						break;
					case 6:
						text = text + CommonUtil.GetText(200011715) + ",";
						break;
					}
				}
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.RemoveReturnEvent(OnBackBtnClick);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			Deinitialize();
			Destroy();
			CancelInvoke("UpdateRecoverTime");
			NeedCheckLimitType = false;
			SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
		}

		protected override void OnPanelDestroy()
		{
		}

		public void Destroy()
		{
			_topStage = default(R_DesignEndlessTowerRow);
			_nowSelectStage = default(R_DesignEndlessTowerRow);
			_preSelectStage = default(R_DesignEndlessTowerRow);
			ClearStageInfos();
		}

		private void UpdateFriend(int group)
		{
			if (_asyncUpdateFriend != null)
			{
				Timing.KillCoroutines(GetInstanceID(), "_asyncUpdateFriend");
				_asyncUpdateFriend = null;
			}
			_asyncUpdateFriend = WaitUpdateFriend(group);
			Timing.RunCoroutine(_asyncUpdateFriend, GetInstanceID(), "_asyncUpdateFriend");
		}

		private IEnumerator<float> WaitUpdateFriend(int group)
		{
			CoroutineAggregator aggregator = CoroutineAggregator.Create("PanelEndlessTower.WaitUpdateFriend");
			aggregator.AddCoroutine(AsyncResetFriend(), 1);
			aggregator.AddCoroutine(AsyncCheckAddFriend(group), 2);
			IEnumerator enumerator = aggregator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_asyncUpdateFriend = null;
			UnityEngine.Object.DestroyImmediate(aggregator);
		}

		private IEnumerator<float> AsyncCheckAddFriend(int group)
		{
			int counter = 0;
			for (int i = 0; i < PlayerFriend.friends.Count; i++)
			{
				Friend friend = PlayerFriend.friends[i];
				int highestStageId = friend.GetHighestStage(group);
				if (_groupLookup.ContainsKey(highestStageId))
				{
					TowerStageInfo info = _groupLookup[highestStageId];
					info.AddFriend(friend);
					counter++;
					if (counter > 2)
					{
						counter = 0;
						yield return Timing.WaitForOneFrame;
					}
				}
			}
		}

		private IEnumerator<float> AsyncResetFriend()
		{
			int counter = 0;
			for (int i = 0; i < _groupDatas.Count; i++)
			{
				TowerStageInfo tsi = _groupDatas[i];
				tsi.ResetFriend();
				counter++;
				if (counter > 2)
				{
					counter = 0;
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private IEnumerator<float> SyncUpdateGroup(int group)
		{
			BR.GPanelMgr.RegPureNeedShow("EndlessTower");
			_openGroupID = group;
			if (_groupDatas.Count <= 0)
			{
				IEnumerator<float> enumerator3;
				if (_desc)
				{
					IEnumerator<float> enumerator2 = CreateListByDesc(group);
					enumerator3 = enumerator2;
				}
				else
				{
					enumerator3 = CreateListByAsc(group);
				}
				IEnumerator<float> enumerator = enumerator3;
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			CheckTopStage(group);
			InitializeFocusStage();
			SetRemoteCtrlIndex();
			UpdateLabelInfo(_nowSelectStage);
			UpdateWipeOutBtn(_nowSelectStage);
			UpdateStartBattleBtn(_nowSelectStage);
			if (!IsInvoking("UpdateRecoverTime"))
			{
				InvokeRepeating("UpdateRecoverTime", 0f, (_nowEnergyAutofillShowStr.Length > 0) ? 60f : 1f);
			}
			UpdateFriend(group);
			UpdateProgressBar();
			BR.GPanelMgr.UnRegPureNeedShow("EndlessTower");
		}

		private void CountAllAchv(int group)
		{
			List<R_DesignEndlessTowerRow> groupRows = RTDesignUtil.EndlessTowerForm.GetGroupRows(group);
			SingletonBase<PlayerEndlessTower>.Instance.TotalAchievedStarValue = 0;
			for (int i = 0; i < groupRows.Count; i++)
			{
				for (int j = 0; j < groupRows[i].StageAchvs.Length; j++)
				{
					int achvID = groupRows[i].StageAchvs[j];
					if (TowerUtil.IsAchieved(achvID))
					{
						SingletonBase<PlayerEndlessTower>.Instance.TotalAchievedStarValue++;
					}
				}
			}
		}

		private IEnumerator<float> CreateListByDesc(int group)
		{
			List<R_DesignEndlessTowerRow> groupRows = RTDesignUtil.EndlessTowerForm.GetGroupRows(group);
			int counter = 0;
			for (int i = groupRows.Count - 1; i >= 0; i--)
			{
				TowerStageInfo info = CreateStageInfo(groupRows[i]);
				AddStageInfo(info);
				counter++;
				if (counter > 2)
				{
					counter = 0;
					yield return Timing.WaitForOneFrame;
				}
			}
			_grid.Reposition();
			_scrollView.ResetPosition();
		}

		private IEnumerator<float> CreateListByAsc(int group)
		{
			List<R_DesignEndlessTowerRow> groupRows = RTDesignUtil.EndlessTowerForm.GetGroupRows(group);
			int counter = 0;
			for (int i = 0; i < groupRows.Count; i++)
			{
				R_DesignEndlessTowerRow row = groupRows[i];
				TowerStageInfo info = CreateStageInfo(row);
				AddStageInfo(info);
				counter++;
				if (counter > 2)
				{
					counter = 0;
					yield return Timing.WaitForOneFrame;
				}
			}
			_grid.Reposition();
			_scrollView.ResetPosition();
		}

		private void AddStageInfo(TowerStageInfo info)
		{
			_groupDatas.Add(info);
			if (!_groupLookup.ContainsKey(info.DesignData.Id))
			{
				_groupLookup.Add(info.DesignData.Id, info);
			}
		}

		private TowerStageInfo CreateStageInfo(R_DesignEndlessTowerRow row)
		{
			TowerStageInfo towerStageInfo = (TowerStageInfo)UnityEngine.Object.Instantiate(_infoPrefab);
			towerStageInfo.Init(row);
			towerStageInfo.Event.AddNotExistListener(1, OnStageClick);
			_grid.AddChild(towerStageInfo.transform);
			towerStageInfo.transform.localScale = Vector3.one;
			return towerStageInfo;
		}

		private void FocusStage()
		{
			TowerStageInfo value = null;
			_groupLookup.TryGetValue(_nowSelectStage.Id, out value);
			TowerStageInfo value2 = null;
			if (_preSelectStage.IsAvailable() && _groupLookup.TryGetValue(_preSelectStage.Id, out value2))
			{
				value2.UnFocus();
			}
			if (value != null)
			{
				value.TryFocus();
			}
		}

		private void SetRemoteCtrlIndex()
		{
		}

		private void OnStageClick(TowerStageEvent evt)
		{
			SetNowSelectStageRow(evt.Info.DesignData);
			UpdateLabelInfo(_nowSelectStage);
			UpdateWipeOutBtn(_nowSelectStage);
			UpdateStartBattleBtn(_nowSelectStage);
			FocusStage();
		}

		private void Initialize()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			_startBtn.Event.AddNotExistListener(1, OnStartBtnClick);
			_wipeOutBtn.Event.AddNotExistListener(1, OnWipeOutBtnClick);
			_formationBtn.Event.AddNotExistListener(1, OnFormationClick);
			_infoBtn.Event.AddNotExistListener(1, OnInfoClick);
			SingletonBase<PlayerEnergy>.Instance.Event.AddNotExistListener(2, OnEnergyUpdate);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(18, OnQuestComplete);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(1, OnSyncComplete);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(2, KeyNotEnoughHandle);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(4, HandleCanNotWithDraw);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(7, OnWipeOutReward);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(6, OnRpcFail);
			SingletonBase<PlayerFriend>.Instance.Event.AddNotExistListener(1, OnFriendUpdate);
		}

		private void Deinitialize()
		{
			if (!BR.IsShuttingdown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
				_startBtn.Event.RemoveExistListener(1, OnStartBtnClick);
				_wipeOutBtn.Event.RemoveExistListener(1, OnWipeOutBtnClick);
				_formationBtn.Event.RemoveExistListener(1, OnFormationClick);
				_infoBtn.Event.RemoveExistListener(1, OnInfoClick);
				SingletonBase<PlayerEnergy>.Instance.Event.RemoveExistListener(2, OnEnergyUpdate);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(18, OnQuestComplete);
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(1, OnSyncComplete);
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(2, KeyNotEnoughHandle);
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(4, HandleCanNotWithDraw);
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(7, OnWipeOutReward);
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(6, OnRpcFail);
				SingletonBase<PlayerFriend>.Instance.Event.RemoveExistListener(1, OnFriendUpdate);
			}
		}

		private void OnInfoClick(UIClickEvent obj)
		{
			RewardUtil.ShowQuestRewardContent(_nowSelectStage.Quest, _stageName.text, ReportType.QuickBattlePreview);
		}

		private void OnFriendUpdate(FriendEvent obj)
		{
			UpdateFriend(_openGroupID);
		}

		private void KeyNotEnoughHandle(PlayerEndlessTowerEvent evt)
		{
			int args = evt.GetArgs<int>(0);
			HandleKeyNotEnough(args, evt.WipeOut);
		}

		private void OnSyncComplete(PlayerEndlessTowerEvent obj)
		{
		}

		private void OnFormationClick(UIClickEvent obj)
		{
			object[] args = new object[2]
			{
				UIRolePageType.Formation,
				UIRoleShowType.EndlessTower
			};
			BR.GCorePanelMgr.LaunchPanel("panel_role", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
		}

		private void OnBackBtnClick()
		{
			_openGroupID = -1;
			SingletonBase<PlayerEndlessTower>.Instance.ResetIndexID();
			BR.GPanelMgr.DelPanelAliveRef(BR.GPanelMgr);
			BR.GCorePanelMgr.ClosePanel("panel_tower");
		}

		private void OnStartBtnClick(UIClickEvent obj)
		{
			if (CheckGameCanStart(isWipOut: false))
			{
				QuickBattleData info = CreateEditTeamData();
				PanelEditTeam.Open(info, BattleButtonOnClickAction);
			}
		}

		private void OnWipeOutClickConfirmDo(UnitSettingOption[] options)
		{
			SingletonBase<PlayerEndlessTower>.Instance.LastQuestID = _nowSelectStage.Quest;
			QuestStatus status = QuestUtil.GetStatus(_nowSelectStage.Quest);
			SingletonBase<PlayerEndlessTower>.Instance.IsCurrentQuestComplete = status == QuestStatus.Completed;
			BR.GPanelMgr.RegPureNeedShow("EndlessTowerWipe");
			int id = _nowSelectStage.Id;
			SendStartRpc(id, isWipeOut: true);
		}

		private void OnWipeOutBtnClick(UIClickEvent obj)
		{
			if (CheckGameCanStart(isWipOut: true))
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(9621, OnWipeOutClickConfirmDo, null);
			}
		}

		private bool CheckGameCanStart(bool isWipOut)
		{
			if (!CheckKeyEnough())
			{
				HandleKeyNotEnough(_nowSelectStage.Id, isWipOut);
				return false;
			}
			if (SingletonBase<PlayerBackpack>.Instance.IsAnyBackpackFull())
			{
				BR.GSceneMgr.ShowConfirmMsg(80, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return false;
			}
			if (QuestUtil.GetStatus(_nowSelectStage.Quest) != QuestStatus.Completed)
			{
				int num = CheckCurrencyOverflow(_nowSelectStage.FirstReward);
				if (num != 0)
				{
					HandleCurrencyOverFlow(num);
					return false;
				}
			}
			return true;
		}

		private void HandleCurrencyOverFlow(int overflowCurrencyId)
		{
			string currencyTextString = CommonUtil.GetCurrencyTextString((CurrencyType)overflowCurrencyId);
			BR.GSceneMgr.ShowConfirmMsg(1146, null, UnitSettingOption.TextFormatParam(currencyTextString));
		}

		private int CheckCurrencyOverflow(int giftBoxId)
		{
			if (giftBoxId == 0)
			{
				return 0;
			}
			List<RRewardReport> giftBoxReward = RewardUtil.GetGiftBoxReward(giftBoxId);
			if (giftBoxReward == null)
			{
				return 0;
			}
			for (int i = 0; i < giftBoxReward.Count; i++)
			{
				RRewardReport rRewardReport = giftBoxReward[i];
				if (rRewardReport.Type == RewardReportItemType.Currency)
				{
					CurrencyType iD = (CurrencyType)rRewardReport.ID;
					if (!SingletonBase<PlayerCurrency>.Instance.CanDeposit(iD, rRewardReport.Amount))
					{
						return rRewardReport.ID;
					}
				}
			}
			return 0;
		}

		private void BattleButtonOnClickAction(QuickBattleData data)
		{
			int id = data.Id;
			int aP = data.AP;
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType);
			if (_nowEnergyType > 0 && energy < aP)
			{
				CommonUtil.ShowApNotEnoughMsg();
				return;
			}
			SendStartRpc(id);
			SaveSelectStagePlayerData(data);
			SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(5, new PlayerEndlessTowerEvent(0, data.Quest));
		}

		private void SendStartRpc(int towerId, bool isWipeOut = false)
		{
			SingletonBase<PlayerEndlessTower>.Instance.StartStage(towerId, isWipeOut);
		}

		private void ConfirmBuyAP(UnitSettingOption[] unitSettingOption = null)
		{
			long num = SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
			if (_buyTotalPrice > num)
			{
				CanNotWithDraw();
				return;
			}
			SingletonBase<PlayerEndlessTower>.Instance.BuyKey(_buyTowerID, _buyKeyCount, _buyIsWipeOut);
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(3, OnBuyKeyRply);
		}

		private void SaveSelectStagePlayerData(QuickBattleData data)
		{
			SingletonBase<PlayerEndlessTower>.Instance.LastIndex = _nowSelectStage.Index;
			SingletonBase<PlayerEndlessTower>.Instance.IsTopStage = (_nowSelectStage.Id.Equals(_topStage.Id) ? true : false);
			SingletonBase<PlayerEndlessTower>.Instance.LastQuestID = data.Quest;
		}

		private bool CheckKeyEnough()
		{
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType);
			return _nowEnergyType <= 0 || energy >= _nowSelectStage.CostKey;
		}

		private void OnEnergyUpdate(EnergyEvent evt)
		{
			UpdateKeyInfo(withButton: true);
		}

		private void OnQuestComplete(QuestEvent evt)
		{
			if (evt.EventArgs is QuestEventArgs questEventArgs && _topStage.IsAvailable() && questEventArgs.Id == _topStage.Quest)
			{
				TowerStageInfo stageInfoObject = GetStageInfoObject(_nowSelectStage);
				if (stageInfoObject != null)
				{
					stageInfoObject.UpdateState();
				}
				stageInfoObject = GetStageInfoObject(_topStage);
				if (stageInfoObject != null)
				{
					stageInfoObject.UpdateState();
				}
				StartNextStage();
				FocusStage();
				stageInfoObject = GetStageInfoObject(_topStage);
				if (stageInfoObject != null)
				{
					stageInfoObject.UpdateState();
				}
			}
		}

		private TowerStageInfo GetStageInfoObject(R_DesignEndlessTowerRow row)
		{
			TowerStageInfo value = null;
			_groupLookup.TryGetValue(row.Id, out value);
			return value;
		}

		private void StartNextStage()
		{
			int nextId = _topStage.Index + 1;
			R_DesignEndlessTowerRow stageRowByIndex = RTDesignUtil.EndlessTowerForm.GetStageRowByIndex(_topStage.Group, nextId);
			if (stageRowByIndex.IsAvailable())
			{
				if (_nowSelectStage.Id == _topStage.Id)
				{
					SetNowSelectStageRow(stageRowByIndex);
				}
				_topStage = stageRowByIndex;
				UpdateLabelInfo(_nowSelectStage);
			}
		}

		private void CheckTopStage(int group)
		{
			List<R_DesignEndlessTowerRow> groupRows = RTDesignUtil.EndlessTowerForm.GetGroupRows(group);
			R_DesignEndlessTowerRow r_DesignEndlessTowerRow = default(R_DesignEndlessTowerRow);
			R_DesignEndlessTowerRow topStage = default(R_DesignEndlessTowerRow);
			for (int i = 0; i < groupRows.Count; i++)
			{
				r_DesignEndlessTowerRow = groupRows[i];
				TowerStageInfo stageInfoObject = GetStageInfoObject(r_DesignEndlessTowerRow);
				if (stageInfoObject.IsAchvSumEnoughUnlock() && QuestUtil.IsBrowsable(r_DesignEndlessTowerRow.Quest))
				{
					topStage = r_DesignEndlessTowerRow;
					continue;
				}
				_topStage = topStage;
				return;
			}
			if (!_topStage.IsAvailable() && groupRows.Count > 0)
			{
				_topStage = groupRows[groupRows.Count - 1];
				_preSelectStage = _topStage;
			}
		}

		private void InitializeFocusStage()
		{
			int lastIndex = SingletonBase<PlayerEndlessTower>.Instance.LastIndex;
			if (SingletonBase<PlayerEndlessTower>.Instance.IsTopStage)
			{
				SetNowSelectStageRow(_topStage);
				FocusStage();
			}
			else
			{
				R_DesignEndlessTowerRow stageRowByIndex = RTDesignUtil.EndlessTowerForm.GetStageRowByIndex(_topStage.Group, lastIndex);
				SetNowSelectStageRow(stageRowByIndex);
				FocusStage();
			}
		}

		private void SetNowSelectStageRow(R_DesignEndlessTowerRow row)
		{
			_preSelectStage = _nowSelectStage;
			_nowSelectStage = row;
		}

		private void UpdateLabelInfo(R_DesignEndlessTowerRow row)
		{
			TowerStageInfo stageInfoObject = GetStageInfoObject(row);
			UpdateKeyInfo(withButton: false);
			UpdateRecoverTime();
			_stageName.text = string.Format(CommonUtil.GetText(row.NameId), row.Sort);
			_isStartBtnLocked = ((!stageInfoObject.IsAchvSumEnoughUnlock() || !QuestUtil.IsBrowsable(row.Quest)) ? true : false);
			SetLockLabelInfo(row, _isStartBtnLocked);
			UpdateBattleScore(row);
			string text = $"x{row.CostKey}";
			_keyCost.text = text;
			_wipeOutkeyCost.text = text;
			if (_nowBannerID != row.BannerId)
			{
				_nowBannerID = row.BannerId;
				LoadAtlas(_nowBannerID);
			}
		}

		private void SetLockLabelInfo(R_DesignEndlessTowerRow row, bool islock)
		{
			if (islock)
			{
				SetUnlockDescribe(row);
				_startBtnCtrl.isEnabled = false;
				_recommendTitle.gameObject.SetGoActive(bActive: false);
				_requireTitle.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_stageDescribe.text = CommonUtil.GetText(row.DescribeId);
				_startBtnCtrl.isEnabled = true;
				_recommendTitle.gameObject.SetGoActive(bActive: true);
				_requireTitle.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetUnlockDescribe(R_DesignEndlessTowerRow row)
		{
			int unlockAchvSum = row.UnlockAchvSum;
			int totalAchievedStarValue = SingletonBase<PlayerEndlessTower>.Instance.TotalAchievedStarValue;
			string arg = ((unlockAchvSum != 0) ? totalAchievedStarValue.ToString() : string.Format(CommonUtil.GetText(row.NameId), row.Sort - 1));
			string arg2 = ((unlockAchvSum != 0) ? unlockAchvSum.ToString() : string.Empty);
			_stageDescribe.text = string.Format(CommonUtil.GetText(row.UnlockDescribeId), arg, arg2);
		}

		private void UpdateWipeOutBtn(R_DesignEndlessTowerRow nowSelectStage)
		{
			int num = StageAchvCompleteCount(nowSelectStage);
			_wipeOutBtnCtrl.isEnabled = false;
			if (num == nowSelectStage.StageAchvs.Length && nowSelectStage.WipeOutGift != 0)
			{
				_wipeOutBtnCtrl.isEnabled = true;
			}
			int sequenceData = RTDesignUtil.ProgressiveDataForm.GetSequenceData(_nowProgressID, 0);
			if (sequenceData <= 0 && nowSelectStage.CostKey > SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType))
			{
				_wipeOutBtnCtrl.isEnabled = false;
			}
		}

		private void UpdateStartBattleBtn(R_DesignEndlessTowerRow nowSelectStage)
		{
			int sequenceData = RTDesignUtil.ProgressiveDataForm.GetSequenceData(_nowProgressID, 0);
			if (sequenceData <= 0 && nowSelectStage.CostKey > SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType))
			{
				_startBtnCtrl.isEnabled = false;
			}
			else
			{
				_startBtnCtrl.isEnabled = !_isStartBtnLocked;
			}
		}

		private int StageAchvCompleteCount(R_DesignEndlessTowerRow nowSelectStage)
		{
			int num = 0;
			for (int i = 0; i < nowSelectStage.StageAchvs.Length; i++)
			{
				int achvID = nowSelectStage.StageAchvs[i];
				if (TowerUtil.IsAchieved(achvID))
				{
					num++;
				}
			}
			return num;
		}

		private int TryGetMobGroupByTrigger(int trigger)
		{
			R_DesignTriggerRow row = RTDesignUtil.TriggerForm.GetRow(trigger);
			return row.IsAvailable() ? row.ABattleMobGroup : 0;
		}

		private void UpdateKeyInfo(bool withButton)
		{
			if (_nowEnergyType > 0)
			{
				_curKeyAmount.text = GlobalFunc.MemSafeToString(_curKeyAmount.text, SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType));
				_maxKeyAmount.text = GlobalFunc.MemSafeToString(_maxKeyAmount.text, SingletonBase<PlayerEnergy>.Instance.GetEnergyCap(_nowEnergyType));
			}
			else
			{
				_curKeyAmount.text = "--";
				_maxKeyAmount.text = "--";
			}
			if (withButton)
			{
				UpdateWipeOutBtn(_nowSelectStage);
				UpdateStartBattleBtn(_nowSelectStage);
			}
		}

		private void UpdateRecoverTime()
		{
			string andCheckCoolTimeSpan = GetAndCheckCoolTimeSpan();
			if (!(_cdTime == null))
			{
				_cdTime.text = andCheckCoolTimeSpan;
				_cdTime.gameObject.SetGoActive(_cdTime.text != string.Empty);
			}
		}

		private void UpdateBattleScore(R_DesignEndlessTowerRow row)
		{
			_battleScore.text = row.BattleScore;
			_nowBattleScore.text = GetPlayerBattleScore().ToString();
			_nowBattleScore.color = Color.white;
			int num = int.Parse(_nowBattleScore.text);
			int result = 0;
			if (int.TryParse(_battleScore.text, out result) && result > num)
			{
				_nowBattleScore.color = Color.red;
			}
		}

		private string GetAndCheckCoolTimeSpan()
		{
			if (_nowEnergyAutofillShowStr.Length <= 0)
			{
				int countdown = SingletonBase<PlayerEnergy>.Instance.GetCountdown(_nowEnergyType);
				TimeSpan timeSpan = TimeSpan.FromSeconds(countdown);
				if (countdown == 900)
				{
					UpdateKeyInfo(withButton: true);
					return $"{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
				}
				if (countdown > 0)
				{
					return $"{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
				}
				UpdateKeyInfo(withButton: true);
				return string.Empty;
			}
			UpdateKeyInfo(withButton: true);
			return _nowEnergyAutofillShowStr;
		}

		private int GetPlayerBattleScore()
		{
			List<RoleData> teamRoles = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoles();
			return RoleUtil.GetDummyTeamScore(teamRoles);
		}

		private void LoadAtlas(int bannerId)
		{
			if (bannerId != 0)
			{
				BR.GPanelMgr.RegPureNeedShow("LoadEndlessTowerBanne");
				AtlasUtil.LoadAtlas(bannerId, _bannerBg, LoadAtlasOptions.None, OnBannerLoadFinish, -1, OnBannerLoadFinish);
			}
		}

		private void OnBannerLoadFinish(UISprite uiSprite)
		{
			BR.GPanelMgr.UnRegPureNeedShow("LoadEndlessTowerBanne");
		}

		private void ClearStageInfos()
		{
			_groupLookup.Clear();
			_groupLookup = new Dictionary<int, TowerStageInfo>();
			for (int i = 0; i < _groupDatas.Count; i++)
			{
				TowerStageInfo towerStageInfo = _groupDatas[i];
				towerStageInfo.Clear();
				towerStageInfo.Event.RemoveExistListener(1, OnStageClick);
				UnityEngine.Object.Destroy(towerStageInfo.gameObject);
			}
			_groupDatas.Clear();
			_groupDatas = new List<TowerStageInfo>();
		}

		private QuickBattleData CreateEditTeamData()
		{
			QuickBattleData quickBattleData = new QuickBattleData();
			quickBattleData.Id = _nowSelectStage.Id;
			quickBattleData.Quest = _nowSelectStage.Quest;
			quickBattleData.Attribute = _nowSelectStage.Attr;
			int result = 0;
			string s = FixBattleScore(_nowSelectStage.BattleScore);
			int.TryParse(s, out result);
			quickBattleData.BattleScore = result;
			quickBattleData.Description = CommonUtil.GetText(_nowSelectStage.DescribeId);
			quickBattleData.Name = string.Format(CommonUtil.GetText(_nowSelectStage.NameId), _nowSelectStage.Sort);
			quickBattleData.RewardReportItemList = _nowSelectStage.PrizeInfos;
			quickBattleData.StartBattleText = CommonUtil.GetText(2808);
			quickBattleData.RewardTextID = _nowSelectStage.RewardTextId;
			quickBattleData.Difficulty = -1;
			quickBattleData.SpecialShowCase = 2;
			int num = TryGetMobGroupByTrigger(_nowSelectStage.Trigger);
			if (num == 0)
			{
				quickBattleData.TotalBattleCount = 0;
			}
			else
			{
				List<R_DesignMobGroupRow> continuousMobGroups = RTDesignUtil.MobGroupForm.GetContinuousMobGroups(num);
				quickBattleData.TotalBattleCount = continuousMobGroups.Count;
			}
			return quickBattleData;
		}

		private string FixBattleScore(string battleScore)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int result = -1;
			for (int i = 0; i < battleScore.Length; i++)
			{
				string text = battleScore[i].ToString();
				if (int.TryParse(text, out result))
				{
					stringBuilder.Append(text);
					continue;
				}
				break;
			}
			return stringBuilder.ToString();
		}

		private void EditTeamReceived(RoleEvent obj)
		{
			UpdateBattleScore(_nowSelectStage);
			BR.GPanelMgr.UnRegPureNeedShow("EditTeam");
		}

		private void HandleKeyNotEnough(int towerId, bool isWipeOut)
		{
			BR.GPanelMgr.RegPureNeedShow("EndlessTower");
			_buyTowerID = towerId;
			_buyIsWipeOut = isWipeOut;
			if (_nowProgressID > 0)
			{
				SingletonBase<PlayerProgressiveData>.Instance.SendUpdateReq(_nowProgressID);
				SingletonBase<PlayerProgressiveData>.Instance.Dispatcher.AddNotExistListener(2, OnProgressiveDataUpdate);
			}
			else
			{
				HandleKeyNotEnoughAfterUpdate(_buyTowerID, _buyIsWipeOut);
			}
		}

		private void OnProgressiveDataUpdate(ProgressiveDataEvent evt)
		{
			SingletonBase<PlayerProgressiveData>.Instance.Dispatcher.RemoveExistListener(2, OnProgressiveDataUpdate);
			if (_buyTowerID > 0)
			{
				HandleKeyNotEnoughAfterUpdate(_buyTowerID, _buyIsWipeOut);
			}
			BR.GPanelMgr.UnRegPureNeedShow("EndlessTower");
		}

		private void HandleKeyNotEnoughAfterUpdate(int towerId, bool isWipeOut = false)
		{
			int num = RTDesignUtil.EndlessTowerForm.GetRow(towerId).CostKey - SingletonBase<PlayerEnergy>.Instance.GetEnergy(_nowEnergyType);
			int index = SingletonBase<PlayerProgressiveData>.Instance.GetData(_nowProgressID)?.Count ?? 0;
			int sequenceData = RTDesignUtil.ProgressiveDataForm.GetSequenceData(_nowProgressID, index);
			if (sequenceData <= 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(200011718, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			_buyKeyCount = num;
			_buyTotalPrice = sequenceData * num;
			BR.GSceneMgr.ShowConfirmCacelMsg(9615, ConfirmBuyAP, null, UnitSettingOption.TextFormatParam(_buyTotalPrice.ToString(), num.ToString()));
		}

		private void OnBuyKeyRply(PlayerEndlessTowerEvent evt)
		{
			if (evt.ErrorNo == 0)
			{
				SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(3, OnBuyKeyRply);
				if (!evt.WipeOut)
				{
					QuickBattleData info = CreateEditTeamData();
					PanelEditTeam.Open(info, BattleButtonOnClickAction);
				}
				else
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(9621, OnWipeOutClickConfirmDo, null);
				}
			}
		}

		private void HandleCanNotWithDraw(PlayerEndlessTowerEvent obj)
		{
			CanNotWithDraw();
		}

		private void CanNotWithDraw()
		{
			CommonUtil.ShowPrepayMsg(null, null);
		}

		private void OnWipeOutReward(PlayerEndlessTowerEvent obj)
		{
			BR.GPanelMgr.UnRegPureNeedShow("EndlessTowerWipe");
			if (obj.ErrorNo == 0)
			{
				CheckQuestIsCompletedAndShowReward();
				ShowWipeOutReward(obj);
			}
		}

		private void ShowWipeOutReward(PlayerEndlessTowerEvent obj)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = ReportType.EndlessTowerRush;
			cReportData.ItemList = DeserializeAndGetReportItems(obj);
			RewardUtil.ShowRewardReport(cReportData);
		}

		private List<RRewardReport> DeserializeAndGetReportItems(PlayerEndlessTowerEvent obj)
		{
			GiftBoxResultInfo obj2 = GiftBoxResultInfo.Empty;
			if (obj.Args[1] != null)
			{
				JsonSerializationUtil.DeserializeObject((string)obj.Args[1], ref obj2);
			}
			return obj2.GetReportItems();
		}

		private void UpdateProgressBar()
		{
			int index = _nowSelectStage.Index;
			int count = _groupDatas.Count;
			if (count > 0)
			{
				float num = 1.03f / (float)count;
				num *= (float)index - 2f;
				num = ((!(num < 0f)) ? num : 0f);
				num = ((!(num > 1f)) ? num : 1f);
				_slider.value = 1f - num;
				_slider.ForceUpdate();
				Log.Debug("offset :{0},  now index:{1}, total index:{2}", num, index, count);
			}
		}

		private void CheckQuestIsCompletedAndShowReward()
		{
			if (!SingletonBase<PlayerEndlessTower>.Instance.IsCurrentQuestComplete)
			{
				int lastQuestID = SingletonBase<PlayerEndlessTower>.Instance.LastQuestID;
				if (!SingletonBase<PlayerEndlessTower>.Instance.IsCurrentQuestComplete && QuestUtil.GetStatus(lastQuestID) == QuestStatus.Completed)
				{
					RewardUtil.ShowEndlessTowerRewardContent(lastQuestID, string.Empty);
					SingletonBase<PlayerEndlessTower>.Instance.IsCurrentQuestComplete = true;
				}
			}
		}

		private void CloseTowerPanel()
		{
			PanelTool.ForcedClosePanel("panel_tower");
			Log.Warn("Feature have not openning");
		}

		private void OnRpcFail(PlayerEndlessTowerEvent evt)
		{
			if (evt.ErrorNo == 255)
			{
				BR.GPanelMgr.UnRegPureNeedShow("LoadEndlessTowerBanne");
				BR.GPanelMgr.UnRegPureNeedShow("EndlessTower");
				BR.GPanelMgr.UnRegPureNeedShow("EndlessTowerWipe");
				BR.GPanelMgr.DoAllReturnFunc();
			}
		}

		public static bool IsPassLimitType(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			if (!NeedCheckLimitType)
			{
				return true;
			}
			switch (LimitType)
			{
			case 1:
				return role.level >= LimitParams[0];
			case 2:
			{
				for (int j = 0; j < LimitParams.Count; j++)
				{
					if (role.Class == (ClassType)LimitParams[j])
					{
						return true;
					}
				}
				return false;
			}
			case 3:
			{
				for (int i = 0; i < LimitParams.Count; i++)
				{
					if (role.Element == (ElementType)LimitParams[i])
					{
						return true;
					}
				}
				return false;
			}
			default:
				return true;
			}
		}
	}
}
