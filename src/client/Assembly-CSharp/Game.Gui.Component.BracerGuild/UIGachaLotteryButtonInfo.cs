using Defines;
using Game.Core.Common;
using Game.Player.Gacha;
using Game.Player.Mall;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaLotteryButtonInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel _amount;

		[SerializeField]
		private UILabel _demand;

		[SerializeField]
		private UILabel _demandType;

		[SerializeField]
		private UISprite _demandSprite;

		[SerializeField]
		private UILabel _discount;

		[SerializeField]
		private GameObject _pregachaTitle;

		[SerializeField]
		private UILabel _pregachaAmount;

		[SerializeField]
		private GameObject _pregachaSymbol;

		[SerializeField]
		private GameObject _paidBC;

		public bool IsDailyGacha;

		public void SetInfo(int amount, int demand, string demandType, int discount, int pregachaVersion)
		{
			if (_amount != null)
			{
				_amount.text = amount.ToString();
			}
			if (_demand != null)
			{
				_demand.text = demand.ToString();
				SingletonBase<PlayerGacha>.Instance.LastGachaBoxDemand = demand;
			}
			if (_demandType != null)
			{
				_demandType.text = demandType;
			}
			if (_discount != null)
			{
				_discount.text = discount.ToString();
			}
			if ((bool)_pregachaTitle)
			{
				_pregachaTitle.gameObject.SetGoActive(bActive: false);
				if (pregachaVersion != 0)
				{
					_pregachaTitle.gameObject.SetGoActive(bActive: true);
					_pregachaAmount.text = amount.ToString();
				}
			}
		}

		public void SetIcon(int id, CurrencyType currencyType = CurrencyType.BC)
		{
			if (_pregachaSymbol != null)
			{
				_pregachaSymbol.SetGoActive(currencyType == CurrencyType.Money && BR.Lang != E_Lang.Cn);
			}
			if (_demandSprite != null)
			{
				SingletonBase<PlayerGacha>.Instance.LastGachaBoxDemandIconId = id;
				AtlasUtil.LoadAtlas(id, _demandSprite, LoadAtlasOptions.MakePixelPerfect);
				_demandSprite.gameObject.SetGoActive(currencyType != 0 || BR.Lang == E_Lang.Cn);
			}
			if (_paidBC != null)
			{
				_paidBC.SetGoActive(currencyType == CurrencyType.BC_Real);
			}
		}
	}
}
