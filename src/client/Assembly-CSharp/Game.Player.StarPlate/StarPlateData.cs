using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Design;
using Game.Player.Role;
using Game.Player.StarStone;
using Newtonsoft.Json;

namespace Game.Player.StarPlate
{
	[JsonObject(MemberSerialization.OptIn)]
	public class StarPlateData
	{
		public string roleUID;

		[JsonProperty("role_group_id")]
		public int roleGroupID;

		[JsonProperty("choose_slot_skill_group_id")]
		public int chooseSlotSkillGroupID;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("star_stone_list")]
		public Dictionary<int, string> starStoneList = new Dictionary<int, string>();

		[JsonProperty("star_stone_element_type_list")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> starStoneElementTypeList = new Dictionary<int, int>();

		[JsonProperty("open_slot_skill_group_list")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> openSlotSkillGroupList = new Dictionary<int, int>();

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("all_stone_element_sum_tbl")]
		public Dictionary<int, int> allStoneElementSumList = new Dictionary<int, int>();

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("attr_sum_list")]
		public Dictionary<int, AttrSumData> attrSumList = new Dictionary<int, AttrSumData>();

		public string GetSocketStoneUID(int socketNum)
		{
			if (!starStoneList.ContainsKey(socketNum))
			{
				return string.Empty;
			}
			return starStoneList[socketNum];
		}

		public int GetStoneElementType(int socketNum)
		{
			if (!starStoneElementTypeList.ContainsKey(socketNum))
			{
				return -1;
			}
			return starStoneElementTypeList[socketNum];
		}

		public bool CheckStoneInsert(int socketNum, StarStoneData starStoneData)
		{
			RoleGroupStarPlateData roleGroupStarPlateData = RTDesignUtil.StarPlateForm.GetRoleGroupStarPlateData(roleGroupID);
			if (roleGroupStarPlateData.GetElementType(socketNum) == starStoneData.slotElementType || roleGroupStarPlateData.GetElementType(socketNum) == 0)
			{
				using (Dictionary<int, string>.Enumerator enumerator = starStoneList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int key = enumerator.Current.Key;
						if (key != socketNum)
						{
							string value = enumerator.Current.Value;
							int insertGroup = SingletonBase<PlayerStarStone>.Instance.GetInsertGroup(value);
							if (insertGroup == starStoneData.insertGroup)
							{
								return false;
							}
						}
					}
				}
				return true;
			}
			return false;
		}

		public List<LevelSkillData> GetMaxLvLevelSkillDataList(RoleData role)
		{
			Dictionary<int, int> nowSumElement = GetNowSumElement();
			SlotSkillGroupData slotSkillGroupData = RTDesignUtil.StarPlateForm.GetSlotSkillGroupData(roleGroupID, chooseSlotSkillGroupID);
			return slotSkillGroupData.GetRoleHasMaxLvLevelSkillDataList(role.crafts, nowSumElement);
		}

		public Dictionary<int, int> GetNowSumElement()
		{
			return GetSumElement(chooseSlotSkillGroupID);
		}

		public Dictionary<int, int> GetSumElement(int slotSkillGroupID)
		{
			return allStoneElementSumList;
		}

		public bool CheckSlotSkillGroupOpen(int slotSkillGroupID)
		{
			if (openSlotSkillGroupList == null)
			{
				return false;
			}
			if (openSlotSkillGroupList.ContainsKey(slotSkillGroupID))
			{
				return openSlotSkillGroupList[slotSkillGroupID] == 1;
			}
			return false;
		}

		public void InitEmptyStarPlate(string roleUID, int roleGroupID)
		{
			this.roleUID = roleUID;
			this.roleGroupID = roleGroupID;
			allStoneElementSumList.Clear();
			for (int i = 1; i <= 7; i++)
			{
				allStoneElementSumList.Add(i, 0);
			}
		}
	}
}
