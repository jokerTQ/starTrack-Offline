using System.Collections.Generic;
using TitanUtil;

namespace Game.Design
{
	public class RoleGroupStarPlateData
	{
		public List<int> slotElementList = new List<int>();

		public Dictionary<int, SlotSkillGroupData> slotSkillGroupList = new Dictionary<int, SlotSkillGroupData>();

		public Dictionary<int, SlotSkillGroupData> GetSlotSkillGroupDataList()
		{
			AutoAddDefaultSlotSkillGroup();
			return slotSkillGroupList;
		}

		public SlotSkillGroupData GetSlotSkillGroupData(int slotSkillGroupID)
		{
			AutoAddDefaultSlotSkillGroup();
			if (!slotSkillGroupList.ContainsKey(slotSkillGroupID))
			{
				SlotSkillGroupData value = new SlotSkillGroupData();
				slotSkillGroupList.Add(slotSkillGroupID, value);
				Log.Error("錯誤 !! design表中沒有此連線號碼 slotSkillGroupID ={0} ", slotSkillGroupID);
			}
			return slotSkillGroupList[slotSkillGroupID];
		}

		private void AutoAddDefaultSlotSkillGroup()
		{
			if (!slotSkillGroupList.ContainsKey(0))
			{
				SlotSkillGroupData value = new SlotSkillGroupData();
				slotSkillGroupList.Add(0, value);
			}
		}

		public int GetElementType(int socketNum)
		{
			if (socketNum - 1 >= slotElementList.Count)
			{
				Log.Error("錯誤 !! 找不到此 元素, socketNum ={0} ", socketNum);
				return 0;
			}
			return slotElementList[socketNum - 1];
		}
	}
}
