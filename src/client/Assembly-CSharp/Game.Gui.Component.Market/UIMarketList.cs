using System;
using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Currency;
using Game.Gui.Component.Orbment.Common;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Market;
using Game.Player.Orbment;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Market
{
	public class UIMarketList : MonoBehaviour
	{
		[SerializeField]
		private UILabel mItemHint;

		[SerializeField]
		private UILabel mOwnNumber;

		[SerializeField]
		private UILabel mEqNumber;

		[SerializeField]
		private UILabel mLeftTimeTxt;

		[SerializeField]
		private UIButton mBtnBuy;

		[SerializeField]
		private UIButton mBtnRefresh;

		[SerializeField]
		private UIMarketCost uiMarketCost;

		[SerializeField]
		private UIMarketItem[] mMarketItems;

		[SerializeField]
		private UIQuartzHint uiQuartzHint;

		[SerializeField]
		private UIMarketRefreshInfo uiRefreshInfo;

		[SerializeField]
		private UICustomGrid mGrid;

		[SerializeField]
		private UICustomScrollView mScrollView;

		private uint mMarketID;

		private int mTokenID;

		private int mSelectIdx = -1;

		private int mRefreshID = 6;

		private int mRefreshCount;

		private int mLeftTime;

		private bool mTimeFlag;

		private List<MarketItem> mMarketCommodities;

		private int ambit_A;

		private int ambit_B;

		private UICustomScrollViewItem _nowClickItem;

		public uint MarketID
		{
			get
			{
				return mMarketID;
			}
			set
			{
				mMarketID = value;
			}
		}

		public int TokenID
		{
			get
			{
				return mTokenID;
			}
			set
			{
				mTokenID = value;
			}
		}

		private void Awake()
		{
			UIEventListener.Get(mBtnBuy.gameObject).onClick = onClick_Buy;
			UIEventListener.Get(mBtnRefresh.gameObject).onClick = onClick_Refresh;
			for (int i = 0; i < mMarketItems.Length; i++)
			{
				try
				{
					UIEventListener.Get(mMarketItems[i].gameObject).onClick = onClick_Item;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message + ex.StackTrace, this);
				}
			}
			mGrid.onDragChangeItem = onGridDragChange;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerMarket>.Instance.Event.AddNotExistListener(3, OnUpdate_Bought);
			SingletonBase<PlayerMarket>.Instance.Event.AddNotExistListener(1, OnUpdate_Refresh);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateUI);
		}

		private void OnDisable()
		{
			SingletonBase<PlayerMarket>.FInstanced.Event.RemoveExistListener(3, OnUpdate_Bought);
			SingletonBase<PlayerMarket>.FInstanced.Event.RemoveExistListener(1, OnUpdate_Refresh);
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateUI);
			if (IsInvoking("updateLeftTime"))
			{
				CancelInvoke("updateLeftTime");
			}
			ResetHint();
			uiQuartzHint.Reset();
			setOwnItem();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerMarket>.FInstanced.Event.RemoveExistListener(3, OnUpdate_Bought);
				SingletonBase<PlayerMarket>.FInstanced.Event.RemoveExistListener(1, OnUpdate_Refresh);
			}
			if (IsInvoking("updateLeftTime"))
			{
				CancelInvoke("updateLeftTime");
			}
		}

		public void Init()
		{
			reset();
			getMarketData();
			if (mMarketCommodities == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			MarketItem marketItem = null;
			while (num2 < mMarketItems.Length && num < mMarketCommodities.Count)
			{
				marketItem = mMarketCommodities[num];
				if (settingItem(num2, marketItem, mMarketItems[num2]))
				{
					num2++;
				}
				num++;
			}
			onRefresh_RCount();
			checkCanBuy();
			uiMarketCost.SetTokenInfo(mTokenID);
			uiQuartzHint.Reset();
			mScrollView.movement = UICustomScrollView.Movement.Vertical;
			mScrollView.RealItemNum = mMarketCommodities.Count;
			mScrollView.ResetPosition();
			mGrid.Reposition();
		}

		public void OnUpdate_Refresh(MarketEvent evt)
		{
			if (SingletonBase<PlayerMarket>.FInstanced.MarketDatas.ContainsKey(MarketID))
			{
				Init();
				if (!IsInvoking("updateLeftTime"))
				{
					InvokeRepeating("updateLeftTime", 0f, 30f);
				}
			}
			else
			{
				reset();
				if (IsInvoking("updateLeftTime"))
				{
					CancelInvoke("updateLeftTime");
				}
			}
		}

		public void OnUpdate_Bought(MarketEvent evt)
		{
			reset();
			if (SingletonBase<PlayerMarket>.FInstanced.MarketDatas.ContainsKey(MarketID))
			{
				getMarketData();
				onRefresh_ItemList();
				onRefresh_RCount();
				checkCanBuy();
			}
		}

		private bool settingItem(int index, MarketItem _good, UIMarketItem _item)
		{
			if (_good == null)
			{
				Log.Error("Market Item is Null");
				return false;
			}
			if (_good.item_id == 0)
			{
				Log.Error($"Item ID is {_good.item_id}");
				return false;
			}
			if (_good.cost_id == 0)
			{
				Log.Error($"Cost ID is {_good.cost_id}");
				return false;
			}
			int num = 0;
			num = ((index < ambit_A) ? 1 : ((index < ambit_B) ? 2 : 0));
			_item.SetInfo(num, _good);
			_item.gameObject.SetGoActive(bActive: true);
			return true;
		}

		private bool onGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= mMarketCommodities.Count)
			{
				return false;
			}
			UIMarketItem component = scrollViewItem.gameObject.GetComponent<UIMarketItem>();
			return settingItem(idx, mMarketCommodities[idx], component);
		}

		private void getMarketData()
		{
			mRefreshCount = 0;
			mMarketCommodities = null;
			if (SingletonBase<PlayerMarket>.FInstanced.MarketDatas.ContainsKey(MarketID))
			{
				MarketShop marketShop = SingletonBase<PlayerMarket>.FInstanced.MarketDatas[MarketID];
				mMarketCommodities = marketShop.m_Aitems.Values.ToList();
				mMarketCommodities.AddRange(marketShop.m_Bitems.Values.ToList());
				mMarketCommodities.AddRange(marketShop.m_Citems.Values.ToList());
				ambit_A = marketShop.m_Aitems.Count;
				ambit_B = ambit_A + marketShop.m_Bitems.Count;
				mRefreshCount = marketShop.refresh_count;
				mTokenID = marketShop.costitem;
				mRefreshID = SingletonBase<PlayerMarket>.FInstanced.GetRefreshItemID(MarketID);
				mLeftTime = (int)SingletonBase<PlayerMarket>.FInstanced.LeftTime + (int)Time.time;
				mTimeFlag = true;
			}
		}

		private void updateLeftTime()
		{
			int num = mLeftTime - (int)Time.time;
			if (num < 0)
			{
				num = 0;
				if (mTimeFlag)
				{
					mTimeFlag = false;
					SingletonBase<PlayerMarket>.FInstanced.OnOpenUI();
				}
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			mLeftTimeTxt.text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}";
		}

		private void checkCanBuy()
		{
			bool isEnabled = true;
			if (mSelectIdx < 0 || mSelectIdx >= mMarketCommodities.Count)
			{
				isEnabled = false;
			}
			else
			{
				MarketItem marketItem = mMarketCommodities[mSelectIdx];
				if (marketItem.buy_limit <= 0)
				{
					isEnabled = false;
				}
				else if (!IsEnough(marketItem.cost_id))
				{
					isEnabled = false;
				}
			}
			mBtnBuy.isEnabled = isEnabled;
		}

		private void onRefresh_ItemList()
		{
			int count = mMarketCommodities.Count;
			UICustomScrollViewItem uICustomScrollViewItem = null;
			for (int i = 0; i < mMarketItems.Length; i++)
			{
				uICustomScrollViewItem = mMarketItems[i].gameObject.GetComponent<UICustomScrollViewItem>();
				if (count > uICustomScrollViewItem.Index)
				{
					settingItem(uICustomScrollViewItem.Index, mMarketCommodities[uICustomScrollViewItem.Index], mMarketItems[i]);
				}
			}
		}

		private void onRefresh_RCount()
		{
			uiRefreshInfo.SetInfo(MarketID, mRefreshID, mRefreshCount);
		}

		private void reset()
		{
			for (int i = 0; i < mMarketItems.Length; i++)
			{
				mMarketItems[i].gameObject.SetGoActive(bActive: false);
			}
			setOwnItem();
		}

		private void CB_RefreshShop(UnitSettingOption[] param)
		{
			SingletonBase<PlayerMarket>.FInstanced.RequestServerRefresh(mMarketID);
		}

		private void onClick_Refresh(GameObject go)
		{
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, mRefreshID);
			if (itemCount > 0)
			{
				CB_RefreshShop(null);
				return;
			}
			int refreshPrice = SingletonBase<PlayerMarket>.FInstanced.GetRefreshPrice(mMarketID);
			if (refreshPrice == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(4698, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (!IsCurrencyEnough(CurrencyType.Cash, refreshPrice))
			{
				BR.GSceneMgr.ShowConfirmMsg(1017, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			BR.GSceneMgr.ShowConfirmCacelMsg(4699, CB_RefreshShop, null, UnitSettingOption.TextFormatParam(refreshPrice.ToString()));
		}

		private void onClick_Buy(GameObject go)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				int cost_id = mMarketCommodities[mSelectIdx].cost_id;
				if (SingletonBase<CostHandler>.Instance.GetCostCurrency(cost_id, CurrencyType.Cash) > 0)
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(2000106, (Action<UnitSettingOption[]>)requestSeverBuy, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					requestSeverBuy(null);
				}
			}
		}

		private void requestSeverBuy(UnitSettingOption[] args)
		{
			SingletonBase<PlayerMarket>.FInstanced.RequestServerBuy(mMarketID, (uint)(mSelectIdx + 1));
		}

		private void onClick_Item(GameObject go)
		{
			UICustomScrollViewItem component = go.gameObject.GetComponent<UICustomScrollViewItem>();
			_nowClickItem = component;
			UpdateUI(_nowClickItem);
		}

		private void EventUpdateUI(CurrencyEvent evt)
		{
			UpdateUI(_nowClickItem);
		}

		private void UpdateUI(UICustomScrollViewItem item)
		{
			if (item == null)
			{
				return;
			}
			mSelectIdx = item.Index;
			checkCanBuy();
			uiMarketCost.SetCostInfo(mMarketCommodities[mSelectIdx].cost_id);
			if (mMarketCommodities == null || item.Index >= mMarketCommodities.Count)
			{
				return;
			}
			uiQuartzHint.Reset();
			int item_id = mMarketCommodities[item.Index].item_id;
			if (item_id != 0)
			{
				if (OrbmentUtil.IsQuartz(item_id))
				{
					Quartz quartz = new Quartz(item_id);
					if (quartz != null)
					{
						mItemHint.text = string.Empty;
						uiQuartzHint.Show(quartz);
					}
				}
				else
				{
					R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(item_id);
					string note = row.Note1;
					string note2 = row.Note2;
					mItemHint.text = $"{note}\n{note2}";
					uiQuartzHint.Reset();
				}
				setOwnItem(item_id);
			}
			else
			{
				ResetHint();
				setOwnItem();
			}
			if (mItemHint != null)
			{
				mItemHint.gameObject.SetGoActive(bActive: true);
			}
		}

		private void ResetHint()
		{
			mItemHint.text = string.Empty;
		}

		private void setOwnItem(int itemId = -1)
		{
			if (itemId == -1)
			{
				mOwnNumber.text = "0";
				mEqNumber.text = "0";
			}
			else
			{
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(itemId);
				int itemEqCount = SingletonBase<PlayerBackpack>.Instance.GetItemEqCount(itemId);
				mOwnNumber.text = itemCount.ToString();
				mEqNumber.text = itemEqCount.ToString();
			}
			mOwnNumber.gameObject.SetGoActive(bActive: true);
			mEqNumber.gameObject.SetGoActive(bActive: true);
		}

		private bool IsEnough(int costID)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(costID);
			if (!row.IsAvailable())
			{
				return false;
			}
			int num = 0;
			for (num = 0; num < row.CurrType.Length; num++)
			{
				if (row.CurrType[num] != 0 && !IsCurrencyEnough((CurrencyType)row.CurrType[num], row.CurrAmount[num]))
				{
					return false;
				}
			}
			int num2 = 0;
			for (num = 0; num < row.ItemId.Length; num++)
			{
				num2 = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, row.ItemId[num]);
				if (row.ItemAmount[num] > num2)
				{
					return false;
				}
			}
			return true;
		}

		private bool IsCurrencyEnough(CurrencyType currType, int amount)
		{
			return (int)SingletonBase<PlayerCurrency>.Instance.Balance(currType) >= amount;
		}
	}
}
