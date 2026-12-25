using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Role;
using Newtonsoft.Json.Linq;

namespace Game.Item
{
	public class ItemStruct
	{
		private string _note1;

		public int Id;

		public int Amount;

		public int CbpType;

		public int SlotId;

		public string UId;

		public string ItemName;

		public string ItemName2;

		public int Icon;

		public int Rarity;

		public int Order;

		public string ActionScript;

		public int Class;

		public int BackpackStack;

		public int StorageStack;

		public int Buy;

		public int Sell;

		public int SellCost;

		public int BattleGroup;

		public int BackpackGroup;

		public int StorageGroup;

		public int Action;

		public int Param1;

		public int Param2;

		public int Param3;

		public int Delay;

		public string Note2;

		public int DropInformation;

		public Dictionary<string, object> Attr;

		public string Note1
		{
			get
			{
				string equipDescription = EquipDescription;
				string str = equipDescription;
				str = AddDesc(str, _note1);
				if (!R_DesignEquipmentForm.USE_ENCHANT_ATTRS)
				{
					return $"{str}{EnhancedItemUtil.GetEnhancedText(Id)}";
				}
				string equipEnchantAttrsDescription = EquipEnchantAttrsDescription;
				string equiEnchantAddsDescription = EquiEnchantAddsDescription;
				string equipExtraAttrsDescription = EquipExtraAttrsDescription;
				string equipExtraAddsDescription = EquipExtraAddsDescription;
				str = AddDesc(str, equipEnchantAttrsDescription);
				str = AddDesc(str, equiEnchantAddsDescription);
				if (!R_DesignEquipmentForm.USE_EXTRA_ATTRS)
				{
					return $"{str}{EnhancedItemUtil.GetEnhancedText(Id)}";
				}
				str = AddDesc(str, equipExtraAttrsDescription);
				str = AddDesc(str, equipExtraAddsDescription);
				return $"{str}{EnhancedItemUtil.GetEnhancedText(Id)}";
			}
			set
			{
				_note1 = value;
			}
		}

		public string RealNote1 => _note1;

		public string MasterDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				int param = Param1;
				R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(param);
				if (row.Master == 0)
				{
					return string.Empty;
				}
				List<int> roleIdListByGroupId = RTDesignUtil.RoleForm.GetRoleIdListByGroupId(row.Master);
				if (roleIdListByGroupId.Count > 0)
				{
					int iRowId = roleIdListByGroupId[0];
					R_DesignRoleRow row2 = RTDesignUtil.RoleForm.GetRow(iRowId);
					return string.Format(CommonUtil.GetText(2001128), row2.Name);
				}
				return string.Empty;
			}
		}

		public string EquipDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				int param = Param1;
				R_DesignEquipmentForm equipmentForm = RTDesignUtil.EquipmentForm;
				R_DesignEquipmentRow row = equipmentForm.GetRow(param);
				int lv = 0;
				if (Attr != null && Attr.ContainsKey("enhancement"))
				{
					if (Attr["enhancement"].GetType() == typeof(JObject))
					{
						JObject jObject = Attr["enhancement"] as JObject;
						EnhancedItem.EnhancementData value = jObject.ToObject<EnhancedItem.EnhancementData>();
						Attr["enhancement"] = value;
					}
					else if (Attr["enhancement"].GetType() == typeof(EnhancedItem.EnhancementData) && Attr["enhancement"] is EnhancedItem.EnhancementData enhancementData)
					{
						lv = enhancementData.level.Lv;
					}
				}
				string eqDescription = row.GetEqDescription(lv);
				string masterDescription = MasterDescription;
				if (masterDescription != string.Empty)
				{
					return $"{masterDescription}, {eqDescription}";
				}
				return eqDescription;
			}
		}

		public string EquipExtraAttrsDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				Dictionary<RoleAttribute, Dictionary<ValueType, int>> eqExtraAttrs = GetEqExtraAttrs();
				return GetAttrDescription(eqExtraAttrs);
			}
		}

		public string EquipExtraAddsDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				Dictionary<int, int> eqExtraAdds = GetEqExtraAdds();
				return GetEqExtraAddDescription(eqExtraAdds);
			}
		}

		public string EquipEnchantAttrsDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				Dictionary<RoleAttribute, Dictionary<ValueType, int>> enchantAttrs = GetEnchantAttrs();
				return GetAttrDescription(enchantAttrs);
			}
		}

		public string EquiEnchantAddsDescription
		{
			get
			{
				if (!IsEquipment())
				{
					return string.Empty;
				}
				Dictionary<int, int> enchantAdds = GetEnchantAdds();
				return GetEqExtraAddDescription(enchantAdds);
			}
		}

		public ItemStruct()
		{
			Reset();
		}

		public ItemStruct(int id)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(id);
			Id = row.Id;
			ItemName = row.ItemName;
			ItemName2 = row.ItemName2;
			Icon = row.Icon;
			Rarity = row.Rarity;
			Order = row.Order;
			ActionScript = row.ActionScript;
			Class = row.Class;
			BackpackStack = row.BackpackStack;
			StorageStack = row.StorageStack;
			Buy = row.Buy;
			Sell = row.Sell;
			SellCost = row.SellCost;
			BattleGroup = row.BattleGroup;
			BackpackGroup = row.BackpackGroup;
			StorageGroup = row.StorageGroup;
			Action = row.Action;
			Param1 = row.Param1;
			Param2 = row.Param2;
			Param3 = row.Param3;
			Delay = row.Delay;
			Note1 = row.Note1;
			Note2 = row.Note2;
			DropInformation = row.DropInformation;
			CbpType = 0;
			Amount = 0;
			SlotId = 0;
			UId = string.Empty;
			Attr = new Dictionary<string, object>();
		}

		public ItemStruct(R_DesignItemRow data)
		{
			Id = data.Id;
			ItemName = data.ItemName;
			ItemName2 = data.ItemName2;
			Icon = data.Icon;
			Rarity = data.Rarity;
			Order = data.Order;
			ActionScript = data.ActionScript;
			Class = data.Class;
			BackpackStack = data.BackpackStack;
			StorageStack = data.StorageStack;
			Buy = data.Buy;
			Sell = data.Sell;
			SellCost = data.SellCost;
			BattleGroup = data.BattleGroup;
			BackpackGroup = data.BackpackGroup;
			StorageGroup = data.StorageGroup;
			Action = data.Action;
			Param1 = data.Param1;
			Param2 = data.Param2;
			Param3 = data.Param3;
			Delay = data.Delay;
			Note1 = data.Note1;
			Note2 = data.Note2;
			DropInformation = data.DropInformation;
			CbpType = 0;
			Amount = 0;
			SlotId = 0;
			UId = string.Empty;
			Attr = new Dictionary<string, object>();
		}

		public ItemStruct(ItemStruct item)
		{
			Id = item.Id;
			ItemName = item.ItemName;
			ItemName2 = item.ItemName2;
			Icon = item.Icon;
			Rarity = item.Rarity;
			Order = item.Order;
			ActionScript = item.ActionScript;
			Class = item.Class;
			BackpackStack = item.BackpackStack;
			StorageStack = item.StorageStack;
			Buy = item.Buy;
			Sell = item.Sell;
			SellCost = item.SellCost;
			BattleGroup = item.BattleGroup;
			BackpackGroup = item.BackpackGroup;
			StorageGroup = item.StorageGroup;
			Action = item.Action;
			Param1 = item.Param1;
			Param2 = item.Param2;
			Param3 = item.Param3;
			Delay = item.Delay;
			Note1 = item.RealNote1;
			Note2 = item.Note2;
			DropInformation = item.DropInformation;
			CbpType = item.CbpType;
			Amount = item.Amount;
			SlotId = item.SlotId;
			UId = item.UId;
			if (item.Attr == null)
			{
				Attr = new Dictionary<string, object>();
			}
			else
			{
				Attr = item.Attr;
			}
		}

		~ItemStruct()
		{
			Attr = null;
		}

		public void SetInfo(int id)
		{
			if (id == 0)
			{
				Reset();
				return;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(id);
			if (row.IsAvailable())
			{
				SetInfo(row);
			}
			else
			{
				Reset();
			}
		}

		public void SetInfo(R_DesignItemRow data)
		{
			Id = data.Id;
			ItemName = data.ItemName;
			ItemName2 = data.ItemName2;
			Icon = data.Icon;
			Rarity = data.Rarity;
			Order = data.Order;
			ActionScript = data.ActionScript;
			Class = data.Class;
			BackpackStack = data.BackpackStack;
			StorageStack = data.StorageStack;
			Buy = data.Buy;
			Sell = data.Sell;
			SellCost = data.SellCost;
			BattleGroup = data.BattleGroup;
			BackpackGroup = data.BackpackGroup;
			StorageGroup = data.StorageGroup;
			Action = data.Action;
			Param1 = data.Param1;
			Param2 = data.Param2;
			Param3 = data.Param3;
			Delay = data.Delay;
			Note1 = data.Note1;
			Note2 = data.Note2;
			DropInformation = data.DropInformation;
		}

		public ItemStruct Clone()
		{
			return new ItemStruct(this);
		}

		private void Reset()
		{
			CbpType = 0;
			SlotId = 0;
			UId = string.Empty;
			Id = 0;
			Amount = 0;
			if (Attr == null)
			{
				Attr = new Dictionary<string, object>();
			}
			else
			{
				Attr.Clear();
			}
			ItemName = string.Empty;
			ItemName2 = string.Empty;
			Icon = 0;
			Rarity = 0;
			Order = 0;
			ActionScript = string.Empty;
			Class = 0;
			BackpackStack = 0;
			StorageStack = 0;
			Buy = 0;
			Sell = 0;
			SellCost = 0;
			BattleGroup = 0;
			BackpackGroup = 0;
			StorageGroup = 0;
			Action = 0;
			Param1 = 0;
			Param2 = 0;
			Param3 = 0;
			Delay = 0;
			Note1 = string.Empty;
			Note2 = string.Empty;
			DropInformation = 0;
		}

		public void SetItemStruct(ItemStruct item)
		{
			Id = item.Id;
			ItemName = item.ItemName;
			ItemName2 = item.ItemName2;
			Icon = item.Icon;
			Rarity = item.Rarity;
			Order = item.Order;
			ActionScript = item.ActionScript;
			Class = item.Class;
			BackpackStack = item.BackpackStack;
			StorageStack = item.StorageStack;
			Buy = item.Buy;
			Sell = item.Sell;
			SellCost = item.SellCost;
			BattleGroup = item.BattleGroup;
			BackpackGroup = item.BackpackGroup;
			StorageGroup = item.StorageGroup;
			Action = item.Action;
			Param1 = item.Param1;
			Param2 = item.Param2;
			Param3 = item.Param3;
			Delay = item.Delay;
			Note1 = item.RealNote1;
			Note2 = item.Note2;
			DropInformation = item.DropInformation;
			CbpType = item.CbpType;
			Amount = item.Amount;
			SlotId = item.SlotId;
			UId = item.UId;
			if (item.Attr == null)
			{
				Attr = new Dictionary<string, object>();
			}
			else
			{
				Attr = item.Attr;
			}
		}

		private bool IsEquipment()
		{
			switch ((ItemType)Class)
			{
			case ItemType.Accessories:
			case ItemType.Equipment:
			case ItemType.Weapon:
			case ItemType.Armor:
			case ItemType.Boots:
				return true;
			default:
				return false;
			}
		}

		private string AddDesc(string str, string add)
		{
			if (str.Length > 0 && add.Length > 0)
			{
				return $"{str}, {add}";
			}
			return $"{str}{add}";
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetEqExtraAttrs()
		{
			if (!IsEquipment())
			{
				return null;
			}
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> dictionary = null;
			if (Attr != null && Attr.ContainsKey("eq_extra_attr") && Attr["eq_extra_attr"] != null)
			{
				EnhancedItem.EqExtraAttrDatas eqExtraAttrDatas = null;
				if (Attr["eq_extra_attr"].GetType() == typeof(JObject))
				{
					JObject jObject = Attr["eq_extra_attr"] as JObject;
					eqExtraAttrDatas = jObject.ToObject<EnhancedItem.EqExtraAttrDatas>();
					Attr["eq_extra_attr"] = eqExtraAttrDatas;
				}
				else if (Attr["eq_extra_attr"].GetType() == typeof(EnhancedItem.EqExtraAttrDatas))
				{
					eqExtraAttrDatas = Attr["eq_extra_attr"] as EnhancedItem.EqExtraAttrDatas;
				}
				if (eqExtraAttrDatas != null)
				{
					dictionary = new Dictionary<RoleAttribute, Dictionary<ValueType, int>>(RoleAttributeComparer.CommInst);
					using (Dictionary<int, EnhancedItem.EqExtraAttrData>.Enumerator enumerator = eqExtraAttrDatas.eqExtraAttrData.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							RoleAttribute id = (RoleAttribute)enumerator.Current.Value.id;
							ValueType valueType = (ValueType)enumerator.Current.Value.valueType;
							if (!dictionary.ContainsKey(id))
							{
								dictionary.Add(id, new Dictionary<ValueType, int>(ValueTypeComparer.CommInst));
							}
							if (!dictionary[id].ContainsKey(valueType))
							{
								dictionary[id].Add(valueType, 0);
							}
							dictionary[id][valueType] = dictionary[id][valueType] + enumerator.Current.Value.value;
						}
					}
				}
			}
			return dictionary;
		}

		public string GetAttrDescription(Dictionary<RoleAttribute, Dictionary<ValueType, int>> attrs)
		{
			string text = string.Empty;
			if (attrs == null)
			{
				return text;
			}
			Dictionary<RoleAttribute, bool> dictionary = new Dictionary<RoleAttribute, bool>(RoleAttributeComparer.CommInst);
			int num = 0;
			int num2 = 0;
			if (attrs.Count > 0)
			{
				using (Dictionary<RoleAttribute, Dictionary<ValueType, int>>.Enumerator enumerator = attrs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RoleAttribute key = enumerator.Current.Key;
						using (Dictionary<ValueType, int>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (dictionary.ContainsKey(key))
								{
									continue;
								}
								dictionary.Add(key, value: true);
								if (!RTDesignUtil.EquipmentForm.AttrText.ContainsKey(key))
								{
									continue;
								}
								string text2 = string.Empty;
								if (enumerator2.Current.Key == ValueType.Percent)
								{
									text2 = "%";
								}
								num = enumerator2.Current.Value;
								if (num != 0)
								{
									if (num > 0)
									{
										text = ((num2 != 0) ? $"{text}, {RTDesignUtil.EquipmentForm.AttrText[key]}+{num}{text2}" : $"{text}{RTDesignUtil.EquipmentForm.AttrText[key]}+{num}{text2}");
										num2++;
									}
									else if (num < 0)
									{
										text = ((num2 != 0) ? $"{text}, {RTDesignUtil.EquipmentForm.AttrText[key]}{num}{text2}" : $"{text}{RTDesignUtil.EquipmentForm.AttrText[key]}{num}{text2}");
										num2++;
									}
									R_DesignEquipmentForm equipmentForm = RTDesignUtil.EquipmentForm;
									text = equipmentForm.AddExtraRateText(key, text);
								}
							}
						}
					}
				}
				text = $"[33FF44]{text}[-][/c]";
			}
			return text;
		}

		public Dictionary<int, int> GetEqExtraAdds()
		{
			if (!IsEquipment())
			{
				return null;
			}
			Dictionary<int, int> result = null;
			if (Attr != null && Attr.ContainsKey("eq_extra_add") && Attr["eq_extra_add"] != null)
			{
				result = new Dictionary<int, int>();
				EnhancedItem.EqExtraAddDatas eqExtraAddDatas = null;
				if (Attr["eq_extra_add"].GetType() == typeof(JObject))
				{
					JObject jObject = Attr["eq_extra_add"] as JObject;
					eqExtraAddDatas = jObject.ToObject<EnhancedItem.EqExtraAddDatas>();
					Attr["eq_extra_add"] = eqExtraAddDatas;
				}
				else if (Attr["eq_extra_add"].GetType() == typeof(EnhancedItem.EqExtraAddDatas))
				{
					eqExtraAddDatas = Attr["eq_extra_add"] as EnhancedItem.EqExtraAddDatas;
				}
				result = eqExtraAddDatas.eqExtraAddData;
			}
			return result;
		}

		public string GetEqExtraAddDescription(Dictionary<int, int> adds)
		{
			string text = string.Empty;
			if (adds == null)
			{
				return text;
			}
			if (adds.Count == 0)
			{
				return text;
			}
			int num = 0;
			int num2 = 0;
			using (Dictionary<int, int>.Enumerator enumerator = adds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					num2 = enumerator.Current.Value;
					if (RTDesignUtil.SkillForm.HasRow(num2))
					{
						R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(enumerator.Current.Value);
						if (row.IsAvailable())
						{
							text = ((num != 0) ? $"{text}, {row.Name}" : $"{text}{row.Name}");
							num++;
						}
					}
				}
			}
			return $"[33FF44]{text}[-][/c]";
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetEnchantAttrs()
		{
			if (!IsEquipment())
			{
				return null;
			}
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> dictionary = null;
			if (Attr != null)
			{
				for (int i = 0; i < ItemAttr.EQ_ENCHANT_ATTRS.Length; i++)
				{
					string key = ItemAttr.EQ_ENCHANT_ATTRS[i];
					if (!Attr.ContainsKey(key) || Attr[key] == null)
					{
						continue;
					}
					EnhancedItem.EqExtraAttrDatas eqExtraAttrDatas = null;
					if (Attr[key].GetType() == typeof(JObject))
					{
						JObject jObject = Attr[key] as JObject;
						eqExtraAttrDatas = jObject.ToObject<EnhancedItem.EqExtraAttrDatas>();
						Attr[key] = eqExtraAttrDatas;
					}
					else if (Attr[key].GetType() == typeof(EnhancedItem.EqExtraAttrDatas))
					{
						eqExtraAttrDatas = Attr[key] as EnhancedItem.EqExtraAttrDatas;
					}
					if (eqExtraAttrDatas == null)
					{
						continue;
					}
					if (dictionary == null)
					{
						dictionary = new Dictionary<RoleAttribute, Dictionary<ValueType, int>>(RoleAttributeComparer.CommInst);
					}
					using (Dictionary<int, EnhancedItem.EqExtraAttrData>.Enumerator enumerator = eqExtraAttrDatas.eqExtraAttrData.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							RoleAttribute id = (RoleAttribute)enumerator.Current.Value.id;
							ValueType valueType = (ValueType)enumerator.Current.Value.valueType;
							if (!dictionary.ContainsKey(id))
							{
								dictionary.Add(id, new Dictionary<ValueType, int>(ValueTypeComparer.CommInst));
							}
							if (!dictionary[id].ContainsKey(valueType))
							{
								dictionary[id].Add(valueType, 0);
							}
							dictionary[id][valueType] = dictionary[id][valueType] + enumerator.Current.Value.value;
						}
					}
				}
			}
			return dictionary;
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetEnchantAttrs(int part)
		{
			if (!IsEquipment())
			{
				return null;
			}
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> dictionary = null;
			if (Attr != null)
			{
				string key = ItemAttr.EQ_ENCHANT_ATTRS[part - 1];
				if (Attr.ContainsKey(key) && Attr[key] != null)
				{
					EnhancedItem.EqExtraAttrDatas eqExtraAttrDatas = null;
					if (Attr[key].GetType() == typeof(JObject))
					{
						JObject jObject = Attr[key] as JObject;
						eqExtraAttrDatas = jObject.ToObject<EnhancedItem.EqExtraAttrDatas>();
						Attr[key] = eqExtraAttrDatas;
					}
					else if (Attr[key].GetType() == typeof(EnhancedItem.EqExtraAttrDatas))
					{
						eqExtraAttrDatas = Attr[key] as EnhancedItem.EqExtraAttrDatas;
					}
					if (eqExtraAttrDatas != null)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<RoleAttribute, Dictionary<ValueType, int>>(RoleAttributeComparer.CommInst);
						}
						using (Dictionary<int, EnhancedItem.EqExtraAttrData>.Enumerator enumerator = eqExtraAttrDatas.eqExtraAttrData.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								RoleAttribute id = (RoleAttribute)enumerator.Current.Value.id;
								ValueType valueType = (ValueType)enumerator.Current.Value.valueType;
								if (!dictionary.ContainsKey(id))
								{
									dictionary.Add(id, new Dictionary<ValueType, int>(ValueTypeComparer.CommInst));
								}
								if (!dictionary[id].ContainsKey(valueType))
								{
									dictionary[id].Add(valueType, 0);
								}
								dictionary[id][valueType] = dictionary[id][valueType] + enumerator.Current.Value.value;
							}
						}
					}
				}
			}
			return dictionary;
		}

		public Dictionary<int, int> GetEnchantAdds()
		{
			if (!IsEquipment())
			{
				return null;
			}
			Dictionary<int, int> result = null;
			if (Attr != null)
			{
				for (int i = 0; i < ItemAttr.EQ_ENCHANT_ADDS.Length; i++)
				{
					string key = ItemAttr.EQ_ENCHANT_ADDS[i];
					if (Attr.ContainsKey(key) && Attr[key] != null)
					{
						result = new Dictionary<int, int>();
						EnhancedItem.EqExtraAddDatas eqExtraAddDatas = null;
						if (Attr[key].GetType() == typeof(JObject))
						{
							JObject jObject = Attr["eq_extra_add"] as JObject;
							eqExtraAddDatas = jObject.ToObject<EnhancedItem.EqExtraAddDatas>();
							Attr[key] = eqExtraAddDatas;
						}
						else if (Attr[key].GetType() == typeof(EnhancedItem.EqExtraAddDatas))
						{
							eqExtraAddDatas = Attr[key] as EnhancedItem.EqExtraAddDatas;
						}
						result = eqExtraAddDatas.eqExtraAddData;
					}
				}
			}
			return result;
		}

		public string GetEnchantTitle()
		{
			int enchantLv = GetEnchantLv();
			return GetEnchantPartText(enchantLv);
		}

		public string GetEnchantPartText(int lv)
		{
			switch (lv)
			{
			case 0:
				return "α";
			case 1:
				return "β";
			case 2:
				return "γ";
			case 3:
				return "δ";
			default:
				return string.Empty;
			}
		}

		public int GetEnchantLv()
		{
			if (!IsEquipment())
			{
				return -1;
			}
			if (!R_DesignEquipmentForm.USE_ENCHANT_ATTRS)
			{
				return -1;
			}
			if (Attr != null)
			{
				for (int num = ItemAttr.EQ_ENCHANT_ATTRS.Length - 1; num >= 0; num--)
				{
					string key = ItemAttr.EQ_ENCHANT_ATTRS[num];
					if (Attr.ContainsKey(key) && Attr[key] != null)
					{
						EnhancedItem.EqExtraAttrDatas eqExtraAttrDatas = null;
						if (Attr[key].GetType() == typeof(JObject))
						{
							JObject jObject = Attr[key] as JObject;
							eqExtraAttrDatas = jObject.ToObject<EnhancedItem.EqExtraAttrDatas>();
						}
						else if (Attr[key].GetType() == typeof(EnhancedItem.EqExtraAttrDatas))
						{
							eqExtraAttrDatas = Attr[key] as EnhancedItem.EqExtraAttrDatas;
						}
						if (eqExtraAttrDatas != null && eqExtraAttrDatas.eqExtraAttrData.Count > 0)
						{
							return num;
						}
					}
				}
			}
			return -1;
		}

		public string GetEnchantDescription(int part)
		{
			if (!IsEquipment())
			{
				return string.Empty;
			}
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> enchantAttrs = GetEnchantAttrs(part);
			return GetAttrDescription(enchantAttrs);
		}
	}
}
