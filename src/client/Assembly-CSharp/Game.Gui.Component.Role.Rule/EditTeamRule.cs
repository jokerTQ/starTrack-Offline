using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Panel;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class EditTeamRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass,
			InExpedition,
			NonRegular,
			IsKizunaMember,
			TeamSlotFull,
			UnmannedTeam,
			HasSameGroup,
			FixedMember,
			NotFitLimitType
		}

		public List<RoleData> TeamRoles { get; set; }

		public OperationStatus GetAddToTeamStatus(RoleData role)
		{
			if (role.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			if (role.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (HasSameGroupInTeam(role))
			{
				return OperationStatus.HasSameGroup;
			}
			if (GetCountOfTeamMember() >= SingletonBase<PlayerRole>.Instance.GetTeamSlotCount())
			{
				return OperationStatus.TeamSlotFull;
			}
			if (!PanelEndlessTower.IsPassLimitType(role))
			{
				return OperationStatus.NotFitLimitType;
			}
			return OperationStatus.Pass;
		}

		public OperationStatus GetRemoveFromTeamStatus(RoleData role)
		{
			if (role.roleType == RoleType.LeadingRole)
			{
				return OperationStatus.FixedMember;
			}
			if (GetCountOfTeamMember() <= 1)
			{
				return OperationStatus.UnmannedTeam;
			}
			return OperationStatus.Pass;
		}

		public OperationStatus GetSwapRoleStatus(RoleData teamRole, RoleData crewRole)
		{
			if (teamRole.roleType == RoleType.LeadingRole)
			{
				return OperationStatus.FixedMember;
			}
			if (crewRole.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			if (crewRole.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (crewRole.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (teamRole.RoleGroup != crewRole.RoleGroup && HasSameGroupInTeam(crewRole))
			{
				return OperationStatus.HasSameGroup;
			}
			if (!PanelEndlessTower.IsPassLimitType(crewRole))
			{
				return OperationStatus.NotFitLimitType;
			}
			return OperationStatus.Pass;
		}

		public UIRoleData GetUIRoleDataForTeam(RoleData roledata, int index = 0)
		{
			bool flag = index < SingletonBase<PlayerRole>.Instance.GetTeamSlotCount() && roledata == null;
			UIRoleData uIRoleData = new UIRoleData(roledata);
			uIRoleData.Type = ((uIRoleData.Role != null) ? (Define.Normal | UIRoleType.Lv) : ((!flag) ? UIRoleType.Behavior : (UIRoleType.Behavior | UIRoleType.Notify)));
			return uIRoleData;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = GetFilteredStatus(data.Role) != OperationStatus.Pass;
			if (data.IsFiltered)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			if (IsRoleInTeam(data.Role))
			{
				return Define.Normal | Define.Select;
			}
			return Define.Normal;
		}

		private OperationStatus GetFilteredStatus(RoleData role)
		{
			if (role.IsOnExpedition(isReal: true))
			{
				return OperationStatus.InExpedition;
			}
			if (role.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (!PanelEndlessTower.IsPassLimitType(role))
			{
				return OperationStatus.NotFitLimitType;
			}
			return OperationStatus.Pass;
		}

		private bool HasSameGroupInTeam(RoleData role)
		{
			if (TeamRoles != null)
			{
				for (int i = 0; i < TeamRoles.Count; i++)
				{
					if (TeamRoles[i].RoleGroup == role.RoleGroup)
					{
						return true;
					}
				}
			}
			return false;
		}

		private int GetCountOfTeamMember()
		{
			return (TeamRoles != null) ? TeamRoles.Count : 0;
		}

		private bool IsRoleInTeam(RoleData role)
		{
			if (TeamRoles != null)
			{
				for (int i = 0; i < TeamRoles.Count; i++)
				{
					if (TeamRoles[i] == role || TeamRoles[i].uid.Equals(role.uid))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
