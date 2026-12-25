using System.Collections.Generic;
using Game.Design;

namespace Game.Console.Battle
{
	public class BattleConsoleData
	{
		private MementoManager _mementoManager;

		private Dictionary<int, List<int>> _mobRoleTable;

		public string Name { get; set; }

		public int CombatState { get; set; }

		public int Deployment { get; set; }

		public int Lv { get; set; }

		public List<int> JoinIds { get; set; }

		public List<Memento> Mementos => _mementoManager.Datas;

		public Dictionary<int, List<int>> MobRolesTable
		{
			get
			{
				if (_mobRoleTable == null)
				{
					_mobRoleTable = new Dictionary<int, List<int>>();
					foreach (R_DesignRoleRow value in RTDesignUtil.RoleForm.Rows.Values)
					{
						if (value.Faction == 1)
						{
							if (!_mobRoleTable.ContainsKey(value.ModelInfo))
							{
								_mobRoleTable.Add(value.ModelInfo, new List<int>());
							}
							_mobRoleTable[value.ModelInfo].Add(value.Id);
						}
					}
				}
				return _mobRoleTable;
			}
		}

		public BattleConsoleData()
		{
			Name = string.Empty;
			CombatState = 1;
			Deployment = 0;
			Lv = 1;
			JoinIds = new List<int>();
			_mementoManager = MementoManager.GetMementos();
			if (Mementos.Count == 0)
			{
				for (int i = 0; i < 8; i++)
				{
					Mementos.Add(new Memento());
				}
			}
		}

		public string GetGroupFirstMobNameById(int groupId)
		{
			int id = MobRolesTable[groupId][0];
			return GetMobNameById(id);
		}

		public string GetMobNameById(int id)
		{
			return RTDesignUtil.RoleForm.GetRow(id).Name;
		}

		public int GetMobIconIdById(int id)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(id);
			return RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo).CharBattlePortrait;
		}

		public void Save(int index)
		{
			Mementos[index].Name = Name;
			Mementos[index].CombatState = CombatState;
			Mementos[index].Deployment = Deployment;
			Mementos[index].Lv = Lv;
			Mementos[index].JoinIds = new List<int>(JoinIds);
			_mementoManager.SaveMementos();
		}

		public void Load(int index)
		{
			Name = Mementos[index].Name;
			CombatState = Mementos[index].CombatState;
			Deployment = Mementos[index].Deployment;
			Lv = Mementos[index].Lv;
			JoinIds = new List<int>(Mementos[index].JoinIds);
		}

		public bool HasMementos(int id)
		{
			if (id < Mementos.Count)
			{
				return Mementos[id].JoinIds.Count > 0;
			}
			return false;
		}
	}
}
