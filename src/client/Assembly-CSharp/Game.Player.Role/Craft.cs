using System.Collections.Generic;
using Game.Battle.Skill;
using Game.Design;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Craft : CloneableBase
	{
		[JsonProperty("crafts")]
		private List<int> _crafts = new List<int>();

		[JsonProperty("craft_group")]
		public int CraftGroup { get; private set; }

		public Craft()
		{
		}

		public Craft(int craftGroup, List<int> crafts = null)
		{
			CraftGroup = craftGroup;
			if (crafts != null)
			{
				_crafts = new List<int>(crafts);
			}
		}

		public void Dispose()
		{
			_crafts.Clear();
		}

		private bool CraftContains(List<int> skills, int skillId)
		{
			for (int i = 0; i < skills.Count; i++)
			{
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skills[i]);
				R_DesignSkillRow row2 = RTDesignUtil.SkillForm.GetRow(skillId);
				if (row.IsAvailable() && row2.IsAvailable() && row.SkillGroup == row2.SkillGroup)
				{
					return true;
				}
			}
			return false;
		}

		private bool CheckCraftLearning(R_DesignCraftLearningRow row, int rarity, int avatar, bool learned, List<int> equipmentGroups)
		{
			bool flag = true;
			for (int i = 0; i < row.Condition.Length; i++)
			{
				switch (row.Condition[i])
				{
				case CraftLearningCond.Rarity:
					flag = flag && rarity >= row.Param[i, 0];
					break;
				case CraftLearningCond.Aura:
					flag = flag && !(learned ^ CraftContains(_crafts, row.Skill));
					break;
				case CraftLearningCond.Avatar:
					flag = flag && avatar == row.Param[i, 0];
					break;
				case CraftLearningCond.Equipment:
					flag = flag && equipmentGroups.Contains(row.Param[i, 0]);
					break;
				}
				if (!flag)
				{
					break;
				}
			}
			return flag;
		}

		private int GetLearningSkill(List<int> skills, int skillId)
		{
			for (int i = 0; i < skills.Count; i++)
			{
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skills[i]);
				R_DesignSkillRow row2 = RTDesignUtil.SkillForm.GetRow(skillId);
				if (row.IsAvailable() && row2.IsAvailable() && row.SkillGroup == row2.SkillGroup)
				{
					return skills[i];
				}
			}
			int skillGroup = RTDesignUtil.SkillForm.GetRow(skillId).SkillGroup;
			if (RTDesignUtil.FriendshipUnlockForm.ReplaceCraftLookUp.ContainsKey(skillGroup))
			{
				R_DesignFriendshipUnlockRow r_DesignFriendshipUnlockRow = RTDesignUtil.FriendshipUnlockForm.ReplaceCraftLookUp[skillGroup];
				for (int j = 0; j < skills.Count; j++)
				{
					if (RTDesignUtil.SkillForm.GetRow(skills[j]).SkillGroup == r_DesignFriendshipUnlockRow.Bonus)
					{
						return skills[j];
					}
				}
			}
			return skillId;
		}

		public List<int> GetCrafts(int rarity, int avatarId, List<int> equipmentGroups, bool skipFilter = false)
		{
			List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(CraftGroup);
			List<int> list = new List<int>();
			for (int i = 0; i < craftGroup.Count; i++)
			{
				R_DesignCraftLearningRow row = craftGroup[i];
				if (!CraftContains(list, row.Skill) && (skipFilter || CheckCraftLearning(row, rarity, avatarId, learned: true, equipmentGroups)))
				{
					int learningSkill = GetLearningSkill(_crafts, row.Skill);
					list.Add(learningSkill);
				}
			}
			return list;
		}

		public List<int> GetPureCraft()
		{
			return _crafts;
		}

		public List<int> GetActivatableAuras(int rarity, int avatarId, List<int> equipmentGroups)
		{
			List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(CraftGroup);
			List<int> list = new List<int>();
			for (int i = 0; i < craftGroup.Count; i++)
			{
				R_DesignCraftLearningRow row = craftGroup[i];
				if (RTDesignUtil.SkillForm.GetRow(row.Skill).Type == EnType.Aura && !CraftContains(list, row.Skill) && CheckCraftLearning(row, rarity, avatarId, learned: false, equipmentGroups))
				{
					list.Add(row.Skill);
				}
			}
			return list;
		}

		public bool IsLearnedAura()
		{
			List<R_DesignCraftLearningRow> craftGroup = RTDesignUtil.CraftLearningForm.GetCraftGroup(CraftGroup);
			for (int i = 0; i < craftGroup.Count; i++)
			{
				for (int j = 0; j < craftGroup[i].Condition.Length; j++)
				{
					if (craftGroup[i].Condition[j] == CraftLearningCond.Aura)
					{
						return CraftContains(_crafts, craftGroup[i].Skill);
					}
				}
			}
			return false;
		}
	}
}
