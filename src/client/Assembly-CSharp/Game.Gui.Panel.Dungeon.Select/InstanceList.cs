using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using Game.Player.EventDungeon;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class InstanceList : MonoBehaviour
	{
		private class SectionEnabledTimeComparere : IComparer<InstanceListData>
		{
			public int Compare(InstanceListData x, InstanceListData y)
			{
				if (x.EnabledTime > y.EnabledTime)
				{
					return -1;
				}
				if (x.EnabledTime == y.EnabledTime)
				{
					return 0;
				}
				return 1;
			}
		}

		private class SectionNewClearOrderComparere : IComparer<InstanceListData>
		{
			public int Compare(InstanceListData x, InstanceListData y)
			{
				if (x.IsNew)
				{
					if (y.IsNew)
					{
						if (x.SectionId > y.SectionId)
						{
							return -1;
						}
						return 1;
					}
					return -1;
				}
				if (x.SectionClear)
				{
					if (y.IsNew)
					{
						return 1;
					}
					if (x.SectionId > y.SectionId)
					{
						return -1;
					}
					return 1;
				}
				if (x.SectionId > y.SectionId)
				{
					return -1;
				}
				return 1;
			}
		}

		private const float _START_POS_X = 0f;

		private const float _START_POS_Y = 0f;

		private const float _HEIGHT = 88f;

		private const float _SPACING = 0f;

		[SerializeField]
		private SectionInfo _sectionInfoPrefab;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _uiScrollView;

		private Dictionary<int, SectionInfo> _infos = new Dictionary<int, SectionInfo>();

		private List<InstanceListData> _listData;

		private int _nowFilterType;

		private int _nowExplorationType = 1;

		private int _displayCount;

		public void UpdateList(int explorationType, int filterType)
		{
			_nowExplorationType = explorationType;
			_nowFilterType = filterType;
			RemoveInfo();
			BuildInfo();
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = 0;
			InitPopInfo();
		}

		public void Open()
		{
			_nowExplorationType = 1;
			_nowFilterType = 0;
			SingletonBase<PlayerDungeon>.Instance.Dispatcher.AddListener(6, OnDataUpdate);
			RemoveInfo();
			BuildInfo();
			InitPopInfo();
		}

		public void Close()
		{
			SingletonBase<PlayerDungeon>.Instance.Dispatcher.RemoveListener(6, OnDataUpdate);
			_nowFilterType = 0;
			RemoveInfo();
		}

		public int GetDisplayCount()
		{
			return _displayCount;
		}

		private void OnEnable()
		{
		}

		private void OnDataUpdate(PlayerDungeonEvent obj)
		{
			UpdateList(_nowExplorationType, _nowFilterType);
		}

		private void CheckDataUpdated(SectionInfo si, InstanceListData data)
		{
			si.SetData(data);
			if (data.HasFlag(InstanceDataUpdatedFlag.Enable))
			{
				data.ClearlUpdatedFlag(InstanceDataUpdatedFlag.Enable);
			}
			if (data.HasFlag(InstanceDataUpdatedFlag.IsNew))
			{
				data.ClearlUpdatedFlag(InstanceDataUpdatedFlag.IsNew);
			}
			if (data.HasFlag(InstanceDataUpdatedFlag.Clear))
			{
				data.ClearlUpdatedFlag(InstanceDataUpdatedFlag.Clear);
			}
		}

		private void BuildInfo()
		{
			if (_listData == null)
			{
				_listData = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.GetSections();
			}
			int num = 0;
			int selectInstance = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance;
			EventDungeon eventByInstanceId = SingletonBase<PlayerEventDungeon>.Instance.GetEventByInstanceId(selectInstance);
			for (int i = 0; i < _listData.Count; i++)
			{
				InstanceListData instanceListData = _listData[i];
				SectionInfo sectionInfo = CreateNewSectionInfo(i);
				sectionInfo.SetData(instanceListData);
				sectionInfo.SetPassLimit(eventByInstanceId.PassLimit[i], eventByInstanceId.Data.PassLimit[i]);
				if (!_infos.ContainsKey(instanceListData.SectionId))
				{
					_infos.Add(instanceListData.SectionId, sectionInfo);
				}
				CheckDataUpdated(sectionInfo, instanceListData);
				if (CheckEnable(instanceListData))
				{
					num++;
					sectionInfo.gameObject.SetActive(value: true);
					if (num == 1)
					{
						sectionInfo.OnLeftClick(null);
					}
				}
				else
				{
					sectionInfo.gameObject.SetActive(value: false);
				}
			}
			_displayCount = num;
			_grid.Reposition();
			_uiScrollView.ResetPosition();
		}

		private SectionInfo CreateNewSectionInfo(int idx)
		{
			SectionInfo sectionInfo = (SectionInfo)Object.Instantiate(_sectionInfoPrefab, GetPosition(idx), Quaternion.Euler(Vector3.zero));
			sectionInfo.transform.SetParent(_grid.transform, worldPositionStays: false);
			return sectionInfo;
		}

		private Vector3 GetPosition(int idx)
		{
			return new Vector3(0f, 0f - 88f * (float)idx, 0f);
		}

		private void RemoveInfo()
		{
			foreach (SectionInfo value in _infos.Values)
			{
				value.Reset();
				Object.Destroy(value.gameObject);
			}
			_displayCount = 0;
			_listData = null;
			_infos.Clear();
		}

		private void InitPopInfo()
		{
			SectionInfo value = null;
			int num = -1;
			if (SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection == 0)
			{
				if (_listData.Count <= 0)
				{
					return;
				}
				for (int i = 0; i < _listData.Count; i++)
				{
					if (CheckEnable(_listData[i]))
					{
						num = _listData[i].SectionId;
						SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = num;
						break;
					}
				}
			}
			else
			{
				num = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			}
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = num;
			_infos.TryGetValue(num, out value);
			if (value != null)
			{
				value.DisplayInfo();
			}
		}

		private bool CheckEnable(InstanceListData data)
		{
			if (!data.Enable)
			{
				return false;
			}
			R_DesignDgnSectionRow row = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnSectionForm>().GetRow(data.SectionId);
			if (_nowExplorationType != 0 && row.ExplorationType != _nowExplorationType)
			{
				return false;
			}
			if (_nowFilterType == 0 || row.SectionType == _nowFilterType)
			{
				return true;
			}
			return false;
		}
	}
}
