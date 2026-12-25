#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Shop;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Shop
{
	public sealed class PlayerShop : PlayerBase<PlayerShop>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class ProductDatas
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("products")]
			public Dictionary<int, int> products;
		}

		private bool DEBUG = true;

		private StringBuilder _package_strarg = new StringBuilder();

		private Dictionary<int, Dictionary<ProductType, List<ProductData>>> _productList;

		public int _nowOpenShopId;

		private int[] _quickShopIds = new int[6];

		private bool[] _quickSelected = new bool[6];

		private int _buyApTimes = 1;

		public EventDispatcher<ShopEvent> Event { get; private set; }

		public Dictionary<int, Dictionary<ProductType, List<ProductData>>> ProductList => _productList;

		public int ShopId => _nowOpenShopId;

		public int[] QuickShopIds
		{
			get
			{
				return _quickShopIds;
			}
			set
			{
				_quickShopIds = value;
			}
		}

		public bool[] QuickSelected
		{
			get
			{
				return _quickSelected;
			}
			set
			{
				_quickSelected = value;
			}
		}

		public int BuyApTimes => _buyApTimes;

		public void OnClientCmdReceived(ShopRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case ShopRpcClientCmd.OpenShop:
				HandleOpenShopCmd(intargs, strargs);
				break;
			case ShopRpcClientCmd.BuyItem:
				HandleBuyItemCmd(intargs, strargs);
				BR.GSceneMgr.ShowConfirmMsg(100020035, null);
				break;
			case ShopRpcClientCmd.SellItem:
				HandleSellItemCmd(intargs, strargs);
				break;
			case ShopRpcClientCmd.SellSepith:
				HandleSellSepithCmd(intargs, strargs);
				BR.GSceneMgr.ShowConfirmMsg(100020036, null);
				break;
			case ShopRpcClientCmd.CombineQuartz:
				HandleCombineQuartzCmd(intargs, strargs);
				break;
			case ShopRpcClientCmd.QuickBuy:
				HandleQuickBuyCmd();
				break;
			case ShopRpcClientCmd.BuyAp:
				HandleBuyApCmd(intargs);
				break;
			case ShopRpcClientCmd.UseApItem:
				HandleUseApItemCmd(intargs);
				break;
			case ShopRpcClientCmd.BuyApTimes:
				HandleBuyApTimesCmd(intargs);
				break;
			case ShopRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendOpenShopCmd(int id)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)id);
			ServerRpc.PlayerShopServerCmd(256u, list, null);
		}

		public AsyncOpBase SendOpenShopCmd(int id, float timeout)
		{
			SendOpenShopCmd(id);
			return WaitRpcEvents(timeout, 1);
		}

		public void SendBuyItemCmd(List<uint> ids, List<string> amounts)
		{
			ServerRpc.PlayerShopServerCmd(257u, ids, amounts);
		}

		public AsyncOpBase SendBuyItemCmd(List<uint> ids, List<string> amounts, float timeout)
		{
			SendBuyItemCmd(ids, amounts);
			return WaitRpcEvents(timeout, 2);
		}

		public void SendSellSepithCmd(List<uint> ids, List<string> amounts)
		{
			ServerRpc.PlayerShopServerCmd(259u, ids, amounts);
		}

		public AsyncOpBase SendSellSepithCmd(List<uint> ids, List<string> amounts, float timeout)
		{
			SendSellSepithCmd(ids, amounts);
			return WaitRpcEvents(timeout, 4);
		}

		public void SendQuickBuyCmd(List<uint> ids)
		{
			ServerRpc.PlayerShopServerCmd(261u, ids, null);
		}

		public AsyncOpBase SendQuickBuyCmd(List<uint> ids, float timeout)
		{
			SendQuickBuyCmd(ids);
			return WaitRpcEvents(timeout, 6);
		}

		public void SendQuickBuy()
		{
			List<uint> list = new List<uint>();
			for (int i = 0; i < _quickSelected.Length; i++)
			{
				if (_quickSelected[i] && _quickShopIds[i] != 0)
				{
					list.Add((uint)_quickShopIds[i]);
				}
			}
			if (list.Count > 0)
			{
				SendQuickBuyCmd(list, 0f);
			}
		}

		public void SendBuyApCmd()
		{
			ServerRpc.PlayerShopServerCmd(262u, null, null);
		}

		public void SendUseApItemCmd(int itemId, int itemAmount)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)itemId);
			list.Add((uint)itemAmount);
			ServerRpc.PlayerShopServerCmd(263u, list, null);
		}

		public void SendBuyApTimesCmd()
		{
			ServerRpc.PlayerShopServerCmd(264u, null, null);
		}

		public AsyncOpBase SendBuyApTimesCmd(float timeout)
		{
			SendBuyApTimesCmd();
			return WaitRpcEvents(timeout, 9);
		}

		private void HandleOpenShopCmd(List<uint> intargs, List<string> strargs)
		{
			string value = strargs[0];
			int num = (int)intargs[0];
			int num2 = (int)intargs[1];
			_package_strarg.Append(value);
			if (num2 != 1)
			{
				return;
			}
			value = _package_strarg.ToString();
			_package_strarg.Remove(0, _package_strarg.Length);
			if (DEBUG)
			{
				Log.Debug("shop:" + value);
			}
			ProductDatas obj = null;
			if (!JsonSerializationUtil.DeserializeObject(value, ref obj))
			{
				Log.Error("decode ProductDatas json error!");
				return;
			}
			if (!_productList.ContainsKey(num))
			{
				_productList[num] = new Dictionary<ProductType, List<ProductData>>();
			}
			else
			{
				_productList[num].Clear();
			}
			int num3 = 1;
			if (RTDesignUtil.ShopForm.ProductList.ContainsKey(num))
			{
				for (int i = 0; i < RTDesignUtil.ShopForm.ProductList[num].Count; i++)
				{
					ProductData productData = RTDesignUtil.ShopForm.ProductList[num][i].Clone();
					if (productData.Amount != -1 && obj.products.ContainsKey(productData.Id))
					{
						productData.Amount -= obj.products[productData.Id];
					}
					num3 = productData.ProductType;
					if (!_productList[num].ContainsKey((ProductType)num3))
					{
						_productList[num][(ProductType)num3] = new List<ProductData>();
					}
					_productList[num][(ProductType)num3].Add(productData);
				}
			}
			Array values = Enum.GetValues(typeof(ProductType));
			for (int j = 0; j < values.Length; j++)
			{
				ProductType key = (ProductType)(int)values.GetValue(j);
				if (_productList[num].ContainsKey(key))
				{
					_productList[num][key].Sort(SortComparison);
				}
			}
			Event.Dispatch(1, new ShopEvent(num));
		}

		private void HandleBuyItemCmd(List<uint> intargs, List<string> strargs)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < intargs.Count; i++)
			{
				num = (int)intargs[i];
				num2 = Convert.ToInt32(strargs[i]);
				list.Add(num);
				list2.Add(num2);
				R_DesignShopRow row = RTDesignUtil.ShopForm.GetRow(num);
				num3 = row.ShopId;
				ProductType productType = (ProductType)row.ProductType;
				for (int j = 0; j < _productList[num3][productType].Count; j++)
				{
					if (num == _productList[num3][productType][j].Id && _productList[num3][productType][j].Amount >= 0)
					{
						_productList[num3][productType][j].Amount -= num2;
						break;
					}
				}
			}
			ShopRpcBuyItemEventArgs shopRpcBuyItemEventArgs = new ShopRpcBuyItemEventArgs();
			shopRpcBuyItemEventArgs.Ids = list;
			shopRpcBuyItemEventArgs.Amounts = list2;
			ShopRpcBuyItemEventArgs eventArgs = shopRpcBuyItemEventArgs;
			Event.Dispatch(2, new ShopEvent(eventArgs));
		}

		private void HandleSellItemCmd(List<uint> intargs, List<string> strargs)
		{
			Event.Dispatch(3, new ShopEvent());
		}

		private void HandleSellSepithCmd(List<uint> intargs, List<string> strargs)
		{
			Event.Dispatch(4, new ShopEvent());
		}

		private void HandleCombineQuartzCmd(List<uint> intargs, List<string> strargs)
		{
			Event.Dispatch(5, new ShopEvent());
		}

		private void HandleQuickBuyCmd()
		{
			Event.Dispatch(6, new ShopEvent());
		}

		private void HandleBuyApCmd(List<uint> intargs)
		{
			ShopRpcMessage message = (ShopRpcMessage)intargs[0];
			ShopRpcMessageArgs shopRpcMessageArgs = new ShopRpcMessageArgs();
			shopRpcMessageArgs.Message = message;
			ShopRpcMessageArgs shopRpcMessageArgs2 = shopRpcMessageArgs;
			if (shopRpcMessageArgs2.Message != ShopRpcMessage.ModifyAmount)
			{
				BR.GSceneMgr.ShowConfirmMsg(100020035, null);
			}
			Event.Dispatch(7, new ShopEvent(shopRpcMessageArgs2));
		}

		private void HandleUseApItemCmd(List<uint> intargs)
		{
			ShopRpcMessage message = (ShopRpcMessage)intargs[0];
			ShopRpcMessageArgs shopRpcMessageArgs = new ShopRpcMessageArgs();
			shopRpcMessageArgs.Message = message;
			ShopRpcMessageArgs eventArgs = shopRpcMessageArgs;
			Event.Dispatch(8, new ShopEvent(eventArgs));
		}

		private void HandleBuyApTimesCmd(List<uint> intargs)
		{
			_buyApTimes = (int)intargs[0];
			Event.Dispatch(9, new ShopEvent());
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			ShopRpcErrno errno = (ShopRpcErrno)intargs[0];
			ShopRpcErrorEventArgs shopRpcErrorEventArgs = new ShopRpcErrorEventArgs();
			shopRpcErrorEventArgs.Errno = errno;
			ShopRpcErrorEventArgs eventArgs = shopRpcErrorEventArgs;
			Event.Dispatch(255, new ShopEvent(eventArgs));
		}

		private EventWaiter<ShopEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ShopEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ShopEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerShop>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(ShopEvent evt)
			{
				ShopRpcErrorEventArgs shopRpcErrorEventArgs = (ShopRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(shopRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private ShopException RpcErrorToException(ShopRpcErrno errno)
		{
			switch (errno)
			{
			case ShopRpcErrno.OpenShopError:
				return new ShopException(18);
			case ShopRpcErrno.BuyItemError:
				return new ShopException(19);
			case ShopRpcErrno.SellItemError:
				return new ShopException(20);
			case ShopRpcErrno.SellSepithError:
				return new ShopException(21);
			case ShopRpcErrno.CombineQuartzError:
				return new ShopException(22);
			case ShopRpcErrno.CooldownNotOver:
				return new ShopException(16);
			default:
				return new ShopException(17, errno);
			}
		}

		private void Awake()
		{
			Event = new EventDispatcher<ShopEvent>();
			_productList = new Dictionary<int, Dictionary<ProductType, List<ProductData>>>();
			_nowOpenShopId = 1;
		}

		public int GetProductAmount(int id)
		{
			R_DesignShopRow row = RTDesignUtil.ShopForm.GetRow(id);
			int shopId = row.ShopId;
			ProductType productType = (ProductType)row.ProductType;
			return _productList[shopId][productType][id].Amount;
		}

		public void OpenShop(int id)
		{
			_nowOpenShopId = id;
			SendOpenShopCmd(id, 0f);
		}

		public List<ProductData> GetProductList(int shopId, ProductType pType, ShopItemType itemType)
		{
			if (itemType == ShopItemType.All)
			{
				return _productList[shopId][pType];
			}
			List<ProductData> list = new List<ProductData>();
			for (int i = 0; i < _productList[shopId][pType].Count; i++)
			{
				ProductData productData = _productList[shopId][pType][i];
				if (productData.ItemType == (int)itemType)
				{
					list.Add(productData);
				}
			}
			return list;
		}

		private int SortComparison(ProductData x, ProductData y)
		{
			int result = 1;
			if (x.Order < y.Order)
			{
				result = -1;
			}
			else if (x.Order == y.Order && x.Id < y.Id)
			{
				result = -1;
			}
			return result;
		}
	}
}
