using Game.Common;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Market;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Market
{
	public class UIMarketItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite mIcon;

		[SerializeField]
		private UISprite mCostIcon;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mAmount;

		[SerializeField]
		private UILabel mCostAmount;

		[SerializeField]
		private UILabel mSoldOutTxt;

		[SerializeField]
		private GameObject mSoldOut;

		[SerializeField]
		private GameObject[] mBgType;

		[SerializeField]
		private UIMarketSoulInfo mSoulInfo;

		private bool isSoldOut = true;

		private MarketItem marketItem;

		public bool IsSoldOut => isSoldOut;

		public void SetInfo(int bgType, MarketItem item)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(item.item_id);
			if (!row.IsAvailable())
			{
				reset();
				Log.Error($"shop item data is null from ID {item.item_id}");
				return;
			}
			marketItem = item;
			mName.text = row.ItemName;
			mAmount.text = $"x {item.item_cnt}";
			AtlasUtil.LoadAtlas(row.Icon, mIcon);
			setCostInfo(item.cost_id, item.buy_limit);
			setSoldOutInfo(bgType);
			setBgType(bgType - 1);
			if (row.Class == 9)
			{
				mSoulInfo.SetSoulInfo(row.Id);
				mSoulInfo.Show();
			}
			else
			{
				mSoulInfo.Hide();
			}
			checkSoldOut();
		}

		public int GetItemID()
		{
			return marketItem.item_id;
		}

		private void setBgType(int type)
		{
			for (int i = 0; i < mBgType.Length; i++)
			{
				if (i == type)
				{
					mBgType[i].SetGoActive(bActive: true);
				}
				else
				{
					mBgType[i].SetGoActive(bActive: false);
				}
			}
		}

		private void setCostInfo(int costId, int amount)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costId);
			if (!row.IsAvailable())
			{
				mCostAmount.gameObject.SetGoActive(bActive: false);
				return;
			}
			bool flag = false;
			for (int i = 0; i < row.CurrType.Length; i++)
			{
				if (row.CurrType[i] != 0)
				{
					CurrencyUtil.SetCurrencySprite((CurrencyType)row.CurrType[0], mCostIcon, LoadAtlasOptions.MakePixelPerfect, 25);
					mCostAmount.text = $"{row.CurrAmount[0]}";
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				AtlasUtil.LoadAtlas(RTDesignUtil.ItemForm.GetRow(row.ItemId[0]).Icon, mCostIcon);
				mCostAmount.text = $"{row.ItemAmount[0]}";
			}
			mCostAmount.gameObject.SetGoActive(bActive: true);
		}

		private void setSoldOutInfo(int type)
		{
			int textId = 4695 + type;
			mSoldOutTxt.text = CommonUtil.GetText(textId);
		}

		private void checkSoldOut()
		{
			if (marketItem.buy_limit > 0)
			{
				isSoldOut = false;
				mName.color = Color.white;
				mAmount.color = Color.white;
			}
			else
			{
				isSoldOut = true;
				mName.color = Color.gray;
				mAmount.color = Color.gray;
			}
			mCostIcon.gameObject.SetGoActive(!isSoldOut);
			mCostAmount.gameObject.SetGoActive(!isSoldOut);
			mSoldOut.SetGoActive(isSoldOut);
		}

		private void reset()
		{
			mIcon.spriteName = string.Empty;
			mCostIcon.spriteName = string.Empty;
			mName.text = string.Empty;
			mAmount.text = "x 0";
			mCostAmount.text = "0";
			mSoldOut.SetGoActive(bActive: true);
		}
	}
}
