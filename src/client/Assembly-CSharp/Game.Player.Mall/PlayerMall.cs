#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Core.Scene;
using Game.Gui.Panel;
using Game.Mall;
using Game.Player.Acc;
using Game.Player.Currency;
using Game.Player.General;
using MovementEffects;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Mall
{
	public class PlayerMall : PlayerBase<PlayerMall>
	{
		[JsonObject(MemberSerialization.OptIn)]
		[SerializeField]
		public sealed class ValidGoodsDic
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("goods_dic")]
			public Dictionary<int, ValidGoods> goodsDic;
		}

		[SerializeField]
		[JsonObject(MemberSerialization.OptIn)]
		public sealed class ValidGoods
		{
			[JsonProperty("id")]
			public int id;

			[JsonProperty("buy_times")]
			public int buyTimes;

			[JsonProperty("handle_order")]
			public int handleOrder;

			[JsonProperty("time_limit_starting_time")]
			public int timeLimitStartingTime;
		}

		[SerializeField]
		private int timerSec = 180;

		private MallData mallData = new MallData();

		private float _requestTime;

		public float tipDeadline;

		public EventDispatcher<MallEvent> Event { get; private set; }

		public MallData MallData => mallData;

		public int TimeLeft
		{
			get
			{
				int num = (int)(tipDeadline - Time.realtimeSinceStartup);
				if (num < 0)
				{
					return 0;
				}
				return num;
			}
		}

		public int MonthlyCharge { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<MallEvent>();
			MonthlyCharge = 0;
		}

		private EventWaiter<MallEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<MallEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<MallEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerMall>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(MallEvent evt)
			{
				MallRpcErrorEventArgs mallRpcErrorEventArgs = (MallRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(mallRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private MallException RpcErrorToException(MallRpcErrno errno)
		{
			switch (errno)
			{
			case MallRpcErrno.SyncError:
				return new MallException(18);
			case MallRpcErrno.CooldownNotOver:
				return new MallException(16);
			case MallRpcErrno.IllegalGoods:
				return new MallException(16);
			case MallRpcErrno.IllegalPeriod:
				return new MallException(16);
			case MallRpcErrno.IllegalTimes:
				return new MallException(16);
			case MallRpcErrno.CurrencyInsufficient:
				return new MallException(16);
			case MallRpcErrno.BonusMailIdNotExist:
				return new MallException(16);
			default:
				return new MallException(17, errno);
			}
		}

		public void RequestMarsOrderList(GoodsData goods = null)
		{
			Timing.RunCoroutine(coRequestMarsOrderList(goods));
		}

		public IEnumerator<float> coRequestMarsOrderList(GoodsData goods)
		{
			string acc = SingletonBase<PlayerGeneral>.Instance.Acc;
			if (string.IsNullOrEmpty(acc))
			{
				Log.Debug("acc is NULL!! passing request uj order phase.");
				yield break;
			}
			AskMarsOrderListRequest req = SingletonBase<PlayerAcc>.Instance.GetMarsOrderList(ConfigWebApis.WebApiID.UJMarsOrderListReq, (int)SingletonBase<PlayerAcc>.Instance.GameSdkType, acc);
			while (!req.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (req.Error != null)
			{
				Debug.LogError("Failed toget order info:" + req.Error.ToString());
			}
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			RequestSync();
			return WaitRpcEvents(timeout, 1);
		}

		public bool RequestSync()
		{
			if (Time.realtimeSinceStartup > _requestTime)
			{
				_requestTime = Time.realtimeSinceStartup + 0.7f;
				ServerRpc.PlayerMallServerCmd(1, null, null);
				return true;
			}
			return false;
		}

		public void RequestBuy(int row_id, int times, int price, int currencyType)
		{
			List<int> list = new List<int>();
			list.Add(row_id);
			list.Add(times);
			list.Add(price);
			list.Add(currencyType);
			if (currencyType == 0)
			{
				if (CommonUtil.BiliSDKEnabled() || CommonUtil.MarsSDKEnabled())
				{
					ServerRpc.PlayerMallServerCmd(2, list, null);
				}
				else
				{
					Log.Warn("開啟Bili或MarsSDK選項才能購買");
				}
			}
			else
			{
				ServerRpc.PlayerMallServerCmd(2, list, null);
			}
		}

		public void RequestRecord()
		{
			if (BiliApis.payGoodsid > 0)
			{
				List<int> list = new List<int>();
				list.Add(BiliApis.payGoodsid);
				ServerRpc.PlayerMallServerCmd(3, list, null);
				Debug.LogError("RequestRecord: " + BiliApis.payGoodsid);
			}
			else
			{
				Debug.LogError("Wrong number of goods ID");
			}
			BiliApis.payGoodsid = 0;
		}

		public void OnClientCmdReceived(MallRpcReplyCmd cmd, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case MallRpcReplyCmd.mall_sync_rply:
				HandleSyncDataReplyCmd(intargs, strargs);
				break;
			case MallRpcReplyCmd.mall_buy_rply:
				HandleBuyReplyCmd(intargs);
				break;
			case MallRpcReplyCmd.mall_grant_rply:
				HandleGrantReplyCmd(intargs);
				break;
			case MallRpcReplyCmd.error:
				HandleErrorReplyCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private void HandleSyncDataReplyCmd(List<int> intargs, List<string> strargs)
		{
			if (intargs.Count >= 1)
			{
				MonthlyCharge = intargs[0];
			}
			ValidGoodsDic obj = null;
			if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj))
			{
				Log.Error("decode MallData json error!");
				return;
			}
			mallData.SetData(obj);
			Event.Dispatch(1, new MallEvent());
		}

		private void HandleBuyReplyCmd(List<int> intargs)
		{
			int rowId = intargs[0];
			GoodsData goodsData = mallData.GetGoodsData(rowId);
			if (CommonUtil.BiliSDKEnabled())
			{
				if (goodsData == null)
				{
					Log.Warn("商品錯誤，無法找當相對應的商品ID");
				}
				else
				{
					BiliApis.PayGoods(goodsData);
				}
			}
			else if (CommonUtil.MarsSDKEnabled())
			{
				if (goodsData == null)
				{
					Log.Warn("商品錯誤，無法找當相對應的商品ID");
				}
			}
			else
			{
				Log.Warn("開啟Bili或MarsSDK選項才能購買");
			}
		}

		private void HandleGrantReplyCmd(List<int> intargs)
		{
			int rowId = intargs[0];
			string[] array = new string[1] { mallData.GetGoodsName(rowId) };
			if (array != null)
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(array);
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001814, null, unitSettingOption);
			}
			else
			{
				Debug.LogError("Goods id is null");
			}
		}

		private void HandleErrorReplyCmd(List<int> intargs, List<string> strargs)
		{
			MallRpcErrno mallRpcErrno = (MallRpcErrno)intargs[0];
			int num = -1;
			long num2 = 0L;
			int num3 = 0;
			if (intargs.Count > 1)
			{
				num3 = intargs[1];
				GoodsData goodsData = mallData.GetGoodsData(num3);
				num = goodsData.CurrencyType;
			}
			MallRpcErrorEventArgs mallRpcErrorEventArgs = new MallRpcErrorEventArgs();
			mallRpcErrorEventArgs.Errno = mallRpcErrno;
			MallRpcErrorEventArgs eventArgs = mallRpcErrorEventArgs;
			Event.Dispatch(255, new MallEvent(eventArgs));
			switch (mallRpcErrno)
			{
			case MallRpcErrno.CurrencyInsufficient:
				switch (num)
				{
				case 1:
					ShowCurrencyInsufficientMsg(200010709, SingletonBase<PlayerCurrency>.Instance.Balance(Game.Player.Currency.CurrencyType.Cash).ToString());
					break;
				case 2:
					ShowCurrencyInsufficientMsg(200010710, SingletonBase<PlayerCurrency>.Instance.AmountCash(Game.Player.Currency.CurrencyType.Cash).ToString());
					break;
				default:
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001809, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				}
				break;
			case MallRpcErrno.IllegalGoods:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001806, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				SingletonBase<PlayerMall>.Instance.RequestSync();
				break;
			case MallRpcErrno.IllegalPeriod:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001807, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				SingletonBase<PlayerMall>.Instance.RequestSync();
				break;
			case MallRpcErrno.IllegalTimes:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001808, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				SingletonBase<PlayerMall>.Instance.RequestSync();
				break;
			case MallRpcErrno.BonusMailIdNotExist:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001805, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				break;
			}
		}

		private void ShowCurrencyInsufficientMsg(int textID, string balance)
		{
			string strMsg = string.Format(CommonUtil.GetText(textID), balance);
			string text = CommonUtil.GetText(13);
			string text2 = CommonUtil.GetText(14);
			BR.GSceneMgr.ShowConfirmCacelMsg(strMsg, text, text2, ConfirmToLaunchMall, null);
		}

		private void ConfirmToLaunchMall(UnitSettingOption[] unitSettingOption = null)
		{
			CommonUtil.LaunchMall();
			PanelMall panelMall = (PanelMall)BR.GCorePanelMgr.GetPanel("panel_mall");
			if (panelMall != null)
			{
				panelMall.PageType = MallPageType.BC;
			}
		}
	}
}
