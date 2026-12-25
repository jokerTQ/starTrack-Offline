using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.BracerGuild;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UITeamRoleList : MonoBehaviour
	{
		[SerializeField]
		private UITeamRoleListUnit[] _starterRoles = new UITeamRoleListUnit[0];

		[SerializeField]
		private UITeamRoleListUnit[] _substituteRoles = new UITeamRoleListUnit[0];

		[SerializeField]
		private UITeamRoleListUnit _nonmemberRole;

		[SerializeField]
		private UIRoleList _rolePool;

		private List<UITeamRoleListUnit> _allRoles;

		private RoleData _selectedRole;

		public RoleData SelectedRole
		{
			get
			{
				return _selectedRole;
			}
			private set
			{
				bool flag = _selectedRole != value;
				_selectedRole = value;
				if (flag)
				{
					OnSelectedRoleChanged.SafeInvoke(_selectedRole);
				}
			}
		}

		public Action<RoleData> OnSelectedRoleChanged { get; set; }

		private void Awake()
		{
			_allRoles = new List<UITeamRoleListUnit>();
			_allRoles.AddRange(_starterRoles);
			_allRoles.AddRange(_substituteRoles);
			_allRoles.Add(_nonmemberRole);
		}

		private void OnEnable()
		{
			InitRoles();
			InitRoleSelectStates();
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleUpdated);
			for (int i = 0; i < _allRoles.Count; i++)
			{
				UITeamRoleListUnit uITeamRoleListUnit = _allRoles[i];
				uITeamRoleListUnit.OnClicked = (Action<UITeamRoleListUnit>)Delegate.Combine(uITeamRoleListUnit.OnClicked, new Action<UITeamRoleListUnit>(OnRoleSelected));
			}
			_rolePool.AddRolesOnClickedAction(OnRoleSelectedFromPool);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleUpdated);
				for (int i = 0; i < _allRoles.Count; i++)
				{
					UITeamRoleListUnit uITeamRoleListUnit = _allRoles[i];
					uITeamRoleListUnit.OnClicked = (Action<UITeamRoleListUnit>)Delegate.Remove(uITeamRoleListUnit.OnClicked, new Action<UITeamRoleListUnit>(OnRoleSelected));
				}
				_rolePool.RemoveRolesOnClickedAction(OnRoleSelectedFromPool);
			}
		}

		private void InitRoles()
		{
			_rolePool.InitRoleBusy();
			_rolePool.UpdateRoleData();
			List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles();
			PopulateTeamRoles(teamRoles[0], _starterRoles);
			PopulateTeamRoles(teamRoles[1], _substituteRoles);
			_nonmemberRole.Role = null;
		}

		private void OnInitRoleSelectMappingDo(UITeamRoleListUnit u)
		{
			UIToggle component = u.GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: false);
			}
			SetRoleSelectableInPool(u.Role, selectable: false);
		}

		private void InitRoleSelectStates()
		{
			_allRoles.Map(OnInitRoleSelectMappingDo);
			SetRoleSelected(FindFirstAvailableRole());
		}

		private void PopulateTeamRoles(List<RoleData> from, UITeamRoleListUnit[] to)
		{
			for (int i = 0; i < to.Length; i++)
			{
				RoleData role = ((from.Count <= i) ? null : from[i]);
				to[i].Role = role;
			}
		}

		private void SetRoleSelected(UITeamRoleListUnit unit)
		{
			if (unit.Role != null)
			{
				SelectedRole = unit.Role;
				if (unit == _nonmemberRole)
				{
					SetRoleSelectedInPool(SelectedRole);
				}
				UIToggle component = unit.GetComponent<UIToggle>();
				if (component != null)
				{
					component.Set(state: true);
				}
			}
		}

		private void SetRoleSelectedInPool(RoleData role)
		{
			if (role != null)
			{
				_rolePool.SetRoleBusy(role, UIRoleList.BlackMethod.SelectChar);
			}
		}

		private void SetRoleSelectableInPool(RoleData role, bool selectable)
		{
			if (role != null)
			{
				if (selectable)
				{
					_rolePool.RoleBusyDeselect(role);
				}
				else
				{
					_rolePool.SetRoleBusy(role, UIRoleList.BlackMethod.Unselectable);
				}
			}
		}

		private UITeamRoleListUnit FindFirstAvailableRole()
		{
			return _allRoles.Where((UITeamRoleListUnit u) => u.Role != null).FirstOrDefault();
		}

		private void OnRoleUpdated(RoleEvent e)
		{
			_rolePool.UpdateRoleData();
			UITeamRoleListUnit uITeamRoleListUnit = null;
			IEnumerable<UITeamRoleListUnit> enumerable = _allRoles.Where((UITeamRoleListUnit u) => u.Role != null);
			foreach (UITeamRoleListUnit item in enumerable)
			{
				RoleData role = item.Role;
				RoleData role3 = (item.Role = SingletonBase<PlayerRole>.Instance.GetRole(role.uid));
				SetRoleSelectableInPool(role3, selectable: false);
				if (role == SelectedRole)
				{
					uITeamRoleListUnit = item;
				}
			}
			if (uITeamRoleListUnit != null)
			{
				SetRoleSelected(uITeamRoleListUnit);
			}
		}

		private void OnRoleSelected(UITeamRoleListUnit unit)
		{
			SetRoleSelected(unit);
		}

		private void OnRoleSelectedFromPool(UIRoleListUnit unit)
		{
			RoleData role = _nonmemberRole.Role;
			SetRoleSelectableInPool(role, selectable: true);
			role = unit.Role;
			SetRoleSelectedInPool(role);
			_nonmemberRole.Role = role;
			SetRoleSelected(_nonmemberRole);
		}
	}
}
