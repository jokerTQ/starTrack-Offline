using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Player.Battle;
using Game.Player.Role;
using TitanUtil;

namespace Game.Player.Dungeon.Handler
{
	public class RoleStatusUpdateHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			if (strargs[0] != string.Empty)
			{
				List<RoleUpdateByStatusSync> obj = null;
				if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
				{
					for (int i = 0; i < obj.Count; i++)
					{
						RoleUpdateByStatusSync roleUpdateByStatusSync = obj[i];
						RoleData teamRole = GetTeamRole(roleUpdateByStatusSync.uid);
						if (teamRole == null)
						{
							Log.Warn("null role uid:{0}", roleUpdateByStatusSync.uid);
						}
						else
						{
							SingletonBase<PlayerRole>.Instance.UpdateRoleByStatus(teamRole, roleUpdateByStatusSync);
						}
					}
				}
			}
			PlayerDungeon.Dispatch(9);
		}

		private RoleData GetTeamRole(string uid)
		{
			List<RoleData>[] teamRoles = SingletonBase<PlayerBattle>.Instance.TeamRoles;
			foreach (List<RoleData> list in teamRoles)
			{
				for (int j = 0; j < list.Count; j++)
				{
					RoleData roleData = list[j];
					if (roleData.uid == uid)
					{
						return roleData;
					}
				}
			}
			return null;
		}
	}
}
