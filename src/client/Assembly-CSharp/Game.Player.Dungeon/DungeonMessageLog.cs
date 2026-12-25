using Game.Core.Common;
using Game.Design;
using Game.Player.Currency;

namespace Game.Player.Dungeon
{
	public struct DungeonMessageLog
	{
		public string message;

		public int iconId;

		public DungeonMessageLog(int type, int stringId, params object[] args)
		{
			R_DesignTextForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignTextForm>();
			string format = ((!binForm.HasRow(stringId)) ? string.Empty : binForm.GetRow(stringId).Text);
			object obj = null;
			object arg = null;
			if (args.Length > 0)
			{
				obj = args[0];
			}
			if (args.Length > 1)
			{
				arg = args[1];
			}
			message = string.Empty;
			iconId = 0;
			switch (type)
			{
			case 1:
				message = format;
				break;
			case 2:
				message = string.Format(format, GetItemName((int)obj));
				iconId = GetItemIconId((int)obj);
				break;
			case 3:
				message = string.Format(format, GetItemName((int)obj), arg);
				iconId = GetItemIconId((int)obj);
				break;
			case 4:
				message = string.Format(format, (string)obj);
				break;
			case 5:
				message = string.Format(format, GetRoleName((int)obj), arg);
				break;
			case 6:
				message = string.Format(format, GetCurrencyName((CurrencyType)(int)obj), arg);
				break;
			case 7:
				message = string.Format(format, GetRoleName((int)obj), arg);
				break;
			case 8:
				message = string.Format(format, args);
				break;
			}
		}

		private int GetItemIconId(int itemId)
		{
			R_DesignItemForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignItemForm>();
			return binForm.HasRow(itemId) ? binForm.GetRow(itemId).Icon : 0;
		}

		private string GetItemName(int itemId)
		{
			R_DesignItemForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignItemForm>();
			return (!binForm.HasRow(itemId)) ? string.Empty : binForm.GetRow(itemId).ItemName;
		}

		private string GetCurrencyName(CurrencyType currencyType)
		{
			return CurrencyUtil.GetCurrencyName(currencyType);
		}

		private string GetStatusName(int statusId)
		{
			R_DesignStatusForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignStatusForm>();
			return (!binForm.HasRow(statusId)) ? string.Empty : binForm.GetRow(statusId).Name;
		}

		private string GetRoleName(int roleId)
		{
			R_DesignRoleForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignRoleForm>();
			return (!binForm.HasRow(roleId)) ? string.Empty : binForm.GetRow(roleId).Name;
		}
	}
}
