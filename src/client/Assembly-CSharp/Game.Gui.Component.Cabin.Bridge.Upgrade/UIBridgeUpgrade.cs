using System;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Upgrade
{
	public class UIBridgeUpgrade : UICabinTabContent
	{
		[SerializeField]
		private UIBridgeUpgradeInfo uiInfo;

		[SerializeField]
		private UIBridgeUpgradePrice uiPrice;

		public void Init()
		{
			InitBase();
			uiInfo.Init();
			uiPrice.Init();
			uiInfo.AddOnClickUpgradeBtnCB(uiPrice.Show);
		}

		public override void Show()
		{
			base.Show();
			uiInfo.Show();
			uiPrice.Hide();
		}

		public override bool Hide()
		{
			if (uiPrice.IsShowing)
			{
				uiPrice.Hide();
				uiInfo.Show();
				return false;
			}
			return base.Hide();
		}

		public override void Refresh()
		{
			uiInfo.SetContent(null);
			uiPrice.SetContent(null);
		}

		public void HideAllSubUI()
		{
			uiInfo.Hide();
			uiPrice.Hide();
		}

		public void AddOnClickUpgradeShipBtnCB(Action callback)
		{
			uiPrice.AddOnClickUpgradeBtnCB(callback);
		}

		private void ShowPriceUI()
		{
			uiPrice.Show();
		}
	}
}
