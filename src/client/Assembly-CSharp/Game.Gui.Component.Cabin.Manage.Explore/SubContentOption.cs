using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class SubContentOption : SubContentBase
	{
		[SerializeField]
		private UIToggle miraToggle;

		[SerializeField]
		private UIToggle itemToggle;

		[SerializeField]
		private UILabel miraCountLabel;

		[SerializeField]
		private UILabel itemNameLabel;

		[SerializeField]
		private UILabel itemCountLabel;

		public bool IsTogglingMira => miraToggle.value;

		public bool IsTogglingItem => itemToggle.value;

		public void CbOnChangeStage(R_DesignExpeditionRow stageRow)
		{
			miraToggle.Set(state: false);
			itemToggle.Set(state: false);
			miraCountLabel.text = $"x{stageRow.costMiraCount}";
			int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira);
			if (num < stageRow.costMiraCount)
			{
				miraCountLabel.color = Color.red;
				miraToggle.enabled = false;
			}
			else
			{
				miraCountLabel.color = Color.green;
				miraToggle.enabled = true;
			}
			if (!RTDesignUtil.ItemForm.HasRow(stageRow.costItemID))
			{
				Log.Warn("designItemForm.HasRow = false. costItemID : " + stageRow.costItemID);
				return;
			}
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(stageRow.costItemID);
			itemNameLabel.text = row.ItemName;
			itemCountLabel.text = $"x{stageRow.costItemCount}";
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(stageRow.costItemID);
			if (itemCount < stageRow.costItemCount)
			{
				itemCountLabel.color = Color.red;
				itemToggle.enabled = false;
			}
			else
			{
				itemCountLabel.color = Color.green;
				itemToggle.enabled = true;
			}
		}
	}
}
