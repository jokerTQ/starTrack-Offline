using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Util;
using Game.Design;
using UnityEngine;

namespace Game.Player.Role
{
	public static class RoleUtil
	{
		public static void CalculateAndSetSupAddValue(RoleData atkRoleData, RoleData supRoleData)
		{
			if (supRoleData == null)
			{
				ResetRoleDummySupAddValue(atkRoleData);
				return;
			}
			int dummySupAddHp = Mathf.FloorToInt((float)((double)supRoleData.Hp * 0.2));
			int dummySupAddEp = Mathf.FloorToInt((float)((double)supRoleData.Ep * 0.2));
			int dummySupAddStr = Mathf.FloorToInt((float)((double)supRoleData.Str * 0.2));
			int dummySupAddDef = Mathf.FloorToInt((float)((double)supRoleData.Def * 0.2));
			int dummySupAddAts = Mathf.FloorToInt((float)((double)supRoleData.Ats * 0.2));
			int dummySupAddAdf = Mathf.FloorToInt((float)((double)supRoleData.Adf * 0.2));
			atkRoleData.DummySupAddHp = dummySupAddHp;
			atkRoleData.DummySupAddEp = dummySupAddEp;
			atkRoleData.DummySupAddStr = dummySupAddStr;
			atkRoleData.DummySupAddDef = dummySupAddDef;
			atkRoleData.DummySupAddAts = dummySupAddAts;
			atkRoleData.DummySupAddAdf = dummySupAddAdf;
		}

		public static void ResetRoleDummySupAddValue(RoleData roleData)
		{
			if (roleData != null)
			{
				roleData.DummySupAddHp = 0;
				roleData.DummySupAddEp = 0;
				roleData.DummySupAddStr = 0;
				roleData.DummySupAddDef = 0;
				roleData.DummySupAddAts = 0;
				roleData.DummySupAddAdf = 0;
			}
		}

		public static int GetTeamScore(List<RoleData> roles, bool doConstructRole = false)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < roles.Count; i++)
			{
				if (doConstructRole)
				{
					roles[i].OnConstructRole();
				}
				int roleScore = roles[i].GetRoleScore();
				num2 += roleScore;
				if (roleScore > num)
				{
					num = roleScore;
				}
			}
			return num + (int)Math.Floor((float)(num2 - num) * 0.1f);
		}

		public static int GetDummyTeamScore(List<RoleData> roles, bool doConstructRole = false)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < roles.Count; i++)
			{
				if (doConstructRole)
				{
					roles[i].OnConstructRole();
				}
				int dummyRoleScroe = roles[i].GetDummyRoleScroe();
				num2 += dummyRoleScroe;
				if (dummyRoleScroe > num)
				{
					num = dummyRoleScroe;
				}
			}
			return num + (int)Math.Floor((float)(num2 - num) * 0.1f);
		}

		public static E_BoolFlag NotConsumeMishi(int iRowID, RoleRarity eCheckRarity = RoleRarity.N)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(iRowID);
			if (!row.IsAvailable())
			{
				return E_BoolFlag.NotSet;
			}
			bool flag = row.NonRegular && row.Orbment == 215;
			bool flag2 = eCheckRarity != RoleRarity.N && row.Rarity < (int)eCheckRarity;
			if (!flag && !flag2)
			{
				return E_BoolFlag.TRUE;
			}
			return E_BoolFlag.FALSE;
		}

		public static Dictionary<int, int> AttrBonusUpgradeSimulation(RoleData baseRole, List<RoleData> consumeRoles, List<int> overflowAttr = null)
		{
			if (baseRole == null || consumeRoles == null)
			{
				return null;
			}
			overflowAttr?.Clear();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			AttrBonusUpgradeSimulation(dictionary, baseRole.AttrBonus, overflowAttr);
			for (int i = 0; i < consumeRoles.Count; i++)
			{
				AttrBonusUpgradeSimulation(dictionary, consumeRoles[i].AttrBonus, overflowAttr);
			}
			for (int j = 0; j < consumeRoles.Count; j++)
			{
				if (BitwiseFlagHelper.HasFlag((int)consumeRoles[j].Catalyst, 8))
				{
					AttrBonusUpgradeSimulation(dictionary, consumeRoles[j].AttrBonusGroup, overflowAttr);
				}
			}
			return dictionary;
		}

		private static void AttrBonusUpgradeSimulation(Dictionary<int, int> baseAttrBonus, Dictionary<int, int> gainedAttrBonus, List<int> overflowAttr)
		{
			using (Dictionary<int, int>.Enumerator enumerator = gainedAttrBonus.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					int maxPoint = RTDesignUtil.RoleAttributeBonusRuleForm.GetMaxPoint((RoleAttribute)key);
					if (!baseAttrBonus.ContainsKey(key))
					{
						baseAttrBonus[key] = 0;
					}
					if (baseAttrBonus[key] + value > maxPoint)
					{
						baseAttrBonus[key] = maxPoint;
						if (overflowAttr != null && !overflowAttr.Contains(key))
						{
							overflowAttr.Add(key);
						}
					}
					else
					{
						Dictionary<int, int> dictionary;
						Dictionary<int, int> dictionary2 = (dictionary = baseAttrBonus);
						int key2;
						int key3 = (key2 = key);
						key2 = dictionary[key2];
						dictionary2[key3] = key2 + value;
					}
				}
			}
		}

		private static void AttrBonusUpgradeSimulation(Dictionary<int, int> baseAttrBonus, int groupID, List<int> overflowAttr)
		{
			Dictionary<int, int> dictionary = null;
			int num = 0;
			if (RTDesignUtil.RoleAttrBonusForm.HasRow(groupID))
			{
				R_DesignRoleAttributeBonusRow row = RTDesignUtil.RoleAttrBonusForm.GetRow(groupID);
				num = row.DiceCount;
				dictionary = row.AttrBonus;
				List<int> list = new List<int>(dictionary.Keys);
				while (num > 0 && list.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, list.Count);
					int num2 = list[index];
					if (!baseAttrBonus.ContainsKey(num2))
					{
						baseAttrBonus[num2] = 0;
					}
					if (!IsAttrBonusReachedMax(num2, baseAttrBonus[num2]))
					{
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = (dictionary2 = baseAttrBonus);
						int key;
						int key2 = (key = num2);
						key = dictionary2[key];
						dictionary3[key2] = key + dictionary[num2];
						num--;
					}
					list.RemoveAt(index);
				}
				if (num <= 0 || overflowAttr == null)
				{
					return;
				}
				{
					foreach (int key3 in dictionary.Keys)
					{
						if (!overflowAttr.Contains(key3))
						{
							overflowAttr.Add(key3);
						}
					}
					return;
				}
			}
			Debug.LogWarning("Invalid attribute bonus group " + groupID);
		}

		public static bool IsAttrBonusReachedMax(int attrID, int curPoint)
		{
			return curPoint >= RTDesignUtil.RoleAttributeBonusRuleForm.GetMaxPoint((RoleAttribute)attrID);
		}
	}
}
