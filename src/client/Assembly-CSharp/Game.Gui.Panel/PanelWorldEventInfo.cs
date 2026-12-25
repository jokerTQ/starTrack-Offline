using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration;
using Game.Exploration.WorldMapV2;
using Game.Player.Exploration;
using Game.Player.Quest;
using Game.Player.Trigger;
using Game.Res.Atlas;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelWorldEventInfo : PanelBase
	{
		public NpcEventInfo NpcInfo;

		public UICustomGrid Grid;

		public UISprite ExitSprite;

		public CityInfo CityData;

		private List<int> _evenList;

		private int _npcId;

		private EventDispatcher<PanelWorldEvent> _event;

		private List<GameObject> _npcBtnList;

		private Dictionary<int, Dictionary<int, R_DesignWorldEventRow>> _worldEventLookup;

		public EventDispatcher<PanelWorldEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelWorldEvent>();
				}
				return _event;
			}
		}

		public List<int> EventList
		{
			get
			{
				return _evenList;
			}
			set
			{
				_evenList = value;
			}
		}

		public int NpcID
		{
			get
			{
				return _npcId;
			}
			set
			{
				_npcId = value;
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
			UIEventListener.Get(ExitSprite.gameObject).onClick = Exit;
			if (_npcBtnList == null)
			{
				_npcBtnList = new List<GameObject>();
			}
			_worldEventLookup = RTDesignUtil.WorldEventForm.WorldStoryEventLookup;
			if (EventList != null)
			{
				ResetNpcBtnList();
				Init();
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			_evenList.Clear();
			_evenList = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_npcBtnList.Clear();
			_npcBtnList = null;
			_worldEventLookup = null;
		}

		private void Exit(GameObject go)
		{
			BR.GCorePanelMgr.ClosePanel("panel_world_event_info");
		}

		private void BtnOnclick(GameObject go)
		{
			int index = _npcBtnList.IndexOf(go);
			int iRowId = EventList[index];
			R_DesignWorldEventRow row = RTDesignUtil.WorldEventForm.GetRow(iRowId);
			List<uint> list = new List<uint>(1);
			list.Add((uint)EventList[index]);
			BR.GCorePanelMgr.ClosePanel("panel_world_event_info");
			switch (_worldEventLookup[NpcID][EventList[index]].ActionTime)
			{
			case 0:
				SwitchToPanelQuickBattle(row.QuestID);
				break;
			case 1:
				ServerRpc.PlayerExplorationServerCmd(128u, list, null);
				break;
			case 2:
				SingletonBase<PlayerExploration>.Instance.LastCityID = _npcId;
				SingletonBase<PlayerExploration>.Instance.Event.Dispatch(64, new ExplorationEvent());
				ServerRpc.PlayerExplorationServerCmd(128u, list, null);
				break;
			}
		}

		private void SwitchToPanelQuickBattle(int questID)
		{
			bool flag = true;
			int key = 0;
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(questID))
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				flag = quest.AllStepsCompleted;
				key = ((!quest.HasPendingStep()) ? quest.CompletedStep : quest.PendingStep);
			}
			if (QuestUtil.GetStatus(questID) != QuestStatus.Pending || flag)
			{
				return;
			}
			if (!RTDesignUtil.QuestGuideForm.QuestLookUp.ContainsKey(questID))
			{
				Log.Error("guide form no this quest id {0}", questID);
				return;
			}
			int eventID = RTDesignUtil.QuestGuideForm.QuestLookUp[questID][key].EventID;
			int action = RTDesignUtil.QuestGuideForm.QuestLookUp[questID][key].Action;
			if (action != 0)
			{
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(action);
			}
			BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, delegate(PanelRes resObj, ExceptionBase resException, object[] args)
			{
				PanelQuickBattle panelQuickBattle = resObj as PanelQuickBattle;
				panelQuickBattle.SwitchToStageItem(eventID);
			}, PanelControlOption.ActivePanel);
		}

		private void ResetNpcBtnList()
		{
			for (int i = 0; i < _npcBtnList.Count; i++)
			{
				_npcBtnList[i].SetGoActive(bActive: false);
			}
		}

		private void Init()
		{
			bool flag = true;
			for (int i = 0; i < EventList.Count; i++)
			{
				if (flag)
				{
					NpcInfo.NpcNme.text = _worldEventLookup[NpcID][EventList[i]].StoryNameString;
					NpcInfo.gameObject.SetGoActive(bActive: true);
					AtlasUtil.LoadAtlas(_worldEventLookup[NpcID][EventList[i]].StoryIcon, NpcInfo.Icon);
					UIEventListener.Get(NpcInfo.gameObject).onClick = BtnOnclick;
					flag = false;
					if (_npcBtnList.Count == i)
					{
						_npcBtnList.Add(NpcInfo.gameObject);
					}
				}
				else if (_npcBtnList.Count == i)
				{
					GameObject gameObject = Object.Instantiate(NpcInfo.gameObject) as GameObject;
					NpcEventInfo component = gameObject.GetComponent<NpcEventInfo>();
					component.transform.SetParent(Grid.transform, worldPositionStays: false);
					component.NpcNme.text = _worldEventLookup[NpcID][EventList[i]].StoryNameString;
					UIEventListener.Get(component.gameObject).onClick = BtnOnclick;
					AtlasUtil.LoadAtlas(_worldEventLookup[NpcID][EventList[i]].StoryIcon, component.Icon);
					component.gameObject.SetGoActive(bActive: true);
					_npcBtnList.Add(component.gameObject);
				}
				else
				{
					NpcEventInfo component2 = _npcBtnList[i].GetComponent<NpcEventInfo>();
					component2.NpcNme.text = _worldEventLookup[NpcID][EventList[i]].StoryNameString;
					AtlasUtil.LoadAtlas(_worldEventLookup[NpcID][EventList[i]].StoryIcon, component2.Icon);
					component2.gameObject.SetGoActive(bActive: true);
				}
			}
			Grid.repositionNow = true;
		}
	}
}
