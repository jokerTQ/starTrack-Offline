using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration;
using TitanStack;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelShowNpcInfo : PanelBase
	{
		public UISprite ExitSprite;

		public UILabel LocName;

		[SerializeField]
		public List<NPCInfoHolder> npcInfoHolder = new List<NPCInfoHolder>();

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollViews;

		[SerializeField]
		private UICustomScrollViewItem[] _infoItemList;

		private EventDispatcher<PanelWorldEvent> _event;

		private Dictionary<int, Dictionary<int, R_DesignDistrictEventRow>> _districtEventLookup;

		private List<NPCInfoHolder> _dataList;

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

		protected override void OnPanelAwake()
		{
			for (int i = 0; i < _infoItemList.Length; i++)
			{
				UIEventListener.Get(_infoItemList[i].gameObject).onClick = BtnOnclick;
			}
			_grid.onDragChangeItem = OnGridDragChange;
			_infoItemList = _grid.GetComponentsInChildren<UICustomScrollViewItem>();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			UIEventListener.Get(ExitSprite.gameObject).onClick = Exit;
			_districtEventLookup = RTDesignUtil.DistrictEventForm.DistrictNpcEventLookup;
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			_districtEventLookup = null;
			_dataList = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		public void SetInfoList(List<NPCInfoHolder> dataList)
		{
			_dataList = dataList;
			for (int i = 0; i < _infoItemList.Length; i++)
			{
				_infoItemList[i].gameObject.SetActive(value: false);
			}
			for (int j = 0; j < _infoItemList.Length; j++)
			{
				InfoDataBind(j, _infoItemList[j]);
			}
			_scrollViews.RealItemNum = _dataList.Count;
			_scrollViews.ResetPosition();
			_grid.Reposition();
			_scrollViews.ResetPosition();
			_grid.Reposition();
		}

		private bool InfoDataBind(int itemIdx, UICustomScrollViewItem infoItem)
		{
			bool flag = itemIdx >= 0 && itemIdx < _dataList.Count;
			infoItem.gameObject.SetActive(flag);
			if (flag)
			{
				NpcEventInfo component = infoItem.GetComponent<NpcEventInfo>();
				component.SetInfo(npcInfoHolder[itemIdx].npcID, npcInfoHolder[itemIdx].eventID, npcInfoHolder[itemIdx].npcName, npcInfoHolder[itemIdx].npcIcon);
			}
			return flag;
		}

		private bool OnGridDragChange(int itemIdx, UICustomScrollViewItem scrollViewItem)
		{
			if (itemIdx < 0 || itemIdx >= _dataList.Count)
			{
				return false;
			}
			InfoDataBind(itemIdx, scrollViewItem);
			return true;
		}

		private void Exit(GameObject go)
		{
			BR.GCorePanelMgr.ClosePanel("panel_show_npc_info");
		}

		private void BtnOnclick(GameObject go)
		{
			BR.GCorePanelMgr.ClosePanel("panel_show_npc_info");
			ServerRpc.PlayerExplorationServerCmd(32u, go.GetComponent<NpcEventInfo>().evenList, null);
		}

		public void SetNpcInfo()
		{
			for (int i = 0; i < npcInfoHolder.Count; i++)
			{
				if (_districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].StepEnabled == _districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].StepClosed)
				{
					npcInfoHolder[i].npcName = _districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].NpcNameString;
				}
				else
				{
					R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(_districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].QuestID);
					npcInfoHolder[i].npcName = row.Name;
				}
				npcInfoHolder[i].npcIcon = _districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].NpcIcon;
				LocName.text = _districtEventLookup[npcInfoHolder[i].npcID][(int)npcInfoHolder[i].eventID[0]].NpcNameString;
			}
			SetInfoList(npcInfoHolder);
		}
	}
}
