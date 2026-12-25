using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;
using Game.Player.Role;

namespace Game.Player.Dungeon.Handler
{
	public class TeamOrderModifyHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			List<RoleData>[] teamRoles = SingletonBase<PlayerBattle>.Instance.TeamRoles;
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					list.Add(teamRoles[i][j]);
				}
			}
			List<RoleData> list2 = new List<RoleData>();
			List<RoleData> list3 = new List<RoleData>();
			for (int k = 0; k < intargs.Count; k++)
			{
				int index = intargs[k];
				if (k < 4)
				{
					list2.Add(list[index]);
				}
				else
				{
					list3.Add(list[index]);
				}
			}
			List<RoleData>[] teamRoles2 = new List<RoleData>[2] { list2, list3 };
			SingletonBase<PlayerBattle>.Instance.TeamRoles = teamRoles2;
			PlayerDungeon.Dispatch(39);
		}
	}
}
