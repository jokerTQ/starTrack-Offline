using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration.Ui;
using Game.Player.Exploration;
using Game.Player.Quest;
using Game.Scene;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDistrictMap : PanelBase
	{
		public UILabel DistrictName;

		public UILabel DistrictEnName;

		public UILabel NameShadow;

		public UILabel EnNameShadow;

		public bool IsBackToDistrictMap;

		public UIPlayTween QuickBar;

		public UIButton BtnQuest;

		public UIDistrictBtn BtnWeapon;

		public UIDistrictBtn BtnOrbment;

		public UIDistrictBtn BtnGrocery;

		public UIDistrictBtn BtnPawnshop;

		public List<UISprite> SelectorSprite;

		public GameObject QuestNum;

		public GameObject QuestHighLight;

		public UILabel MainQuestName;

		public UILabel MainQuestHint;

		public SubSceneDistrict District;

		public GameObject Loading;

		private UIPanel _titlePanel;

		private EventDispatcher<PanelDistrictMapEvent> _event;

		private TweenRotation _rotation;

		private int[] _districtID;

		private int _index;

		private int _nowCityID;

		private int _oldCityID;

		private Dictionary<int, int> _districtIDsTemp;

		public EventDispatcher<PanelDistrictMapEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelDistrictMapEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_titlePanel = BR.GCorePanelMgr.GetPanel<PanelTitleList>("panel_main_titlelist").GetComponent<UIPanel>();
			BR.GPanelMgr.PushReturnEvent(Back);
			UIEventListener.Get(BtnQuest.gameObject).onClick = Quest;
			Event.AddNotExistListener(5, ToDistrict);
			_nowCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			R_DesignExplorationCityRow r_DesignExplorationCityRow = RTDesignUtil.ExplorationCityForm.CityLookup[_nowCityID];
			if (r_DesignExplorationCityRow.DistrictPrefabList.Count > 0)
			{
				_districtID = new int[r_DesignExplorationCityRow.DistrictPrefabList.Count];
				r_DesignExplorationCityRow.DistrictPrefabList.Keys.CopyTo(_districtID, 0);
				Array.Sort(_districtID);
				InitDistrictMap();
			}
			QuickBar.tweenGroup = 1;
			QuickBar.Play(forward: true);
			ShowMainQuestHint();
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>("panel_delegation");
			if (panel != null)
			{
				panel.BulletinQuestCtrl.SetLocation(ExplorationType.District);
				BR.GCorePanelMgr.LaunchPanel("panel_delegation", PanelAnchor.Center, PanelControlOption.ActivePanel, 19);
			}
		}

		protected override void OnPanelDisable()
		{
			QuickBar.tweenGroup = 99;
			QuickBar.Play(forward: true);
			if (BR.GCorePanelMgr.HasPanel("panel_main_background"))
			{
				PanelBackground panel = BR.GCorePanelMgr.GetPanel<PanelBackground>();
				panel.Mask.SetGoActive(bActive: false);
			}
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(20, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(17, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(32, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(34, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(18, OnQuestStatusChange);
			Event.RemoveExistListener(5, ToDistrict);
			BR.GCorePanelMgr.ClosePanel("panel_delegation");
		}

		protected override void OnPanelDestroy()
		{
			_titlePanel = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_rotation = null;
			_districtID = null;
			_districtIDsTemp = null;
		}

		protected override void OnSetActive(bool active)
		{
			if (!active)
			{
				Event.Dispatch(2, new PanelDistrictMapEvent());
			}
		}

		private void Quest(GameObject go)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void ToDistrict(PanelDistrictMapEvent evt)
		{
			int districtID = evt.DistrictID;
			int nPC = evt.NPC;
			for (int i = 0; i < _districtID.Length; i++)
			{
				if (_districtID[i] == districtID)
				{
					_index = i;
				}
			}
			Event.Dispatch(2, new PanelDistrictMapEvent());
			Event.Dispatch(1, new PanelDistrictMapEvent(districtID));
			Event.Dispatch(4, new PanelDistrictMapEvent());
			Event.Dispatch(6, new PanelDistrictMapEvent(nPC));
		}

		private void Back()
		{
			BR.GCorePanelMgr.ClosePanel("panel_district_map");
			BR.GCorePanelMgr.ClosePanel("panel_delegation");
			BR.GCorePanelMgr.LaunchPanel("panel_main_menubtn", PanelAnchor.Center, PanelControlOption.ActivePanel, 14);
			BR.GCorePanelMgr.LaunchPanel("panel_main_chardemo", PanelAnchor.Center, PanelControlOption.ActivePanel, 3);
			Event.Dispatch(2, new PanelDistrictMapEvent());
			IsBackToDistrictMap = false;
		}

		private void OnQuestStatusChange(QuestEvent evt)
		{
			Event.Dispatch(1, new PanelDistrictMapEvent(_districtID[_index]));
			Event.Dispatch(4, new PanelDistrictMapEvent());
			UpdateQuesthighLight();
		}

		private void ShowMainQuestHint()
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			if (panel != null && panel.BulletinQuestCtrl != null)
			{
				R_DesignQuestRow topOperableMainQuestRow = panel.GetTopOperableMainQuestRow();
				if (!topOperableMainQuestRow.IsAvailable())
				{
					MainQuestHint.text = "No main quest startable!!";
				}
				else if (QuestUtil.GetStatus(topOperableMainQuestRow.Id) == QuestStatus.Unstartable)
				{
					MainQuestName.text = topOperableMainQuestRow.Name;
					MainQuestHint.text = "need level = " + topOperableMainQuestRow.RecommendedLv;
				}
				else
				{
					MainQuestName.text = topOperableMainQuestRow.Name;
				}
			}
		}

		private void UpdateQuesthighLight()
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			if (panel.HasCompletable() || panel.BulletinQuestCtrl.HasAnyUnreadQuest())
			{
				QuestHighLight.SetGoActive(bActive: true);
			}
			else
			{
				QuestHighLight.SetGoActive(bActive: false);
			}
		}

		private void InitDistrictMap()
		{
			if (_nowCityID != _oldCityID)
			{
				_oldCityID = _nowCityID;
				_index = 0;
			}
			if (BR.GCorePanelMgr.HasPanel("panel_main_background"))
			{
				PanelBackground panel = BR.GCorePanelMgr.GetPanel<PanelBackground>();
				panel.Mask.SetGoActive(bActive: true);
			}
			if (BR.GCorePanelMgr.HasPanel("panel_main_character"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_main_character");
			}
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(20, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(17, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(32, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(34, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(18, OnQuestStatusChange);
			Event.Dispatch(3, new PanelDistrictMapEvent());
			Event.Dispatch(1, new PanelDistrictMapEvent(_districtID[_index]));
			Event.Dispatch(4, new PanelDistrictMapEvent(_districtID[_index]));
		}
	}
}
