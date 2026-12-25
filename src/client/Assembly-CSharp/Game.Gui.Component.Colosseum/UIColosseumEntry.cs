using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Arena;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumEntry : MonoBehaviour
	{
		private R_DesignItemForm itemTable;

		public void Init()
		{
			if (itemTable == null)
			{
				itemTable = RTDesignUtil.ItemForm;
			}
		}

		public void CheckHasArenaTeam()
		{
			int num = 0;
			List<string> list = new List<string>();
			if (SingletonBase<PlayerArena>.Instance.MyArenaTeam == null || SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams.Count == 0)
			{
				List<RoleData> list2 = SingletonBase<PlayerRole>.Instance.GetTeamRoles()[0];
				for (num = 0; num < list2.Count; num++)
				{
					if (!SingletonBase<PlayerArena>.Instance.IsBannedRole(list2[num].RoleGroup))
					{
						list.Add(list2[num].uid);
					}
				}
			}
			else
			{
				string empty = string.Empty;
				Dictionary<string, RoleData> teams = SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams;
				for (num = 0; num < teams.Count; num++)
				{
					empty = (num + 1).ToString();
					if (teams.ContainsKey(empty))
					{
						list.Add(teams[empty].uid);
					}
				}
			}
			SingletonBase<PlayerArena>.Instance.RequestServerSetArenaTeam(list, 1);
		}
	}
}
