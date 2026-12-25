using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using TitanStack;
using TitanUtil;

namespace Game.Player.Market
{
	public sealed class PlayerMarket : PlayerBase<PlayerMarket>
	{
		private double nextSyncTime;

		public Dictionary<uint, MarketShop> MarketDatas;

		public uint LeftTime;

		public EventDispatcher<MarketEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<MarketEvent>();
			MarketDatas = new Dictionary<uint, MarketShop>();
		}

		private void _syncReceived(List<uint> intargs, List<string> strargs)
		{
			LeftTime = intargs[0];
			Log.Info("===== PlayerMarket LeftTime  {0}", LeftTime);
			if (strargs.Count > 0)
			{
				if (MarketDatas.Count > 0)
				{
					MarketDatas.Clear();
				}
				MarketDatas = new Dictionary<uint, MarketShop>();
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref MarketDatas, new LuaTableConverter()))
				{
					return;
				}
			}
			Event.Dispatch(1, new MarketEvent());
			BR.GNoti.SendMarketRefresh(LeftTime);
		}

		private void _oneShopReceived(List<uint> intargs, List<string> strargs)
		{
			uint key = intargs[0];
			MarketShop obj = null;
			if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj, new LuaTableConverter()))
			{
				MarketDatas[key] = obj;
				Event.Dispatch(1, new MarketEvent());
			}
		}

		public void OnClientCmdReceived(RoleMarketRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case RoleMarketRpcClientCmd.sync:
				Log.Info("===== PlayerMarket sync =====");
				_syncReceived(intargs, strargs);
				Log.Info("===== PlayerMarket sync end=====");
				break;
			case RoleMarketRpcClientCmd.refresh:
				Log.Info("===== PlayerMarket refresh =====");
				_oneShopReceived(intargs, strargs);
				Log.Info("===== PlayerMarket refresh end=====");
				break;
			case RoleMarketRpcClientCmd.buy:
			{
				uint key = intargs[0];
				uint key2 = intargs[1];
				switch (intargs[2])
				{
				case 2u:
					MarketDatas[key].m_Aitems[key2].buy_limit--;
					break;
				case 1u:
					MarketDatas[key].m_Bitems[key2].buy_limit--;
					break;
				default:
					MarketDatas[key].m_Citems[key2].buy_limit--;
					break;
				}
				Event.Dispatch(3, new MarketEvent());
				BR.GSceneMgr.ShowConfirmMsg(100020035, null);
				break;
			}
			case RoleMarketRpcClientCmd.error:
				if (intargs.Count == 1)
				{
					int num = (int)intargs[0];
					if (num == 141)
					{
						BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
						break;
					}
					BR.GSceneMgr.ShowConfirmMsg(2, null, UnitSettingOption.TextFormatParam(num.ToString()));
				}
				break;
			}
		}

		public void RequestServerSync()
		{
			if (MarketDatas.Count > 0)
			{
				ServerRpc.PlayerMarketServerCmd(272u, new List<uint> { 0u });
			}
			else
			{
				ServerRpc.PlayerMarketServerCmd(272u, new List<uint> { 1u });
			}
		}

		public void RequestServerRefresh(uint shopID)
		{
			ServerRpc.PlayerMarketServerCmd(273u, new List<uint> { shopID });
		}

		public void RequestServerBuy(uint shopID, uint index)
		{
			uint item = 0u;
			uint item2 = index;
			uint count = (uint)MarketDatas[shopID].m_Aitems.Count;
			uint count2 = (uint)MarketDatas[shopID].m_Bitems.Count;
			if (index <= count)
			{
				item = 2u;
			}
			else if (index <= count + count2)
			{
				item2 = index - count;
				item = 1u;
			}
			else
			{
				item2 = index - count - count2;
			}
			ServerRpc.PlayerMarketServerCmd(274u, new List<uint>
			{
				shopID,
				MarketDatas[shopID].timestamp,
				item2,
				item
			});
		}

		public bool OnOpenUI()
		{
			RequestServerSync();
			return true;
		}

		public int GetRefreshPrice(uint key)
		{
			if (!MarketDatas.ContainsKey(key))
			{
				return 0;
			}
			int iRowId = RTDesignUtil.ProgressivePriceForm.RefreshMax - MarketDatas[key].refresh_count + 1;
			R_DesignProgressivePriceRow row = RTDesignUtil.ProgressivePriceForm.GetRow(iRowId);
			if (!row.IsAvailable())
			{
				return 0;
			}
			return row.RowMarketRefreshPrice;
		}

		public int GetRefreshItemID(uint key)
		{
			if (!MarketDatas.ContainsKey(key))
			{
				return 0;
			}
			int iRowId = (int)(key + 5);
			R_DesignSystemDefineRow row = RTDesignUtil.SystemDefineForm.GetRow(iRowId);
			if (!row.IsAvailable())
			{
				return 0;
			}
			return row.DefineInt;
		}
	}
}
