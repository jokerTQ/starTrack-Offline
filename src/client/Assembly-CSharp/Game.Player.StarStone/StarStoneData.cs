using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Design;
using Game.Item;
using Game.Player.Common;
using Game.Player.Level;
using Game.Player.Role;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.Player.StarStone
{
	[JsonObject(MemberSerialization.OptIn)]
	public class StarStoneData
	{
		[JsonProperty("star_stone_uid")]
		public string starStoneUid;

		[JsonProperty("item_id")]
		public int itemId;

		[JsonProperty("item_sid")]
		public int itemSid;

		[JsonProperty("backpack_type")]
		public int backpackType;

		[JsonProperty("stone_design_id")]
		public int stoneDesignID;

		[JsonProperty("insert_plate_role_uid")]
		public string insertPlateRoleUID;

		[JsonProperty("extra_rule_first")]
		public int extraRuleFirst;

		[JsonProperty("element_sum_tbl")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> elementSumList;

		[JsonProperty("level_tbl")]
		public Game.Player.Level.Level level;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("attr_list")]
		public Dictionary<int, AttrData> attrList;

		public int slotElementType;

		public int insertGroup;

		public int levelGroup;

		public int upgradePrice;

		public int expGroup;

		private bool _isParseDesign;

		public void ParseDesign()
		{
			if (!_isParseDesign)
			{
				_isParseDesign = true;
				R_DesignStarStoneRow row = RTDesignUtil.StarStoneForm.GetRow(stoneDesignID);
				slotElementType = row.SlotElementType;
				insertGroup = row.InserGroup;
				levelGroup = row.LevelGroup;
				upgradePrice = row.UpgradePrice;
				expGroup = row.ExpGroup;
			}
		}

		public int GetElementSumValue(int elementType)
		{
			if (elementSumList.ContainsKey(elementType))
			{
				return elementSumList[elementType];
			}
			return 0;
		}

		public Dictionary<int, int> GetValuableElementSumList()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			using (Dictionary<int, int>.Enumerator enumerator = elementSumList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					if (value != 0)
					{
						dictionary.Add(key, value);
					}
				}
				return dictionary;
			}
		}

		public string GetStoneNameWithLV()
		{
			return GetStoneNameWithLV(level.Lv);
		}

		public string GetStoneNameWithLV(int Lv)
		{
			ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(itemId);
			if (Lv > 0)
			{
				return $"{itemStruct.ItemName} +{Lv}";
			}
			return $"{itemStruct.ItemName}";
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetAttrs()
		{
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<ValueType, int>>();
			foreach (KeyValuePair<int, AttrData> attr in attrList)
			{
				AttrData value = attr.Value;
				if (value.roleAttribute < RoleAttribute.Max)
				{
					RoleAttribute roleAttribute = value.roleAttribute;
					Dictionary<ValueType, int> dictionary2 = (dictionary.ContainsKey(roleAttribute) ? dictionary[roleAttribute] : new Dictionary<ValueType, int>());
					ValueType valueType = value.valueType;
					if (!dictionary2.ContainsKey(valueType))
					{
						dictionary2.Add(valueType, value.value);
					}
					else
					{
						Dictionary<ValueType, int> dictionary3;
						Dictionary<ValueType, int> dictionary4 = (dictionary3 = dictionary2);
						ValueType key;
						ValueType key2 = (key = valueType);
						int num = dictionary3[key];
						dictionary4[key2] = num + value.value;
					}
					dictionary[roleAttribute] = dictionary2;
				}
			}
			return dictionary;
		}

		public void SetStoneItemData(int stoneDesignID)
		{
			R_DesignStarStoneRow row = RTDesignUtil.StarStoneForm.GetRow(stoneDesignID);
			if (!row.IsAvailable())
			{
				Log.Error("stoneDesignID = {0} has no stone", stoneDesignID);
				return;
			}
			elementSumList = new Dictionary<int, int>();
			for (int i = 0; i < 7; i++)
			{
				elementSumList.Add(i + 1, row.ElementList[i]);
			}
			slotElementType = row.SlotElementType;
			starStoneUid = string.Empty;
		}
	}
}
