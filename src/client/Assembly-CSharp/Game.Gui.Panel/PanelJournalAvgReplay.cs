using System.Collections.Generic;
using Game.Avg;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal.AvgReplay;
using Game.Player.Quest;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalAvgReplay : PanelBase
	{
		[SerializeField]
		private UIAvgGroupTab _tabPrefab;

		[SerializeField]
		private UIGrid _tabGrid;

		[SerializeField]
		private UICustomScrollView _tabScrollView;

		private Dictionary<int, UIAvgGroupTab> _mainTabs = new Dictionary<int, UIAvgGroupTab>();

		private Dictionary<int, UIAvgGroupTab> _subTabs = new Dictionary<int, UIAvgGroupTab>();

		private List<UIAvgGroupTab> _tabs = new List<UIAvgGroupTab>();

		private int _currentMainTab = int.MaxValue;

		private int _lastMainTab = int.MaxValue;

		private int _currentSubTab = int.MaxValue;

		private int _lastSubTab = int.MaxValue;

		[SerializeField]
		private UIAvgReplayBtn _btnPrefab;

		[SerializeField]
		private UIGrid _btnGrid;

		[SerializeField]
		private UICustomScrollView _btnScrollView;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UIPanel _mask;

		private List<UIAvgReplayBtn> _btns = new List<UIAvgReplayBtn>();

		private R_DesignAvgReplayForm ReplayForm => RTDesignUtil.AvgReplayForm;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			InitTab();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitTab()
		{
			_tabGrid.onCustomSort = GridSortTabs;
			_lastMainTab = int.MaxValue;
			for (int i = 0; i < ReplayForm.Groups.Count; i++)
			{
				UpdateMainTab(ReplayForm.GroupLookUp[ReplayForm.Groups[i]]);
			}
			OnMainTab(_currentMainTab);
		}

		private int GridSortTabs(Transform x, Transform y)
		{
			return (int.Parse(x.name) >= int.Parse(y.name)) ? 1 : (-1);
		}

		private void UpdateMainTab(List<R_DesignAvgReplayRow> rows)
		{
			for (int i = 0; i < rows.Count; i++)
			{
				if (IsTabShow(rows[i]))
				{
					CreateMainTab(rows[i]);
					break;
				}
			}
		}

		private bool IsTabShow(R_DesignAvgReplayRow row)
		{
			return QuestUtil.GetStatus(row.UnlockId) == QuestStatus.Completed;
		}

		private void CreateMainTab(R_DesignAvgReplayRow row)
		{
			_currentMainTab = ((_currentMainTab >= row.Group) ? row.Group : _currentMainTab);
			if (!_mainTabs.ContainsKey(row.Group))
			{
				UIAvgGroupTab uIAvgGroupTab = (UIAvgGroupTab)Object.Instantiate(_tabPrefab);
				_mainTabs.Add(row.Group, uIAvgGroupTab);
				uIAvgGroupTab.transform.SetParent(_tabGrid.transform, worldPositionStays: false);
				uIAvgGroupTab.Init(row.Group, row.Order);
				uIAvgGroupTab.OnTabClick = OnMainTab;
			}
		}

		private void OnMainTab(int groupId)
		{
			if (_lastMainTab != groupId)
			{
				_currentMainTab = groupId;
				_lastMainTab = groupId;
				UpdateSubTab(ReplayForm.GroupLookUp[groupId]);
				SortTabs();
			}
		}

		private static int UIAvgGrpTabComparer(UIAvgGroupTab x, UIAvgGroupTab y)
		{
			return (x.SortId >= y.SortId) ? 1 : (-1);
		}

		private void SortTabs()
		{
			_tabs.Clear();
			using (Dictionary<int, UIAvgGroupTab>.Enumerator enumerator = _mainTabs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_tabs.Add(enumerator.Current.Value);
				}
			}
			using (Dictionary<int, UIAvgGroupTab>.Enumerator enumerator2 = _subTabs.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_tabs.Add(enumerator2.Current.Value);
				}
			}
			_tabs.Sort(UIAvgGrpTabComparer);
			for (int i = 0; i < _tabs.Count; i++)
			{
				_tabs[i].name = i.ToString();
			}
			_tabGrid.Reposition();
			_tabScrollView.ResetPosition();
		}

		private void UpdateSubTab(List<R_DesignAvgReplayRow> rows)
		{
			using (Dictionary<int, UIAvgGroupTab>.Enumerator enumerator = _subTabs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.gameObject.SetGoActive(bActive: false);
					Object.Destroy(enumerator.Current.Value.gameObject);
				}
			}
			_subTabs.Clear();
			_currentSubTab = int.MaxValue;
			_lastSubTab = int.MaxValue;
			for (int i = 0; i < rows.Count; i++)
			{
				if (IsTabShow(rows[i]))
				{
					CreateSubTab(rows[i]);
				}
			}
			OnSubTab(_currentSubTab);
		}

		private void CreateSubTab(R_DesignAvgReplayRow row)
		{
			_currentSubTab = ((_currentSubTab >= row.SubGroup) ? row.SubGroup : _currentSubTab);
			if (!_subTabs.ContainsKey(row.SubGroup))
			{
				UIAvgGroupTab uIAvgGroupTab = (UIAvgGroupTab)Object.Instantiate(_tabPrefab);
				_subTabs.Add(row.SubGroup, uIAvgGroupTab);
				uIAvgGroupTab.transform.SetParent(_tabGrid.transform, worldPositionStays: false);
				uIAvgGroupTab.Init(row.SubGroup, row.SubOrder, GroupType.Sub);
				uIAvgGroupTab.OnTabClick = OnSubTab;
			}
		}

		private void OnSubTab(int subGroupId)
		{
			if (_lastSubTab == subGroupId)
			{
				return;
			}
			_subTabs[_currentSubTab].Foucs(value: false);
			_lastSubTab = subGroupId;
			_currentSubTab = subGroupId;
			_subTabs[_currentSubTab].Foucs(value: true);
			List<R_DesignAvgReplayRow> list = ReplayForm.GroupLookUp[_currentMainTab];
			for (int i = 0; i < list.Count; i++)
			{
				R_DesignAvgReplayRow r_DesignAvgReplayRow = list[i];
				if (r_DesignAvgReplayRow.SubGroup == subGroupId)
				{
					_title.text = RTDesignUtil.TextForm.GetText(r_DesignAvgReplayRow.SubGroup);
					UpdateContent(r_DesignAvgReplayRow.AvgReplayDatas);
					break;
				}
			}
		}

		private void UpdateContent(List<AvgReplayData> rpData)
		{
			for (int i = 0; i < _btns.Count; i++)
			{
				_btns[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < rpData.Count; j++)
			{
				if (j < _btns.Count)
				{
					_btns[j].gameObject.SetGoActive(bActive: true);
					_btns[j].Init(rpData[j]);
				}
				else
				{
					CreateBtn(rpData[j]);
				}
			}
			_btnGrid.Reposition();
			_btnScrollView.ResetPosition();
		}

		private void CreateBtn(AvgReplayData data)
		{
			UIAvgReplayBtn uIAvgReplayBtn = (UIAvgReplayBtn)Object.Instantiate(_btnPrefab);
			_btns.Add(uIAvgReplayBtn);
			uIAvgReplayBtn.transform.SetParent(_btnGrid.transform, worldPositionStays: false);
			uIAvgReplayBtn.Init(data);
			uIAvgReplayBtn.OnAvgBtnCb = OnAvgBtnClick;
		}

		private void OnAvgBtnClick(int id)
		{
			AvgPlayerCtrl AvgCtrl = new GameObject("AvgReplay").AddComponent<AvgPlayerCtrl>();
			AvgCtrl.CBAvgFinish = delegate
			{
				Object.Destroy(AvgCtrl.gameObject);
				_mask.alpha = 0f;
			};
			AvgPlayCmd cmd = new AvgPlayCmd(id);
			AvgCtrl.IsGMCommand = true;
			AvgCtrl.Play(cmd);
			_mask.alpha = 1f;
		}
	}
}
