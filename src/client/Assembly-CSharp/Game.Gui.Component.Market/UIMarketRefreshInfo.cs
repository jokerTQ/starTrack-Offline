using System;
using Game.Core.Common;
using Game.Player.Backpack;
using Game.Player.Market;
using UnityEngine;

namespace Game.Gui.Component.Market
{
	[Serializable]
	public class UIMarketRefreshInfo
	{
		[SerializeField]
		private UILabel mCost;

		[SerializeField]
		private UILabel mRefreshCount;

		[SerializeField]
		private GameObject mIconBC;

		[SerializeField]
		private GameObject mIconToken;

		public void SetInfo(uint mid, int rid, int rcount)
		{
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, rid);
			if (itemCount > 0)
			{
				mCost.text = "1";
				mRefreshCount.text = $"更新({itemCount})";
				mIconBC.SetGoActive(bActive: false);
				mIconToken.SetGoActive(bActive: true);
			}
			else
			{
				mCost.text = SingletonBase<PlayerMarket>.FInstanced.GetRefreshPrice(mid).ToString();
				mRefreshCount.text = $"更新({rcount})";
				mIconBC.SetGoActive(bActive: true);
				mIconToken.SetGoActive(bActive: false);
			}
		}
	}
}
