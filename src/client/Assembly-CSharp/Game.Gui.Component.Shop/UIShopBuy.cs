using Game.Design;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UIShopBuy : MonoBehaviour
	{
		[SerializeField]
		private UIItemShop _uiItemShop;

		[SerializeField]
		private UICurrencyShop _uiCurrencyShop;

		public int ShopId;

		public void HideItemShop()
		{
			if (_uiItemShop != null)
			{
				_uiItemShop.Hide();
			}
		}

		public void SetShop(int id)
		{
			int storeType = RTDesignUtil.StoreForm.GetRow(id).StoreType;
			switch ((StoreType)storeType)
			{
			case StoreType.Equipment:
			case StoreType.Orbment:
			case StoreType.Currency:
			case StoreType.GuildPoints:
				_uiCurrencyShop.SetShop(id, (StoreType)storeType);
				_uiCurrencyShop.gameObject.SetGoActive(bActive: true);
				_uiItemShop.gameObject.SetGoActive(bActive: false);
				break;
			case StoreType.ColosseumPoints:
				_uiCurrencyShop.SetShop(id, (StoreType)storeType);
				_uiCurrencyShop.gameObject.SetGoActive(bActive: true);
				_uiItemShop.gameObject.SetGoActive(bActive: false);
				break;
			case StoreType.Item:
				_uiItemShop.SetShop(id);
				_uiItemShop.gameObject.SetGoActive(bActive: true);
				_uiCurrencyShop.gameObject.SetGoActive(bActive: false);
				break;
			}
		}

		public void SetItemPowderShop(int id)
		{
			_uiItemShop.SetShop(id, ShopItemType.Powder);
			_uiItemShop.gameObject.SetGoActive(bActive: true);
			_uiCurrencyShop.gameObject.SetGoActive(bActive: false);
		}
	}
}
