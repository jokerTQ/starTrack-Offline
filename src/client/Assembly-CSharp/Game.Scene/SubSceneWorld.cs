using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Core.Util;
using Game.Design;
using Game.Exploration;
using Game.Exploration.WorldMapV2;
using Game.Gui.Panel;
using Game.Player.Exploration;
using Game.Player.Quest;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Exploration;
using Game.Res.Scene;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SubSceneWorld : SubSceneBase
	{
		private const string c_agent_obj_name = "SubSceneWorldResAgentObj";

		private static ResAgent _FResAgent;

		public WorldMapInfo currentWorldMap;

		private R_DesignExplorationCityRow _cityRow;

		private PanelWorldLandmark _panelWorldLandMark;

		private PanelAreaName _areaName;

		private string _bgmName;

		private IResSpec _bgmSpec;

		private AudioRes _bgmPlayer;

		public override string SceneName => "world";

		public static void ClearStaticRef()
		{
			_FResAgent = null;
		}

		private void CbEnterCity(PanelWorldInfoEvent evt)
		{
			SceneExploration sceneExploration = base.Parent as SceneExploration;
			sceneExploration.ChangeToLocation();
		}

		public void InitWorldMapCity()
		{
			Dictionary<int, bool> cityList = SingletonBase<PlayerExploration>.Instance.CityList;
			CityInfo[] cityInfos = currentWorldMap.CityInfos;
			PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>("panel_world_info");
			panel.ResetWorldBtn();
			_panelWorldLandMark.ResetLandMark();
			currentWorldMap.ClearWorldEventOfAllCity();
			int num = 0;
			foreach (CityInfo cityInfo in cityInfos)
			{
				num = cityInfo.ID;
				cityInfo.gameObject.SetGoActive(bActive: false);
				if (cityList.ContainsKey(num) && cityList[num])
				{
					cityInfo.gameObject.SetGoActive(bActive: true);
				}
				if (!RTDesignUtil.WorldEventForm.WorldStoryEventLookup.ContainsKey(num))
				{
					continue;
				}
				foreach (R_DesignWorldEventRow value in RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num].Values)
				{
					int id = value.Id;
					switch (QuestUtil.GetStatus(value.QuestID))
					{
					case QuestStatus.Startable:
						if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled == 0 && RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepClosed != 0)
						{
							currentWorldMap.OpenCity(num, id);
							_panelWorldLandMark.InitLandMark(cityInfo);
						}
						break;
					case QuestStatus.Pending:
					{
						Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(value.QuestID);
						int num2 = 0;
						if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled != 0)
						{
							num2 = ((!quest.HasPendingStep()) ? quest.CompletedStep : quest.PendingStep);
							if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled <= num2 && num2 < RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepClosed)
							{
								currentWorldMap.OpenCity(num, id);
								_panelWorldLandMark.InitLandMark(cityInfo);
							}
							else if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled <= num2 && RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepClosed == 0)
							{
								currentWorldMap.OpenCity(num, id);
								_panelWorldLandMark.InitLandMark(cityInfo);
							}
						}
						break;
					}
					case QuestStatus.Completed:
						if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled == 0 && RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepClosed == 0)
						{
							currentWorldMap.OpenCity(num, id);
							_panelWorldLandMark.InitLandMark(cityInfo);
						}
						if (RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepEnabled != 0 && RTDesignUtil.WorldEventForm.WorldStoryEventLookup[num][id].StepClosed == 0)
						{
							currentWorldMap.CloseCity(num, id);
						}
						break;
					}
				}
			}
			BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, delegate
			{
				PanelDelegation panel2 = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
				panel2.CloseBtns();
				panel2.BulletinQuestCtrl.SetLocation(ExplorationType.WorldMap);
			}, PanelControlOption.ActivePanel, 19);
		}

		private void SyncWorldMapData(ExplorationEvent evt)
		{
			InitWorldMapCity();
		}

		private void OnQuestStepStatusChange(QuestEvent evt)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, delegate
			{
				PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
				QuestEventArgs questEventArgs = evt.EventArgs as QuestEventArgs;
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questEventArgs.Id);
				if (quest.AllStepsCompleted && (quest.Type == QuestType.Main || quest.Type == QuestType.Side || quest.Type == QuestType.Daily))
				{
					panel.OpenPaper(questEventArgs.Id);
				}
				closeCity(quest.Id);
				openCity(quest.Id);
			}, PanelControlOption.ActivePanel, 19);
		}

		protected override void OnSceneCreate()
		{
			if (BR.EfficacyPolicy == E_LvHighLow.High)
			{
				AddToScenePanel("panel_main_titlelist", PanelAnchor.Top, activeWhenStart: true, 16);
				AddToScenePanel("panel_world_info", PanelAnchor.Center, activeWhenStart: true, 15);
				AddToScenePanel("panel_world_landmark", PanelAnchor.Center, activeWhenStart: true, 4);
				AddToScenePanel("panel_delegation", PanelAnchor.Center, activeWhenStart: true, 19);
				AddToScenePanel("panel_main_areaname", PanelAnchor.Top_Left, activeWhenStart: true);
				AddToScenePanel("panel_quickbattle", PanelAnchor.Center, activeWhenStart: false, -1, reservePrototype: true);
			}
			else
			{
				AddPanelToScene("panel_world_info", bactiveWhenStart: true);
				AddPanelToScene("panel_world_landmark", bactiveWhenStart: true);
				AddPanelToScene("panel_delegation", bactiveWhenStart: true);
				AddPanelToScene("panel_main_areaname", bactiveWhenStart: true);
				AddPanelToScene("panel_main_titlelist", bactiveWhenStart: true);
				AddPanelToScene("panel_quickbattle", bactiveWhenStart: false, reservePrototype: true);
			}
			AddPanelToScene("panel_bracer_journal");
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
			LoadWorldMapModel();
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneDisabled()
		{
			PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>("panel_world_info");
			if (panel != null)
			{
				panel.Event.RemoveExistListener(1, CbEnterCity);
			}
			SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(1, SyncWorldMapData);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(32, OnQuestStepStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(33, OnQuestStepStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(18, OnQuestStepStatusChange);
			EnableFog(enableState: false);
			if (BR.GSceneMgr == null || !BR.GSceneMgr.IsNextSubSceneName("battle"))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, delegate
				{
					PanelDelegation panel2 = BR.GCorePanelMgr.GetPanel<PanelDelegation>("panel_delegation");
					panel2.OpenBtns();
				}, PanelControlOption.ActivePanel, 19);
			}
			Uinit();
		}

		protected override void OnSceneDestroy()
		{
		}

		protected override void OnSceneSwitched()
		{
			EnableFog(enableState: true);
			PanelQuickBattle.CheckAndOpenBattleBackPanel();
			base.Dispatcher.Dispatch(4, new SceneEvent());
		}

		private void LoadWorldMapModel()
		{
			if (_FResAgent == null)
			{
				_FResAgent = GameObjectUtil.CreateAndAddComponent<ResAgent>("SubSceneWorldResAgentObj");
			}
			int nowShipModelType = RTDesignUtil.AirshipUpgradeForm.GetNowShipModelType();
			string worldMapAirshipName = ExplorationContent.GetWorldMapAirshipName(nowShipModelType);
			if (!_FResAgent.HasObject(Game.Res.ResType.Exploration, worldMapAirshipName))
			{
				ResAgentCmd<GameObject> resAgentCmd = new ResAgentCmd<GameObject>();
				resAgentCmd.Spec = new ExplorationResSpec("worldmap", worldMapAirshipName);
				_FResAgent.AddCommand(Game.Res.ResType.Exploration, worldMapAirshipName, resAgentCmd);
			}
			if (!_FResAgent.HasObject(Game.Res.ResType.Exploration, "shipFollowCamera"))
			{
				ResAgentCmd<GameObject> resAgentCmd2 = new ResAgentCmd<GameObject>();
				resAgentCmd2.Spec = new ExplorationResSpec("worldmap", "shipFollowCamera");
				_FResAgent.AddCommand(Game.Res.ResType.Exploration, "shipFollowCamera", resAgentCmd2);
			}
			foreach (string value in RTDesignUtil.ExplorationCityForm.MapPrefabList.Values)
			{
				if (!_FResAgent.HasObject(Game.Res.ResType.Exploration, value))
				{
					ResAgentCmd<GameObject> resAgentCmd3 = new ResAgentCmd<GameObject>();
					resAgentCmd3.Spec = new ExplorationResSpec("worldmap", value);
					_FResAgent.AddCommand(Game.Res.ResType.Exploration, value, resAgentCmd3);
				}
			}
			if (!_FResAgent.HasObject(Game.Res.ResType.Exploration, "airship_target"))
			{
				ResAgentCmd<GameObject> resAgentCmd4 = new ResAgentCmd<GameObject>();
				resAgentCmd4.Spec = new ExplorationResSpec("worldmap", "airship_target");
				_FResAgent.AddCommand(Game.Res.ResType.Exploration, "airship_target", resAgentCmd4);
			}
			if (!_FResAgent.HasObject(Game.Res.ResType.Scene, "scene_m01"))
			{
				_FResAgent.AddCommand(Game.Res.ResType.Scene, "scene_m01", new SceneResCmd(string.Format("{0}/{0}", "scene_m01")));
			}
			if (!_FResAgent.HasObject(Game.Res.ResType.Scene, "scene_m02"))
			{
				_FResAgent.AddCommand(Game.Res.ResType.Scene, "scene_m02", new SceneResCmd(string.Format("{0}/{0}", "scene_m02")));
			}
			if (!_FResAgent.HasObject(Game.Res.ResType.Scene, "scene_m03"))
			{
				_FResAgent.AddCommand(Game.Res.ResType.Scene, "scene_m03", new SceneResCmd(string.Format("{0}/{0}", "scene_m03")));
			}
			if (BR.GCorePanelMgr.GetPanel<PanelWorldInfo>() == null)
			{
				_FResAgent.AddCommand(Game.Res.ResType.Panel, "panel_world_info", new PanelResCmd("panel_world_info"));
			}
			if (BR.GCorePanelMgr.GetPanel<PanelWorldLandmark>() == null)
			{
				_FResAgent.AddCommand(Game.Res.ResType.Panel, "panel_world_landmark", new PanelResCmd("panel_world_landmark"));
			}
			_cityRow = RTDesignUtil.ExplorationCityForm.CityLookup[SingletonBase<PlayerExploration>.Instance.LastCityID];
			_bgmName = _cityRow.CityBgmString;
			AudioResCmd audioResCmd = new AudioResCmd(_bgmName, Game.Res.Audio.AudioType.Bgm);
			_bgmSpec = audioResCmd.Spec;
			_FResAgent.AddCommand(audioResCmd);
			_FResAgent.CallBack = Init;
			_FResAgent.ExecuteAllCmd(0f);
		}

		private void Uinit()
		{
			if (_FResAgent != null)
			{
				_FResAgent.ReleaseAllRes();
			}
		}

		private void Init()
		{
			InitPanels();
			InitWorldMap();
			InitWorldMapCity();
			_bgmPlayer = _FResAgent.GetObject<AudioRes>(_bgmSpec);
			if (_bgmPlayer != null)
			{
				_bgmPlayer.gameObject.SetGoActive(bActive: true);
				_bgmPlayer.PlayCtrl.Loop = true;
				_bgmPlayer.PlayCtrl.Play();
			}
			PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>("panel_world_info");
			if (panel != null)
			{
				panel.Event.AddNotExistListener(1, CbEnterCity);
			}
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(1, SyncWorldMapData);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(32, OnQuestStepStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(33, OnQuestStepStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(18, OnQuestStepStatusChange);
			Resources.UnloadUnusedAssets();
			LaunchScene();
		}

		private void EnableFog(bool enableState)
		{
			SceneRenderConf component = GetComponent<SceneRenderConf>();
			if (component != null)
			{
				component.Fog = enableState;
				component.SendUpdate();
			}
		}

		private void InitPanels()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_world_info", PanelAnchor.Center, PanelControlOption.ActivePanel, 15);
			BR.GCorePanelMgr.LaunchPanel("panel_world_landmark", PanelAnchor.Center, PanelControlOption.ActivePanel, 4);
			BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, PanelControlOption.ActivePanel, 19);
			BR.GCorePanelMgr.LaunchPanel("panel_main_areaname", PanelAnchor.Top_Left, PanelControlOption.ActivePanel);
			BR.GCorePanelMgr.LaunchPanel("panel_main_titlelist", PanelAnchor.Top, PanelControlOption.ActivePanel, 16);
		}

		private void InitWorldMap()
		{
			Transform parent = base.transform;
			int lastMapID = SingletonBase<PlayerExploration>.Instance.LastMapID;
			GameObject @object = _FResAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, RTDesignUtil.ExplorationCityForm.MapPrefabList[lastMapID]);
			@object.SetGoActive(bActive: true);
			@object.transform.SetParent(parent, worldPositionStays: false);
			WorldMapInfo worldMapInfo = (currentWorldMap = @object.GetComponent<WorldMapInfo>());
			currentWorldMap.SubSceneWorld = this;
			currentWorldMap.LoadAllCityModel();
			GameObject object2 = _FResAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, "airship_target");
			object2.SetGoActive(bActive: true);
			AirshipFlyTarget component = object2.GetComponent<AirshipFlyTarget>();
			component.MyTransf.SetParent(parent, worldPositionStays: false);
			component.ClearOnAirshipArrivedCB();
			component.AddOnAirshipArrivedCB(currentWorldMap.CbOnAirshipArrived);
			int nowShipModelType = RTDesignUtil.AirshipUpgradeForm.GetNowShipModelType();
			GameObject object3 = _FResAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, ExplorationContent.GetWorldMapAirshipName(nowShipModelType));
			object3.SetGoActive(bActive: true);
			Transform transform = object3.transform;
			AirshipCtr component2 = object3.GetComponent<AirshipCtr>();
			component2.Reset();
			transform.SetParent(parent, worldPositionStays: false);
			currentWorldMap.SetShipLocatCity(transform);
			component2.flyTarget = component;
			component.MyTransf.position = transform.position;
			GameObject object4 = _FResAgent.GetObject<GameObject>(Game.Res.ResType.Exploration, "shipFollowCamera");
			object4.SetGoActive(bActive: true);
			object4.transform.SetParent(parent, worldPositionStays: false);
			ShipFollowCamera component3 = object4.GetComponent<ShipFollowCamera>();
			component3.Reset();
			component3.AirShipTransf = component2.transform;
			component3.MainTransf = component2.transform;
			component3.TarTr = object2.transform;
			component2.AddOnAirshipReadyToFlyCB(component3.SetStartingPerform);
			GameObject object5 = _FResAgent.GetObject<GameObject>(Game.Res.ResType.Scene, currentWorldMap.MapModelName);
			object5.SetGoActive(bActive: true);
			object5.transform.Find("scene_map").gameObject.layer = 0;
			object5.transform.SetParent(worldMapInfo.transform, worldPositionStays: false);
			currentWorldMap.AirshipControl = component2;
			currentWorldMap.FlyTarget = component;
			currentWorldMap.FollowCam = component3;
			_panelWorldLandMark = BR.GCorePanelMgr.GetPanel<PanelWorldLandmark>("panel_world_landmark");
			_panelWorldLandMark.SetWroldMapCamera(object4.GetComponent<Camera>());
			_panelWorldLandMark.MapInfo = currentWorldMap;
			PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>();
			panel.MapInfo = currentWorldMap;
			panel.PlayShowPanelTweens();
			if (_areaName == null)
			{
				_areaName = BR.GCorePanelMgr.GetPanel<PanelAreaName>("panel_main_areaname");
			}
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			switch (lastMapID)
			{
			case 101:
				_areaName.AreaName.text = textForm.GetText(2001);
				break;
			case 100:
				_areaName.AreaName.text = textForm.GetText(2003);
				break;
			case 99:
				_areaName.AreaName.text = textForm.GetText(2005);
				break;
			}
		}

		private void openCity(int questId)
		{
			if (!SingletonBase<PlayerQuest>.Instance.HasQuest(questId))
			{
				return;
			}
			Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questId);
			int num = 0;
			num = ((!quest.HasPendingStep()) ? quest.CompletedStep : quest.PendingStep);
			if (!RTDesignUtil.QuestGuideForm.QuestLookUp[questId].ContainsKey(num))
			{
				return;
			}
			int eventID = RTDesignUtil.QuestGuideForm.QuestLookUp[questId][num].EventID;
			if (RTDesignUtil.WorldEventForm.HasRow(eventID))
			{
				int storyPoint = RTDesignUtil.WorldEventForm.GetRow(eventID).StoryPoint;
				currentWorldMap.OpenCity(storyPoint, eventID);
				CityInfo value = null;
				if (currentWorldMap.CityInfoIDDic.TryGetValue(storyPoint, out value))
				{
					_panelWorldLandMark.InitLandMark(value);
				}
			}
		}

		private void closeCity(int questId)
		{
			if (!SingletonBase<PlayerQuest>.Instance.HasQuest(questId))
			{
				return;
			}
			Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questId);
			int num = quest.CompletedStep - 1;
			if (num <= 0)
			{
				return;
			}
			int eventID = RTDesignUtil.QuestGuideForm.QuestLookUp[questId][num].EventID;
			if (RTDesignUtil.WorldEventForm.HasRow(eventID))
			{
				int storyPoint = RTDesignUtil.WorldEventForm.GetRow(eventID).StoryPoint;
				currentWorldMap.CloseCity(storyPoint, eventID);
				CityInfo value = null;
				if (currentWorldMap.CityInfoIDDic.TryGetValue(storyPoint, out value))
				{
					_panelWorldLandMark.CloseLandMarkIcon(value);
				}
			}
		}
	}
}
