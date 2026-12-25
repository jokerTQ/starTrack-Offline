using System.Collections.Generic;
using Game.Core.Util;
using Game.Player.Role;

namespace Game.Gui.Component.Role
{
	public class UIRoleDataMng
	{
		private List<UIRoleData> _roles = new List<UIRoleData>();

		private List<UIRoleData> _unfilterRoles = new List<UIRoleData>();

		private UIRoleRule _rule;

		private static bool Descending = true;

		private static SortType Type;

		public bool IsShowAll { get; set; }

		public List<UIRoleData> UIRoleDataPool => _roles;

		public List<UIRoleData> UIRoleDatas
		{
			get
			{
				if (IsShowAll)
				{
					return _roles;
				}
				return _unfilterRoles;
			}
		}

		public void Init(List<RoleData> roles, UIRoleRule rule)
		{
			if (roles != null && rule != null)
			{
				_roles.Clear();
				_unfilterRoles.Clear();
				_rule = rule;
				for (int i = 0; i < roles.Count; i++)
				{
					_roles.Add(new UIRoleData(roles[i]));
					_rule.Parse(_roles[i]);
				}
				CreateUnfilterPool();
			}
		}

		public void SortData(SortType type, bool descending)
		{
			_rule.SortType = type;
			for (int i = 0; i < UIRoleDatas.Count; i++)
			{
				_rule.Parse(UIRoleDatas[i]);
			}
			SortRoles(UIRoleDatas, type, descending);
		}

		private void CreateUnfilterPool()
		{
			for (int i = 0; i < _roles.Count; i++)
			{
				if (!_roles[i].IsFiltered)
				{
					_unfilterRoles.Add(_roles[i]);
				}
			}
		}

		private static void SortRoles(List<UIRoleData> roles, SortType type, bool descending)
		{
			Type = type;
			Descending = descending;
			roles.Sort(ComparisonMethod);
		}

		private static int ComparisonMethod(UIRoleData x, UIRoleData y)
		{
			int num;
			switch (Type)
			{
			case SortType.Lv:
				num = SortComparison(x, x.Role.level, y, y.Role.level);
				break;
			case SortType.Rarity:
				num = SortComparison(x, x.Role.Rarity, y, y.Role.Rarity);
				break;
			case SortType.Score:
				num = SortComparison(x, x.Role.GetRoleScore(), y, y.Role.GetRoleScore());
				break;
			case SortType.Getting:
				num = SortComparison(y, y.Role.time, x, x.Role.time);
				break;
			case SortType.Luck:
				num = SortComparison(x, x.Role.luck, y, y.Role.luck);
				break;
			case SortType.Group:
				num = SortComparison(x, x.Role.RoleGroup, y, y.Role.RoleGroup);
				break;
			case SortType.AttrBonus:
				num = SortComparison(x, x.Role.GetAttrBonusTotalPoint(), y, y.Role.GetAttrBonusTotalPoint());
				break;
			default:
				num = 0;
				break;
			}
			int num2 = 1;
			int num3 = 1;
			if (BitwiseFlagHelper.HasFlag((int)x.Type, 256))
			{
				num2 = 0;
			}
			if (BitwiseFlagHelper.HasFlag((int)y.Type, 256))
			{
				num3 = 0;
			}
			if (num2 != num3)
			{
				num = SortComparison(x, num2, y, num3);
			}
			if (!Descending)
			{
				num = -num;
			}
			return num;
		}

		private static int SortComparison(UIRoleData x, int valuex, UIRoleData y, int valuey)
		{
			if (valuex > valuey)
			{
				return -1;
			}
			if (valuex < valuey)
			{
				return 1;
			}
			if (x.Role.RoleGroup > y.Role.RoleGroup)
			{
				return 1;
			}
			if (x.Role.RoleGroup < y.Role.RoleGroup)
			{
				return -1;
			}
			if (x.Role.Rarity > y.Role.Rarity)
			{
				return -1;
			}
			if (x.Role.Rarity < y.Role.Rarity)
			{
				return 1;
			}
			if (x.Role.level > y.Role.level)
			{
				return -1;
			}
			if (x.Role.level < y.Role.level)
			{
				return 1;
			}
			return x.Role.uid.CompareTo(y.Role.uid);
		}
	}
}
