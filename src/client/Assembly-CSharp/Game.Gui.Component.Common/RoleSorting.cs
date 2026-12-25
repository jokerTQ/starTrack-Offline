using System;
using System.Collections.Generic;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class RoleSorting : MonoBehaviour
	{
		public delegate void SortDelegate(SortType sortType);

		public delegate float CustomValueDelegate(RoleData role);

		public UIButton btnLvSort;

		public UIButton btnScoreSort;

		public UIButton btnRaritySort;

		public UIButton btnGettingSort;

		public UIButton btnLuckSort;

		public UIButton btnOrder;

		public UIButton btnAttrBonusSort;

		public UIButton btnCustomSort;

		public UILabel lbSorting;

		public UISprite spOrder;

		private SortType _sortType;

		private bool descending = true;

		private SortDelegate _callBack;

		private List<RoleData> _rolesAll;

		private CustomValueDelegate _customFunc;

		public List<RoleData> AllRoles => _rolesAll;

		public SortType SortType
		{
			get
			{
				return _sortType;
			}
			set
			{
				_sortType = value;
				SetSortLabel();
			}
		}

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
			if (btnRaritySort != null)
			{
				UIEventListener.Get(btnRaritySort.gameObject).onClick = RaritySorting;
			}
			if (btnGettingSort != null)
			{
				UIEventListener.Get(btnGettingSort.gameObject).onClick = GettingSorting;
			}
			if (btnLuckSort != null)
			{
				UIEventListener.Get(btnLuckSort.gameObject).onClick = LuckSorting;
			}
			if (btnAttrBonusSort != null)
			{
				UIEventListener.Get(btnAttrBonusSort.gameObject).onClick = AttrBonusSorting;
			}
			if (btnCustomSort != null)
			{
				UIEventListener.Get(btnCustomSort.gameObject).onClick = CustomSorting;
			}
			SortType = SortType.Lv;
			if (_customFunc == null)
			{
				_customFunc = DefaultCustomFunc;
			}
		}

		public void SetAndSort(List<RoleData> roleDatas, SortDelegate callBack)
		{
			if (roleDatas == null || callBack == null)
			{
				Log.Warn("Parameters should not be null");
				return;
			}
			_rolesAll = roleDatas;
			_callBack = callBack;
			RoleSort();
		}

		public void SetCustomFunc(CustomValueDelegate func)
		{
			_customFunc = func ?? new CustomValueDelegate(DefaultCustomFunc);
		}

		private void RoleSort()
		{
			if (_rolesAll != null)
			{
				_rolesAll.Sort(ComparisonMethod);
				_callBack(SortType);
			}
		}

		private int SortComparison<T>(RoleData x, T valuex, RoleData y, T valuey) where T : IComparable<T>
		{
			int num = valuex.CompareTo(valuey);
			if (num > 0)
			{
				return -1;
			}
			if (num < 0)
			{
				return 1;
			}
			if (x.RoleGroup > y.RoleGroup)
			{
				return 1;
			}
			if (x.RoleGroup < y.RoleGroup)
			{
				return -1;
			}
			if (x.level > y.level)
			{
				return -1;
			}
			if (x.level < y.level)
			{
				return 1;
			}
			return x.uid.CompareTo(y.uid);
		}

		private int ComparisonMethod(RoleData x, RoleData y)
		{
			int num;
			switch (SortType)
			{
			case SortType.Lv:
				num = SortComparison(x, x.level, y, y.level);
				break;
			case SortType.Rarity:
				num = SortComparison(x, x.Rarity, y, y.Rarity);
				break;
			case SortType.Score:
				num = SortComparison(x, x.GetRoleScore(), y, y.GetRoleScore());
				break;
			case SortType.Getting:
				num = SortComparison(y, y.time, x, x.time);
				break;
			case SortType.Luck:
				num = SortComparison(x, x.luck, y, y.luck);
				break;
			case SortType.AttrBonus:
				num = SortComparison(x, x.GetAttrBonusTotalPoint(), y, y.GetAttrBonusTotalPoint());
				break;
			case SortType.Custom:
				num = SortComparison(x, _customFunc(x), y, _customFunc(y));
				break;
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
			SortType = SortType.Lv;
			RoleSort();
		}

		private void ScoreSorting(GameObject go)
		{
			SortType = SortType.Score;
			RoleSort();
		}

		private void RaritySorting(GameObject go)
		{
			SortType = SortType.Rarity;
			RoleSort();
		}

		private void GettingSorting(GameObject go)
		{
			SortType = SortType.Getting;
			RoleSort();
		}

		private void LuckSorting(GameObject go)
		{
			SortType = SortType.Luck;
			RoleSort();
		}

		private void AttrBonusSorting(GameObject go)
		{
			SortType = SortType.AttrBonus;
			RoleSort();
		}

		private void CustomSorting(GameObject go)
		{
			SortType = SortType.Custom;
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
			switch (SortType)
			{
			case SortType.Lv:
			{
				UILabel componentInChildren6 = btnLvSort.GetComponentInChildren<UILabel>();
				if (componentInChildren6 != null)
				{
					lbSorting.text = componentInChildren6.text;
				}
				break;
			}
			case SortType.Rarity:
			{
				UILabel componentInChildren2 = btnRaritySort.GetComponentInChildren<UILabel>();
				if (componentInChildren2 != null)
				{
					lbSorting.text = componentInChildren2.text;
				}
				break;
			}
			case SortType.Score:
			{
				UILabel componentInChildren4 = btnScoreSort.GetComponentInChildren<UILabel>();
				if (componentInChildren4 != null)
				{
					lbSorting.text = componentInChildren4.text;
				}
				break;
			}
			case SortType.Getting:
			{
				UILabel componentInChildren7 = btnGettingSort.GetComponentInChildren<UILabel>();
				if (componentInChildren7 != null)
				{
					lbSorting.text = componentInChildren7.text;
				}
				break;
			}
			case SortType.Luck:
			{
				UILabel componentInChildren5 = btnLuckSort.GetComponentInChildren<UILabel>();
				if (componentInChildren5 != null)
				{
					lbSorting.text = componentInChildren5.text;
				}
				break;
			}
			case SortType.AttrBonus:
			{
				UILabel componentInChildren3 = btnAttrBonusSort.GetComponentInChildren<UILabel>();
				if (componentInChildren3 != null)
				{
					lbSorting.text = componentInChildren3.text;
				}
				break;
			}
			case SortType.Custom:
			{
				UILabel componentInChildren = btnCustomSort.GetComponentInChildren<UILabel>();
				if (componentInChildren != null)
				{
					lbSorting.text = componentInChildren.text;
				}
				break;
			}
			case SortType.Group:
				break;
			}
		}

		private float DefaultCustomFunc(RoleData role)
		{
			return 0f;
		}
	}
}
