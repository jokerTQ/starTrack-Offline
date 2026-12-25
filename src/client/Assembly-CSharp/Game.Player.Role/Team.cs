using System.Collections.Generic;

namespace Game.Player.Role
{
	public class Team
	{
		private string[][] _teamOrder = new string[2][];

		public Team()
		{
			_teamOrder[0] = new string[4];
			_teamOrder[1] = new string[4];
		}

		public string[][] GetTeamOrder()
		{
			return _teamOrder;
		}

		public void SetTeamOrder(string[] starters, string[] substitues)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < 4; i++)
			{
				_teamOrder[0][i] = null;
				if (starters[i] == null || !list.Contains(starters[i]))
				{
					list.Add(starters[i]);
				}
			}
			for (int j = 0; j < 4; j++)
			{
				_teamOrder[1][j] = null;
				if (substitues[j] == null || !list.Contains(substitues[j]))
				{
					list.Add(substitues[j]);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (k < 4)
				{
					_teamOrder[0][k] = list[k];
				}
				else if (k >= 4 && k < 8)
				{
					_teamOrder[1][k - 4] = list[k];
				}
			}
		}

		public void SyncTeamOrder(string[][] tempTeam)
		{
			for (int i = 0; i < 4; i++)
			{
				if (i < tempTeam[0].Length)
				{
					_teamOrder[0][i] = tempTeam[0][i];
				}
				else
				{
					_teamOrder[0][i] = null;
				}
			}
			for (int j = 0; j < 4; j++)
			{
				if (j < tempTeam[1].Length)
				{
					_teamOrder[1][j] = tempTeam[1][j];
				}
				else
				{
					_teamOrder[1][j] = null;
				}
			}
		}

		public string[] GetStarters()
		{
			return _teamOrder[0];
		}

		public string[] GetSubstitues()
		{
			return _teamOrder[1];
		}

		public int GetStartersIndex(RoleData roleData)
		{
			int result = 99;
			for (int i = 0; i < _teamOrder[0].Length; i++)
			{
				if (roleData != null && roleData.uid == _teamOrder[0][i])
				{
					result = i;
				}
			}
			return result;
		}

		public RoleData GetRoleInTeam(List<RoleData>[] teamRoles, int index)
		{
			if (index < 4 && index < teamRoles[0].Count)
			{
				return teamRoles[0][index];
			}
			if (index >= 4 && index - 4 < teamRoles[1].Count)
			{
				return teamRoles[1][index - 4];
			}
			return null;
		}
	}
}
