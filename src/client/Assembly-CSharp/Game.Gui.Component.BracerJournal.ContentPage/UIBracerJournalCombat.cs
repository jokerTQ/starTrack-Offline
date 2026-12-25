using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BracerJournal.Labels;
using Game.Player.MonsterBook;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIBracerJournalCombat : MonoBehaviour
	{
		private const int PAGE_COMBAT = 0;

		private const int PAGE_MONSTER = 1;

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

		private UICustomScrollViewItem[] _combatScrollViewItems;

		private int _page;

		private List<int> _tabIDList;

		private Dictionary<int, List<R_DesignBooktabsRow>> booktabsMaintitleBelongKey;

		private List<R_DesignBooktabsRow> booktabsMaintitleKey;

		private int _maxTitleLv = 1;

		private void Awake()
		{
			_tabIDList = new List<int>();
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

		private void OnEnable()
		{
			SetToCombat();
			ResetTabItems();
			SetTabItems();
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

		private void Init()
		{
			_grid.onDragChangeItem = GridDragChange;
			_combatScrollViewItems = _grid.gameObject.GetComponentsInChildren<UICustomScrollViewItem>(includeInactive: true);
		}

		private void ResetTabItems(int tabID = -1, int titleLv = 1)
		{
			_tabIDList.Clear();
			for (int i = 0; i < booktabsMaintitleKey.Count; i++)
			{
				if (booktabsMaintitleKey[i].Titlelevel == 1 && SingletonBase<PlayerMonsterBook>.Instance.IsShowChapter(booktabsMaintitleKey[i].Id))
				{
					_tabIDList.Add(booktabsMaintitleKey[i].Id);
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
							_tabIDList.Add(booktabsMaintitleBelongKey[tabID][j].Id);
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
							_tabIDList.Add(booktabsMaintitleBelongKey[belong][k].Id);
						}
						if (tabID != booktabsMaintitleBelongKey[belong][k].Id)
						{
							continue;
						}
						for (int l = 0; l < booktabsMaintitleBelongKey[tabID].Count; l++)
						{
							if (SingletonBase<PlayerMonsterBook>.Instance.IsMeeted(booktabsMaintitleBelongKey[tabID][l].Param, 1))
							{
								_tabIDList.Add(booktabsMaintitleBelongKey[tabID][l].Id);
							}
						}
					}
				}
			}
			_combatScrollView.RealItemNum = _tabIDList.Count;
		}

		private void SetTabItems()
		{
			int count = _tabIDList.Count;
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
			_combatScrollView.ResetPosition();
		}

		private void SetTabItem(int idx, GameObject go)
		{
			int iRowId = _tabIDList[idx];
			R_DesignBooktabsRow row = RTDesignUtil.BooktabsForm.GetRow(iRowId);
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
		}

		private bool GridDragChange(int idx, UICustomScrollViewItem item)
		{
			if (idx < 0 || idx >= _tabIDList.Count)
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
			SetTabItems();
		}

		private void SubTabItemOnClick(int tabID, int itemID, int titleLv)
		{
			SetPage(1, tabID);
		}
	}
}
