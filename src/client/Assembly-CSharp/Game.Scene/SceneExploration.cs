#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Battle.Res;
using Game.BiliSdk;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Exploration;
using Game.Exploration.WorldMapV2;
using Game.Gui.Panel;
using Game.Player.Airship;
using Game.Player.Battle;
using Game.Player.Camping;
using Game.Player.Exploration;
using Game.Player.General;
using Game.Player.Notification;
using Game.Player.Quest;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Scene;
using MovementEffects;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SceneExploration : MainSceneBase
	{
		private const uint _MB = 1048576u;

		public ExplorationContent explorationResPool;

		public ResAgent resAgent;

		public AvgPlayerCtrl AvgCtrl;

		public string BattleBackScene = string.Empty;

		private RPreSwitchScenePanelInfo preSwitchPanelSetting;

		private AvgPlayCmd _playCmd;

		private SubSceneDistrict _district;

		private bool _isCloseAvg = true;

		private bool _isFirstEnterAirshipSubScene = true;

		private List<AvgPlayCmd> _cmdList;

		private CoroutineHandle _waitSubSceneHandle;

		private SceneCamping _camping;

		private int _battleCount;

		private bool _isReconnecting;

		public static SceneExploration Instance { get; private set; }

		private bool IsInBattle => base.CurSubScene.SceneName == "battle";

		private ExplorationProgressSetting ProgressSetting { get; set; }

		private int BattleReleaseCount => 1;

		public void ChangeToWorld(PanelBridgeEvent evt, string strReturnSub = "district")
		{
			if (explorationResPool.ResAgent.IsAgentExecuting)
			{
				Log.Warn("explorationResPool.ResAgent.IsAgentExecuting = true");
				return;
			}
			SubSceneDistrict subScene = GetSubScene<SubSceneDistrict>();
			if (subScene != null && subScene.currentMap != null)
			{
				subScene.currentMap.gameObject.SetGoActive(bActive: false);
			}
			PanelWorldInfo.SetReturnSubScene(strReturnSub);
			SwitchSubScene("world", showLoading: true);
			foreach (string value in RTDesignUtil.ExplorationCityForm.CityLookup[SingletonBase<PlayerExploration>.Instance.LastCityID].DistrictPrefabList.Values)
			{
				resAgent.ReleaseRes(ResType.Exploration, value);
			}
		}

		private void cbReadyToOpenWorldEventPnl(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			WorldMapInfo currentWorldMap = GetSubScene<SubSceneWorld>().currentWorldMap;
			PanelWorldEventInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldEventInfo>();
			panel.CityData = currentWorldMap.CurArrivedCity;
			panel.EventList = currentWorldMap.CurArrivedCity.WorldEventIDs;
			panel.NpcID = currentWorldMap.CurArrivedCity.ID;
			BR.GCorePanelMgr.OpenPanel("panel_world_event_info");
		}

		public void ChangeToLocation()
		{
			WorldMapInfo currentWorldMap = GetSubScene<SubSceneWorld>().currentWorldMap;
			if (currentWorldMap.CurArrivedCity == null)
			{
				Log.Warn("nowMap.CurArrivedCity == null");
				return;
			}
			if (BR.GDeveLog)
			{
				Log.Warn("WorldEventIDs.Count " + currentWorldMap.CurArrivedCity.WorldEventIDs.Count);
			}
			if (currentWorldMap.CurArrivedCity.WorldEventIDs.Count > 0)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_world_event_info", PanelAnchor.Center, cbReadyToOpenWorldEventPnl, PanelControlOption.DontDo);
			}
			else if (currentWorldMap.CurArrivedCity.WorldEventIDs.Count == 1)
			{
				int num = currentWorldMap.CurArrivedCity.WorldEventIDs[0];
				List<uint> list = new List<uint>();
				list.Add((uint)num);
				if (!RTDesignUtil.WorldEventForm.HasRow(num))
				{
					Log.Warn("worldEventForm.HasRow = false. ID " + num);
					return;
				}
				switch (RTDesignUtil.WorldEventForm.GetRow(num).ActionTime)
				{
				case 1:
					Log.Warn("trigger AVG");
					ServerRpc.PlayerExplorationServerCmd(128u, list, null);
					SingletonBase<PlayerExploration>.Instance.Event.Dispatch(112, new ExplorationEvent());
					break;
				case 2:
					Log.Warn("enter city");
					SingletonBase<PlayerExploration>.Instance.LastCityID = currentWorldMap.CurArrivedCity.ID;
					SingletonBase<PlayerExploration>.Instance.UpdateLocation(SingletonBase<PlayerExploration>.Instance.LastCityID, SingletonBase<PlayerExploration>.Instance.LastMapID);
					SingletonBase<PlayerExploration>.Instance.Event.Dispatch(64, new ExplorationEvent());
					ServerRpc.PlayerExplorationServerCmd(128u, list, null);
					break;
				}
			}
			else
			{
				ChangeToDistrict();
			}
		}

		public void ChangeToDistrict()
		{
			bool flag = BR.GSceneMgr.SceneIsSwitching();
			SwitchSubScene("district", !flag);
		}

		private void CBOnDistrictLoadDone()
		{
			bool flag = BR.GSceneMgr.SceneIsSwitching();
			SwitchSubScene("district", !flag);
			resAgent.CallBack = null;
		}

		public void ChangeToAirship(PanelMenuBtnEvent evt)
		{
			int type = 1;
			if (evt != null && evt.Arg != null)
			{
				type = (int)evt.Arg;
			}
			Timing.RunCoroutine(WaitAndChangeToAirship(type));
		}

		private IEnumerator<float> WaitAndChangeToAirship(int type)
		{
			while (explorationResPool.ResAgent.IsAgentExecuting)
			{
				BR.GPanelMgr.RegPureNeedShow("ExplorationRes");
				Log.Warn("explorationResPool.ResAgent.IsAgentExecuting = true");
				yield return Timing.WaitForSeconds(1f);
			}
			BR.GPanelMgr.UnRegPureNeedShow("ExplorationRes");
			SwitchSubScene("airship", _isFirstEnterAirshipSubScene);
			_isFirstEnterAirshipSubScene = false;
			if (type == 2)
			{
				IEnumerator<float> enumerator = WaitAndOpenAirship();
				while (enumerator.MoveNext())
				{
					yield return enumerator.Current;
				}
			}
		}

		private void OnPanelStartToLoad()
		{
			base.ProgressRecoder.Progress = base.PanelLoadingProgress * ProgressSetting.PanelProgress;
		}

		protected override void OnPanelLoaded()
		{
			OnPanelStartToLoad();
			BR.GCorePanelMgr.LaunchPanel("panel_main_menubtn", PanelAnchor.Center, delegate
			{
				PanelMenuBtn panel2 = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
				panel2.Event.AddNotExistListener(2, ChangeToAirship);
			}, PanelControlOption.DontDo);
			PanelBulletin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelBulletin>("panel_bulletin");
			if (panel != null)
			{
				panel.Event.AddNotExistListener(1, EnterToLoginBonus);
				panel.Event.AddNotExistListener(2, EnterToBeginnerReward);
			}
			QuestStatus status = QuestUtil.GetStatus(101);
			if (status != QuestStatus.Completed)
			{
				if (SingletonBase<PlayerExploration>.Instance.IsReconnected)
				{
					SingletonBase<PlayerExploration>.Instance.SendReconnectCmd();
					SingletonBase<PlayerExploration>.Instance.IsReconnected = false;
					return;
				}
				QuestStatus status2 = QuestUtil.GetStatus(9063);
				AvgPlayCmd cmd = ((status2 == QuestStatus.Pending) ? new AvgPlayCmd(30001) : ((status != QuestStatus.Pending) ? new AvgPlayCmd(10001) : new AvgPlayCmd(30002)));
				BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0).Stop(0f);
				AvgCtrl.Play(cmd);
				LaunchScene();
			}
			else
			{
				ChangeToDistrict();
				_waitSubSceneHandle = Timing.RunCoroutine(WaitSubSceneLoad());
			}
		}

		private IEnumerator<float> WaitSubSceneLoad()
		{
			_district = GetSubScene("district") as SubSceneDistrict;
			_district.Preload();
			_camping = GetSubScene("camping") as SceneCamping;
			float progress2 = base.ProgressRecoder.Progress;
			while (_district.ProgressRecoder.Progress < 1f)
			{
				base.ProgressRecoder.Progress = progress2 + _district.ProgressRecoder.Progress * ProgressSetting.District;
				yield return Timing.WaitForOneFrame;
			}
			while (ProgressSetting.WaitBattleSceneLoad)
			{
				yield return Timing.WaitForOneFrame;
			}
			progress2 = base.ProgressRecoder.Progress;
			float fCharPrgs = 1f;
			BattleCharResAgent agent = BattleCharResAgent.GetInstance();
			if (agent != null && agent.IsAgentExecuting)
			{
				fCharPrgs = agent.Progress;
			}
			base.ProgressRecoder.Progress = progress2 + fCharPrgs * ProgressSetting.BattleCharPreLoad;
			if (fCharPrgs < 1f)
			{
				yield return Timing.WaitForOneFrame;
			}
			LaunchScene();
		}

		protected override void OnSceneCreate()
		{
			AddToScenePanel("panel_utility_tutorial", PanelAnchor.Center, activeWhenStart: false, reservePrototype: true);
			if (SingletonBase<PlayerGeneral>.Instance.CheckpointId == CheckpointId.ExplorationBattle)
			{
				ProgressSetting = new ExplorationBattleProgressSetting();
				PanelLoading panel = BR.GCorePanelMgr.GetPanel<PanelLoading>("panel_loading");
				if (panel != null)
				{
					panel.SetLoadingObjActive(active: true);
				}
			}
			else
			{
				ProgressSetting = new ExplorationProgressSetting();
			}
		}

		protected override void OnSceneAwake()
		{
			if ((bool)Instance && (bool)Instance.gameObject && Instance != this)
			{
				UnityEngine.Object.Destroy(Instance.gameObject);
			}
			Instance = this;
			explorationResPool = new GameObject("Exploration Resource Pool").AddComponent<ExplorationContent>();
			explorationResPool.transform.SetParent(base.transform, worldPositionStays: false);
			resAgent = base.gameObject.AddComponent<ResAgent>();
			AvgCtrl = new GameObject("AvgPlayerCtrl").AddComponent<AvgPlayerCtrl>();
			AvgCtrl.CBAvgFinish = PlayCompleteCB;
			_playCmd = new AvgPlayCmd(10001);
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(1, CBTriggerEvent);
		}

		protected override void OnSceneStart()
		{
			BiliApis.GameEvent(GameEvent.ExplorationSceneStart);
			base.OnPanelProgressChanged = OnPanelStartToLoad;
		}

		protected override void OnSceneUpdate()
		{
			if (!BR.GSceneMgr.SceneIsSwitching() && AvgCtrl.HasPlayCmdInQueue())
			{
				AvgCtrl.Play();
			}
		}

		protected override void OnSceneEnabled()
		{
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(9, OnBattleFinish);
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(2, OnBattleStart);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(64, ChangeToCity);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(80, ChangeToMap);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(96, SwitchAirship);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(112, ResetWorldMap);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(128, PlayAvg);
			SingletonBase<PlayerNotification>.Instance.Event.AddNotExistListener(5, NotificationOpenPanel);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(3, ToCamping);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(4, BackFromCamping);
			_battleCount = 0;
			BR.GNoti.SendLoginRemind();
		}

		protected override void OnSceneDisabled()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_main_menubtn", PanelAnchor.Center, delegate
			{
				PanelMenuBtn panel2 = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
				panel2.Event.RemoveExistListener(2, ChangeToAirship);
			}, PanelControlOption.DontDo);
			PanelBulletin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelBulletin>("panel_bulletin");
			if (panel != null)
			{
				panel.Event.RemoveExistListener(1, EnterToLoginBonus);
				panel.Event.RemoveExistListener(2, EnterToBeginnerReward);
			}
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(9, OnBattleFinish);
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(2, OnBattleStart);
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(96, SwitchAirship);
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(64, ChangeToCity);
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(80, ChangeToMap);
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(112, ResetWorldMap);
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(128, PlayAvg);
			SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(1, CBTriggerEvent);
			SingletonBase<PlayerNotification>.Instance.Event.RemoveExistListener(5, NotificationOpenPanel);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(3, ToCamping);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(4, BackFromCamping);
		}

		protected override void OnSceneDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
			CancelInvoke();
			BR.GCorePanelMgr.ClosePanel("panel_district_map");
			resAgent.ReleaseAllRes();
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneSwitched()
		{
		}

		private void OnBattleFinish(BattleEvent evt)
		{
			LaunchScene();
			if (!SingletonBase<PlayerBattle>.Instance.HasNextBattle())
			{
				SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
				SceneBattle subScene = GetSubScene<SceneBattle>();
				subScene.ReleaseBattleResource();
			}
			if (base.CurSubScene != null && base.CurSubScene.SceneName == "district")
			{
				GetSubScene<SubSceneDistrict>().LaunchScene();
			}
		}

		private void OnBattleStart(BattleEvent evt)
		{
			BR.gLogRuntime("SceneExploration.OnBattleStart()");
			if (base.CurSubScene != null && !IsInBattle && !_isReconnecting)
			{
				BattleBackScene = base.CurSubScene.SceneName;
			}
			AddSwitchSubSceneEvent("battle", BattleToExploration);
			PreloadAndSwitchSubScene("battle");
			Timing.RunCoroutine(WaitingBattleLoaded());
		}

		private void BattleToExploration(SceneEvent evt)
		{
			RemoveSwitchSubSceneEvent("battle", BattleToExploration);
			if (!SingletonBase<PlayerBattle>.Instance.HasNextBattle())
			{
				if (string.IsNullOrEmpty(BattleBackScene))
				{
					CloseSubScene("battle");
				}
				else
				{
					SwitchSubScene(BattleBackScene, showLoading: true);
				}
			}
		}

		private IEnumerator<float> WaitingBattleLoaded()
		{
			if (_waitSubSceneHandle.IsRunning)
			{
				Timing.KillCoroutines(_waitSubSceneHandle);
				_district.LaunchScene();
			}
			SceneBattle subSceneBattle = GetSubScene<SceneBattle>();
			float progress = base.ProgressRecoder.Progress;
			float initProgress = base.ProgressRecoder.Progress + ProgressSetting.BattlePreLoad;
			while (!subSceneBattle.ProgressRecoder.IsPreloadDone || subSceneBattle.ProgressRecoder.Progress < 1f)
			{
				if (!subSceneBattle.ProgressRecoder.IsPreloadDone)
				{
					base.ProgressRecoder.Progress = progress + subSceneBattle.ProgressRecoder.Progress * ProgressSetting.BattlePreLoad;
				}
				else
				{
					base.ProgressRecoder.Progress = initProgress + subSceneBattle.ProgressRecoder.Progress * ProgressSetting.BattleInit;
				}
				yield return Timing.WaitForOneFrame;
			}
			LaunchScene();
			subSceneBattle.LaunchScene();
			BR.gLogRuntimeEnd("SceneExploration.OnBattleStart()");
		}

		private void CBTriggerEvent(TriggerEvent evt)
		{
			Timing.RunCoroutine(WaitAndHandleTriggerEvent(evt));
		}

		private IEnumerator<float> WaitAndHandleTriggerEvent(TriggerEvent evt)
		{
			while (IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			TriggerTriggeredEventArgs temp = evt.EventArgs as TriggerTriggeredEventArgs;
			ITriggerAction[] avg_actions = RTDesignUtil.TriggerForm.GetActions(temp.Id, 61440);
			ITriggerAction[] panel_actions = RTDesignUtil.TriggerForm.GetActions(temp.Id, 61441);
			ITriggerAction[] openShopActions = RTDesignUtil.TriggerForm.GetActions(temp.Id, 8304);
			ITriggerAction[] openMarketActions = RTDesignUtil.TriggerForm.GetActions(temp.Id, 8305);
			if (avg_actions != null && avg_actions.Length == 0)
			{
				avg_actions = null;
				if (!AvgCtrl.IsPlaying)
				{
					AvgCtrl.Close();
				}
			}
			if (avg_actions != null && avg_actions.Length > 0)
			{
				if (AvgCtrl.IsPanelOpen)
				{
					_isCloseAvg = false;
				}
				for (int i = 0; i < avg_actions.Length; i++)
				{
					ShowAvgAction avgAction = avg_actions[i] as ShowAvgAction;
					AvgPlayCmd cmd = new AvgPlayCmd(avgAction.Id);
					AvgCtrl.AddPlayCmd(cmd);
				}
			}
			if (panel_actions != null && panel_actions.Length > 0)
			{
				for (int l = 0; l < panel_actions.Length; l++)
				{
					ShowPanelAction panelAction = panel_actions[l] as ShowPanelAction;
					if (PanelUtil.CanPanelOpen(panelAction.Name))
					{
						Log.Debug("Open panel '{0}' by trigger", panelAction.Name);
						ShowPanelInExploration(panelAction.Name, PanelAnchor.Center, PanelControlOption.ActivePanel, panelAction.Params);
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
				}
			}
			if (openShopActions != null && openShopActions.Length > 0)
			{
				if (PanelUtil.CanPanelOpen("panel_shop"))
				{
					for (int k = 0; k < openShopActions.Length; k++)
					{
						OpenShopAction openShopAction = openShopActions[k] as OpenShopAction;
						int shopId = openShopAction.Id;
						BR.GCorePanelMgr.LaunchPanel("panel_shop", PanelAnchor.Center, CbPanelShopLoaded, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, shopId);
					}
				}
				else
				{
					BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
			}
			if (openMarketActions == null || openMarketActions.Length <= 0)
			{
				yield break;
			}
			if (PanelUtil.CanPanelOpen("panel_market"))
			{
				for (int j = 0; j < openMarketActions.Length; j++)
				{
					OpenMarketAction openMarketAction = openMarketActions[j] as OpenMarketAction;
					int marketId = openMarketAction.Id;
					BR.GCorePanelMgr.LaunchPanel("panel_market", PanelAnchor.Center, cb_OpenMarketPanel, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, marketId);
				}
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void CbPanelShopLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null && args.Length > 0)
			{
				BR.GCorePanelMgr.GetPanel<PanelShop>().ShopId = (int)args[0];
			}
		}

		private void cb_OpenMarketPanel(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (args.Length > 0)
			{
				BR.GCorePanelMgr.GetPanel<PanelMarket>().SetMarketID(Convert.ToInt32(args[0]));
			}
		}

		internal bool TakeOutPreSwitchPanelSetting(out RPreSwitchScenePanelInfo rInfo)
		{
			rInfo = default(RPreSwitchScenePanelInfo);
			if (!preSwitchPanelSetting.IsAvailable)
			{
				return false;
			}
			rInfo = preSwitchPanelSetting;
			preSwitchPanelSetting = default(RPreSwitchScenePanelInfo);
			return true;
		}

		private void ShowPanelInExploration(string strPanelName, PanelAnchor eAnchor, PanelControlOption eOption, object[] args)
		{
			if (IsPanelInDistrict(strPanelName))
			{
				preSwitchPanelSetting = new RPreSwitchScenePanelInfo(strPanelName, args);
				if (base.CurSubScene.SceneName != "district")
				{
					ChangeToDistrict();
					return;
				}
				SubSceneDistrict subScene = GetSubScene<SubSceneDistrict>();
				subScene.PreSwitchPanel();
			}
			else if (IsPanelInAirship(strPanelName))
			{
				preSwitchPanelSetting = new RPreSwitchScenePanelInfo(strPanelName, args);
				if (base.CurSubScene.SceneName != "airship")
				{
					ChangeToAirship(null);
					return;
				}
				SubSceneAirship subScene2 = GetSubScene<SubSceneAirship>();
				subScene2.PreSwitchPanel();
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel(strPanelName, eAnchor, null, eOption, -1, PanelGroup.GameUI, args);
				preSwitchPanelSetting = default(RPreSwitchScenePanelInfo);
			}
		}

		private void PlayCompleteCB()
		{
			SubSceneWorld subScene = GetSubScene<SubSceneWorld>();
			if (base.CurSubScene != null && base.CurSubScene.SceneName.Equals(subScene.SceneName))
			{
				SingletonBase<PlayerExploration>.Instance.Event.Dispatch(112, new ExplorationEvent());
			}
			if (_isCloseAvg)
			{
				AvgCtrl.Close();
			}
			else
			{
				_isCloseAvg = true;
			}
		}

		private void ChangeToCity(ExplorationEvent evt)
		{
			ChangeToDistrict();
		}

		private void ChangeToMap(ExplorationEvent evt)
		{
			ChangeToWorld(null);
		}

		private void PlayAvg(ExplorationEvent evt)
		{
			ExplorationPlayAvgEventArgs explorationPlayAvgEventArgs = evt.EventArgs as ExplorationPlayAvgEventArgs;
			int avgId = explorationPlayAvgEventArgs.AvgId;
			_playCmd = new AvgPlayCmd(avgId);
			AvgCtrl.Play(_playCmd);
		}

		private void SwitchAirship(ExplorationEvent evt)
		{
			explorationResPool.ResAgent.ReleaseRes(ResType.Scene, "scene_a");
			string arg = string.Format("{0}{1:00}", "scene_a", SingletonBase<PlayerAirship>.Instance.ShipModel);
			explorationResPool.ResAgent.AddCommand(ResType.Scene, "scene_a", new SceneResCmd(string.Format("{0}/{0}", arg)));
			explorationResPool.ResAgent.CallBack = LoadAirshipDone;
			explorationResPool.ResAgent.ExecuteAllCmd(0f);
		}

		private void LoadAirshipDone()
		{
			explorationResPool.ResAgent.CallBack = null;
			SubSceneAirship subScene = GetSubScene<SubSceneAirship>();
			subScene.RestInit();
			subScene.RemoveShipModel();
			SwitchSubScene("airship", showLoading: true);
			BR.GCorePanelMgr.ClosePanel("panel_bridge");
		}

		private IEnumerator<float> WaitAndOpenAirship()
		{
			while (IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			PanelBridge bridge = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
			if (base.CurSubScene.SceneName == "airship" && bridge != null)
			{
				bridge.GoToAirShip();
			}
		}

		private void ResetWorldMap(ExplorationEvent evt)
		{
			SubSceneWorld subScene = GetSubScene<SubSceneWorld>();
			subScene.InitWorldMapCity();
		}

		private void EnterToLoginBonus(PanelBulletinEvent evt)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>("panel_gacha");
			if (!(panel != null) || !panel.enabled)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, delegate
				{
					BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenLoginBonus(isAuto: true);
				}, PanelControlOption.ActivePanel);
			}
		}

		private void EnterToBeginnerReward(PanelBulletinEvent evt)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>("panel_gacha");
			if (!(panel != null) || !panel.enabled)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, delegate
				{
					BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenBeginnerReward();
				}, PanelControlOption.ActivePanel);
			}
		}

		private void NotificationOpenPanel(NotificationEvent evt)
		{
			NotificationShortcutOpenPanelEventArgs notificationShortcutOpenPanelEventArgs = (NotificationShortcutOpenPanelEventArgs)evt.EventArgs;
			if (notificationShortcutOpenPanelEventArgs != null && (notificationShortcutOpenPanelEventArgs.PanelName != null || notificationShortcutOpenPanelEventArgs.AryArgs != null))
			{
				ShowPanelInExploration(notificationShortcutOpenPanelEventArgs.PanelName, PanelAnchor.Center, PanelControlOption.ActivePanel, notificationShortcutOpenPanelEventArgs.AryArgs);
			}
		}

		private bool IsPanelInDistrict(string panelName)
		{
			switch (panelName)
			{
			case "panel_delegation":
			case "panel_gacha":
			case "panel_role":
			case "panel_role_training":
			case "panel_role_advancing":
			case "panel_role_formation":
			case "panel_role_return":
			case "panel_bracer_journal":
			case "panel_shop":
			case "panel_eqptupgrade":
			case "panel_charexchange":
			case "panel_main_chat":
				return true;
			default:
				return false;
			}
		}

		private bool IsPanelInAirship(string panelName)
		{
			switch (panelName)
			{
			case "panel_bridge":
			case "panel_telegram":
			case "panel_production_summery":
				return true;
			default:
				return false;
			}
		}

		private void ToCamping(CampingEvent evt)
		{
			if (evt.EventArgs is string)
			{
				_camping.CampingSceneID = (string)evt.EventArgs;
			}
			PreloadAndSwitchSubScene("camping");
			Timing.RunCoroutine(WaitingCampingLoaded());
		}

		private void BackFromCamping(CampingEvent evt)
		{
			SwitchSubScene("district", showLoading: true);
		}

		private IEnumerator<float> WaitingCampingLoaded()
		{
			SceneCamping subSceneCamping = GetSubScene<SceneCamping>();
			while (!subSceneCamping.ProgressRecoder.IsPreloadDone || subSceneCamping.ProgressRecoder.Progress < 1f)
			{
				yield return Timing.WaitForOneFrame;
			}
			subSceneCamping.LaunchScene();
		}

		private void BattleReleaseCountAndCheck(BattleEvent e)
		{
			_battleCount++;
			if (e.EventArg is BattleEndRewardEventArgs battleEndRewardEventArgs && !battleEndRewardEventArgs.HasNext && _battleCount >= BattleReleaseCount)
			{
				BR.GResMgr.UnloadUnusedResources();
				_battleCount = 0;
			}
		}

		public void ReloadSubScene()
		{
			_isReconnecting = true;
			SingletonBase<PlayerBattle>.Instance.IsUnlimited = false;
			if (SingletonBase<PlayerGeneral>.Instance.CheckpointId == CheckpointId.ExplorationBattle)
			{
				ProgressSetting = new ExplorationBattleProgressSetting();
				base.ProgressRecoder.Reset();
				base.ProgressRecoder.Progress = ProgressSetting.PanelProgress;
				PanelTool.OpenLoadingPanel();
				PanelLoadingBase panel = BR.GCorePanelMgr.GetPanel<PanelLoadingBase>("panel_loading");
				panel.DoFlyIn();
				Timing.RunCoroutine(UpdateLoadingProcess(panel));
				if (base.CurSubScene != null && base.CurSubScene.SceneName == "battle")
				{
					(base.CurSubScene as SceneBattle).InBattleReconnectDo();
				}
				RemoveSwitchSubSceneEvent("battle", BattleToExploration);
				SwitchSubScene("district", showLoading: false);
				_waitSubSceneHandle = Timing.RunCoroutine(WaitSubSceneLoad());
				return;
			}
			if (base.CurSubScene == null)
			{
				_isReconnecting = false;
				return;
			}
			if (base.CurSubScene.SceneName == "battle")
			{
				if (string.IsNullOrEmpty(BattleBackScene))
				{
					SwitchSubScene("district", showLoading: true);
				}
				else
				{
					SwitchSubScene(BattleBackScene, showLoading: true);
				}
			}
			_isReconnecting = false;
		}

		public IEnumerator<float> WaitSceneAvailable()
		{
			while (IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (base.CurSubScene != null && IsInBattle)
			{
				SceneBattle battle = GetSubScene<SceneBattle>();
				while (battle.IsBattlePerforming())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private IEnumerator<float> UpdateLoadingProcess(PanelLoadingBase loading)
		{
			float progress = base.ProgressRecoder.Progress;
			while (progress < 1f)
			{
				progress = Mathf.Clamp(base.ProgressRecoder.Progress, progress, 1f);
				loading.UpdateProgressBar(progress);
				yield return Timing.WaitForOneFrame;
			}
			while (!loading.RunDone() || IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (QuestUtil.GetStatus(101) != QuestStatus.Completed)
			{
				CloseSubScene("district");
				yield return Timing.WaitForOneFrame;
			}
			_isReconnecting = false;
			BR.GCorePanelMgr.ClosePanel(loading.name);
		}
	}
}
