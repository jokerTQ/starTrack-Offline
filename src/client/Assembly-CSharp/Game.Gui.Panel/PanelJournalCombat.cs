using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Gui.Component.BracerJournal.Labels;
using Game.Gui.Component.Drop;
using Game.Player.MonsterBook;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalCombat : PanelBase
	{
		private const int PAGE_COMBAT = 0;

		private const int PAGE_MONSTER = 1;

		private const int DROP_TYPE_MAX = 20;

		private const int c_tit_lv_1st = 1;

		private const int c_tit_lv_2nd = 2;

		private const int c_tit_lv_3rd = 3;

		[SerializeField]
		private UICombatRecord _combatRecord;

		[SerializeField]
		private UIMonsterRecord _monsterRecord;

		[SerializeField]
		private UICombatTabItem _tabItem;

		[SerializeField]
		private UICustomScrollView _combatScrollView;

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UIDropInfoList _uiIDropInfoList;

		private UICustomScrollViewItem[] _combatScrollViewItems;

		private int _page;

		private List<TabData> _tabList;

		private Dictionary<int, List<R_DesignBooktabsRow>> booktabsMaintitleBelongKey;

		private List<R_DesignBooktabsRow> booktabsMaintitleKey;

		private int _maxTitleLv = 1;

		private List<int> _showDropTabIDList = new List<int>();

		protected override void OnPanelAwake()
		{
			_tabList = new List<TabData>();
			if (RTDesignUtil.BooktabsForm.BooktabsMaintitleBelongKey.ContainsKey(3))
			{
				booktabsMaintitleBelongKey = RTDesignUtil.BooktabsForm.BooktabsMaintitleBelongKey[3];
			}
			else
			{
				booktabsMaintitleBelongKey = new Dictionary<int, List<R_DesignBooktabsRow>>();
			}
			if (RTDesignUtil.BooktabsForm.BooktabsMaxTitleLevel.ContainsKey(3))
			{
				_maxTitleLv = RTDesignUtil.BooktabsForm.BooktabsMaxTitleLevel[3];
			}
			if (RTDesignUtil.BooktabsForm.BooktabsMaintitleKey.ContainsKey(3))
			{
				booktabsMaintitleKey = RTDesignUtil.BooktabsForm.BooktabsMaintitleKey[3];
			}
			else
			{
				booktabsMaintitleKey = new List<R_DesignBooktabsRow>();
			}
			Init();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			SetToCombat();
			ResetTabItems();
			ResetItemInfoItems();
			SetTabItems();
			_uiIDropInfoList.Close(null);
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void SetToCombat()
		{
			SetPage(0);
		}

		public void SetPage(int page, int key = 0)
		{
			_page = page;
			SetContent(key);
		}

		public void OpenDropDefault()
		{
			OnItemInfoClick(RTDesignUtil.TrainingEventForm.FirstDropType, -1, 2);
			OnItemClick(RTDesignUtil.TrainingEventForm.FirstDropType, RTDesignUtil.TrainingEventForm.FirstDropId, 3);
		}

		public void OpenDropItem(int tabId, int itemId)
		{
			OnItemInfoClick(tabId, itemId, 2);
			OnItemClick(tabId, itemId, 3);
			int num = 0;
			float num2 = 0f;
			for (int i = 0; i < _tabList.Count; i++)
			{
				int itemID = _tabList[i].itemID;
				if (itemID == itemId)
				{
					num = i;
				}
			}
			float num3 = (float)num / (float)_combatScrollView.RealItemNum;
			num2 = ((num3 >= 0.9f) ? 1f : ((!(num3 <= 0.1f)) ? num3 : 0f));
			_combatScrollView.SetDragAmount(0f, num2, updateScrollbars: false);
		}

		private void Init()
		{
			_grid.onDragChangeItem = GridDragChange;
			_combatScrollViewItems = _grid.gameObject.GetComponentsInChildren<UICustomScrollViewItem>(includeInactive: true);
		}

		private void ResetTabItems(int tabID = -1, int titleLv = 1)
		{
			_tabList.Clear();
			for (int i = 0; i < booktabsMaintitleKey.Count; i++)
			{
				if (booktabsMaintitleKey[i].Titlelevel == 1 && SingletonBase<PlayerMonsterBook>.Instance.IsShowChapter(booktabsMaintitleKey[i].Id))
				{
					AddBookTab(booktabsMaintitleKey[i].Id);
				}
				if (tabID != booktabsMaintitleKey[i].Id)
				{
					continue;
				}
				if (booktabsMaintitleKey[i].Titlelevel == 1)
				{
					for (int j = 0; j < booktabsMaintitleBelongKey[tabID].Count; j++)
					{
						if (SingletonBase<PlayerMonsterBook>.Instance.IsShowSection(booktabsMaintitleBelongKey[tabID][j].Id))
						{
							AddBookTab(booktabsMaintitleBelongKey[tabID][j].Id);
						}
					}
				}
				else
				{
					if (booktabsMaintitleKey[i].Titlelevel != 2)
					{
						continue;
					}
					int belong = booktabsMaintitleKey[i].Belong;
					for (int k = 0; k < booktabsMaintitleBelongKey[belong].Count; k++)
					{
						if (SingletonBase<PlayerMonsterBook>.Instance.IsShowSection(booktabsMaintitleBelongKey[belong][k].Id))
						{
							AddBookTab(booktabsMaintitleBelongKey[belong][k].Id);
						}
						if (tabID != booktabsMaintitleBelongKey[belong][k].Id)
						{
							continue;
						}
						for (int l = 0; l < booktabsMaintitleBelongKey[tabID].Count; l++)
						{
							if (SingletonBase<PlayerMonsterBook>.Instance.IsMeeted(booktabsMaintitleBelongKey[tabID][l].Param, 1))
							{
								AddBookTab(booktabsMaintitleBelongKey[tabID][l].Id);
							}
						}
					}
				}
			}
			_combatScrollView.RealItemNum = _tabList.Count;
		}

		private void ResetItemInfoItems(int tabID = -1, int titleLv = -1)
		{
			TabData tabData = new TabData();
			tabData.isItemInfo = true;
			tabData.titleLv = 1;
			_tabList.Add(tabData);
			if (tabID == -1)
			{
				_showDropTabIDList.Clear();
			}
			else if (_showDropTabIDList.Contains(tabID))
			{
				_showDropTabIDList.Remove(tabID);
			}
			else
			{
				_showDropTabIDList.Add(tabID);
			}
			if (titleLv == 1 || titleLv == 2)
			{
				Dictionary<int, DropInformationData> dropInfoDatas = GetDropInfoDatas();
				for (int i = 1; i <= 20; i++)
				{
					int num = i;
					if (!dropInfoDatas.ContainsKey(num))
					{
						continue;
					}
					TabData tabData2 = new TabData();
					tabData2.isItemInfo = true;
					tabData2.tabID = num;
					tabData2.titleLv = 2;
					_tabList.Add(tabData2);
					if (titleLv != 2 || !_showDropTabIDList.Contains(num))
					{
						continue;
					}
					DropInformationData dropInformationData = dropInfoDatas[i];
					Dictionary<int, TrainingIDData> itemInfoList = dropInformationData.GetItemInfoList();
					foreach (KeyValuePair<int, TrainingIDData> item in itemInfoList)
					{
						int key = item.Key;
						TabData tabData3 = new TabData();
						tabData3.isItemInfo = true;
						tabData3.tabID = num;
						tabData3.itemID = key;
						tabData3.titleLv = 3;
						_tabList.Add(tabData3);
					}
				}
			}
			_combatScrollView.RealItemNum = _tabList.Count;
		}

		private Dictionary<int, DropInformationData> GetDropInfoDatas()
		{
			return RTDesignUtil.TrainingEventForm.GetDropInfoDatas();
		}

		private void AddBookTab(int id)
		{
			TabData tabData = new TabData();
			tabData.tabID = id;
			_tabList.Add(tabData);
		}

		private void SetTabItems(bool resetPosititon = true)
		{
			int count = _tabList.Count;
			for (int i = 0; i < _combatScrollViewItems.Length; i++)
			{
				GameObject go = _combatScrollViewItems[i].gameObject;
				if (i >= count)
				{
					go.SetGoActive(bActive: false);
					continue;
				}
				go.SetGoActive(bActive: true);
				SetTabItem(i, go);
			}
			_grid.Reposition();
			if (resetPosititon)
			{
				_combatScrollView.ResetPosition();
			}
			else
			{
				_combatScrollView.Scroll(-0.001f);
			}
		}

		private void SetTabItem(int idx, GameObject go)
		{
			if (!_tabList[idx].isItemInfo)
			{
				int tabID = _tabList[idx].tabID;
				R_DesignBooktabsRow row = RTDesignUtil.BooktabsForm.GetRow(tabID);
				UICombatTabItem component = go.GetComponent<UICombatTabItem>();
				bool flag = row.Titlelevel < _maxTitleLv;
				component.SetInfo(row.Id, -1, row.Text, row.Titlelevel);
				if (flag)
				{
					component.SetTabOnClickAction(MainTabItemOnClick);
				}
				else
				{
					component.SetTabOnClickAction(SubTabItemOnClick);
				}
				return;
			}
			TabData tabData = _tabList[idx];
			UICombatTabItem component2 = go.GetComponent<UICombatTabItem>();
			if (tabData.titleLv == 1)
			{
				component2.SetInfo(tabData.tabID, -1, 9550, tabData.titleLv);
				component2.SetTabOnClickAction(OnItemInfoClick);
			}
			else if (tabData.titleLv == 2)
			{
				int descTextID = tabData.tabID + 9550;
				component2.SetInfo(tabData.tabID, -1, descTextID, tabData.titleLv);
				component2.SetTabOnClickAction(OnItemInfoClick);
			}
			else if (tabData.titleLv == 3)
			{
				R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(tabData.itemID);
				component2.SetInfo(tabData.tabID, tabData.itemID, row2.itemNameID, tabData.titleLv);
				component2.SetTabOnClickAction(OnItemClick);
			}
		}

		private bool GridDragChange(int idx, UICustomScrollViewItem item)
		{
			if (idx < 0 || idx >= _tabList.Count)
			{
				return false;
			}
			SetTabItem(idx, item.gameObject);
			return true;
		}

		private void SetContent(int key)
		{
			if (_page == 0)
			{
				_combatRecord.gameObject.SetGoActive(bActive: true);
				_monsterRecord.gameObject.SetGoActive(bActive: false);
				_combatRecord.SetRecord(SingletonBase<PlayerMonsterBook>.Instance.CombatRecordData);
				return;
			}
			int param = RTDesignUtil.BooktabsForm.GetRow(key).Param;
			int param2 = RTDesignUtil.BooktabsForm.GetRow(key).Param1;
			_combatRecord.gameObject.SetGoActive(bActive: false);
			_monsterRecord.gameObject.SetGoActive(bActive: true);
			_monsterRecord.MonsterSize = RTDesignUtil.BooktabsForm.GetRow(key).Param2;
			_monsterRecord.SetRecord(param, param2);
		}

		private void MainTabItemOnClick(int tabID, int itemID, int titleLv)
		{
			ResetTabItems(tabID, titleLv);
			ResetItemInfoItems();
			SetTabItems();
			_uiIDropInfoList.Close(null);
		}

		private void SubTabItemOnClick(int tabID, int itemID, int titleLv)
		{
			SetPage(1, tabID);
			_uiIDropInfoList.Close(null);
		}

		private void OnItemInfoClick(int tabID, int itemID, int titleLv)
		{
			ResetTabItems();
			ResetItemInfoItems(tabID, titleLv);
			SetTabItems(resetPosititon: false);
		}

		private void OnItemClick(int tabID, int itemID, int titleLv)
		{
			_uiIDropInfoList.ShowDropInfo(tabID, itemID);
			_combatRecord.gameObject.SetGoActive(bActive: false);
			_monsterRecord.gameObject.SetGoActive(bActive: false);
		}
	}
}
