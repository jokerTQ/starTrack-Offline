using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Shop;
using Game.Player.Exploration;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public sealed class SubPanelOrbmentSellSepith : MonoBehaviour
	{
		[SerializeField]
		private UISellSepithList _uiSellSepithList;

		[SerializeField]
		private UILabel _hintEmpty;

		private bool uiDisplay;

		private void Update()
		{
			if (!uiDisplay && base.isActiveAndEnabled)
			{
				OpenSellSepith();
				_hintEmpty.text = string.Empty;
				uiDisplay = true;
			}
		}

		private void OnDisable()
		{
			uiDisplay = false;
		}

		private void OpenSellSepith()
		{
			int num = 1;
			int lastCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			if (RTDesignUtil.StoreForm.ShopIds.ContainsKey(lastCityID) && RTDesignUtil.StoreForm.ShopIds[lastCityID].ContainsKey(2))
			{
				num = RTDesignUtil.StoreForm.ShopIds[lastCityID][2];
				_uiSellSepithList.OpenSellSepithList(num);
			}
		}
	}
}
