using Game.Common;
using Game.Player.Currency;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UICurrencyShop : MonoBehaviour
	{
		[SerializeField]
		private UIProductList _uiProductList;

		[SerializeField]
		private GameObject _infoSepith;

		[SerializeField]
		private UILabel _infoCurrencyTitle;

		[SerializeField]
		private UISprite _infoCurrencyIcon;

		private int _shopId;

		private void Awake()
		{
			_uiProductList.SetShopType(ShopType.BuyByCurrency);
		}

		public void SetShop(int id, StoreType storeType)
		{
			_shopId = id;
			switch (storeType)
			{
			case StoreType.Currency:
				_infoSepith.SetGoActive(bActive: true);
				_infoCurrencyTitle.text = CommonUtil.GetText(1382);
				CurrencyUtil.SetCurrencySprite(CurrencyType.Mira, _infoCurrencyIcon);
				break;
			case StoreType.GuildPoints:
				_infoSepith.SetGoActive(bActive: false);
				_infoCurrencyTitle.text = CommonUtil.GetText(1383);
				CurrencyUtil.SetCurrencySprite(CurrencyType.GuildPoints, _infoCurrencyIcon);
				break;
			case StoreType.ColosseumPoints:
				_infoSepith.SetGoActive(bActive: false);
				_infoCurrencyTitle.text = CommonUtil.GetText(1385);
				CurrencyUtil.SetCurrencySprite(CurrencyType.ColosseumPoints, _infoCurrencyIcon);
				break;
			}
			_uiProductList.OpenProductList(_shopId, storeType, ShopItemType.All);
		}
	}
}
