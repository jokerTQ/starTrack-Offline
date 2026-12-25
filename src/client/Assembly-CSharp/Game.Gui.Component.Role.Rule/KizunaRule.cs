using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.EndlessTower;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class KizunaRule : UIRoleRule
	{
		private RoleData _currentRole;

		private RoleData _currentRoleOri;

		private int _max;

		private List<RoleData> _selectedRoles = new List<RoleData>();

		private Dictionary<RoleAttribute, int> _diffAttributes;

		public UIRoleIconMenu Menu { get; set; }

		public RoleData CurrentRole
		{
			get
			{
				return _currentRole;
			}
			set
			{
				_currentRole = value;
				_currentRoleOri = SingletonBase<PlayerRole>.Instance.GetVirtualWithoutKizuna(_currentRole);
				_max = _currentRole.KizunUnlockCount;
				_selectedRoles = SingletonBase<PlayerRole>.Instance.GetKizunaMembers(_currentRole);
				_diffAttributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, SelectedRoles);
			}
		}

		public RoleData CurrentRoleOri => _currentRoleOri;

		public List<RoleData> SelectedRoles => _selectedRoles;

		public Dictionary<RoleAttribute, int> DiffAttributes
		{
			get
			{
				if (_diffAttributes == null)
				{
					_diffAttributes = new Dictionary<RoleAttribute, int>(RoleAttributeComparer.CommInst);
				}
				return _diffAttributes;
			}
		}

		public bool IsCurrentRole(RoleData role)
		{
			if (CurrentRole == null || role == null)
			{
				return false;
			}
			return IsCurrentRole(role.uid);
		}

		public bool IsCurrentRole(string uid)
		{
			return CurrentRole.uid == uid;
		}

		public bool RoleSelected(UIRoleData data)
		{
			if (CheckIsFiltered(data))
			{
				return false;
			}
			RoleData roleData = FindSameRoleGroupIdInSelectedRoles(data.Role);
			if (roleData != null)
			{
				int index = SelectedRoles.IndexOf(roleData);
				SelectedRoles[index] = data.Role;
				CurrentRole = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, SelectedRoles);
				_diffAttributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, SelectedRoles);
				Parse(data);
				Parse(Menu.GetUIRoleData(roleData));
				return true;
			}
			if (SelectedRoles.Contains(data.Role))
			{
				SelectedRoles.Remove(data.Role);
				CurrentRole = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, SelectedRoles);
				_diffAttributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, SelectedRoles);
				Parse(data);
				return true;
			}
			if (SelectedRoles.Count < _max)
			{
				SelectedRoles.Add(data.Role);
				CurrentRole = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, SelectedRoles);
				_diffAttributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, SelectedRoles);
				Parse(data);
				return true;
			}
			return false;
		}

		public HoverObject RoleHover(UIRoleData data)
		{
			HoverObject hoverObject = new HoverObject();
			hoverObject.Attributes = new Dictionary<RoleAttribute, int>(RoleAttributeComparer.CommInst);
			hoverObject.IsFiltered = CheckIsFiltered(data);
			if (hoverObject.IsFiltered)
			{
				return hoverObject;
			}
			RoleData roleData = FindSameRoleGroupIdInSelectedRoles(data.Role);
			List<RoleData> list = new List<RoleData>(SelectedRoles);
			if (roleData != null)
			{
				int index = list.IndexOf(roleData);
				list[index] = data.Role;
				hoverObject.Role = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, list);
				hoverObject.Attributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, list);
				return hoverObject;
			}
			if (list.Contains(data.Role))
			{
				list.Remove(data.Role);
				hoverObject.Role = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, list);
				hoverObject.Attributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, list);
				return hoverObject;
			}
			if (list.Count < _max)
			{
				list.Add(data.Role);
				hoverObject.Role = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAddition(CurrentRole, list);
				hoverObject.Attributes = SingletonBase<PlayerRole>.Instance.GetVirtualKizunaAdditionDeviation(CurrentRoleOri, list);
				return hoverObject;
			}
			return hoverObject;
		}

		public bool CheckIsFiltered(UIRoleData data)
		{
			if (data.Role.IsInTeam(isReal: true))
			{
				return true;
			}
			if (_currentRole.uid == data.Role.uid)
			{
				return true;
			}
			if (_currentRole.RoleGroup == data.Role.RoleGroup)
			{
				return true;
			}
			if (data.Role.IsKizunaMember && !IsCurrentRole(data.Role.KizunaAssist))
			{
				return true;
			}
			if (data.Role.HasKizunaMember)
			{
				return true;
			}
			if (data.Role.NonRegular)
			{
				return true;
			}
			if (SingletonBase<PlayerRole>.Instance.IsRoleAttendingConquering(data.Role.uid))
			{
				return true;
			}
			if (SingletonBase<PlayerEndlessTower>.Instance.IsInTeamMembers(data.Role.uid))
			{
				return true;
			}
			return false;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = CheckIsFiltered(data);
			if (data.IsFiltered)
			{
				return GetFilteredType(data);
			}
			if (SelectedRoles.Contains(data.Role))
			{
				return Define.Normal | Define.Select;
			}
			return Define.Normal;
		}

		private UIRoleType GetFilteredType(UIRoleData data)
		{
			if (_currentRole.uid == data.Role.uid)
			{
				return Define.Normal | Define.MainSelect;
			}
			return Define.Normal | UIRoleType.Mask;
		}

		private RoleData FindSameRoleGroupIdInSelectedRoles(RoleData role)
		{
			for (int i = 0; i < SelectedRoles.Count; i++)
			{
				if (!(SelectedRoles[i].uid == role.uid) && SelectedRoles[i].RoleGroup == role.RoleGroup)
				{
					return SelectedRoles[i];
				}
			}
			return null;
		}
	}
}
