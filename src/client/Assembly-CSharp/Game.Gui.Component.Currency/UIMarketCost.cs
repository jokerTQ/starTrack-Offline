using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Currency
{
	public class UIMarketCost : UICurrencyCost
	{
		[SerializeField]
		private UILabel mCashCount;

		[SerializeField]
		private UILabel mCashCost;

		[SerializeField]
		private UILabel mTokenCount;

		[SerializeField]
		private UILabel mTokenCost;

		[SerializeField]
		private UISprite mTokenIcon;

		private int mTokenID;

		private void Awake()
		{
			Reset();
		}

		private void OnEnable()
		{
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnStorageChange);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnStorageChange);
			}
		}

		public void SetTokenInfo(int tokenID)
		{
			if (tokenID == 0)
			{
				mTokenIcon.transform.parent.gameObject.SetGoActive(bActive: false);
				return;
			}
			mTokenIcon.transform.parent.gameObject.SetGoActive(bActive: true);
			mTokenID = tokenID;
			setTokenIcon();
			setTokenAmount();
		}

		private void setTokenIcon()
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(mTokenID);
			if (!row.IsAvailable())
			{
				mTokenIcon.gameObject.SetGoActive(bActive: false);
				return;
			}
			mTokenIcon.gameObject.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(row.Icon, mTokenIcon);
		}

		private void setTokenAmount()
		{
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, mTokenID);
			mTokenCount.text = itemCount.ToString();
		}

		private void setCashAmount()
		{
			int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
			mCashCount.text = num.ToString();
		}

		private void setLabelColor(int amount, int cost, UILabel label)
		{
			if (ChangeColor)
			{
				if (amount >= cost)
				{
					label.color = _colorGreen;
				}
				else
				{
					label.color = _colorRed;
				}
				if (amount == 0)
				{
					label.color = DefaultColor;
				}
				label.gameObject.SetGoActive(bActive: true);
			}
		}

		public void UpdateCash()
		{
			setCashAmount();
			SetCashCost(0);
		}

		public void UpdateToken()
		{
			setTokenAmount();
			SetTokenCost(mTokenID, 0);
		}

		public new void Reset()
		{
			base.Reset();
			resetCash();
			resetToken();
			OnBalanceChange(null);
		}

		public void OnStorageChange(BackpackEvent evt)
		{
			UpdateToken();
		}

		public new void OnBalanceChange(CurrencyEvent evt)
		{
			UpdateCash();
			base.OnBalanceChange(evt);
		}

		public new void SetCostInfo(int costID)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costID);
			if (!row.IsAvailable())
			{
				return;
			}
			Reset();
			bool flag = false;
			for (int i = 0; i < row.CurrType.Length; i++)
			{
				if (row.CurrType[i] != 0)
				{
					if (row.CurrType[i] == 1)
					{
						SetCashCost(row.CurrAmount[0]);
					}
					else
					{
						SetCostInfo(row);
					}
					flag = true;
				}
			}
			if (!flag)
			{
				SetTokenCost(row.ItemId[0], row.ItemAmount[0]);
			}
		}

		public void SetCashCost(int cost)
		{
			mCashCost.text = "( " + cost + " )";
			int amount = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
			setLabelColor(amount, cost, mCashCost);
		}

		public void resetCash()
		{
			mCashCount.text = "0";
			mCashCost.text = "( 0 )";
			mCashCost.color = DefaultColor;
			mCashCost.gameObject.SetGoActive(bActive: true);
		}

		public void SetTokenCost(int tokenID, int cost)
		{
			if (tokenID != mTokenID)
			{
				SetTokenInfo(tokenID);
			}
			mTokenCost.text = "( " + cost + " )";
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, mTokenID);
			setLabelColor(itemCount, cost, mTokenCost);
		}

		public void resetToken()
		{
			mTokenCount.text = "0";
			mTokenCost.text = "( 0 )";
			mTokenCost.color = DefaultColor;
			mTokenCost.gameObject.SetGoActive(bActive: true);
		}
	}
}
