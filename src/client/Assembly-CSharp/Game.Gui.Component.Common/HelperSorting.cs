using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Friend;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class HelperSorting : MonoBehaviour
	{
		public delegate void SortDelegate(HelperSortType sortType);

		public UIButton btnLvSort;

		public UIButton btnScoreSort;

		public UIButton btnTimeSort;

		public UIButton btnFPSort;

		public UIButton btnOrder;

		public UILabel lbSorting;

		public UISprite spOrder;

		public HelperSortType sortType;

		private bool descending = true;

		private SortDelegate _callBack;

		private List<Friend> _helperAll;

		public List<Friend> AllHelper => _helperAll;

		private void Start()
		{
			if (btnOrder != null)
			{
				UIEventListener.Get(btnOrder.gameObject).onClick = ChangeOrder;
			}
			if (btnLvSort != null)
			{
				UIEventListener.Get(btnLvSort.gameObject).onClick = LvSorting;
			}
			if (btnScoreSort != null)
			{
				UIEventListener.Get(btnScoreSort.gameObject).onClick = ScoreSorting;
			}
			if (btnTimeSort != null)
			{
				UIEventListener.Get(btnTimeSort.gameObject).onClick = TimestampSorting;
			}
			if (btnFPSort != null)
			{
				UIEventListener.Get(btnFPSort.gameObject).onClick = FriendPointSorting;
			}
		}

		public void SetAndSort(List<Friend> roleDatas, SortDelegate callBack)
		{
			if (roleDatas == null || callBack == null)
			{
				Log.Warn("Parameters should not be null");
				return;
			}
			_helperAll = roleDatas;
			_callBack = callBack;
			RoleSort();
		}

		private void RoleSort()
		{
			if (_helperAll != null)
			{
				_helperAll.Sort(ComparisonMethod);
				_callBack(sortType);
			}
		}

		private int SortComparison(Friend x, int valuex, Friend y, int valuey)
		{
			if (valuex > valuey)
			{
				return -1;
			}
			if (valuex < valuey)
			{
				return 1;
			}
			return x.uid.CompareTo(y.uid);
		}

		private int ComparisonMethod(Friend x, Friend y)
		{
			int num;
			switch (sortType)
			{
			case HelperSortType.Lv:
				num = SortComparison(x, x.alv, y, y.alv);
				break;
			case HelperSortType.Score:
				num = SortComparison(x, x.helper.GetRoleScore(), y, y.helper.GetRoleScore());
				break;
			case HelperSortType.Timestamp:
				num = SortComparison(y, y.updatetime, x, x.updatetime);
				break;
			case HelperSortType.FriendPoint:
			{
				int valuex = SingletonBase<PlayerFriend>.Instance.CalFriendshipPoint(x);
				int valuey = SingletonBase<PlayerFriend>.Instance.CalFriendshipPoint(y);
				num = SortComparison(x, valuex, y, valuey);
				break;
			}
			default:
				num = 0;
				break;
			}
			if (!descending)
			{
				num = -num;
			}
			return num;
		}

		private void ChangeOrder(GameObject go)
		{
			descending = !descending;
			SetOrdrtIcon();
			RoleSort();
		}

		private void LvSorting(GameObject go)
		{
			sortType = HelperSortType.Lv;
			SetSortLabel();
			RoleSort();
		}

		private void ScoreSorting(GameObject go)
		{
			sortType = HelperSortType.Score;
			SetSortLabel();
			RoleSort();
		}

		private void TimestampSorting(GameObject go)
		{
			sortType = HelperSortType.Timestamp;
			SetSortLabel();
			RoleSort();
		}

		private void FriendPointSorting(GameObject go)
		{
			sortType = HelperSortType.FriendPoint;
			SetSortLabel();
			RoleSort();
		}

		private void SetOrdrtIcon()
		{
			Vector3 localEulerAngles = spOrder.transform.localEulerAngles;
			if (descending)
			{
				localEulerAngles.z = -180f;
			}
			else
			{
				localEulerAngles.z = 0f;
			}
			spOrder.transform.localEulerAngles = localEulerAngles;
		}

		private void SetSortLabel()
		{
			switch (sortType)
			{
			case HelperSortType.Lv:
			{
				UILabel componentInChildren4 = btnLvSort.GetComponentInChildren<UILabel>();
				if (componentInChildren4 != null)
				{
					lbSorting.text = componentInChildren4.text;
				}
				break;
			}
			case HelperSortType.Score:
			{
				UILabel componentInChildren2 = btnScoreSort.GetComponentInChildren<UILabel>();
				if (componentInChildren2 != null)
				{
					lbSorting.text = componentInChildren2.text;
				}
				break;
			}
			case HelperSortType.Timestamp:
			{
				UILabel componentInChildren3 = btnTimeSort.GetComponentInChildren<UILabel>();
				if (componentInChildren3 != null)
				{
					lbSorting.text = componentInChildren3.text;
				}
				break;
			}
			case HelperSortType.FriendPoint:
			{
				UILabel componentInChildren = btnFPSort.GetComponentInChildren<UILabel>();
				if (componentInChildren != null)
				{
					lbSorting.text = componentInChildren.text;
				}
				break;
			}
			}
		}
	}
}
