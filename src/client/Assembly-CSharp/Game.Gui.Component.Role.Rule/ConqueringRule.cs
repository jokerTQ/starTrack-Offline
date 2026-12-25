using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Conquering;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class ConqueringRule : UIRoleRule
	{
		public enum OperationStatus
		{
			Pass,
			NonRegular,
			IsKizunaMember,
			TeamSlotFull,
			HasSameGroup,
			TeamLocked,
			KnockedOut,
			HaveHelperRole
		}

		public Dictionary<int, List<RoleData>> TeamRoles { get; set; }

		public int CurTeamID { get; set; }

		public virtual OperationStatus GetAddToTeamStatus(RoleData role)
		{
			if (role.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (GetCountOfTeamMember(CurTeamID) >= SingletonBase<PlayerRole>.Instance.GetTeamSlotCount())
			{
				return OperationStatus.TeamSlotFull;
			}
			if (HasSameGroupInTeam(role, CurTeamID))
			{
				return OperationStatus.HasSameGroup;
			}
			if (IsTeamLocked())
			{
				return OperationStatus.TeamLocked;
			}
			if (IsRoleKnockedOut(role))
			{
				return OperationStatus.KnockedOut;
			}
			return OperationStatus.Pass;
		}

		public virtual OperationStatus GetRemoveFromTeamStatus(RoleData role)
		{
			if (IsTeamLocked())
			{
				return OperationStatus.TeamLocked;
			}
			return OperationStatus.Pass;
		}

		public virtual OperationStatus GetSwapRoleStatus(RoleData teamRole, RoleData crewRole)
		{
			if (crewRole.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (crewRole.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (teamRole.RoleGroup != crewRole.RoleGroup && HasSameGroupInTeam(crewRole, CurTeamID))
			{
				return OperationStatus.HasSameGroup;
			}
			if (IsTeamLocked())
			{
				return OperationStatus.TeamLocked;
			}
			if (IsRoleKnockedOut(crewRole))
			{
				return OperationStatus.KnockedOut;
			}
			return OperationStatus.Pass;
		}

		public virtual UIRoleData GetUIRoleDataForTeam(RoleData roledata, int index = 0)
		{
			bool flag = index < SingletonBase<PlayerRole>.Instance.GetTeamSlotCount() && roledata == null;
			UIRoleData uIRoleData = new UIRoleData(roledata);
			uIRoleData.Type = ((uIRoleData.Role != null) ? (Define.Normal | UIRoleType.Lv | UIRoleType.HelpBackGround) : ((!flag) ? UIRoleType.Behavior : (UIRoleType.Behavior | UIRoleType.Notify)));
			return uIRoleData;
		}

		protected override UIRoleType OnParse(UIRoleData data)
		{
			data.IsFiltered = GetFilteredStatus(data.Role) != OperationStatus.Pass;
			if (data.IsFiltered)
			{
				return Define.Normal | UIRoleType.Mask;
			}
			if (GetRoleTeamID(data.Role) != 0)
			{
				data.SelectOrder = GetRoleTeamID(data.Role);
				return Define.Normal | Define.SelectNew;
			}
			return Define.Normal;
		}

		private OperationStatus GetFilteredStatus(RoleData role)
		{
			if (role.NonRegular)
			{
				return OperationStatus.NonRegular;
			}
			if (role.IsKizunaMember)
			{
				return OperationStatus.IsKizunaMember;
			}
			if (IsTeamLocked())
			{
				return OperationStatus.TeamLocked;
			}
			if (IsRoleKnockedOut(role))
			{
				return OperationStatus.KnockedOut;
			}
			if (IsTeamHaveHelperRole(CurTeamID) && role.IsHelper)
			{
				return OperationStatus.HaveHelperRole;
			}
			return OperationStatus.Pass;
		}

		private bool HasSameGroupInTeam(RoleData role, int teamID)
		{
			List<RoleData> list = TeamRoles[teamID];
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].RoleGroup == role.RoleGroup)
					{
						return true;
					}
				}
			}
			return false;
		}

		private int GetCountOfTeamMember(int teamID)
		{
			if (!TeamRoles.ContainsKey(teamID))
			{
				return 0;
			}
			return TeamRoles[teamID].Count;
		}

		private bool IsTeamHaveHelperRole(int teamID)
		{
			if (!TeamRoles.ContainsKey(teamID))
			{
				return false;
			}
			for (int i = 0; i < TeamRoles[teamID].Count; i++)
			{
				if (TeamRoles[teamID][i].IsHelper)
				{
					return true;
				}
			}
			return false;
		}

		private int GetRoleTeamID(RoleData role)
		{
			IEnumerator<int> enumerator = TeamRoles.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				for (int i = 0; i < TeamRoles[enumerator.Current].Count; i++)
				{
					if (TeamRoles[enumerator.Current][i] == role)
					{
						return enumerator.Current;
					}
				}
			}
			return 0;
		}

		private bool IsRoleKnockedOut(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			int num = ((!SingletonBase<PlayerConquering>.Instance.RoleStatus.ContainsKey(role.uid)) ? role.MaxHp : SingletonBase<PlayerConquering>.Instance.RoleStatus[role.uid].hp);
			return num <= 0;
		}

		private bool IsTeamLocked()
		{
			return SingletonBase<PlayerConquering>.Instance.ChallengedCount > 0;
		}
	}
}
