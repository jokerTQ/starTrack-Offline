using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration;
using Game.Exploration.Ui;
using Game.Exploration.WorldMapV2;
using Game.Player.Exploration;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelWorldInfo : PanelBase
	{
		private static string _returnTarget = "district";

		public UIButton btnEnter;

		public UIButton btnBack;

		public UIButton btnExit;

		public UIButton btnJournal;

		public UISprite touchExit;

		public UISprite zoomSprite;

		public UILabel questList;

		public UIScrollView cityInfoScroll;

		public UILabel cityInfo;

		public UILabel cityType;

		public UILabel cityName;

		public GameObject cityInfoWindow;

		public GameObject btnZoom;

		public GameObject tweenWnOn;

		public GameObject tweenWnOff;

		public GameObject tweenSelectLoc;

		public GameObject tweenUnselectLoc;

		public GameObject profileTab;

		public UIPlayTween zoomTween;

		public int AP_Format_Text_Id;

		public int Level_Format_Text_Id;

		public int Dungeon_Format_Text_Id;

		public int City_Text_Id = 1010;

		public int Dungeon_Text_Id = 1011;

		public int Story_Text_Id = 1039;

		public List<UIWorldBtn> worldList;

		private UIPlayTween[] closeInfoTweens;

		private UIPlayTween[] showInfoTweens;

		private UIPlayTween[] showPanelTweens;

		private UIPlayTween[] hidePanelTweens;

		private bool _isWindowOpened;

		private int _nowCityID;

		private int curCityType;

		private CityInfo _cityData;

		private WorldMapInfo mapInfo;

		private EventDispatcher<PanelWorldInfoEvent> _event = new EventDispatcher<PanelWorldInfoEvent>();

		public WorldMapInfo MapInfo
		{
			set
			{
				mapInfo = value;
			}
		}

		public EventDispatcher<PanelWorldInfoEvent> Event
		{
			get
			{
				return _event;
			}
			set
			{
				_event = value;
			}
		}

		public int NowCityID
		{
			get
			{
				return _nowCityID;
			}
			set
			{
				_nowCityID = value;
			}
		}

		public static void SetReturnSubScene(string strTargetSceneName)
		{
			_returnTarget = strTargetSceneName;
		}

		protected override void OnPanelAwake()
		{
			GlobalFunc.SetGOActive(btnBack, bActive: false);
			GlobalFunc.SetGOActive(btnExit, bActive: false);
		}

		protected override void OnPanelStart()
		{
			UIEventListener.Get(btnEnter.gameObject).onClick = enter;
			UIEventListener.Get(touchExit.gameObject).onClick = touch;
			UIEventListener.Get(btnZoom.gameObject).onClick = zoom;
			UIEventListener.Get(btnJournal.gameObject).onClick = journal;
			for (int i = 0; i < worldList.Count; i++)
			{
				UIWorldBtn uIWorldBtn = worldList[i];
				UIEventListener.Get(uIWorldBtn.gameObject).onClick = switchMap;
			}
			showPanelTweens = tweenWnOn.GetComponents<UIPlayTween>();
			hidePanelTweens = tweenWnOff.GetComponents<UIPlayTween>();
			showInfoTweens = tweenSelectLoc.GetComponents<UIPlayTween>();
			closeInfoTweens = tweenUnselectLoc.GetComponents<UIPlayTween>();
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			ResetWorldBtn();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false);
			_cityData = null;
			SetBackBtnActive(active: false);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ResetWorldBtn()
		{
			SetBackBtnActive(active: true);
			for (int i = 0; i < worldList.Count; i++)
			{
				UIWorldBtn uIWorldBtn = worldList[i];
				uIWorldBtn.gameObject.SetGoActive(bActive: false);
				uIWorldBtn.CloseNowLoactionLabel();
				if (uIWorldBtn.MapId == SingletonBase<PlayerExploration>.Instance.LastMapID)
				{
					uIWorldBtn.OpenNowLoactionLabel();
				}
			}
			foreach (int key in SingletonBase<PlayerExploration>.Instance.MapList.Keys)
			{
				for (int j = 0; j < worldList.Count; j++)
				{
					UIWorldBtn uIWorldBtn2 = worldList[j];
					if (key == uIWorldBtn2.MapId && SingletonBase<PlayerExploration>.Instance.MapList[key])
					{
						uIWorldBtn2.gameObject.SetGoActive(bActive: true);
					}
				}
			}
		}

		public void SetInfoContent(int cityID)
		{
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			int[] array = new int[6] { City_Text_Id, Dungeon_Text_Id, Dungeon_Format_Text_Id, AP_Format_Text_Id, Level_Format_Text_Id, Story_Text_Id };
			string[] array2 = new string[6];
			for (int i = 0; i < array.Length; i++)
			{
				if (textForm.HasRow(array[i]))
				{
					array2[i] = textForm.GetRow(array[i]).Text;
				}
				else
				{
					array2[i] = string.Empty;
				}
			}
			string arg = array2[0];
			string arg2 = array2[1];
			string arg3 = array2[5];
			if (RTDesignUtil.ExplorationCityForm.CityLookup.ContainsKey(cityID))
			{
				R_DesignExplorationCityRow r_DesignExplorationCityRow = RTDesignUtil.ExplorationCityForm.CityLookup[cityID];
				cityName.text = r_DesignExplorationCityRow.CityNameString;
				cityInfo.text = r_DesignExplorationCityRow.CityDescString;
				string empty = string.Empty;
				switch ((CityType)r_DesignExplorationCityRow.CityType)
				{
				case CityType.City:
					empty = $"{arg}";
					cityType.text = empty;
					break;
				case CityType.Hybrid:
					empty = $"{arg}/{arg2}";
					profileTab.gameObject.SetGoActive(bActive: true);
					cityType.text = empty;
					break;
				case CityType.StoryPoint:
					empty = $"{arg3}";
					cityType.text = empty;
					break;
				}
				if (cityInfoScroll.canMoveVertically && cityInfoScroll.verticalScrollBar != null)
				{
					cityInfoScroll.verticalScrollBar.value = 0f;
				}
				if (cityInfoScroll.canMoveHorizontally && cityInfoScroll.horizontalScrollBar != null)
				{
					cityInfoScroll.horizontalScrollBar.value = 0f;
				}
				cityInfoScroll.ResetPosition();
			}
		}

		public void SetQuestList(string text)
		{
			questList.text = text;
		}

		public void OpenInfoWindow(CityInfo cityInfo)
		{
			_cityData = cityInfo;
			_nowCityID = cityInfo.ID;
			btnEnter.gameObject.SetGoActive(cityInfo.LocatType != LocationType.StoryPoint);
			RestContent();
			DoShowCityInfo();
			touchExit.gameObject.SetGoActive(bActive: true);
			_isWindowOpened = true;
			curCityType = RTDesignUtil.ExplorationCityForm.CityLookup[_nowCityID].CityType;
			btnEnter.gameObject.SetGoActive(bActive: true);
			if (curCityType == 4 && _cityData.WorldEventIDs.Count == 0)
			{
				btnEnter.gameObject.SetGoActive(bActive: false);
			}
		}

		public void CloseInfoWindow()
		{
			if (_isWindowOpened)
			{
				_isWindowOpened = false;
				touchExit.gameObject.SetGoActive(bActive: false);
				PlayCloseInfoWInTweens();
			}
		}

		public void PlayShowPanelTweens()
		{
			if (showPanelTweens != null)
			{
				for (int i = 0; i < showPanelTweens.Length; i++)
				{
					showPanelTweens[i].Play(forward: true);
				}
			}
		}

		public void PlayHidePanelTweens()
		{
			if (hidePanelTweens != null)
			{
				for (int i = 0; i < hidePanelTweens.Length; i++)
				{
					hidePanelTweens[i].Play(forward: true);
				}
			}
		}

		private void LinkCloseInfoWinTweenOnFinished(EventDelegate.Callback callback)
		{
			if (closeInfoTweens.Length > 0)
			{
				EventDelegate.Add(closeInfoTweens[0].onFinished, callback, oneShot: true);
			}
		}

		private void PlayShowInfoWinTweens()
		{
			if (showInfoTweens != null)
			{
				for (int i = 0; i < showInfoTweens.Length; i++)
				{
					showInfoTweens[i].Play(forward: true);
				}
			}
		}

		private void PlayCloseInfoWInTweens()
		{
			if (closeInfoTweens != null)
			{
				for (int i = 0; i < closeInfoTweens.Length; i++)
				{
					closeInfoTweens[i].Play(forward: true);
				}
			}
		}

		private void switchMap(GameObject go)
		{
			CloseInfoWindow();
			UIWorldBtn component = go.GetComponent<UIWorldBtn>();
			component.OpenNowLoactionLabel();
			if (component.MapId != SingletonBase<PlayerExploration>.Instance.LastMapID && component.MapId != 0)
			{
				SingletonBase<PlayerExploration>.Instance.LastMapID = component.MapId;
				switch ((WorldMapType)component.MapId)
				{
				case WorldMapType.Crossbell:
					SingletonBase<PlayerExploration>.Instance.LastCityID = 101;
					_nowCityID = 101;
					break;
				case WorldMapType.Liberl:
					SingletonBase<PlayerExploration>.Instance.LastCityID = 201;
					_nowCityID = 201;
					break;
				case WorldMapType.Principality:
					SingletonBase<PlayerExploration>.Instance.LastCityID = 401;
					_nowCityID = 401;
					break;
				}
				SingletonBase<PlayerExploration>.Instance.UpdateLocation(SingletonBase<PlayerExploration>.Instance.LastCityID, component.MapId);
				SingletonBase<PlayerExploration>.Instance.Event.Dispatch(80, new ExplorationEvent());
			}
		}

		private void touch(GameObject go)
		{
			CloseInfoWindow();
			LinkCloseInfoWinTweenOnFinished(CbOnPlayCloseInfoWInTweensFinished);
		}

		private void CbOnPlayCloseInfoWInTweensFinished()
		{
			Timing.RunCoroutine(DelayTellMapOnCloseCityInfo());
		}

		private IEnumerator<float> DelayTellMapOnCloseCityInfo()
		{
			yield return Timing.WaitForSeconds(0.1f);
			mapInfo.OnCloseCityInfo();
		}

		private void enter(GameObject go)
		{
			CloseInfoWindow();
			LinkCloseInfoWinTweenOnFinished(CbTellMapSetAirshipTargetCity);
		}

		private void CbTellMapSetAirshipTargetCity()
		{
			mapInfo.SetAirshipTargetCity(_cityData.ID);
		}

		private void SetBackBtnActive(bool active)
		{
			if (active)
			{
				if (string.Equals(_returnTarget, "airship"))
				{
					BR.GPanelMgr.PushReturnEvent(DoReturnToAirShip, this);
					PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
					if (!panel || !panel.IsActive)
					{
						BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, PanelControlOption.ActivePanel);
					}
				}
				else
				{
					BR.GPanelMgr.PushReturnEvent(DoReturnToDistrict, this);
				}
			}
			else if (string.Equals(_returnTarget, "airship"))
			{
				BR.GPanelMgr.RemoveReturnEvent(DoReturnToAirShip);
			}
			else
			{
				BR.GPanelMgr.RemoveReturnEvent(DoReturnToDistrict);
			}
		}

		public void DoReturnToDistrict()
		{
			if (_isWindowOpened)
			{
				CloseInfoWindow();
				return;
			}
			BR.GCorePanelMgr.ClosePanel("panel_world_info");
			SingletonBase<PlayerExploration>.Instance.Event.Dispatch(64, new ExplorationEvent());
		}

		private void DoReturnToAirShip()
		{
			if (_isWindowOpened)
			{
				CloseInfoWindow();
			}
			BR.GCorePanelMgr.ClosePanel("panel_world_info");
			PanelMenuBtn panel = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			panel.Event.Dispatch(2, new PanelMenuBtnEvent());
			PanelDelegation panel2 = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			if ((bool)panel2 && panel2.IsActive)
			{
				BR.GCorePanelMgr.ClosePanel("panel_delegation");
			}
		}

		private void zoom(GameObject go)
		{
		}

		private void journal(GameObject go)
		{
			CloseInfoWindow();
			BR.GCorePanelMgr.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, PanelControlOption.ActivePanel, 20);
		}

		private void DoShowCityInfo()
		{
			SetInfoContent(_nowCityID);
			PlayShowInfoWinTweens();
		}

		private void RestContent()
		{
			UIToggle component = profileTab.GetComponent<UIToggle>();
			component.Set(state: true);
		}
	}
}
