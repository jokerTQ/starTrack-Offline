using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBCInfo : PanelBase
	{
		[SerializeField]
		private UILabel _virtualBC;

		[SerializeField]
		private UILabel _realBC;

		[SerializeField]
		private UILabel _totalBC;

		[SerializeField]
		private UIButton _buyBtn;

		[SerializeField]
		private GameObject _maskCollider;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			if ((bool)_buyBtn)
			{
				UIEventListener.Get(_buyBtn.gameObject).onClick = OnBuyClick;
			}
			if ((bool)_maskCollider)
			{
				UIEventListener.Get(_maskCollider.gameObject).onClick = OnMaskClick;
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			UpdateBC();
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBCChange);
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBCChange);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnBuyClick(GameObject go)
		{
			Close();
			CommonUtil.LaunchMall();
		}

		private void OnMaskClick(GameObject go)
		{
			Close();
		}

		private void UpdateBC()
		{
			if ((bool)_virtualBC)
			{
				_virtualBC.text = SingletonBase<PlayerCurrency>.Instance.AmountFree(CurrencyType.Cash).ToString();
			}
			if ((bool)_realBC)
			{
				_realBC.text = SingletonBase<PlayerCurrency>.Instance.AmountCash(CurrencyType.Cash).ToString();
			}
			if ((bool)_totalBC)
			{
				_totalBC.text = SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash).ToString();
			}
		}

		private void OnBCChange(CurrencyEvent e)
		{
			CurrencyBalanceChangedEventArgs currencyBalanceChangedEventArgs = (CurrencyBalanceChangedEventArgs)e.EventArgs;
			if (currencyBalanceChangedEventArgs.Type == CurrencyType.Cash)
			{
				UpdateBC();
			}
		}

		private void Close()
		{
			BR.GCorePanelMgr.ClosePanel("panel_bc_info");
		}
	}
}
