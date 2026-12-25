using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIMobMenu : MonoBehaviour
	{
		private class PageData
		{
			public List<UIMobTab> Tabs;

			public List<int> IDs;

			public int CurrentPage = 1;

			public int IndexFrom => Tabs.Count * (CurrentPage - 1);

			public int IndexTo => Tabs.Count * CurrentPage;

			public int BtnCount => Tabs.Count;

			public int InfoCount => IDs.Count;

			public void SetMobRolesTable(Dictionary<int, List<int>> tabel)
			{
				IDs = new List<int>();
				using (Dictionary<int, List<int>>.KeyCollection.Enumerator enumerator = tabel.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IDs.Add(enumerator.Current);
					}
				}
			}
		}

		[SerializeField]
		private UIGrid _mobGroup;

		[SerializeField]
		private UIGrid _mobs;

		[SerializeField]
		private UIPageLabel _pageLabel;

		[SerializeField]
		private UIButton _returnBtn;

		private bool _isInit = true;

		private PageData _groupData = new PageData();

		private PageData _listData = new PageData();

		private int _currentGroup;

		private Dictionary<int, List<int>> MobRolesTable => BCData.MobRolesTable;

		private PageData CurrentPageData { get; set; }

		public Action OnAddMob { get; set; }

		public BattleConsoleData BCData { get; set; }

		public void UpdateMenu()
		{
			if (_isInit)
			{
				Timing.RunCoroutine(Init());
			}
		}

		public void OnReturnCb()
		{
			RefreshDataBtns(_groupData);
			_returnBtn.gameObject.SetGoActive(bActive: false);
		}

		private void Update()
		{
			if (Input.GetMouseButtonDown(1) && _returnBtn.gameObject.activeInHierarchy)
			{
				_returnBtn.gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f)
			{
				_pageLabel.Previous();
			}
			else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
			{
				_pageLabel.Next();
			}
		}

		private IEnumerator<float> Init()
		{
			_isInit = false;
			yield return Timing.WaitForOneFrame;
			_groupData.Tabs = new List<UIMobTab>(_mobGroup.GetComponentsInChildren<UIMobTab>());
			_listData.Tabs = new List<UIMobTab>(_mobs.GetComponentsInChildren<UIMobTab>());
			for (int j = 0; j < _groupData.Tabs.Count; j++)
			{
				_groupData.Tabs[j].IsGroup = true;
				_groupData.Tabs[j].OnClickCb = OnGroupClick;
			}
			for (int i = 0; i < _listData.Tabs.Count; i++)
			{
				_listData.Tabs[i].IsGroup = false;
				_listData.Tabs[i].OnClickCb = OnMobClickToAdd;
			}
			_pageLabel.OnPageChange = OnPageChange;
			yield return Timing.WaitForOneFrame;
			_groupData.SetMobRolesTable(MobRolesTable);
			OnReturnCb();
		}

		private void OnGroupClick(int id)
		{
			_currentGroup = id;
			_listData.IDs = MobRolesTable[_currentGroup];
			_listData.CurrentPage = 1;
			RefreshDataBtns(_listData);
			_returnBtn.gameObject.SetGoActive(bActive: true);
		}

		private void OnMobClickToAdd(int id)
		{
			if (BCData.JoinIds.Count < 8)
			{
				BCData.JoinIds.Add(id);
				OnAddMob.SafeInvoke();
			}
		}

		private void OnPageChange()
		{
			CurrentPageData.CurrentPage = _pageLabel.Page;
			RefreshDataBtns(CurrentPageData);
		}

		private void RefreshDataBtns(PageData data)
		{
			CurrentPageData = data;
			int num = 0;
			for (int i = data.IndexFrom; i < data.IndexTo; i++)
			{
				if (i < data.InfoCount)
				{
					data.Tabs[num].gameObject.SetGoActive(bActive: true);
					data.Tabs[num].SetMob(BCData, data.IDs[i]);
				}
				else
				{
					data.Tabs[num].gameObject.SetGoActive(bActive: false);
				}
				num++;
			}
			_pageLabel.Init(Mathf.CeilToInt((float)data.InfoCount / (float)data.BtnCount), data.CurrentPage);
		}
	}
}
