using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using Game.Design;
using Game.Item;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Player.Orbment
{
	public static class OrbmentUtil
	{
		public static Orbment CreateOrbment(int orbmentId)
		{
			Orbment orbment = new Orbment(orbmentId);
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(orbmentId);
			foreach (int[] item in orbment.IterateLinks())
			{
				foreach (int num in item)
				{
					if (num == 0)
					{
						continue;
					}
					int slotDefaultRank = row.GetSlotDefaultRank(num);
					while (orbment.GetSlotRank(num) < slotDefaultRank)
					{
						if (orbment.IsLockedSlot(num))
						{
							orbment.TestUnlockSlot(num, checkCost: false);
							orbment.UnlockSlot(num);
						}
						else
						{
							orbment.TestUpgradeSlot(num, checkCost: false);
							orbment.UpgradeSlot(num);
						}
					}
				}
			}
			for (int j = 0; j <= 6; j++)
			{
				if (j == 0)
				{
					if (row.HasDefaultMasterQuartz())
					{
						Quartz quartz = new Quartz(row.GetDefaultMasterQuartz());
						orbment.TestInsertMasterQuartz(quartz);
						orbment.TestInsertMasterQuartz(quartz);
					}
				}
				else if (row.HasSlotDefaultQuartz(j))
				{
					Quartz quartz2 = new Quartz(row.GetSlotDefaultQuartz(j));
					orbment.TestInsertQuartz(j, quartz2);
					orbment.InsertQuartz(j, quartz2);
				}
			}
			return orbment;
		}

		public static Orbment CreateOrbment(int orbmentId, int[] orbmentSlotLv, int[] quartzID)
		{
			Orbment orbment = new Orbment(orbmentId);
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(orbmentId);
			foreach (int[] item in orbment.IterateLinks())
			{
				foreach (int num in item)
				{
					if (num == 0)
					{
						continue;
					}
					int slotDefaultRank = row.GetSlotDefaultRank(num);
					while (orbment.GetSlotRank(num) < slotDefaultRank)
					{
						if (orbment.IsLockedSlot(num))
						{
							orbment.TestUnlockSlot(num, checkCost: false);
							orbment.UnlockSlot(num);
						}
						else
						{
							orbment.TestUpgradeSlot(num, checkCost: false);
							orbment.UpgradeSlot(num);
						}
					}
				}
			}
			for (int j = 0; j < quartzID.Length; j++)
			{
				int num2 = orbmentSlotLv[j];
				while (orbment.GetSlotRank(j) < num2)
				{
					if (orbment.IsLockedSlot(j))
					{
						orbment.UnlockSlot(j);
					}
					else
					{
						orbment.UpgradeSlot(j);
					}
				}
				Quartz quartz = new Quartz(quartzID[j]);
				if (quartzID[j] != 0)
				{
					if (j == 0)
					{
						orbment.InsertMasterQuartz(quartz);
					}
					else
					{
						orbment.InsertQuartz(j, quartz);
					}
				}
			}
			return orbment;
		}

		public static int GetOrbmentMaxEp(int orbmentId)
		{
			int num = 0;
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(orbmentId);
			for (int i = 1; i <= 6; i++)
			{
				num += GetSlotEp(orbmentId, i, row.GetSlotMaxRank(i));
			}
			return num;
		}

		public static int GetSlotEp(int orbmentId, int slot, int slotRank)
		{
			int num = 0;
			R_DesignOrbmentRow row = RTDesignUtil.OrbmentForm.GetRow(orbmentId);
			for (int i = 1; i <= slotRank; i++)
			{
				num = ((i != 1) ? (num + row.GetSlotEpOnUpgrade(slot, i - 1)) : (num + row.GetSlotEpOnUnlock(slot)));
			}
			return num;
		}

		public static int GetQuartzId(int itemId)
		{
			return RTDesignUtil.ItemForm.GetRow(itemId).Param1;
		}

		public static List<Quartz> GetQuartzsByType(QuartzType type)
		{
			List<ItemStruct> list = null;
			switch (type)
			{
			case QuartzType.Master:
				list = SingletonBase<PlayerBackpack>.Instance.BpMasterQuartzList;
				break;
			case QuartzType.Slot:
				list = SingletonBase<PlayerBackpack>.Instance.BpNormalQuartzList;
				break;
			default:
				list = new List<ItemStruct>();
				break;
			}
			List<Quartz> list2 = new List<Quartz>();
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(new Quartz(list[i]));
			}
			return list2;
		}

		public static List<Quartz> GetMergedQuartzsByType(QuartzType type)
		{
			List<Quartz> quartzsByType = GetQuartzsByType(type);
			if (type != QuartzType.Slot)
			{
				return quartzsByType;
			}
			Dictionary<int, Quartz> dictionary = new Dictionary<int, Quartz>();
			for (int i = 0; i < quartzsByType.Count; i++)
			{
				Quartz quartz = quartzsByType[i];
				if (!dictionary.ContainsKey(quartz.Id))
				{
					dictionary[quartz.Id] = quartz;
				}
				else
				{
					dictionary[quartz.Id].Item.Amount += quartz.Item.Amount;
				}
			}
			return dictionary.Values.ToList();
		}

		public static Quartz GetQuartzByBackpackItemId(ClientBackpackType cbpType, int itemId)
		{
			ItemStruct itemByItemId = SingletonBase<PlayerBackpack>.Instance.GetItemByItemId(cbpType, itemId);
			return (itemByItemId == null) ? null : new Quartz(itemByItemId);
		}

		public static Quartz GetQuartzByBackpackSlotId(ClientBackpackType cbpType, int slotId)
		{
			ItemStruct itemBySlotId = SingletonBase<PlayerBackpack>.Instance.GetItemBySlotId(cbpType, slotId);
			return (itemBySlotId == null) ? null : new Quartz(itemBySlotId);
		}

		public static Quartz GetNextRankQuartz(Quartz quartz)
		{
			Quartz result = null;
			R_DesignQuartzRow row = RTDesignUtil.QuartzForm.GetRow(quartz.Id);
			if (row.HasRankOnUpgrade() && RTDesignUtil.ItemForm.HasRow(row.RankOnUpgrade))
			{
				result = new Quartz(row.RankOnUpgrade);
			}
			return result;
		}

		public static bool HasNextRankQuartz(Quartz quartz)
		{
			return RTDesignUtil.QuartzForm.GetRow(quartz.Id).HasRankOnUpgrade();
		}

		public static bool IsValidLink(int[] link)
		{
			if (link.Length == 0 || link.Length > 7)
			{
				return false;
			}
			if (link[0] != 0)
			{
				return false;
			}
			int slot = link[0];
			for (int i = 1; i < link.Length; i++)
			{
				int num = link[i];
				if (num < 0 || num > 6)
				{
					return false;
				}
				if (!IsAdjacentSlots(slot, num))
				{
					return false;
				}
				slot = num;
			}
			return true;
		}

		public static bool IsAdjacentSlots(int slot1, int slot2)
		{
			if (Mathf.Abs(slot1 - slot2) == 1)
			{
				return true;
			}
			if (slot1 == 0 || slot2 == 0)
			{
				return true;
			}
			if (slot1 != 1 && slot1 != 6)
			{
				return false;
			}
			if (slot2 != 1 && slot2 != 6)
			{
				return false;
			}
			return true;
		}

		public static bool IsQuartz(int itemId)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemId);
			return row.Class == 7 || row.Class == 6 || row.Class == 15;
		}

		public static int GetMinLv(int quartzIid)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(quartzIid);
			if (row.Class != 15)
			{
				return 0;
			}
			R_DesignEnhancedItemRow row2 = RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem);
			return RTDesignUtil.LevelForm.GetRow(row2.LevelGroup).LvMin;
		}
	}
}
