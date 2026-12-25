using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Component.AP
{
	public class UISpendOption : UIOptionBase
	{
		[SerializeField]
		private UIWidget _discountTag;

		private int Count => SingletonBase<PlayerShop>.Instance.BuyApTimes;

		private ApPriceData ApPrice => RTDesignUtil.ProgressivePriceForm.GetApPrice(Count);

		private long Cash => SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);

		protected override Color ValueColor => (ApPrice.Price <= Cash) ? _enoughColor : _notEnoughColor;

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnSetData()
		{
			SetValue(ApPrice.PriceText);
			ShowTag(ApPrice.Discount);
			_useBtn.Active = ApPrice.CanBuy;
		}

		protected override void OnUse()
		{
			if (Cash >= ApPrice.Price)
			{
				ShowAskMsg(56, ApPrice.PriceText, base.Item.Energy.ToString());
			}
			else
			{
				CommonUtil.ShowPrepayMsg(null, null);
			}
		}

		protected override void AskConfirm(UnitSettingOption[] obj)
		{
			if (Cash >= ApPrice.Price)
			{
				SingletonBase<PlayerShop>.Instance.SendBuyApCmd();
			}
		}

		private void ShowTag(bool value)
		{
			if ((bool)_discountTag)
			{
				_discountTag.alpha = (value ? 1 : 0);
			}
		}
	}
}
