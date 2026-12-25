using System.Collections.Generic;

namespace Game.Design
{
	public class SkillGroupData
	{
		public Dictionary<int, LevelSkillData> levelSkillList = new Dictionary<int, LevelSkillData>();

		public LevelSkillData GetEnoughElementMaxLvLevelSkillData(Dictionary<int, int> sumElementList)
		{
			int num = 0;
			foreach (KeyValuePair<int, LevelSkillData> levelSkill in levelSkillList)
			{
				LevelSkillData value = levelSkill.Value;
				bool flag = true;
				for (int i = 0; i < value.elementNeed.Count; i++)
				{
					int key = i + 1;
					int num2 = value.elementNeed[i];
					int num3 = sumElementList[key];
					if (num3 < num2)
					{
						flag = false;
					}
				}
				if (flag && value.level > num)
				{
					num = value.level;
				}
			}
			if (num != 0)
			{
				return levelSkillList[num];
			}
			return null;
		}
	}
}
