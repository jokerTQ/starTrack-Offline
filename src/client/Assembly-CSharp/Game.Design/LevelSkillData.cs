using System.Collections.Generic;
using TitanUtil;

namespace Game.Design
{
	public class LevelSkillData
	{
		private const int OVER_WRITE = 1;

		private const int OVER_ADDED = 2;

		private const int OVER_MULTIPLIED = 3;

		public int level;

		public int skillGroup;

		public int skillName;

		public int skillNote;

		public List<int> elementNeed = new List<int>();

		public Dictionary<int, SwitchData> switchDataList = new Dictionary<int, SwitchData>();

		public Dictionary<int, AddData> addDataList = new Dictionary<int, AddData>();

		public bool IsElementEnough(Dictionary<int, int> sumElement)
		{
			bool result = true;
			for (int i = 0; i < elementNeed.Count; i++)
			{
				int num = elementNeed[i];
				int key = i + 1;
				int num2 = sumElement[key];
				if (num2 < num)
				{
					result = false;
				}
			}
			return result;
		}

		public string GetSkillName()
		{
			return RTDesignUtil.TextForm.GetText(skillName);
		}

		public string GetSkillNote()
		{
			return RTDesignUtil.TextForm.GetText(skillNote);
		}

		public int GetNewSwitchValue(string column, int originalValue)
		{
			SwitchData switchData = null;
			foreach (KeyValuePair<int, SwitchData> switchData2 in switchDataList)
			{
				SwitchData value = switchData2.Value;
				if (value.column == column)
				{
					switchData = value;
				}
			}
			if (switchData != null)
			{
				if (switchData.method == 1)
				{
					originalValue = switchData.add;
				}
				else if (switchData.method == 2)
				{
					originalValue += switchData.add;
				}
				else if (switchData.method == 3)
				{
					originalValue = (int)((float)originalValue * ((float)switchData.add / 100f));
				}
				else
				{
					Log.Error("錯誤的型態 , method = {0}", switchData.method);
				}
			}
			return originalValue;
		}
	}
}
