using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UIItemShop : MonoBehaviour
	{
		[SerializeField]
		private UIProductList _uiProductList;

		[SerializeField]
		private UIWidget _uiInfoWidget;

		[SerializeField]
		private UIWidget _uiControlWidget;

		private int _shopId;

		private void Awake()
		{
			_uiProductList.SetShopType(ShopType.BuyByItem);
		}

		public void SetShop(int id, ShopItemType shop = ShopItemType.All)
		{
			_shopId = id;
			_uiProductList.OpenProductList(_shopId, StoreType.Item, shop);
		}

		public void Hide()
		{
			if (_uiInfoWidget != null)
			{
				_uiInfoWidget.alpha = 0f;
			}
			if (_uiControlWidget != null)
			{
				_uiControlWidget.alpha = 0f;
			}
		}
	}
}
