using Game.Common;
using Game.Design;

namespace Game.Item
{
	public static class EnhancedItemUtil
	{
		public static bool CanUpgrade(int itemId)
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
			if (RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).LevelGroup == 0)
			{
				return false;
			}
			if (RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).UpgradePrice == 0)
			{
				return false;
			}
			return true;
		}

		public static bool CanRecreate(int itemId)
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
			return RTDesignUtil.EnhancedItemForm.GetRow(row.EnhancedItem).SyntheticBox != 0;
		}

		public static string GetEnhancedText(int itemId)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemId))
			{
				return string.Empty;
			}
			if (!RTDesignUtil.ItemForm.GetRow(itemId).IsEnhanceItem())
			{
				return string.Empty;
			}
			bool flag = CanUpgrade(itemId);
			bool flag2 = CanRecreate(itemId);
			if (!flag && !flag2)
			{
				return $"[c][FA4468]{CommonUtil.GetText(2000910)}[-][/c]";
			}
			if (!flag)
			{
				return $"[c][FA4468]{CommonUtil.GetText(2000908)}[-][/c]";
			}
			if (!flag2)
			{
				return $"[c][FA4468]{CommonUtil.GetText(2000909)}[-][/c]";
			}
			return string.Empty;
		}
	}
}
