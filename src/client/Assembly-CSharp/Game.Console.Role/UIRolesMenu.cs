using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Console.Role
{
	[RequireComponent(typeof(UIRoleIconMouseHandler))]
	public class UIRolesMenu : MonoBehaviour
	{
		[SerializeField]
		private UIDropdown _dropdown;

		[SerializeField]
		private UISortOrder _sortOrder;

		[SerializeField]
		private UICheckBox _filterChecker;

		[SerializeField]
		private UILabel _memberLabel;

		[SerializeField]
		private UIRoleIconList _iconList;

		[SerializeField]
		private UIPageLabel _pageLabel;

		private UIRoleIconMouseHandler _mouseHandler;

		private UIRoleDataMng _manager = new UIRoleDataMng();

		private List<RoleData> Roles;

		private UIRoleIconMouseHandler MouseHandler
		{
			get
			{
				if (!_mouseHandler)
				{
					_mouseHandler = GetComponent<UIRoleIconMouseHandler>();
				}
				return _mouseHandler;
			}
		}

		private int IndexFrom => _iconList.Count * (_pageLabel.Page - 1);

		private int IndexTo => _iconList.Count * _pageLabel.Page;

		private int MaxPage => Mathf.CeilToInt((float)_manager.UIRoleDatas.Count / (float)_iconList.Count);

		public List<UIRoleData> UIRoleDataPool => _manager.UIRoleDataPool;

		public List<UIRoleIcon> UIRoleIcons => _iconList.Icons;

		public EventDispatcher<UIRoleIconEvent> Event => MouseHandler.Event;

		public int Page => _pageLabel.Page;

		public void SetPage(int value)
		{
			_pageLabel.ToPage(value);
		}

		public void UpdateRoleData(UIRoleRule rule)
		{
			if (Roles == null)
			{
				Roles = GetDesignRoles();
			}
			_manager.Init(Roles, rule);
			OnFilterChange();
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		public void RefreshIcons()
		{
			int num = 0;
			for (int i = IndexFrom; i < IndexTo; i++)
			{
				if (i < _manager.UIRoleDatas.Count)
				{
					_iconList.Icons[num].SetData(_manager.UIRoleDatas[i]);
				}
				else
				{
					UIRoleData.Empty.Type = (_iconList.ShowIconBG ? UIRoleType.BackGround : UIRoleType.None);
					_iconList.Icons[num].SetData(UIRoleData.Empty);
				}
				num++;
			}
		}

		public UIRoleData GetUIRoleData(RoleData data)
		{
			for (int i = 0; i < UIRoleDataPool.Count; i++)
			{
				if (UIRoleDataPool[i].Role.uid == data.uid)
				{
					return UIRoleDataPool[i];
				}
			}
			return null;
		}

		private void Start()
		{
			_filterChecker.OnValueChange = OnFilterChange;
			_dropdown.OnSelectCb = OnDropdownSelect;
			_sortOrder.OnClickCb = OnOrderChange;
			_pageLabel.OnPageChange = RefreshIcons;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, OnRoleExpand);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, OnRoleExpand);
			}
		}

		private List<RoleData> GetDesignRoles()
		{
			List<RoleData> list = new List<RoleData>();
			foreach (R_DesignRoleRow value in RTDesignUtil.RoleForm.Rows.Values)
			{
				if (value.Faction == 0)
				{
					R_DesignLevelRow row = RTDesignUtil.LevelForm.GetRow(value.LevelGroup);
					RoleData gmUIRole = SingletonBase<PlayerRole>.Instance.GetGmUIRole(value.Id, row.LvMin);
					list.Add(gmUIRole);
				}
			}
			return list;
		}

		private void OnRoleExpand(RoleEvent e)
		{
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		private void UpdateMemberLabel(int current, int max)
		{
			if ((bool)_memberLabel)
			{
				_memberLabel.text = $"{current}/{max}";
			}
		}

		private void OnFilterChange()
		{
			_manager.IsShowAll = _filterChecker.Value;
			_pageLabel.Init(MaxPage);
			Refresh();
		}

		private void OnDropdownSelect(int value)
		{
			Refresh();
		}

		private void OnOrderChange(bool value)
		{
			Refresh();
		}

		private void Refresh()
		{
			_manager.SortData((SortType)_dropdown.ID, _sortOrder.Descending);
			RefreshIcons();
		}
	}
}
