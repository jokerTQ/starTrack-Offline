using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Design;
using Game.Player.Level;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Item
{
	[JsonObject(MemberSerialization.OptIn)]
	public class EnhancedItem : ItemData
	{
		[JsonObject(MemberSerialization.OptIn)]
		public class Attrs
		{
			[JsonProperty("enhancement")]
			public EnhancementData enhancement;

			[JsonProperty("eq_extra_attr")]
			public EqExtraAttrDatas eqExtraAttrDatas;

			[JsonProperty("eq_extra_add")]
			public EqExtraAddDatas eqExtraAddDatas;

			[JsonProperty("enchant_attr_alpha")]
			public EqExtraAttrDatas eqEnchantAttrAlpha;

			[JsonProperty("enchant_attr_beta")]
			public EqExtraAttrDatas eqEnchantAttrBeta;

			[JsonProperty("enchant_attr_gamma")]
			public EqExtraAttrDatas eqEnchantAttrGamma;

			[JsonProperty("enchant_attr_delta")]
			public EqExtraAttrDatas eqEnchantAttrDelta;

			[JsonProperty("last_enchant_attr_alpha")]
			public EqExtraAttrDatas eqLastEnchantAttrAlpha;

			[JsonProperty("last_enchant_attr_beta")]
			public EqExtraAttrDatas eqLastEnchantAttrBeta;

			[JsonProperty("last_enchant_attr_gamma")]
			public EqExtraAttrDatas eqLastEnchantAttrGamma;

			[JsonProperty("last_enchant_attr_delta")]
			public EqExtraAttrDatas eqLastEnchantAttrDelta;

			[JsonProperty("enchant_add_alpha")]
			public EqExtraAddDatas eqEnchantAddAlpha;

			[JsonProperty("enchant_add_beta")]
			public EqExtraAddDatas eqEnchantAddBeta;

			[JsonProperty("enchant_add_gamma")]
			public EqExtraAddDatas eqEnchantAddGamma;

			[JsonProperty("enchant_add_delta")]
			public EqExtraAddDatas eqEnchantAddDelta;

			[JsonProperty("last_enchant_add_alpha")]
			public EqExtraAddDatas eqLastEnchantAddAlpha;

			[JsonProperty("last_enchant_add_beta")]
			public EqExtraAddDatas eqLastEnchantAddBeta;

			[JsonProperty("last_enchant_add_gamma")]
			public EqExtraAddDatas eqLastEnchantAddGamma;

			[JsonProperty("last_enchant_add_delta")]
			public EqExtraAddDatas eqLastEnchantAddDelta;

			public Dictionary<int, EqExtraAttrDatas> eqEnchantAttrDatas = new Dictionary<int, EqExtraAttrDatas>();

			public Dictionary<int, EqExtraAttrDatas> eqLastEnchantAttrDatas = new Dictionary<int, EqExtraAttrDatas>();

			public Dictionary<int, EqExtraAddDatas> eqEnchantAddDatas = new Dictionary<int, EqExtraAddDatas>();

			public Dictionary<int, EqExtraAddDatas> eqLastEnchantAddDatas = new Dictionary<int, EqExtraAddDatas>();

			~Attrs()
			{
				eqEnchantAttrDatas.Clear();
				eqEnchantAttrDatas = null;
				eqLastEnchantAttrDatas.Clear();
				eqLastEnchantAttrDatas = null;
				eqEnchantAddDatas.Clear();
				eqEnchantAddDatas = null;
				eqLastEnchantAddDatas.Clear();
				eqLastEnchantAddDatas = null;
				enhancement = null;
				eqExtraAttrDatas = null;
				eqExtraAddDatas = null;
				eqEnchantAttrAlpha = null;
				eqEnchantAttrBeta = null;
				eqEnchantAttrGamma = null;
				eqEnchantAttrDelta = null;
				eqLastEnchantAttrAlpha = null;
				eqLastEnchantAttrBeta = null;
				eqLastEnchantAttrGamma = null;
				eqLastEnchantAttrDelta = null;
				eqEnchantAddAlpha = null;
				eqEnchantAddBeta = null;
				eqEnchantAddGamma = null;
				eqEnchantAddDelta = null;
				eqLastEnchantAddAlpha = null;
				eqLastEnchantAddBeta = null;
				eqLastEnchantAddGamma = null;
				eqLastEnchantAddDelta = null;
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class EnhancementData
		{
			[JsonProperty("equipped_times")]
			public int equippedTimes;

			[JsonProperty("max_equipped_times")]
			public int maxEquippedTimes;

			[JsonProperty("level")]
			public Level level;

			[JsonConstructor]
			public EnhancementData()
			{
			}

			public EnhancementData(int id)
			{
				R_DesignEnhancedItemRow row = RTDesignUtil.EnhancedItemForm.GetRow(id);
				equippedTimes = row.EquippedTimes;
				level = new Level(row.LevelGroup);
			}

			~EnhancementData()
			{
				level = null;
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class EqExtraAttrDatas
		{
			[JsonProperty("attrs")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, EqExtraAttrData> eqExtraAttrData;

			[JsonConstructor]
			public EqExtraAttrDatas()
			{
				eqExtraAttrData = new Dictionary<int, EqExtraAttrData>();
			}

			~EqExtraAttrDatas()
			{
				eqExtraAttrData.Clear();
				eqExtraAttrData = null;
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class EqExtraAttrData
		{
			[JsonProperty("id")]
			public int id;

			[JsonProperty("value_type")]
			public int valueType;

			[JsonProperty("value")]
			public int value;

			[JsonConstructor]
			public EqExtraAttrData()
			{
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class EqExtraAddDatas
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("adds")]
			public Dictionary<int, int> eqExtraAddData;

			[JsonConstructor]
			public EqExtraAddDatas()
			{
				eqExtraAddData = new Dictionary<int, int>();
			}

			~EqExtraAddDatas()
			{
				eqExtraAddData = null;
			}
		}

		private class DummyLevel : Level
		{
			public new int Lv
			{
				get
				{
					return lv;
				}
				set
				{
					lv = value;
				}
			}

			public new int Xp
			{
				get
				{
					return xp;
				}
				set
				{
					xp = value;
				}
			}

			public DummyLevel(int id)
				: base(id)
			{
			}
		}

		[JsonProperty("attrs")]
		protected new Attrs attrs;

		protected ItemStruct _item;

		protected R_DesignItemRow ItemRow => RTDesignUtil.ItemForm.GetRow(base.Id);

		protected R_DesignEnhancedItemRow EnhancedItemRow => RTDesignUtil.EnhancedItemForm.GetRow(EnhancedId);

		protected EnhancementData Enhancement
		{
			get
			{
				if (attrs.enhancement == null)
				{
					Log.Error("item: {0} is not an enhanced item", iid);
					return new EnhancementData(EnhancedId);
				}
				return attrs.enhancement;
			}
		}

		public Level Level => Enhancement.level;

		public int Lv => Level.Lv;

		public int Exp => Level.Xp;

		public int ExpCap => Level.XpCap;

		public int NextItemId => EnhancedItemRow.NextItem;

		public int ProvidedExp => RTDesignUtil.ItemExpForm.SafeGetRow(EnhancedItemRow.ExpGroup, Lv).Exp;

		public bool IsLvMax => EnhancedItemRow.NextItem == 0 && Level.Lv == Level.LvMax;

		public int EquippedTimes => Enhancement.equippedTimes;

		public int MaxEquippedTimes => Enhancement.maxEquippedTimes;

		public int EnhancedId => RTDesignUtil.ItemForm.GetRow(iid).EnhancedItem;

		public int SyntheticUpgradeId => EnhancedItemRow.SyntheticPrice;

		public Dictionary<int, int> SyntheticRequirement => new Dictionary<int, int>(EnhancedItemRow.SyntheticRequirement);

		[JsonConstructor]
		public EnhancedItem()
		{
		}

		public EnhancedItem(int id)
		{
			if (!RTDesignUtil.ItemForm.HasRow(id))
			{
				Log.Error("EnhancedItem must created by item id, {0} is not an item id.", id);
			}
			if (RTDesignUtil.ItemForm.GetRow(id).EnhancedItem == 0)
			{
				Log.Error("item id: {0} is not an EnhancedItem.", id);
			}
			iid = id;
			attrs = new Attrs();
			attrs.enhancement = new EnhancementData(id);
			attrs.eqExtraAttrDatas = new EqExtraAttrDatas();
			attrs.eqExtraAddDatas = new EqExtraAddDatas();
			attrs.eqEnchantAttrDatas = new Dictionary<int, EqExtraAttrDatas>();
			attrs.eqEnchantAddDatas = new Dictionary<int, EqExtraAddDatas>();
			attrs.eqEnchantAttrAlpha = new EqExtraAttrDatas();
			attrs.eqEnchantAttrBeta = new EqExtraAttrDatas();
			attrs.eqEnchantAttrGamma = new EqExtraAttrDatas();
			attrs.eqEnchantAttrDelta = new EqExtraAttrDatas();
			attrs.eqEnchantAddAlpha = new EqExtraAddDatas();
			attrs.eqEnchantAddBeta = new EqExtraAddDatas();
			attrs.eqEnchantAddGamma = new EqExtraAddDatas();
			attrs.eqEnchantAddDelta = new EqExtraAddDatas();
			attrs.eqLastEnchantAttrAlpha = new EqExtraAttrDatas();
			attrs.eqLastEnchantAttrBeta = new EqExtraAttrDatas();
			attrs.eqLastEnchantAttrGamma = new EqExtraAttrDatas();
			attrs.eqLastEnchantAttrDelta = new EqExtraAttrDatas();
			attrs.eqLastEnchantAddAlpha = new EqExtraAddDatas();
			attrs.eqLastEnchantAddBeta = new EqExtraAddDatas();
			attrs.eqLastEnchantAddGamma = new EqExtraAddDatas();
			attrs.eqLastEnchantAddDelta = new EqExtraAddDatas();
		}

		public EnhancedItem(ItemStruct item)
		{
			_item = item;
			capacity = 1;
			iid = item.Id;
			quantity = 1;
			uid = item.UId;
			attrs = new Attrs();
			if (item.Attr == null)
			{
				return;
			}
			if (item.Attr.ContainsKey("enhancement"))
			{
				if (item.Attr["enhancement"].GetType() == typeof(JObject))
				{
					JObject jObject = item.Attr["enhancement"] as JObject;
					attrs.enhancement = jObject.ToObject<EnhancementData>();
				}
				else if (item.Attr["enhancement"].GetType() == typeof(EnhancementData))
				{
					attrs.enhancement = item.Attr["enhancement"] as EnhancementData;
				}
			}
			else
			{
				attrs.enhancement = new EnhancementData(item.Id);
			}
			if (item.Attr.ContainsKey("eq_extra_attr"))
			{
				if (item.Attr["eq_extra_attr"] != null)
				{
					if (item.Attr["eq_extra_attr"].GetType() == typeof(JObject))
					{
						JObject jObject2 = item.Attr["eq_extra_attr"] as JObject;
						attrs.eqExtraAttrDatas = jObject2.ToObject<EqExtraAttrDatas>();
					}
					else if (item.Attr["eq_extra_attr"].GetType() == typeof(EqExtraAttrDatas))
					{
						attrs.eqExtraAttrDatas = item.Attr["eq_extra_attr"] as EqExtraAttrDatas;
					}
				}
				else
				{
					attrs.eqExtraAttrDatas = new EqExtraAttrDatas();
				}
			}
			else
			{
				attrs.eqExtraAttrDatas = new EqExtraAttrDatas();
			}
			if (item.Attr.ContainsKey("eq_extra_add"))
			{
				if (item.Attr["eq_extra_add"] != null)
				{
					if (item.Attr["eq_extra_add"].GetType() == typeof(JObject))
					{
						JObject jObject3 = item.Attr["eq_extra_add"] as JObject;
						attrs.eqExtraAddDatas = jObject3.ToObject<EqExtraAddDatas>();
					}
					else if (item.Attr["eq_extra_add"].GetType() == typeof(EqExtraAddDatas))
					{
						attrs.eqExtraAddDatas = item.Attr["eq_extra_add"] as EqExtraAddDatas;
					}
				}
				else
				{
					attrs.eqExtraAddDatas = new EqExtraAddDatas();
				}
			}
			else
			{
				attrs.eqExtraAddDatas = new EqExtraAddDatas();
			}
			attrs.eqEnchantAttrDatas = SetEnchantParams<EqExtraAttrDatas>(ItemAttr.EQ_ENCHANT_ATTRS, item);
			attrs.eqLastEnchantAttrDatas = SetEnchantParams<EqExtraAttrDatas>(ItemAttr.EQ_LAST_ENCHANT_ATTRS, item);
			attrs.eqEnchantAddDatas = SetEnchantParams<EqExtraAddDatas>(ItemAttr.EQ_ENCHANT_ADDS, item);
			attrs.eqLastEnchantAddDatas = SetEnchantParams<EqExtraAddDatas>(ItemAttr.EQ_LAST_ENCHANT_ADDS, item);
			if (!attrs.eqEnchantAttrDatas.ContainsKey(0))
			{
				attrs.eqEnchantAttrDatas[0] = new EqExtraAttrDatas();
			}
			if (!attrs.eqEnchantAttrDatas.ContainsKey(1))
			{
				attrs.eqEnchantAttrDatas[1] = new EqExtraAttrDatas();
			}
			if (!attrs.eqEnchantAttrDatas.ContainsKey(2))
			{
				attrs.eqEnchantAttrDatas[2] = new EqExtraAttrDatas();
			}
			if (!attrs.eqEnchantAttrDatas.ContainsKey(3))
			{
				attrs.eqEnchantAttrDatas[3] = new EqExtraAttrDatas();
			}
			attrs.eqEnchantAttrAlpha = attrs.eqEnchantAttrDatas[0];
			attrs.eqEnchantAttrBeta = attrs.eqEnchantAttrDatas[1];
			attrs.eqEnchantAttrGamma = attrs.eqEnchantAttrDatas[2];
			attrs.eqEnchantAttrDelta = attrs.eqEnchantAttrDatas[3];
			if (!attrs.eqLastEnchantAttrDatas.ContainsKey(0))
			{
				attrs.eqLastEnchantAttrDatas[0] = new EqExtraAttrDatas();
			}
			if (!attrs.eqLastEnchantAttrDatas.ContainsKey(1))
			{
				attrs.eqLastEnchantAttrDatas[1] = new EqExtraAttrDatas();
			}
			if (!attrs.eqLastEnchantAttrDatas.ContainsKey(2))
			{
				attrs.eqLastEnchantAttrDatas[2] = new EqExtraAttrDatas();
			}
			if (!attrs.eqLastEnchantAttrDatas.ContainsKey(3))
			{
				attrs.eqLastEnchantAttrDatas[3] = new EqExtraAttrDatas();
			}
			attrs.eqLastEnchantAttrAlpha = attrs.eqLastEnchantAttrDatas[0];
			attrs.eqLastEnchantAttrBeta = attrs.eqLastEnchantAttrDatas[1];
			attrs.eqLastEnchantAttrGamma = attrs.eqLastEnchantAttrDatas[2];
			attrs.eqLastEnchantAttrDelta = attrs.eqLastEnchantAttrDatas[3];
			if (!attrs.eqEnchantAddDatas.ContainsKey(0))
			{
				attrs.eqEnchantAddDatas[0] = new EqExtraAddDatas();
			}
			if (!attrs.eqEnchantAddDatas.ContainsKey(1))
			{
				attrs.eqEnchantAddDatas[1] = new EqExtraAddDatas();
			}
			if (!attrs.eqEnchantAddDatas.ContainsKey(2))
			{
				attrs.eqEnchantAddDatas[2] = new EqExtraAddDatas();
			}
			if (!attrs.eqEnchantAddDatas.ContainsKey(3))
			{
				attrs.eqEnchantAddDatas[3] = new EqExtraAddDatas();
			}
			attrs.eqEnchantAddAlpha = attrs.eqEnchantAddDatas[0];
			attrs.eqEnchantAddBeta = attrs.eqEnchantAddDatas[1];
			attrs.eqEnchantAddGamma = attrs.eqEnchantAddDatas[2];
			attrs.eqEnchantAddDelta = attrs.eqEnchantAddDatas[3];
			if (!attrs.eqLastEnchantAddDatas.ContainsKey(0))
			{
				attrs.eqLastEnchantAddDatas[0] = new EqExtraAddDatas();
			}
			if (!attrs.eqLastEnchantAddDatas.ContainsKey(1))
			{
				attrs.eqLastEnchantAddDatas[1] = new EqExtraAddDatas();
			}
			if (!attrs.eqLastEnchantAddDatas.ContainsKey(2))
			{
				attrs.eqLastEnchantAddDatas[2] = new EqExtraAddDatas();
			}
			if (!attrs.eqLastEnchantAddDatas.ContainsKey(3))
			{
				attrs.eqLastEnchantAddDatas[3] = new EqExtraAddDatas();
			}
			attrs.eqLastEnchantAddAlpha = attrs.eqLastEnchantAddDatas[0];
			attrs.eqLastEnchantAddBeta = attrs.eqLastEnchantAddDatas[1];
			attrs.eqLastEnchantAddGamma = attrs.eqLastEnchantAddDatas[2];
			attrs.eqLastEnchantAddDelta = attrs.eqLastEnchantAddDatas[3];
		}

		~EnhancedItem()
		{
			_item = null;
			attrs = null;
		}

		private Dictionary<int, T> SetEnchantParams<T>(string[] keys, ItemStruct item)
		{
			Dictionary<int, T> dictionary = new Dictionary<int, T>();
			for (int i = 0; i < keys.Length; i++)
			{
				string key = keys[i];
				if (item.Attr.ContainsKey(key) && item.Attr[key] != null)
				{
					if (item.Attr[key].GetType() == typeof(JObject))
					{
						JObject jObject = item.Attr[key] as JObject;
						dictionary[i] = jObject.ToObject<T>();
					}
					else if (item.Attr[key].GetType() == typeof(T))
					{
						dictionary[i] = (T)item.Attr[key];
					}
				}
			}
			return dictionary;
		}

		private int TotalXpCap(Level level)
		{
			Dictionary<int, int> xpCapLookup = level.GetXpCapLookup();
			xpCapLookup[level.Lv] = xpCapLookup[level.Lv] - level.Xp;
			int num = 0;
			for (int i = level.Lv; i <= level.LvMax; i++)
			{
				num += xpCapLookup[i];
			}
			return num;
		}

		private List<XpUpLookUp> XpLookup(Level level, int exp, R_DesignEnhancedItemRow enhancedItemRow)
		{
			Dictionary<int, int> xpCapLookup = level.GetXpCapLookup();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			List<XpUpLookUp> list = new List<XpUpLookUp>();
			int newXp;
			int num = level.CalcNewLv(exp, out newXp);
			if (level.Lv == num)
			{
				list.Add(new XpUpLookUp());
				list[0].xpUpRate = (float)Math.Round((double)(newXp - level.Xp) / (double)xpCapLookup[level.Lv], 4);
				list[0].upgradeId = enhancedItemRow.UpgradePrice + (level.Lv - level.LvMin);
				return list;
			}
			dictionary.Add(level.Lv, level.XpRequiredForLevelUp);
			for (int i = level.Lv + 1; i <= num - 1; i++)
			{
				dictionary.Add(i, xpCapLookup[i]);
			}
			dictionary[num] = newXp;
			for (int j = level.Lv; j <= num; j++)
			{
				if (dictionary[j] != 0)
				{
					list.Add(new XpUpLookUp());
					list[list.Count - 1].xpUpRate = (float)Math.Round((double)dictionary[j] / (double)xpCapLookup[j], 4);
					list[list.Count - 1].upgradeId = enhancedItemRow.UpgradePrice + (j - level.LvMin);
				}
			}
			return list;
		}

		public bool SyntheticCheck(List<int> consumedItems)
		{
			Dictionary<int, int> dictionary = NeedSyntheticRecource(consumedItems);
			if (dictionary == null)
			{
				return false;
			}
			if (dictionary.Count != 0)
			{
				return false;
			}
			return true;
		}

		public bool IsSyntheticResource(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return false;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			if (!RTDesignUtil.EnhancedItemForm.HasRow(row.EnhancedItem))
			{
				return false;
			}
			R_DesignEnhancedItemRow row2 = RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem);
			if (!EnhancedItemRow.SyntheticRequirement.ContainsKey(row2.Group))
			{
				return false;
			}
			return true;
		}

		public Dictionary<int, int> NeedSyntheticRecource(List<int> consumedItems)
		{
			if (EnhancedItemRow.SyntheticRequirement == null)
			{
				return null;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>(EnhancedItemRow.SyntheticRequirement);
			for (int i = 0; i < consumedItems.Count; i++)
			{
				if (consumedItems[i] != 0)
				{
					if (!IsSyntheticResource(consumedItems[i]))
					{
						return null;
					}
					R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(consumedItems[i]);
					R_DesignEnhancedItemRow row2 = RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem);
					Dictionary<int, int> dictionary2;
					Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
					int group;
					int key = (group = row2.Group);
					group = dictionary2[group];
					dictionary3[key] = group - 1;
					if (dictionary[row2.Group] == 0)
					{
						dictionary.Remove(row2.Group);
					}
				}
			}
			return dictionary;
		}

		public List<XpUpLookUp> TestExpUp(int exp, out EnhancedItem newEnhancedItem)
		{
			newEnhancedItem = this;
			if (exp == 0)
			{
				return new List<XpUpLookUp>();
			}
			if (EnhancedItemRow.NextItem == 0 && Level.Lv == Level.LvMax)
			{
				return new List<XpUpLookUp>();
			}
			R_DesignEnhancedItemRow enhancedItemRow = EnhancedItemRow;
			R_DesignItemRow r_DesignItemRow = ItemRow;
			List<XpUpLookUp> list = XpLookup(Level, exp, enhancedItemRow);
			int num = TotalXpCap(Level);
			int nextItem = enhancedItemRow.NextItem;
			Level level = Level;
			while (nextItem != 0 && exp > num)
			{
				exp -= num;
				r_DesignItemRow = RTDesignUtil.ItemForm.GetRow(nextItem);
				int enhancedItem = r_DesignItemRow.EnhancedItem;
				enhancedItemRow = RTDesignUtil.EnhancedItemForm.GetRow(enhancedItem);
				level = new Level(enhancedItemRow.LevelGroup);
				num = TotalXpCap(level);
				list.AddRange(XpLookup(level, exp, enhancedItemRow));
				nextItem = enhancedItemRow.NextItem;
			}
			newEnhancedItem = new EnhancedItem(r_DesignItemRow.Id);
			DummyLevel dummyLevel = new DummyLevel(level.Id);
			dummyLevel.Lv = level.CalcNewLv(exp, out var newXp);
			dummyLevel.Xp = newXp;
			newEnhancedItem.Enhancement.level = dummyLevel;
			return list;
		}

		public ItemStruct GetItem()
		{
			if (_item == null)
			{
				_item = new ItemStruct(base.Id);
				_item.UId = base.Uid;
			}
			_item.Attr["enhancement"] = attrs.enhancement;
			_item.Attr["eq_extra_attr"] = attrs.eqExtraAttrDatas;
			_item.Attr["eq_extra_add"] = attrs.eqExtraAddDatas;
			_item.Attr[ItemAttr.EQ_ENCHANT_ATTRS[0]] = attrs.eqEnchantAttrAlpha;
			_item.Attr[ItemAttr.EQ_ENCHANT_ATTRS[1]] = attrs.eqEnchantAttrBeta;
			_item.Attr[ItemAttr.EQ_ENCHANT_ATTRS[2]] = attrs.eqEnchantAttrGamma;
			_item.Attr[ItemAttr.EQ_ENCHANT_ATTRS[3]] = attrs.eqEnchantAttrDelta;
			_item.Attr[ItemAttr.EQ_LAST_ENCHANT_ATTRS[0]] = attrs.eqLastEnchantAttrAlpha;
			_item.Attr[ItemAttr.EQ_LAST_ENCHANT_ATTRS[1]] = attrs.eqLastEnchantAttrBeta;
			_item.Attr[ItemAttr.EQ_LAST_ENCHANT_ATTRS[2]] = attrs.eqLastEnchantAttrGamma;
			_item.Attr[ItemAttr.EQ_LAST_ENCHANT_ATTRS[3]] = attrs.eqLastEnchantAttrDelta;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[0]] = attrs.eqEnchantAddAlpha;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[1]] = attrs.eqEnchantAddBeta;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[2]] = attrs.eqEnchantAddGamma;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[3]] = attrs.eqEnchantAddDelta;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[0]] = attrs.eqLastEnchantAddAlpha;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[1]] = attrs.eqLastEnchantAddBeta;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[2]] = attrs.eqLastEnchantAddGamma;
			_item.Attr[ItemAttr.EQ_ENCHANT_ADDS[3]] = attrs.eqLastEnchantAddDelta;
			return new ItemStruct(_item);
		}
	}
}
