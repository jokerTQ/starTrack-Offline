using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;

namespace Game.Player.Orbment
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class Orbment
	{
		[JsonProperty("id")]
		private int _id;

		[JsonProperty("master_quartz_sid")]
		private int _masterQuartzSlotId;

		[JsonProperty("slot_ranks")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _slotRanks;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("slot_quartz_iids")]
		private Dictionary<int, int> _slotQuartzItemIds;

		[JsonProperty("slot_quartz_sids")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _slotQuartzItemSids;

		private R_DesignOrbmentRow _row;

		private Quartz _masterQuartz;

		private Dictionary<int, Quartz> _slotQuartzs;

		private R_DesignOrbmentRow Row
		{
			get
			{
				if (!_row.IsAvailable())
				{
					_row = RTDesignUtil.OrbmentForm.GetRow(Id);
				}
				return _row;
			}
		}

		public int Id => _id;

		public Orbment(int id)
		{
			_id = id;
			_masterQuartz = null;
			_masterQuartzSlotId = 0;
			_slotRanks = new Dictionary<int, int>();
			_slotQuartzs = new Dictionary<int, Quartz>();
			_slotQuartzItemIds = new Dictionary<int, int>();
			_slotQuartzItemSids = new Dictionary<int, int>();
		}

		public bool HasMasterQuartz()
		{
			return _masterQuartz != null;
		}

		public bool HasQuartz(int slot)
		{
			return _slotQuartzs.ContainsKey(slot);
		}

		public bool HasSlotCostOnUnlock(int slot)
		{
			return Row.HasSlotCostOnUnlock(slot);
		}

		public bool HasSlotCostOnUpgrade(int slot)
		{
			int slotRank = GetSlotRank(slot);
			return Row.HasSlotCostOnUpgrade(slot, slotRank);
		}

		public bool HasLink(int link)
		{
			return Row.HasLink(link);
		}

		public Quartz GetMasterQuartz()
		{
			return _masterQuartz;
		}

		public Quartz GetQuartz(int slot)
		{
			return _slotQuartzs[slot];
		}

		public Dictionary<int, Quartz> GetQuartzsLookup()
		{
			Dictionary<int, Quartz> dictionary = new Dictionary<int, Quartz>();
			if (HasMasterQuartz())
			{
				dictionary[0] = GetMasterQuartz();
			}
			using (IEnumerator<KeyValuePair<int, Quartz>> enumerator = IterateSlotQuartzs().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					dictionary[enumerator.Current.Key] = enumerator.Current.Value;
				}
				return dictionary;
			}
		}

		public int GetSlotMaxRank(int slot)
		{
			return Row.GetSlotMaxRank(slot);
		}

		public int GetSlotRank(int slot)
		{
			if (!IsValidSlot(slot))
			{
				return 0;
			}
			int value = 0;
			if (!_slotRanks.TryGetValue(slot, out value))
			{
				return 0;
			}
			return value;
		}

		public ElementType GetSlotElementType(int slot)
		{
			return Row.GetSlotElementType(slot);
		}

		public int GetSlotCostOnUnlock(int slot)
		{
			if (!Row.HasSlotCostOnUnlock(slot))
			{
				throw new OrbmentException(48);
			}
			return Row.GetSlotCostOnUnlock(slot);
		}

		public int GetSlotCostOnUpgrade(int slot)
		{
			int slotRank = GetSlotRank(slot);
			if (!Row.HasSlotCostOnUpgrade(slot, slotRank))
			{
				throw new OrbmentException(48);
			}
			return Row.GetSlotCostOnUpgrade(slot, slotRank);
		}

		public int GetSlotEpOnUnlock(int slot)
		{
			return Row.GetSlotEpOnUnlock(slot);
		}

		public int GetSlotEpOnUpgrade(int slot)
		{
			int slotRank = GetSlotRank(slot);
			return Row.GetSlotEpOnUpgrade(slot, slotRank);
		}

		public int GetSlotEp(int slot)
		{
			return (!IsLockedSlot(slot)) ? OrbmentUtil.GetSlotEp(Id, slot, GetSlotRank(slot)) : 0;
		}

		public int[] GetLink(int link)
		{
			return Row.GetLink(link);
		}

		public Dictionary<int, int> GetElements(int link)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (HasLink(link))
			{
				int[] link2 = GetLink(link);
				foreach (int num in link2)
				{
					Quartz quartz = null;
					if (num == 0 && HasMasterQuartz())
					{
						quartz = GetMasterQuartz();
					}
					else if (HasQuartz(num))
					{
						quartz = GetQuartz(num);
					}
					if (quartz == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, int> element in quartz.Elements)
					{
						if (!dictionary.ContainsKey(element.Key))
						{
							dictionary[element.Key] = 0;
						}
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
						int key;
						int key2 = (key = element.Key);
						key = dictionary2[key];
						dictionary3[key2] = key + element.Value;
					}
				}
			}
			return dictionary;
		}

		public Dictionary<int, Dictionary<int, int>> GetElements()
		{
			Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
			for (int i = 0; i < 4; i++)
			{
				dictionary[i] = GetElements(i);
			}
			return dictionary;
		}

		public List<int> GetSkills()
		{
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < 4; i++)
			{
				Dictionary<int, int> elements = GetElements(i);
				for (int j = 0; j < RTDesignUtil.SkillForm.Arts.Count; j++)
				{
					int num = RTDesignUtil.SkillForm.Arts[j];
					bool flag = true;
					Dictionary<int, int> skillElementsNeed = RTDesignUtil.SkillForm.GetSkillElementsNeed2(num);
					foreach (KeyValuePair<int, int> item in skillElementsNeed)
					{
						int num2 = (elements.ContainsKey(item.Key) ? elements[item.Key] : 0);
						if (item.Value > num2)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						hashSet.Add(num);
					}
				}
			}
			return new List<int>(hashSet);
		}

		public void UnlockSlot(int slot)
		{
			_slotRanks[slot] = 1;
		}

		public void UpgradeSlot(int slot)
		{
			Dictionary<int, int> slotRanks;
			Dictionary<int, int> dictionary = (slotRanks = _slotRanks);
			int key;
			int key2 = (key = slot);
			key = slotRanks[key];
			dictionary[key2] = key + 1;
		}

		public void InsertMasterQuartz(Quartz quartz)
		{
			_masterQuartz = quartz;
		}

		public void InsertQuartz(int slot, Quartz quartz)
		{
			_slotQuartzs[slot] = quartz;
		}

		public Quartz RemoveMasterQuartz()
		{
			Quartz masterQuartz = _masterQuartz;
			if (HasMasterQuartz())
			{
				_masterQuartz = null;
			}
			return masterQuartz;
		}

		public Quartz RemoveQuartz(int slot)
		{
			Quartz result = _slotQuartzs[slot];
			if (HasQuartz(slot))
			{
				_slotQuartzs.Remove(slot);
			}
			return result;
		}

		public bool IsLockedSlot(int slot)
		{
			return GetSlotRank(slot) <= 0;
		}

		public bool IsUnlockableSlot(int slot, bool checkCost)
		{
			try
			{
				TestUnlockSlot(slot, checkCost);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool IsUpgradableSlot(int slot, bool checkCost)
		{
			try
			{
				TestUpgradeSlot(slot, checkCost);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool IsInsertableMasterQuartz(Quartz quartz)
		{
			try
			{
				TestInsertMasterQuartz(quartz);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool IsInsertableQuartz(int slot, Quartz quartz)
		{
			try
			{
				TestInsertQuartz(slot, quartz);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool IsRemovableMasterQuartz()
		{
			try
			{
				TestRemoveMasterQuartz();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool IsRemovableQuartz(int slot)
		{
			try
			{
				TestRemoveQuartz(slot);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public void TestSlot(int slot)
		{
			if (!IsValidSlot(slot))
			{
				throw new OrbmentException(17, slot);
			}
		}

		public void TestUnlockSlot(int slot, bool checkCost = true)
		{
			TestSlot(slot);
			if (!IsLockedSlot(slot))
			{
				throw new OrbmentException(18, slot);
			}
			foreach (int[] item in IterateLinks())
			{
				int num = Array.FindIndex(item, 1, (int s) => s == slot);
				if (num > 1)
				{
					int num2 = item[num - 1];
					if (IsLockedSlot(num2))
					{
						throw new OrbmentException(20, num2);
					}
				}
			}
			if (checkCost)
			{
				int slotCostOnUnlock = GetSlotCostOnUnlock(slot);
				if (!SingletonBase<CostHandler>.Instance.IsCurrencyEnough(slotCostOnUnlock))
				{
					throw new OrbmentException(49);
				}
				if (!SingletonBase<CostHandler>.Instance.IsItemEnough(slotCostOnUnlock))
				{
					throw new OrbmentException(50);
				}
			}
		}

		public void TestUpgradeSlot(int slot, bool checkCost = true)
		{
			TestSlot(slot);
			if (IsLockedSlot(slot))
			{
				throw new OrbmentException(19, slot);
			}
			if (GetSlotRank(slot) >= GetSlotMaxRank(slot))
			{
				throw new OrbmentException(22, slot);
			}
			if (checkCost)
			{
				int slotCostOnUpgrade = GetSlotCostOnUpgrade(slot);
				if (!SingletonBase<CostHandler>.Instance.IsCurrencyEnough(slotCostOnUpgrade))
				{
					throw new OrbmentException(49);
				}
				if (!SingletonBase<CostHandler>.Instance.IsItemEnough(slotCostOnUpgrade))
				{
					throw new OrbmentException(50);
				}
			}
		}

		public void TestInsertMasterQuartz(Quartz quartz)
		{
			if (quartz.Type != QuartzType.Master)
			{
				throw new OrbmentException(32, quartz.Type);
			}
		}

		public void TestInsertQuartz(int slot, Quartz quartz)
		{
			if (IsLockedSlot(slot))
			{
				throw new OrbmentException(19, slot);
			}
			if (quartz.Type != QuartzType.Slot)
			{
				throw new OrbmentException(32);
			}
			ElementType slotElementType = GetSlotElementType(slot);
			if (slotElementType != 0 && slotElementType != quartz.ElementType)
			{
				throw new OrbmentException(33);
			}
			if (GetSlotRank(slot) < quartz.Rank)
			{
				throw new OrbmentException(34);
			}
			if (!quartz.HasGroup())
			{
				return;
			}
			for (int i = 1; i <= 6; i++)
			{
				if (i != slot && HasQuartz(i) && quartz.Group == GetQuartz(i).Group)
				{
					throw new OrbmentException(34, quartz.Group);
				}
			}
		}

		public void TestRemoveMasterQuartz()
		{
			if (!HasMasterQuartz())
			{
				throw new OrbmentException(21, 0);
			}
		}

		public void TestRemoveQuartz(int slot)
		{
			if (!HasQuartz(slot))
			{
				throw new OrbmentException(21, slot);
			}
		}

		public int FindLink(int slot)
		{
			int num = 0;
			foreach (int[] item in IterateLinks())
			{
				if (Array.IndexOf(item, slot) >= 0)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		public IEnumerable<int[]> IterateLinks()
		{
			for (int i = 0; i < 4; i++)
			{
				if (Row.HasLink(i))
				{
					yield return Row.GetLink(i);
				}
			}
		}

		public IEnumerable<KeyValuePair<int, Quartz>> IterateSlotQuartzs()
		{
			for (int i = 1; i <= 6; i++)
			{
				if (HasQuartz(i))
				{
					yield return new KeyValuePair<int, Quartz>(i, GetQuartz(i));
				}
			}
		}

		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
			if (_masterQuartzSlotId > 0)
			{
				Quartz quartzByBackpackSlotId = OrbmentUtil.GetQuartzByBackpackSlotId(ClientBackpackType.Quartz, _masterQuartzSlotId);
				InsertMasterQuartz(quartzByBackpackSlotId);
			}
			using (Dictionary<int, int>.Enumerator enumerator = _slotQuartzItemIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					InsertQuartz(quartz: (!_slotQuartzItemSids.ContainsKey(enumerator.Current.Key) || _slotQuartzItemSids[enumerator.Current.Key] == 0) ? OrbmentUtil.GetQuartzByBackpackSlotId(ClientBackpackType.Quartz, enumerator.Current.Value) : OrbmentUtil.GetQuartzByBackpackItemId(ClientBackpackType.Quartz, enumerator.Current.Value), slot: enumerator.Current.Key);
				}
			}
			_slotQuartzItemIds.Clear();
			_slotQuartzItemSids.Clear();
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}

		private static bool IsValidSlot(int slot)
		{
			return slot >= 1 && slot <= 6;
		}
	}
}
