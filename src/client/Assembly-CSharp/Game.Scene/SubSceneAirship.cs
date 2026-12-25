using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Exploration;
using Game.Res;
using Game.Res.Scene;
using TitanUtil;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SubSceneAirship : SubSceneBase
	{
		public Airship currentAirship;

		private Dictionary<int, CabinDataInfo> _cabinIdList;

		private Dictionary<int, bool> _unLockList;

		private SceneExploration _sceneExploration;

		private bool _isInitDone;

		private bool _isUpgradeShip;

		public bool isBackToCabin;

		public override string SceneName => "airship";

		protected override void OnSceneCreate()
		{
			if (BR.GCorePanelMgr.HasPanel("panel_cabin"))
			{
				Log.Warn("HasPanel PanelNameDefine.PANEL_CABIN");
			}
			AddPanelToScene("panel_bridge", bactiveWhenStart: true);
			AddPanelToScene("panel_cabin");
			AddPanelToScene("panel_cabin_modify");
			AddPanelToScene("panel_cabin_manage");
			AddPanelToScene("panel_cabin_bridge");
			AddPanelToScene("panel_dialog_input");
			AddPanelToScene("panel_telegram");
			AddPanelToScene("panel_production");
			AddPanelToScene("panel_production_summery");
			AddPanelToScene("panel_storage");
			AddPanelToScene("panel_production_result");
			AddPanelToScene("panel_explore_report");
			AddPanelToScene("panel_bracer_journal");
			AddPanelToScene("panel_bracer_journal_combat");
			AddPanelToScene("panel_quickbattle");
		}

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(96, CbUpgradeShipSuccess);
			PanelUtil.CheckToLaunchPanel("panel_bridge", PanelAnchor.Center, delegate
			{
				PanelBridge panel5 = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
				if (panel5 != null)
				{
					panel5.Event.AddNotExistListener(3, CbEnterShip);
					panel5.Event.AddNotExistListener(1, ChangeToWorld);
				}
			}, PanelControlOption.ActivePanel, 14);
			BR.GCorePanelMgr.LaunchPanel("panel_main_titlelist", PanelAnchor.Top, PanelControlOption.ActivePanel, 16);
			if (!_isInitDone)
			{
				_sceneExploration = base.Parent as SceneExploration;
				GameObject @object = _sceneExploration.explorationResPool.ResAgent.GetObject<GameObject>(ResType.Scene, "scene_a");
				if (@object == null)
				{
					Log.Error("airShip == null. fileName : scene_a");
				}
				@object.transform.SetParent(base.transform);
				@object.SetGoActive(bActive: true);
				currentAirship = @object.GetComponent<Airship>();
				SceneLightmapConf component = currentAirship.GetComponent<SceneLightmapConf>();
				if (component != null)
				{
					component.SendUpdate();
				}
				SceneRenderConf component2 = currentAirship.GetComponent<SceneRenderConf>();
				if (component2 != null)
				{
					component2.SendUpdate();
				}
				_cabinIdList = SingletonBase<PlayerAirship>.Instance.CabinList;
				_unLockList = SingletonBase<PlayerAirship>.Instance.UnLockList;
				InitCabin();
			}
			PanelGacha.FTmpAgent = _sceneExploration.explorationResPool.ResAgent;
			if (_isUpgradeShip)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_modify", PanelAnchor.Center, delegate
				{
					PanelCabinModify panel4 = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
					panel4.Reset();
				}, PanelControlOption.ActivePanel);
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_manage", PanelAnchor.Center, delegate
				{
					PanelCabinManage panel3 = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
					panel3.Reset();
				}, PanelControlOption.ActivePanel);
				BR.GCorePanelMgr.LaunchPanel("panel_cabin_bridge", PanelAnchor.Center, delegate
				{
					PanelCabinBridge panel2 = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
					panel2.Reset();
				}, PanelControlOption.ActivePanel);
				BR.GCorePanelMgr.LaunchPanel("panel_cabin", PanelAnchor.Center, delegate
				{
					PanelCabin panel = BR.GCorePanelMgr.GetPanel<PanelCabin>();
					panel.Reset();
				}, PanelControlOption.ActivePanel);
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(800091, CBShowAirshipUpgradeDoneMsg, UnitSettingOption.TextFormatParam(" " + SingletonBase<PlayerAirship>.Instance.ShipRank));
				CbEnterShip(null);
				_isUpgradeShip = false;
			}
			else
			{
				currentAirship.gameObject.SetGoActive(bActive: false);
			}
			LaunchScene();
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneDisabled()
		{
			PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
			if (panel != null)
			{
				panel.Event.RemoveExistListener(3, CbEnterShip);
				panel.Event.RemoveExistListener(1, ChangeToWorld);
			}
			BR.GCorePanelMgr.ClosePanel("panel_main_titlelist");
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(96, CbUpgradeShipSuccess);
		}

		protected override void OnSceneDestroy()
		{
			BR.GCorePanelMgr.RemovePanel("panel_cabin");
			BR.GCorePanelMgr.RemovePanel("panel_cabin_modify");
			BR.GCorePanelMgr.RemovePanel("panel_cabin_manage");
			BR.GCorePanelMgr.RemovePanel("panel_cabin_bridge");
			BR.GCorePanelMgr.RemovePanel("panel_telegram");
			BR.GCorePanelMgr.RemovePanel("panel_dialog_input");
			BR.GCorePanelMgr.RemovePanel("panel_production");
			BR.GCorePanelMgr.RemovePanel("panel_production_summery");
			BR.GCorePanelMgr.RemovePanel("panel_storage");
			BR.GCorePanelMgr.RemovePanel("panel_production_result");
			BR.GCorePanelMgr.RemovePanel("panel_explore_report");
		}

		protected override void OnSceneSwitched()
		{
			PreSwitchPanel();
			if (isBackToCabin)
			{
				PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
				if (panel != null)
				{
					panel.Event.Dispatch(3, new PanelBridgeEvent());
					BR.GCorePanelMgr.LaunchPanel("panel_cabin", PanelAnchor.Center, OnAirShipLaunchedPanelCabinDo, PanelControlOption.ActivePanel);
					BR.GCorePanelMgr.ClosePanel("panel_bridge");
				}
			}
			base.Dispatcher.Dispatch(4, new SceneEvent());
		}

		private static void OnAirShipLaunchedPanelCabinDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelCabin panel = BR.GCorePanelMgr.GetPanel<PanelCabin>("panel_cabin");
			panel.Show();
			PanelQuickBattle.CheckAndOpenBattleBackPanel();
		}

		private void InitCabin()
		{
			currentAirship.MyResAgent = _sceneExploration.explorationResPool.ResAgent;
			currentAirship.LoadAudio();
			if (_cabinIdList.Count > 0)
			{
				List<int> list = new List<int>();
				foreach (CabinDataInfo value in _cabinIdList.Values)
				{
					if (!RTDesignUtil.CabinForm.HasRow(value.CabinID))
					{
						Log.Warn("RTDesignUtil.CabinForm.HasRow = false. ID : " + value.CabinID);
						continue;
					}
					R_DesignCabinRow row = RTDesignUtil.CabinForm.GetRow(value.CabinID);
					GameObject clone = _sceneExploration.explorationResPool.ResAgent.GetClone<GameObject>(ResType.Item, row.CabinModel);
					currentAirship.MyCabinCtrl.CabinToSlot(clone, value.SlotID);
					if (value.CrewList.Count > 0)
					{
						list.Add(value.SlotID);
					}
				}
				if (list.Count > 0)
				{
					currentAirship.MyCabinCtrl.LoadRoleToCabin(list, this);
				}
			}
			_isInitDone = true;
		}

		private void ChangeToWorld(PanelBridgeEvent evt)
		{
			SceneExploration sceneExploration = base.Parent as SceneExploration;
			sceneExploration.ChangeToWorld(evt, "airship");
		}

		private void CbEnterShip(PanelBridgeEvent evt)
		{
			currentAirship.gameObject.SetGoActive(bActive: true);
			currentAirship.LetRolesPlayAnim();
			currentAirship.PlayOpenGateAudio();
			foreach (CabinDataInfo value in _cabinIdList.Values)
			{
				currentAirship.MyCabinCtrl.OpenGate(value.SlotID);
			}
			for (int i = 0; i < currentAirship.MyCabinCtrl.CabinGates.Count; i++)
			{
				CabinGate cabinGate = currentAirship.MyCabinCtrl.CabinGates[i];
				if (!cabinGate.IsEnable)
				{
					UIRemoteObject component = cabinGate.GetComponent<UIRemoteObject>();
					if (component != null)
					{
						component.enabled = true;
					}
				}
			}
			foreach (int key in _unLockList.Keys)
			{
				if (_unLockList[key] && !_cabinIdList.ContainsKey(key))
				{
					currentAirship.MyCabinCtrl.EnableGate(key);
				}
			}
			currentAirship.MyCabinCtrl.CheckRolesInCabin();
			currentAirship.LoadWalkerOfTeam();
			CabinGate.EnableAudioPlay = true;
			isBackToCabin = true;
		}

		private void CbUpgradeShipSuccess(ExplorationEvent e)
		{
			_isUpgradeShip = true;
			_isInitDone = false;
		}

		private void CBShowAirshipUpgradeDoneMsg(UnitSettingOption[] unitSettingOption)
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(800092, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void cbOnLaunchBridgePnl()
		{
			BR.GCorePanelMgr.GetPanel<PanelBridge>().OnHideList();
		}

		public void PreSwitchPanel()
		{
			RPreSwitchScenePanelInfo rInfo = default(RPreSwitchScenePanelInfo);
			if (_sceneExploration.TakeOutPreSwitchPanelSetting(out rInfo) && !(rInfo.PanelName == "panel_bridge"))
			{
				if (rInfo.PanelName != "panel_mailbox" && rInfo.PanelName != "panel_campaign" && rInfo.PanelName != "panel_challenge" && rInfo.PanelName != "panel_colosseum")
				{
					PanelUtil.CheckToLaunchPanel("panel_bridge", PanelAnchor.Center, cbOnLaunchBridgePnl, PanelControlOption.DontDo, -1);
				}
				BR.GCorePanelMgr.LaunchPanel(rInfo.PanelName, PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, rInfo.AryArgs);
			}
		}

		public void RestInit()
		{
			_isInitDone = false;
		}

		public void RemoveShipModel()
		{
			base.transform.DestroyChildren();
		}
	}
}
