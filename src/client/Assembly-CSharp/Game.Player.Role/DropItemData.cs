using System.Collections.Generic;
using Game.Design;
using Game.Item;

namespace Game.Player.Role
{
	public class DropItemData : CloneableBase
	{
		public List<ItemStruct> Items { get; private set; }

		internal DropItemData(int giftId, int dropId)
		{
			Items = new List<ItemStruct>();
			List<int> list = new List<int>();
			if (RTDesignUtil.GiftboxForm.HasRow(giftId))
			{
				R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(giftId);
				for (int i = 0; i < row.ItemList.Count; i++)
				{
					if (!list.Contains(row.ItemList[i]))
					{
						list.Add(row.ItemList[i]);
					}
				}
			}
			if (RTDesignUtil.ItemDropForm.HasRow(dropId))
			{
				R_DesignItemDropRow row2 = RTDesignUtil.ItemDropForm.GetRow(dropId);
				for (int j = 0; j < row2.Items.Count; j++)
				{
					if (!list.Contains(row2.Items[j]))
					{
						list.Add(row2.Items[j]);
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				Items.Add(new ItemStruct(list[k]));
			}
			Items.Sort(ItemStructComparer);
		}

		private static int ItemStructComparer(ItemStruct x, ItemStruct y)
		{
			if (x.Rarity > y.Rarity)
			{
				return -1;
			}
			if (x.Rarity < y.Rarity)
			{
				return 1;
			}
			if (x.Id > y.Id)
			{
				return 1;
			}
			if (x.Id < y.Id)
			{
				return -1;
			}
			return 0;
		}

		internal static DropItemData Create(R_DesignRoleRow rRow)
		{
			if (!rRow.IsAvailable())
			{
				return null;
			}
			return new DropItemData(rRow.GiftGroup, rRow.DropGroup);
		}
	}
}
