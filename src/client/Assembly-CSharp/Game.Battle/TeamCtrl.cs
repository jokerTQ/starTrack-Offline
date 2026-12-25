using System.Collections.Generic;
using Game.Battle.Role;
using TitanUtil;

namespace Game.Battle
{
	public class TeamCtrl
	{
		private Dictionary<EnTeam, List<BattleUnit>> _teamTable;

		public TeamCtrl()
		{
			_teamTable = new Dictionary<EnTeam, List<BattleUnit>>(EnTeamComparer.CommInst);
			CreateTeam(EnTeam.Player);
			CreateTeam(EnTeam.Enemy);
			CreateTeam(EnTeam.Obstacle);
			CreateTeam(EnTeam.Death);
		}

		public void CreateTeam(EnTeam teamID)
		{
			if (!_teamTable.ContainsKey(teamID))
			{
				_teamTable.Add(teamID, new List<BattleUnit>());
			}
		}

		public void DeleteTeam(EnTeam teamID)
		{
			List<BattleUnit> value = null;
			if (_teamTable.TryGetValue(teamID, out value))
			{
				value?.Clear();
				_teamTable.Remove(teamID);
			}
		}

		public void AddMember(BattleUnit unit)
		{
			EnTeam gameTeam = unit.GameTeam;
			List<BattleUnit> value = null;
			if (_teamTable.TryGetValue(gameTeam, out value) && FindUnitTeam(unit) == EnTeam.None)
			{
				value.Add(unit);
			}
		}

		public void AddMember(EnTeam teamID, BattleUnit unit)
		{
			List<BattleUnit> value = null;
			if (_teamTable.TryGetValue(teamID, out value))
			{
				if (FindUnitTeam(unit) == EnTeam.None)
				{
					value.Add(unit);
					return;
				}
				Log.Warn(string.Concat("[TeamCtrl.AddMember(teamID,unit)] , unit ", unit.Name, "  is already in ", FindUnitTeam(unit), " team."));
			}
			else
			{
				Log.Warn(string.Concat("[TeamCtrl.AddMember(teamID,unit)] , there dosen't have ", teamID, " teamID."));
			}
		}

		public void RemoveMember(BattleUnit unit)
		{
			EnTeam enTeam = FindUnitTeam(unit);
			if (enTeam != EnTeam.None)
			{
				RemoveMember(enTeam, unit);
			}
		}

		public void RemoveMember(EnTeam teamID, BattleUnit unit)
		{
			List<BattleUnit> value = null;
			if (_teamTable.TryGetValue(teamID, out value))
			{
				value.Remove(unit);
			}
		}

		public void Clear()
		{
			_teamTable.Clear();
		}

		public EnTeam FindUnitTeam(BattleUnit unit)
		{
			foreach (EnTeam key in _teamTable.Keys)
			{
				if (_teamTable[key].Contains(unit))
				{
					return key;
				}
			}
			return EnTeam.None;
		}

		public List<BattleUnit> GetTeamUnits(EnTeam teamID)
		{
			List<BattleUnit> value = null;
			if (_teamTable.TryGetValue(teamID, out value))
			{
				List<BattleUnit> list = new List<BattleUnit>();
				for (int i = 0; i < value.Count; i++)
				{
					list.Add(value[i]);
				}
				return list;
			}
			return null;
		}

		public int GetTeamLength(EnTeam teamID)
		{
			List<BattleUnit> value = null;
			if (!_teamTable.TryGetValue(teamID, out value))
			{
				return 0;
			}
			return value.Count;
		}
	}
}
