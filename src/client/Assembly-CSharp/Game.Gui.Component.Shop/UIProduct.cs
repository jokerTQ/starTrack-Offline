using System;
using Game.Core.Common;
using Game.Design;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Res.Atlas;
using Game.Shop;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Shop
{
	public class UIProduct : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _amount;

		[SerializeField]
		private UISprite _costCurrencyIcon;

		[SerializeField]
		private UILabel _miraCost;

		[SerializeField]
		private UILabel _sepithCost;

		[SerializeField]
		private UISprite _sepithIcon;

		[SerializeField]
		private UILabel _soldOut;

		[SerializeField]
		private ProductData _productData;

		private int _buyAmount;

		private int _miraAmount;

		private int _bcAmount;

		private int _guildPointsAmount;

		public ProductData ProductData
		{
			get
			{
				return _productData;
			}
			set
			{
				_productData = value;
				CheckSoldOut();
			}
		}

		public int Amount => _buyAmount;

		public int MiraAmount => _miraAmount;

		public int BCAmount => _bcAmount;

		public int GuildPointsAmount => _guildPointsAmount;

		public void SetProduct(ProductData productData)
		{
			if (productData == null)
			{
				Log.Error("null product!");
			}
			else if (productData.Id != 0)
			{
				_productData = productData.Clone();
				switch (productData.ItemObjType)
				{
				case 3:
				{
					R_DesignRoleRow row2 = RTDesignUtil.RoleForm.GetRow(_productData.ItemId);
					if (!row2.IsAvailable())
					{
						Log.Error("shop item data null:" + _productData.ItemId);
						base.gameObject.SetGoActive(bActive: false);
						return;
					}
					if ((bool)_icon)
					{
						AtlasUtil.LoadAtlas(96, _icon);
					}
					if ((bool)_name)
					{
						_name.text = R_DesignItemRow.GetRarityColorStr(row2.Name, row2.Rarity);
					}
					break;
				}
				case 1:
					if ((bool)_icon)
					{
						AtlasUtil.LoadAtlas(CurrencyUtil.GetCurrencySpriteID((CurrencyType)_productData.ItemId), _icon);
					}
					if ((bool)_name)
					{
						_name.text = CurrencyUtil.GetCurrencyName((CurrencyType)_productData.ItemId);
					}
					break;
				case 0:
				case 2:
				{
					R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(_productData.ItemId);
					if (!row.IsAvailable())
					{
						Log.Error("shop item data null:" + _productData.ItemId);
						base.gameObject.SetGoActive(bActive: false);
						return;
					}
					if ((bool)_icon)
					{
						AtlasUtil.LoadAtlas(row.Icon, _icon);
					}
					if ((bool)_name)
					{
						_name.text = row.ItemName;
					}
					break;
				}
				}
				if ((bool)_name && _productData.ItemCount > 1)
				{
					_name.text = _name.text + "x " + _productData.ItemCount;
				}
				if ((bool)_amount)
				{
					_amount.text = "x 0";
				}
				if ((bool)_miraCost)
				{
					_miraCost.text = "0";
				}
				if ((bool)_sepithCost)
				{
					_sepithCost.text = "0";
				}
				SetCostSepithIcon();
				CheckSoldOut();
				base.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				if ((bool)_icon)
				{
					_icon.spriteName = null;
				}
				if ((bool)_name)
				{
					_name.text = null;
				}
				if ((bool)_amount)
				{
					_amount.text = "x 0";
				}
				if ((bool)_miraCost)
				{
					_miraCost.text = "0";
				}
				if ((bool)_sepithCost)
				{
					_sepithCost.text = "0";
				}
				if ((bool)_sepithIcon)
				{
					_sepithIcon.spriteName = null;
				}
				if ((bool)_soldOut)
				{
					_soldOut.gameObject.SetGoActive(bActive: false);
				}
				base.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetUIAmount(int amount)
		{
			if (amount < 0)
			{
				return;
			}
			if ((bool)_amount)
			{
				_buyAmount = amount;
				_amount.text = "x " + _buyAmount;
			}
			if ((bool)_miraCost)
			{
				float proportion = RTDesignUtil.ShopForm.GetRow(_productData.Id).Proportion;
				int costCurrency = SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, CurrencyType.Mira);
				int costCurrency2 = SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, CurrencyType.Cash);
				int costCurrency3 = SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, CurrencyType.GuildPoints);
				_miraAmount = (int)((float)costCurrency * proportion);
				_bcAmount = (int)((float)costCurrency2 * proportion);
				_guildPointsAmount = (int)((float)costCurrency3 * proportion);
				if (_bcAmount > 0)
				{
					if ((bool)_costCurrencyIcon)
					{
						CurrencyUtil.SetCurrencySprite(CurrencyType.Cash, _costCurrencyIcon);
					}
					_miraCost.text = _bcAmount.ToString();
				}
				else if (_miraAmount > 0)
				{
					if ((bool)_costCurrencyIcon)
					{
						CurrencyUtil.SetCurrencySprite(CurrencyType.Mira, _costCurrencyIcon);
					}
					_miraCost.text = _miraAmount.ToString();
				}
				else if (_guildPointsAmount > 0)
				{
					if ((bool)_costCurrencyIcon)
					{
						CurrencyUtil.SetCurrencySprite(CurrencyType.GuildPoints, _costCurrencyIcon);
					}
					_miraCost.text = _guildPointsAmount.ToString();
				}
			}
			if (!_sepithCost)
			{
				return;
			}
			float proportion2 = RTDesignUtil.ShopForm.GetRow(_productData.Id).Proportion;
			int num = 0;
			Array values = Enum.GetValues(typeof(CurrencyType));
			for (int i = 0; i < values.Length; i++)
			{
				CurrencyType currencyType = (CurrencyType)(int)values.GetValue(i);
				if (currencyType.CompareTo(CurrencyType.SepithEarth) >= 0 && currencyType.CompareTo(CurrencyType.SepithMirage) <= 0 && SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, currencyType) > 0)
				{
					num += SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, currencyType);
				}
			}
			_sepithCost.text = ((int)(proportion2 * (float)num)).ToString();
		}

		public bool CheckSoldOut()
		{
			if ((bool)_soldOut)
			{
				if (_productData.Amount == 0)
				{
					if ((bool)_name)
					{
						_name.color = Color.gray;
					}
					if ((bool)_amount)
					{
						_amount.color = Color.gray;
					}
					if ((bool)_miraCost)
					{
						_miraCost.gameObject.SetGoActive(bActive: false);
					}
					if ((bool)_sepithCost)
					{
						_sepithCost.gameObject.SetGoActive(bActive: false);
					}
					_soldOut.gameObject.SetGoActive(bActive: true);
					return true;
				}
				if ((bool)_name)
				{
					_name.color = Color.white;
				}
				if ((bool)_amount)
				{
					_amount.color = Color.white;
				}
				if ((bool)_miraCost)
				{
					_miraCost.gameObject.SetGoActive(bActive: true);
				}
				if ((bool)_sepithCost)
				{
					_sepithCost.gameObject.SetGoActive(bActive: true);
				}
				_soldOut.gameObject.SetGoActive(bActive: false);
				return false;
			}
			if (_productData.Amount == 0)
			{
				return true;
			}
			return false;
		}

		private void SetCostSepithIcon()
		{
			if (_sepithIcon == null)
			{
				return;
			}
			_sepithIcon.spriteName = null;
			Array values = Enum.GetValues(typeof(CurrencyType));
			for (int i = 0; i < values.Length; i++)
			{
				CurrencyType currencyType = (CurrencyType)(int)values.GetValue(i);
				if (currencyType.CompareTo(CurrencyType.SepithEarth) >= 0 && currencyType.CompareTo(CurrencyType.SepithMirage) <= 0 && SingletonBase<CostHandler>.Instance.GetCostCurrency(_productData.CostId, currencyType) > 0)
				{
					CurrencyUtil.SetCurrencySprite(currencyType, _sepithIcon);
					break;
				}
			}
		}
	}
}
