using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.EndlessTower;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class DisbandRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass,
			LeadingType,
			SupportingType,
			IsLocked,
			InTeam,
			InExpedition,
			InProduction,
			InCabin,
			InconsumableByFlag,
			IsKizunaMember,
			HasKizunaMember,
			InConquering,
			InEndlessTower
		}

		private readonly int _MAX_NUMBER_TO_DISBAND = 10;

		private List<UIRoleData> _selectedRoles = new List<UIRoleData>();

		public List<UIRoleData> SelectedRoles => _selectedRoles;

		public OperationStatus GetOperationStatus(RoleData role)
		{
			return GetRoleOperationStatus(role);
		}

		public void RoleSelected(UIRoleData role)
		{
			if (IsSelectedRole(role.Role))
			{
				for (int i = 0; i < _selectedRoles.Count; i++)
				{
					if (_selectedRoles[i].Role == role.Role)
					{
						_selectedRoles.Remove(_selectedRoles[i]);
						Parse(role);
						return;
					}
				}
			}
			else if (_selectedRoles.Count < _MAX_NUMBER_TO_DISBAND)
			{
				_selectedRoles.Add(role);
			}
			Parse(role);
		}

		private bool IsSelectedRole(RoleData role)
		{
			for (int i = 0; i < _selectedRoles.Count; i++)
			{
				if (_selectedRoles[i].Role == role)
				{
					return true;
				}
			}
			return false;
		}

		public void Reset()
		{
			if (_selectedRoles != null)
			{
				_selectedRoles.Clear();
			}
			else
			{
				_selectedRoles = new List<UIRoleData>();
			}
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = GetRoleOperationStatus(data.Role) != OperationStatus.Pass;
			if (data.IsFiltered)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			if (IsSelectedRole(data.Role))
			{
				return Define.Normal | Define.Select;
			}
			return Define.Normal;
		}

		private OperationStatus GetRoleOperationStatus(RoleData role)
		{
			if (role.roleType == RoleType.LeadingRole)
			{
				return OperationStatus.LeadingType;
			}
			if (role.roleType == RoleType.SupportingRole)
			{
				return OperationStatus.SupportingType;
			}
			if (role.locked)
			{
				return OperationStatus.IsLocked;
			}
			if (role.IsInTeam(isReal: true))
			{
				return OperationStatus.InTeam;
			}
			if (role.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			if (role.IsOnProduction(isReal: true))
			{
				return OperationStatus.InProduction;
			}
			if (role.IsInCabin(isReal: true))
			{
				return OperationStatus.InCabin;
			}
			if (!role.IsConsumable(RoleConsumeContextFlag.ConsumeOnDisband))
			{
				return OperationStatus.InconsumableByFlag;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (role.HasKizunaMember)
			{
				return OperationStatus.HasKizunaMember;
			}
			if (SingletonBase<PlayerRole>.Instance.IsRoleAttendingConquering(role.uid))
			{
				return OperationStatus.InConquering;
			}
			if (SingletonBase<PlayerEndlessTower>.Instance.IsInTeamMembers(role.uid))
			{
				return OperationStatus.InEndlessTower;
			}
			return OperationStatus.Pass;
		}
	}
}
