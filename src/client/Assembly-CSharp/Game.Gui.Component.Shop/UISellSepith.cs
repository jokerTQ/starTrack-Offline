using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UISellSepith : MonoBehaviour
	{
		[SerializeField]
		private UILabel _now;

		[SerializeField]
		private UILabel _sell;

		[SerializeField]
		private UILabel _mira;

		public SellSepithInfo SellSepithInfo;

		public void SetSepith(SellSepithInfo sellSepithInfo)
		{
			if (sellSepithInfo == null)
			{
				Log.Error("null sepith!");
			}
			else if (sellSepithInfo.productId != 0)
			{
				SellSepithInfo = sellSepithInfo.Clone();
				_now.text = sellSepithInfo.now.ToString();
				_sell.text = sellSepithInfo.sell.ToString();
				_mira.text = sellSepithInfo.mira.ToString();
				base.gameObject.SetGoActive(bActive: true);
			}
		}
	}
}
