using System;
using System.Collections.Generic;
using System.Globalization;
using BiliSdk;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Design;
using Game.Exploration;
using Game.Gui.Panel;
using Game.Gui.Panel.Pandora;
using Game.Pandora;
using Game.Player.Currency;
using Game.Player.Exploration;
using Game.Player.General;
using Game.Player.LoginBonus;
using Game.Player.Quest;
using Game.Player.RoleShop;
using Game.Res;
using Game.Res.Atlas;
using Game.Res.Audio;
using Game.Res.Exploration;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SubSceneDistrict : SubSceneBase
	{
		public DistrictMap currentMap;

		private bool _districtInit;

		private int _districtIndex;

		private ResAgent _resAgent;

		private AudioRes _bgmPlayer;

		private IResSpec _bgmSpec;

		private IResSpec _bgSpec;

		private string _bgmName;

		private GameObject _nowDistrict;

		private R_DesignExplorationCityRow _cityRow;

		private int[] _districtIDs;

		private PanelAreaName _areaName;

		private SceneExploration _sceneExploration;

		private int _rechargeGruop;

		private int _incentiveListIndex;

		private int _minTodayRecharge = 2000;

		private int _maxTodayRecharge = 2999;

		private PanelDistrictMap _panelDistrictMap;

		private PandoraManager PanMgr => SingletonBase<PandoraManager>.FInstanced;

		public override string SceneName => "district";

		public ResAgent DistrictResAgent => _resAgent;

		private PanelDistrictMap FDistrictMap
		{
			get
			{
				return _panelDistrictMap;
			}
			set
			{
				if (_panelDistrictMap != value)
				{
					if ((bool)value)
					{
						_panelDistrictMap = value;
						OnSetDistrictMap(bIsAdd: true);
					}
					else
					{
						OnSetDistrictMap(bIsAdd: false);
						_panelDistrictMap = value;
					}
				}
			}
		}

		private void LoadDistrictModel()
		{
			foreach (string value in RTDesignUtil.ExplorationCityForm.CityLookup[SingletonBase<PlayerExploration>.Instance.LastCityID].DistrictPrefabList.Values)
			{
				ResAgentCmd<GameObject> resAgentCmd = new ResAgentCmd<GameObject>();
				resAgentCmd.Spec = new ExplorationResSpec("districtmap", value);
				_resAgent.AddCommand(Game.Res.ResType.Exploration, value, resAgentCmd);
			}
		}

		private void InitDistrict()
		{
			PanelDistrict panel = BR.GCorePanelMgr.GetPanel<PanelDistrict>();
			if (_districtInit || !panel)
			{
				return;
			}
			if (_cityRow.DistrictPrefabList.Count > 0)
			{
				foreach (string value in _cityRow.DistrictPrefabList.Values)
				{
					GameObject @object = _resAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, value);
					if (!@object)
					{
						Debug.LogWarning("無法取得" + value + "(可能是地城)物件");
						continue;
					}
					@object.transform.SetParent(panel.PanelAnchor.transform, worldPositionStays: false);
					@object.GetComponent<UIPanel>().depth = panel.PanelAnchor.GetComponent<UIPanel>().depth;
				}
			}
			_districtInit = true;
		}

		private void OpenNpcHighlight(PanelDistrictMapEvent evt)
		{
			int id = (int)evt.Arg;
			currentMap.OpenNpcHighlight(id);
		}

		private void UpdateDistrict(PanelDistrictMapEvent evt)
		{
			currentMap.Clear();
			CheckDistrictQuest();
		}

		private void LeaveDistrict(PanelDistrictMapEvent evt)
		{
			if (_nowDistrict != null)
			{
				_nowDistrict.SetGoActive(bActive: false);
			}
		}

		private void EnterDistrict(PanelDistrictMapEvent evt)
		{
			_sceneExploration = base.Parent as SceneExploration;
			_districtIndex = (int)evt.Arg;
			_nowDistrict = _resAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, _cityRow.DistrictPrefabList[_districtIndex]);
			if ((bool)_nowDistrict)
			{
				currentMap = _nowDistrict.GetComponent<DistrictMap>();
				_nowDistrict.gameObject.SetGoActive(bActive: true);
			}
			R_DesignExplorationCommonRow row = RTDesignUtil.ExplorationCommonForm.GetRow(currentMap.id);
			_panelDistrictMap.NameShadow.text = row.NameString;
			_panelDistrictMap.DistrictEnName.text = row.NameEnString;
			_panelDistrictMap.EnNameShadow.text = row.NameEnString;
			_panelDistrictMap.IsBackToDistrictMap = true;
		}

		public void GetQuestStartable(BGQuestMainEvent evt)
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>("panel_delegation");
			panel.BulletinQuestCtrl.GetQuestStartable();
			panel.BulletinQuestCtrl.InitBulletinQuest();
		}

		private void CheckDistrictQuest()
		{
			_panelDistrictMap.Loading.SetGoActive(bActive: true);
			for (int i = 0; i < currentMap.districtObjInfoList.Count; i++)
			{
				DistrictObjInfo districtObjInfo = currentMap.districtObjInfoList[i];
				if (!RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup.ContainsKey(districtObjInfo.id))
				{
					continue;
				}
				foreach (R_DesignDistrictEventRow value in RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id].Values)
				{
					if (value.CityID != SingletonBase<PlayerExploration>.Instance.LastCityID)
					{
						continue;
					}
					int id = value.Id;
					QuestStatus status = QuestUtil.GetStatus(value.QuestID);
					QuestStatus status2 = QuestUtil.GetStatus(102);
					switch (status)
					{
					case QuestStatus.Startable:
						if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled == 0 && RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed != 0 && status2 != QuestStatus.Completed)
						{
							currentMap.OpenNpc(districtObjInfo.id, id);
						}
						break;
					case QuestStatus.Pending:
					{
						Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(value.QuestID);
						int num = 0;
						if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled != 0)
						{
							num = ((!quest.HasPendingStep()) ? quest.CompletedStep : quest.PendingStep);
							if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled <= num && num < RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed)
							{
								currentMap.OpenNpc(districtObjInfo.id, id);
							}
							else if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled <= num && RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed == 0 && status2 != QuestStatus.Completed)
							{
								currentMap.OpenNpc(districtObjInfo.id, id);
							}
						}
						break;
					}
					case QuestStatus.Completed:
						if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled == 0 && RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed == 0)
						{
							currentMap.OpenNpc(districtObjInfo.id, id);
						}
						if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled != 0 && RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed == 0 && status2 != QuestStatus.Completed)
						{
							currentMap.CloseNpc(districtObjInfo.id, id);
						}
						if (RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepEnabled == 1000 && RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup[districtObjInfo.id][id].StepClosed == 1000)
						{
							currentMap.DistrictObjInfos[districtObjInfo.id].EventList = new List<uint>();
							currentMap.OpenNpc(districtObjInfo.id, id);
						}
						break;
					}
				}
			}
			_panelDistrictMap.Loading.SetGoActive(bActive: false);
		}

		private void OnSetDistrictMap(bool bIsAdd)
		{
			if (!(_panelDistrictMap == null))
			{
				if (bIsAdd)
				{
					_panelDistrictMap.Event.AddNotExistListener(2, LeaveDistrict);
					_panelDistrictMap.Event.AddNotExistListener(1, EnterDistrict);
					_panelDistrictMap.Event.AddNotExistListener(4, UpdateDistrict);
					_panelDistrictMap.Event.AddNotExistListener(6, OpenNpcHighlight);
					_panelDistrictMap.District = this;
				}
				else
				{
					_panelDistrictMap.Event.RemoveExistListener(2, LeaveDistrict);
					_panelDistrictMap.Event.RemoveExistListener(1, EnterDistrict);
					_panelDistrictMap.Event.RemoveExistListener(4, UpdateDistrict);
					_panelDistrictMap.Event.RemoveExistListener(6, OpenNpcHighlight);
					_panelDistrictMap.District = null;
				}
			}
		}

		private void cbLaunchDistrictPnlDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelDistrictMap panel = BR.GCorePanelMgr.GetPanel<PanelDistrictMap>("panel_district_map");
			FDistrictMap = panel;
		}

		private void cbLaunchDelegationPnlDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>("panel_delegation");
			panel.BulletinQuestCtrl.SetLocation(ExplorationType.District);
			panel.Event.AddNotExistListener(1, GetQuestStartable);
		}

		private void cbLaunchMenuBtnPnlDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelMenuBtn panel = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			panel.Event.AddNotExistListener(5, MishiEnough);
			panel.Event.AddNotExistListener(6, MishiNotEnough);
		}

		private void cbQuestLaunchDelegationPnlDo(PanelRes resObj, ExceptionBase resException, object[] oArg)
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			panel.OpenPaper();
		}

		protected override void OnSceneCreate()
		{
			RTDesignUtil.TrainingEventForm.ParsedDropInformation();
			AddPanels();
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
			BR.GCorePanelMgr.LaunchPanel("panel_district_map", PanelAnchor.Center, cbLaunchDistrictPnlDo, PanelControlOption.DontDo, 15);
			BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, cbLaunchDelegationPnlDo, PanelControlOption.DontDo);
			BR.GCorePanelMgr.LaunchPanel("panel_main_menubtn", PanelAnchor.Center, cbLaunchMenuBtnPnlDo, PanelControlOption.ActivePanel, 14);
			if (PlayerRoleShop.CanMishiChat)
			{
				MishiEnough(null);
			}
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(34, OnQuestStepStatusChange);
			SingletonBase<PlayerLoginBonus>.Instance.Event.AddNotExistListener(4, ShowPanelBulletin);
			Init();
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneDisabled()
		{
			FDistrictMap = null;
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>("panel_delegation");
			if ((bool)panel)
			{
				panel.Event.RemoveExistListener(1, GetQuestStartable);
			}
			PanelMenuBtn panel2 = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			if ((bool)panel2)
			{
				panel2.Event.RemoveExistListener(5, MishiEnough);
				panel2.Event.RemoveExistListener(6, MishiNotEnough);
			}
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(34, OnQuestStepStatusChange);
			SingletonBase<PlayerLoginBonus>.Instance.Event.RemoveExistListener(4, ShowPanelBulletin);
			UnInit();
		}

		protected override void OnSceneDestroy()
		{
			_bgmPlayer = null;
		}

		protected override void OnSceneSwitched()
		{
			PreSwitchPanel();
			ShowPanelBulletin(null);
			ShowQuickBarNotificationAction();
			PanelQuickBattle.CheckAndOpenBattleBackPanel();
			CheckAndOpenPanelConquering();
			CheckAndOpenPanelEndlessTower();
			base.Dispatcher.Dispatch(4, new SceneEvent());
			if (!CommonUtil.MarsSDKEnabled())
			{
			}
		}

		private void Init()
		{
			UICamera componentInChildren = GetComponentInChildren<UICamera>();
			if ((bool)componentInChildren && (bool)componentInChildren.camera)
			{
				componentInChildren.camera.backgroundColor = Color.black;
			}
			_areaName = BR.GCorePanelMgr.GetPanel<PanelAreaName>("panel_main_areaname");
			_sceneExploration = base.Parent as SceneExploration;
			if (_resAgent == null)
			{
				_resAgent = new GameObject("DistrictResAgent").AddComponent<ResAgent>();
				_resAgent.transform.SetParent(base.transform, worldPositionStays: false);
			}
			_cityRow = RTDesignUtil.ExplorationCityForm.CityLookup[SingletonBase<PlayerExploration>.Instance.LastCityID];
			_bgmName = _cityRow.CityBgmString;
			AudioResCmd audioResCmd = new AudioResCmd(_bgmName, Game.Res.Audio.AudioType.Bgm);
			_resAgent.AddCommand(audioResCmd);
			string pathWithFileName = "single_atlases/" + _cityRow.CityBg;
			PanelBackground panel = BR.GCorePanelMgr.GetPanel<PanelBackground>();
			AtlasUtil.LoadAtlas(pathWithFileName, _cityRow.CityBg, panel.MainBackground);
			base.ProgressRecoder.Progress = 0.7f;
			_bgmSpec = audioResCmd.Spec;
			_resAgent.CallBack = CBDistrictInit;
			LoadDistrictModel();
			_resAgent.ExecuteAllCmd(0f);
			PanelMenuBtn panel2 = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			PanelGacha.FTmpAgent = _resAgent;
			if (_cityRow.DistrictPrefabList.Count == 0 && _cityRow.CityType.Equals(CityType.Dungeon))
			{
				panel2.btnSubMove[1].isEnabled = false;
			}
			else
			{
				panel2.btnSubMove[1].isEnabled = true;
			}
			_areaName.AreaName.text = _cityRow.CityNameString;
		}

		private void MishiEnough(PanelMenuBtnEvent evt)
		{
			PanelTitleList panel = BR.GCorePanelMgr.GetPanel<PanelTitleList>("panel_main_titlelist");
			if ((bool)panel)
			{
				panel.ModifyMishiChat(enable: true);
			}
		}

		private void MishiNotEnough(PanelMenuBtnEvent evt)
		{
			PanelTitleList panel = BR.GCorePanelMgr.GetPanel<PanelTitleList>("panel_main_titlelist");
			if ((bool)panel)
			{
				panel.ModifyMishiChat(enable: false);
			}
		}

		private void OnQuestStepStatusChange(QuestEvent evt)
		{
			QuestEventArgs questEventArgs = evt.EventArgs as QuestEventArgs;
			if (questEventArgs.Id == 9063 || questEventArgs.Id == 101)
			{
				return;
			}
			Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questEventArgs.Id);
			if (quest.AllStepsCompleted && (quest.Type == QuestType.Main || quest.Type == QuestType.Side || quest.Type == QuestType.Daily))
			{
				PanelDelegation.FOpenPaperID = questEventArgs.Id;
				PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
				if (!panel)
				{
					BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, cbQuestLaunchDelegationPnlDo, PanelControlOption.ActivePanel, 19);
				}
				else
				{
					panel.OpenPaper();
				}
			}
		}

		private void CBDistrictInit()
		{
			_bgmPlayer = _resAgent.GetObject<AudioRes>(_bgmSpec);
			if (_bgmPlayer != null)
			{
				_bgmPlayer.gameObject.SetGoActive(bActive: true);
				_bgmPlayer.PlayCtrl.Loop = true;
				_bgmPlayer.PlayCtrl.Play();
			}
			base.ProgressRecoder.Progress = 0.85f;
			InitDistrict();
			SetSceneExplorationToPanelDelegation();
			CheckOrSetSceneExplorationToPanelQuickBattle();
			GetDungeonIntanceList();
			_resAgent.CallBack = null;
			if (_panelDistrictMap.IsBackToDistrictMap)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_district_map", PanelAnchor.Center, PanelControlOption.ActivePanel, 15);
				BR.GCorePanelMgr.ClosePanel("panel_main_menubtn");
				BR.GCorePanelMgr.ClosePanel("panel_main_chardemo");
			}
		}

		private void UnInit()
		{
			LeaveDistrict(null);
			_districtInit = false;
			if ((bool)_resAgent)
			{
				_resAgent.ReleaseAllRes();
				UnityEngine.Object.Destroy(_resAgent.gameObject);
			}
			_resAgent = null;
		}

		private void SetSceneExplorationToPanelDelegation()
		{
			if (BR.GCorePanelMgr.GetPanel<PanelDelegation>() != null)
			{
				PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
				panel.SetSceneExploration(_sceneExploration);
			}
		}

		private void SetSceneExplorationToPanelQuickBattle()
		{
			PanelQuickBattle panel = BR.GCorePanelMgr.GetPanel<PanelQuickBattle>();
			panel.SetSceneExploration(_sceneExploration);
		}

		private void CheckOrSetSceneExplorationToPanelQuickBattle()
		{
			if (BR.GCorePanelMgr.GetPanel<PanelQuickBattle>() != null)
			{
				SetSceneExplorationToPanelQuickBattle();
			}
			else
			{
				BR.GCorePanelMgr.AddAfterEnableDo("panel_quickbattle", SetSceneExplorationToPanelQuickBattle);
			}
		}

		private void GetDungeonIntanceList()
		{
			if (SingletonBase<PlayerExploration>.Instance.IsReconnected)
			{
				SingletonBase<PlayerExploration>.Instance.SendReconnectCmd();
				SingletonBase<PlayerExploration>.Instance.IsReconnected = false;
				SingletonBase<PlayerGeneral>.Instance.alreadyShowPandora = true;
			}
			LaunchScene();
		}

		public void PreSwitchPanel()
		{
			RPreSwitchScenePanelInfo rInfo = default(RPreSwitchScenePanelInfo);
			if (_sceneExploration.TakeOutPreSwitchPanelSetting(out rInfo))
			{
				BR.GCorePanelMgr.LaunchPanel(rInfo.PanelName, PanelAnchor.Center, OnPanelSwitched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, rInfo.AryArgs);
			}
		}

		private static void OnPanelSwitched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Debug.LogWarning(resException.Message);
				return;
			}
			switch (resObj.basePanel.name)
			{
			case "panel_gacha":
				BR.GCorePanelMgr.GetPanel<PanelGacha>().StartPanel();
				break;
			case "panel_delegation":
				BR.GCorePanelMgr.GetPanel<PanelDelegation>().GoIn();
				break;
			case "panel_charexchange":
				BR.GCorePanelMgr.GetPanel<PanelCharExchange>().OpenPanel();
				break;
			case "panel_main_chat":
				BR.GCorePanelMgr.GetPanel<PanelChat>().HandleEnableParameters(args);
				break;
			}
		}

		private void AddPanels()
		{
			AddToScenePanel("panel_main_background", PanelAnchor.Center, activeWhenStart: true, 0);
			AddToScenePanel("panel_district_map", PanelAnchor.Center, activeWhenStart: false, 15, reservePrototype: true);
			AddToScenePanel("panel_main_menubtn", PanelAnchor.Center, activeWhenStart: true, 14);
			AddToScenePanel("panel_main_titlelist", PanelAnchor.Top, activeWhenStart: true, 16);
			AddToScenePanel("panel_delegation", PanelAnchor.Center, activeWhenStart: false);
			AddToScenePanel("panel_main_areaname", PanelAnchor.Top_Left, activeWhenStart: true, 5);
			AddToScenePanel("panel_main_chardemo", PanelAnchor.Center, activeWhenStart: true, 3);
			AddToScenePanel("panel_district", PanelAnchor.Center, activeWhenStart: true, 10, reservePrototype: true);
			AddToScenePanel("panel_main_character", PanelAnchor.Center, activeWhenStart: true);
			AddToScenePanel("panel_main_option", PanelAnchor.Top_Right, activeWhenStart: true, 23);
			AddToScenePanel("panel_main_chat", PanelAnchor.Center, activeWhenStart: true, 17);
			AddToScenePanel("panel_main_quickbar", PanelAnchor.Center, activeWhenStart: true, 22);
			if (BR.EfficacyPolicy == E_LvHighLow.High)
			{
				AddToScenePanel("panel_bulletin", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_bulletin_login_reward", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_bulletin_beginner_reward", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_arena_vs", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_colosseum", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_bracer_journal", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_charinfo", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_quickbattle", PanelAnchor.Center, activeWhenStart: false, -1, reservePrototype: true);
				AddToScenePanel("panel_edit_team", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_tower", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_gacha", PanelAnchor.Center, activeWhenStart: false);
				AddToScenePanel("panel_playerInfo", PanelAnchor.Center, activeWhenStart: false);
			}
			else
			{
				AddPanelToScene("panel_bulletin");
				AddPanelToScene("panel_bulletin_login_reward");
				AddPanelToScene("panel_bulletin_beginner_reward");
				AddPanelToScene("panel_arena_vs");
				AddPanelToScene("panel_colosseum");
				AddPanelToScene("panel_bracer_journal");
				AddPanelToScene("panel_charinfo");
				AddPanelToScene("panel_quickbattle", bactiveWhenStart: false, reservePrototype: true);
				AddPanelToScene("panel_edit_team");
			}
			AddPanelToScene("panel_mailbox");
			AddPanelToScene("panel_ranking");
			AddPanelToScene("panel_show_npc_info");
			AddPanelToScene("panel_role");
			AddPanelToScene("panel_orbment");
			AddPanelToScene("panel_notifier");
			AddPanelToScene("panel_shop");
			AddPanelToScene("panel_identify");
			AddPanelToScene("panel_craftupgrade");
			AddPanelToScene("panel_market");
			AddPanelToScene("panel_kizuna");
			AddPanelToScene("panel_reward_report");
			AddPanelToScene("panel_tool_tip");
			AddPanelToScene("panel_iapmenu");
			AddPanelToScene("panel_world_event_info");
			AddPanelToScene("panel_charexchange");
			AddPanelToScene("panel_eqptupgrade");
			AddPanelToScene("panel_transmute");
			AddPanelToScene("panel_inventory");
			AddPanelToScene("panel_campaign");
			AddPanelToScene("panel_mall");
			AddPanelToScene("panel_conquering");
			AddPanelToScene("panel_dungeon_prepare");
		}

		private void ShowPanelBulletin(LoginBonusEvent evt)
		{
			if (SingletonBase<PlayerLoginBonus>.Instance.GroupData.Count > 0 && SingletonBase<PlayerLoginBonus>.Instance.Active)
			{
				if (!SingletonBase<PlayerLoginBonus>.Instance.AllLoginBonusGroupChecked)
				{
					BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, delegate
					{
						BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenLoginBonus(isAuto: true);
					}, PanelControlOption.ActivePanel);
					return;
				}
				if (!SingletonBase<PlayerLoginBonus>.Instance.BeginnerRewardChecked)
				{
					BR.GCorePanelMgr.LaunchPanel("panel_bulletin", PanelAnchor.Center, delegate
					{
						BR.GCorePanelMgr.GetPanel<PanelBulletin>().OpenBeginnerReward();
					}, PanelControlOption.ActivePanel);
					return;
				}
			}
			ShowNotRecharge();
		}

		public void ShowNotRecharge()
		{
			if (QuestUtil.GetStatus(41002) == QuestStatus.Completed && !SingletonBase<PlayerGeneral>.Instance.alreadyShowPandora)
			{
				ShowPanelMall();
				ShowPanelPandora();
				SingletonBase<PlayerGeneral>.Instance.alreadyShowPandora = true;
			}
		}

		private void ShowPanelPandora()
		{
			if (!SingletonBase<PlayerGeneral>.Instance.IsFirstLoginToday())
			{
				Debug.Log("[Pandora]ShowPanelPandora . Logged in today. ");
			}
			else
			{
				if (PanMgr.IncentiveList == null)
				{
					return;
				}
				_rechargeGruop = 0;
				for (int i = 0; i < PanMgr.IncentiveList.Count; i++)
				{
					int group = PanMgr.IncentiveList[i].group;
					if (group > _rechargeGruop)
					{
						_rechargeGruop = group;
						_incentiveListIndex = i;
					}
				}
				int num = 0;
				if (PanMgr.GetIncentiveRecord != null && PanMgr.GetIncentiveRecord.ContainsKey(_rechargeGruop.ToString()))
				{
					num = PanMgr.GetIncentiveRecord[_rechargeGruop.ToString()];
				}
				bool flag = true;
				for (int j = 0; j < PanMgr.IncentiveList.Count; j++)
				{
					int group2 = PanMgr.IncentiveList[j].group;
					if (group2 == _rechargeGruop && num < PanMgr.IncentiveList[j].purchase)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					BR.GCorePanelMgr.LaunchPanel("panel_pandora", PanelAnchor.Center, delegate
					{
						PanelPandora panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelPandora>("panel_pandora");
						SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
						panel.PageType = PageType.ACCRECHARGE;
						panel.SelectIndex = _incentiveListIndex;
					}, PanelControlOption.ActivePanel);
				}
			}
		}

		private void ShowPanelMall()
		{
			if (PlatformGame.game().GameSdkType == GameSdkType.UJMarsOfficial || PanMgr.IncentiveList == null)
			{
				return;
			}
			_rechargeGruop = 0;
			for (int i = 0; i < PanMgr.IncentiveList.Count; i++)
			{
				int group = PanMgr.IncentiveList[i].group;
				DateTime t = DateTime.ParseExact(PanMgr.IncentiveList[i].startTime, "yyyyMMddHHmm", null, DateTimeStyles.AllowWhiteSpaces);
				DateTime t2 = DateTime.ParseExact(PanMgr.IncentiveList[i].endTime, "yyyyMMddHHmm", null, DateTimeStyles.AllowWhiteSpaces);
				DateTime now = DateTime.Now;
				if (group >= _minTodayRecharge && group <= _maxTodayRecharge && group > _rechargeGruop && DateTime.Compare(now, t) >= 0 && DateTime.Compare(now, t2) <= 0)
				{
					_rechargeGruop = group;
					_incentiveListIndex = i;
				}
			}
			int num = 0;
			if (PanMgr.GetIncentiveRecord != null && PanMgr.GetIncentiveRecord.ContainsKey(_rechargeGruop.ToString()))
			{
				num = PanMgr.GetIncentiveRecord[_rechargeGruop.ToString()];
			}
			if (num == 0 && BR.Lang == E_Lang.Zh)
			{
				CommonUtil.LaunchMall(MallPageType.OTHER);
			}
		}

		private void ShowQuickBarNotificationAction()
		{
			PanelQuickBar panel = BR.GCorePanelMgr.GetPanel<PanelQuickBar>();
			if (panel != null)
			{
				panel.ShowNotifierAction();
			}
		}

		private void CheckAndOpenPanelEndlessTower()
		{
			PanelEndlessTower panel = BR.GCorePanelMgr.GetPanel<PanelEndlessTower>("panel_tower");
			if ((bool)panel && PanelEndlessTower.OpenGroupId != -1)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_tower", PanelAnchor.Center, null, PanelControlOption.ActivePanel);
			}
		}

		private static void CheckAndOpenPanelConquering()
		{
			PanelConquering panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelConquering>();
			if (!(panel == null) && PanelConquering.isEnteredBattle)
			{
				SingletonBase<PanelManager>.Instance.OpenPanel("panel_conquering");
			}
		}
	}
}
