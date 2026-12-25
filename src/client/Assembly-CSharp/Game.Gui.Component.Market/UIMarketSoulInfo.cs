using System;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Market
{
	[Serializable]
	public class UIMarketSoulInfo
	{
		[SerializeField]
		private UILabel mSoulAmount;

		[SerializeField]
		private GameObject mFrame;

		public void SetSoulInfo(int iid)
		{
			int fullCount = R_DesignRoleShopForm.GetFullCount(iid);
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Soul, iid);
			mSoulAmount.text = $"{itemCount} / {fullCount}";
		}

		public void Show()
		{
			mFrame.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			mFrame.SetGoActive(bActive: false);
		}
	}
}
