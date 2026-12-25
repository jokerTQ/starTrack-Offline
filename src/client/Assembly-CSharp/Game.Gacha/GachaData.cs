using System.Collections.Generic;
using Game.Design;

namespace Game.Gacha
{
	public class GachaData
	{
		public int Id { get; private set; }

		public int TotalRole { get; private set; }

		public int TotalRatio { get; private set; }

		public Dictionary<int, int> Roles { get; private set; }

		public List<int> RoleList { get; private set; }

		public Dictionary<int, int> RarityRoles { get; private set; }

		public Dictionary<int, int> UnlockMsg { get; private set; }

		public Dictionary<int, int> RolesRatio { get; private set; }

		public GachaData(R_DesignGachaRow data)
		{
			Roles = new Dictionary<int, int>();
			RoleList = new List<int>();
			RarityRoles = new Dictionary<int, int>();
			RolesRatio = new Dictionary<int, int>();
			UnlockMsg = new Dictionary<int, int>();
			Id = data.Id;
			TotalRole = data.TotalRole;
			TotalRatio = data.TotalRatio;
			AddGachaRoles(data);
			SetUnlockGachaMsgId(data);
		}

		public GachaData(GachaData data)
		{
			Roles = new Dictionary<int, int>();
			RoleList = new List<int>();
			RarityRoles = new Dictionary<int, int>();
			RolesRatio = new Dictionary<int, int>();
			UnlockMsg = new Dictionary<int, int>();
			Id = data.Id;
			TotalRole = data.TotalRole;
			TotalRatio = data.TotalRatio;
			AddGachaRoles(data);
			SetUnlockGachaMsgId(data);
		}

		public GachaData Clone()
		{
			return new GachaData(this);
		}

		public void Add(GachaData data)
		{
			TotalRole += data.TotalRole;
			TotalRatio += data.TotalRatio;
			AddGachaRoles(data);
			SetUnlockGachaMsgId(data);
		}

		private void AddGachaRoles(int rowId)
		{
			R_DesignGachaRow row = RTDesignUtil.GachaForm.GetRow(rowId);
			TotalRole += row.TotalRole;
			TotalRatio += row.TotalRatio;
			AddGachaRoles(row);
			SetUnlockGachaMsgId(row);
		}

		private void AddGachaRoles(R_DesignGachaRow data)
		{
			for (int i = 0; i < 10; i++)
			{
				AddRole(data.Role[i], data.RoleNumber[i]);
				AddRoleList(data.Role[i], data.RoleNumber[i]);
				AddRarityRole(data.GachaRarity, data.RoleNumber[i]);
				AddRoleRatio(data.Role[i], data.RoleRatio[i]);
			}
		}

		private void AddGachaRoles(GachaData data)
		{
			using (Dictionary<int, int>.Enumerator enumerator = data.Roles.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AddRole(enumerator.Current.Key, enumerator.Current.Value);
				}
			}
			using (Dictionary<int, int>.Enumerator enumerator2 = data.RarityRoles.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					AddRarityRole(enumerator2.Current.Key, enumerator2.Current.Value);
				}
			}
			using (Dictionary<int, int>.Enumerator enumerator3 = data.RolesRatio.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					AddRoleRatio(enumerator3.Current.Key, enumerator3.Current.Value);
				}
			}
			for (int i = 0; i < data.RoleList.Count; i++)
			{
				AddRoleList(data.RoleList[i]);
			}
		}

		private void AddRole(int roleId, int roleNumber)
		{
			if (roleId != 0 && roleNumber != 0)
			{
				if (!Roles.ContainsKey(roleId))
				{
					Roles[roleId] = roleNumber;
					return;
				}
				Dictionary<int, int> roles;
				Dictionary<int, int> dictionary = (roles = Roles);
				int key;
				int key2 = (key = roleId);
				key = roles[key];
				dictionary[key2] = key + roleNumber;
			}
		}

		private void AddRoleList(int roleId, int roleNumber = 1)
		{
			if (roleId != 0 && roleNumber != 0)
			{
				RoleList.Add(roleId);
			}
		}

		private void AddRarityRole(int ratity, int roleNumber)
		{
			if (roleNumber != 0)
			{
				if (!RarityRoles.ContainsKey(ratity))
				{
					RarityRoles[ratity] = roleNumber;
					return;
				}
				Dictionary<int, int> rarityRoles;
				Dictionary<int, int> dictionary = (rarityRoles = RarityRoles);
				int key;
				int key2 = (key = ratity);
				key = rarityRoles[key];
				dictionary[key2] = key + roleNumber;
			}
		}

		private void AddRoleRatio(int roleId, int roleRatio)
		{
			if (roleId != 0 && roleRatio != 0)
			{
				if (!RolesRatio.ContainsKey(roleId))
				{
					RolesRatio[roleId] = roleRatio;
					return;
				}
				Dictionary<int, int> rolesRatio;
				Dictionary<int, int> dictionary = (rolesRatio = RolesRatio);
				int key;
				int key2 = (key = roleId);
				key = rolesRatio[key];
				dictionary[key2] = key + roleRatio;
			}
		}

		private void SetUnlockGachaMsgId(R_DesignGachaRow data)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < 10; i++)
			{
				num = data.Role[i];
				num2 = data.UnlockMsg[i];
				if (num != 0 && num2 != 0 && !UnlockMsg.ContainsKey(num))
				{
					UnlockMsg[num] = num2;
				}
			}
		}

		private void SetUnlockGachaMsgId(GachaData data)
		{
			int num = 0;
			int num2 = 0;
			using (Dictionary<int, int>.Enumerator enumerator = data.UnlockMsg.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					num = enumerator.Current.Key;
					num2 = enumerator.Current.Value;
					if (num != 0 && num2 != 0 && !UnlockMsg.ContainsKey(num))
					{
						UnlockMsg[num] = num2;
					}
				}
			}
		}
	}
}
