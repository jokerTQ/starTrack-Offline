using System.Collections.Generic;
using TitanUtil;

namespace Game.Design
{
	public class SlotSkillGroupData
	{
		public int slotName;

		public int openSlotCostId;

		public List<int> activeSlotList = new List<int>();

		public List<string> activeSlotNoLineList = new List<string>();

		public Dictionary<int, SkillGroupData> skillGroupList = new Dictionary<int, SkillGroupData>();

		public string GetSlotName()
		{
			if (slotName == 0)
			{
				return RTDesignUtil.TextForm.GetText(2002032);
			}
			return RTDesignUtil.TextForm.GetText(slotName);
		}

		public Dictionary<int, SkillGroupData> GetRoleHasSkillGroupList(List<int> crafts)
		{
			Dictionary<int, SkillGroupData> dictionary = new Dictionary<int, SkillGroupData>();
			for (int i = 0; i < crafts.Count; i++)
			{
				int num = crafts[i];
				int num2 = num / 10 * 10 + 1;
				if (!skillGroupList.ContainsKey(num2))
				{
					continue;
				}
				if (!dictionary.ContainsKey(num2))
				{
					dictionary.Add(num2, skillGroupList[num2]);
					continue;
				}
				string text = string.Empty;
				for (int j = 0; j < crafts.Count; j++)
				{
					text = $"{text},{crafts[j]}";
				}
				Log.Error("錯誤, 已經有相同的技能群組起始ID = {0}, 原始值 = {1}, totalCrafts = {2}", num2, num, text);
			}
			return dictionary;
		}

		public List<LevelSkillData> GetRoleHasMaxLvLevelSkillDataList(List<int> crafts, Dictionary<int, int> sumElementList)
		{
			List<LevelSkillData> list = new List<LevelSkillData>();
			Dictionary<int, SkillGroupData> roleHasSkillGroupList = GetRoleHasSkillGroupList(crafts);
			foreach (KeyValuePair<int, SkillGroupData> item in roleHasSkillGroupList)
			{
				SkillGroupData value = item.Value;
				LevelSkillData enoughElementMaxLvLevelSkillData = value.GetEnoughElementMaxLvLevelSkillData(sumElementList);
				if (enoughElementMaxLvLevelSkillData != null)
				{
					list.Add(enoughElementMaxLvLevelSkillData);
				}
			}
			return list;
		}
	}
}
