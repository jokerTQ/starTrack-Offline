using System;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;

namespace Game.Common.Checker
{
	public class ItemChecker : CheckerHandler
	{
		public override int Type => 2;

		protected override bool OnExecute(CheckerArgs args)
		{
			for (int i = 0; i < args.ItemArgs.Count; i++)
			{
				if (!CheckItem(args.ItemArgs[i], args.ShowMsg))
				{
					return false;
				}
			}
			return true;
		}

		private bool CheckItem(ItemArgs args, bool showMsg)
		{
			if (SingletonBase<PlayerBackpack>.Instance.GetItemCount(args.ItemId) < args.Amount)
			{
				if (showMsg)
				{
					ShowMsg(args);
				}
				return false;
			}
			return true;
		}

		private void ShowMsg(ItemArgs args)
		{
			if (args.ItemContentID > 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(args.ItemContentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(args.ItemId);
			BR.GSceneMgr.ShowConfirmMsg(2001303, null, UnitSettingOption.TextFormatParam(row.ItemName2, args.Amount.ToString()));
		}
	}
}
