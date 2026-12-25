using System;
using Game.Core.Common;
using Game.Player.Backpack;

namespace Game.Common.Checker
{
	public class BackpackChecker : CheckerHandler
	{
		public override int Type => 4;

		protected override bool OnExecute(CheckerArgs args)
		{
			for (int i = 0; i < args.BackpackArgs.Count; i++)
			{
				if (!CheckBackpack(args.BackpackArgs[i], args.ShowMsg))
				{
					return false;
				}
			}
			return true;
		}

		private bool CheckBackpack(BackpackArgs args, bool showMsg)
		{
			if (SingletonBase<PlayerBackpack>.Instance.IsBackpackFull(args.BackpackTypeId, args.Overflow))
			{
				if (showMsg)
				{
					BR.GSceneMgr.ShowConfirmMsg(args.ContentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				return false;
			}
			return true;
		}
	}
}
