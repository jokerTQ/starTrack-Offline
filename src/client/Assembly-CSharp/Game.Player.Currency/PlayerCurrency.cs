#define LOG_DEBUG
using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Currency
{
	public sealed class PlayerCurrency : PlayerBase<PlayerCurrency>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class CurrencySyncData
		{
			[JsonProperty("currencies")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<CurrencyType, Currency> currencies;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class IncentiveTableData
		{
			[JsonProperty("once")]
			[JsonConverter(typeof(LuaTableConverter))]
			private Dictionary<string, List<TableIncentive>> incentive_once_table;

			[JsonProperty("onedate")]
			[JsonConverter(typeof(LuaTableConverter))]
			private Dictionary<string, List<TableIncentive>> incentive_once_onedate;

			[JsonProperty("longtime")]
			[JsonConverter(typeof(LuaTableConverter))]
			private Dictionary<string, List<TableIncentive>> incentive_once_longtime;

			private void assignValue(Dictionary<string, List<TableIncentive>> resource, ref Dictionary<string, List<TableIncentive>> dic)
			{
				if (resource == null)
				{
					return;
				}
				foreach (KeyValuePair<string, List<TableIncentive>> item in resource)
				{
					dic[item.Key] = item.Value;
				}
			}

			public void AssignTable(ref Dictionary<string, List<TableIncentive>> dic)
			{
				dic.Clear();
				assignValue(incentive_once_table, ref dic);
				assignValue(incentive_once_onedate, ref dic);
				assignValue(incentive_once_longtime, ref dic);
			}
		}

		private Dictionary<CurrencyType, Currency> _currencies;

		public EventDispatcher<CurrencyEvent> Event { get; private set; }

		public long Balance(CurrencyType type)
		{
			return (!_currencies.ContainsKey(type)) ? 0 : _currencies[type].Balance;
		}

		public long AmountCash(CurrencyType type)
		{
			return (!_currencies.ContainsKey(type)) ? 0 : _currencies[type].AmountCash;
		}

		public long AmountFree(CurrencyType type)
		{
			return (!_currencies.ContainsKey(type)) ? 0 : _currencies[type].AmountFree;
		}

		public bool CanDeposit(CurrencyType type, long amount)
		{
			long num = Balance(type);
			if (amount < 0)
			{
				return false;
			}
			if (amount > CurrencyDefine.GetMaxDepositAmount(type))
			{
				return false;
			}
			if (num + amount > CurrencyDefine.GetMaxBalance(type))
			{
				return false;
			}
			return true;
		}

		public bool CanWithdraw(CurrencyType type, long amount)
		{
			long num = Balance(type);
			if (amount < 0)
			{
				return false;
			}
			if (amount > CurrencyDefine.GetMaxWithdrawAmount(type))
			{
				return false;
			}
			if (num < amount)
			{
				return false;
			}
			return true;
		}

		public void OnClientCmdReceived(CurrencyRpcClientCmd cmd, List<int> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case CurrencyRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case CurrencyRpcClientCmd.Update:
				HandleUpdateCmd(intargs, strargs);
				break;
			case CurrencyRpcClientCmd.Sync_Incentive_Table:
			{
				if (intargs[0] != 1)
				{
					string text = ((intargs[0] != 0) ? "no data" : "same version");
					Log.Debug("Player Currency Incentive Table " + text);
					break;
				}
				IncentiveTableData obj2 = null;
				Dictionary<string, List<TableIncentive>> dic = new Dictionary<string, List<TableIncentive>>();
				JsonSerializationUtil.DeserializeObject(strargs[0], ref obj2);
				obj2.AssignTable(ref dic);
				HandleSyncIncentiveTableCmd(dic);
				break;
			}
			case CurrencyRpcClientCmd.Sync_Incentive_Record:
			{
				if (intargs[0] == 0)
				{
					Log.Debug("Incentive Record no data");
					break;
				}
				Dictionary<string, int> obj = new Dictionary<string, int>();
				JsonSerializationUtil.DeserializeObject(strargs[0], ref obj);
				HandleSyncIncentiveRecordCmd(obj);
				break;
			}
			case CurrencyRpcClientCmd.Sync_Charge_Record:
				HandleSyncChargeRecordCmd(intargs);
				break;
			case CurrencyRpcClientCmd.Sync_Server_Time:
				HandleSyncServerTimeCmd(intargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerCurrencyServerCmd(256u);
		}

		public void SendSyncIncentiveTableCmd()
		{
			ServerRpc.PlayerCurrencyServerCmd(259u);
		}

		public void SendSyncIncentiveRecordCmd()
		{
			ServerRpc.PlayerCurrencyServerCmd(260u);
		}

		public void SendSyncChargeRecordCmd()
		{
			ServerRpc.PlayerCurrencyServerCmd(261u);
		}

		public void SendSyncServerTimeCmd()
		{
			ServerRpc.PlayerCurrencyServerCmd(511u);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleSyncCmd(List<int> intargs, List<string> strargs)
		{
			string json = strargs[0];
			CurrencySyncData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				CommonUtil.ReplaceEnumKeyDictionary(CurrencyTypeComparer.CommInst, ref obj.currencies);
				_currencies = obj.currencies;
				Event.Dispatch(1, new CurrencyEvent());
			}
		}

		private void HandleUpdateCmd(List<int> intargs, List<string> strargs)
		{
			string json = strargs[0];
			Currency obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj, new LuaTableConverter()) && _currencies.ContainsKey(obj.Type))
			{
				Currency currency = _currencies[obj.Type];
				_currencies[obj.Type] = obj;
				long num = obj.Balance - currency.Balance;
				long balance = obj.Balance;
				if (num != 0L)
				{
					CurrencyBalanceChangedEventArgs currencyBalanceChangedEventArgs = new CurrencyBalanceChangedEventArgs();
					currencyBalanceChangedEventArgs.Type = obj.Type;
					currencyBalanceChangedEventArgs.Delta = num;
					currencyBalanceChangedEventArgs.NewBC = balance;
					Event.Dispatch(2, new CurrencyEvent(currencyBalanceChangedEventArgs));
					SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4096);
				}
			}
		}

		private void HandleSyncIncentiveTableCmd(Dictionary<string, List<TableIncentive>> dicargs)
		{
			CurrencyRpcIncentiveTable currencyRpcIncentiveTable = new CurrencyRpcIncentiveTable();
			currencyRpcIncentiveTable.IncentiveTableDic = dicargs;
			CurrencyRpcIncentiveTable eventArgs = currencyRpcIncentiveTable;
			Event.Dispatch(5, new CurrencyEvent(eventArgs));
		}

		private void HandleSyncIncentiveRecordCmd(Dictionary<string, int> dicargs)
		{
			CurrencyRpcIncentiveRecord currencyRpcIncentiveRecord = new CurrencyRpcIncentiveRecord();
			currencyRpcIncentiveRecord.RecordDic = dicargs;
			CurrencyRpcIncentiveRecord eventArgs = currencyRpcIncentiveRecord;
			Event.Dispatch(4, new CurrencyEvent(eventArgs));
		}

		private void HandleSyncChargeRecordCmd(List<int> intargs)
		{
			CurrencyRpcChargeRecord currencyRpcChargeRecord = new CurrencyRpcChargeRecord();
			currencyRpcChargeRecord.ChargeRecord = intargs[0];
			CurrencyRpcChargeRecord eventArgs = currencyRpcChargeRecord;
			Event.Dispatch(6, new CurrencyEvent(eventArgs));
		}

		private void HandleSyncServerTimeCmd(List<int> intargs)
		{
			CurrencyRpcServerTimeEventArgs currencyRpcServerTimeEventArgs = new CurrencyRpcServerTimeEventArgs();
			currencyRpcServerTimeEventArgs.ServerTime = intargs[0];
			CurrencyRpcServerTimeEventArgs eventArgs = currencyRpcServerTimeEventArgs;
			Event.Dispatch(7, new CurrencyEvent(eventArgs));
		}

		private void HandleErrorCmd(List<long> intargs, List<string> strargs)
		{
			CurrencyRpcErrno errno = (CurrencyRpcErrno)intargs[0];
			CurrencyRpcErrorEventArgs currencyRpcErrorEventArgs = new CurrencyRpcErrorEventArgs();
			currencyRpcErrorEventArgs.Errno = errno;
			CurrencyRpcErrorEventArgs eventArgs = currencyRpcErrorEventArgs;
			Event.Dispatch(3, new CurrencyEvent(eventArgs));
		}

		private EventWaiter<CurrencyEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<CurrencyEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<CurrencyEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerCurrency>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(3);
			eventWaiter.OnInterrupted = delegate(CurrencyEvent evt)
			{
				CurrencyRpcErrorEventArgs currencyRpcErrorEventArgs = (CurrencyRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(currencyRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private CurrencyException RpcErrorToException(CurrencyRpcErrno errno)
		{
			if (errno == CurrencyRpcErrno.CooldownNotOver)
			{
				return new CurrencyException(32);
			}
			return new CurrencyException(33, errno);
		}

		private void Awake()
		{
			_currencies = new Dictionary<CurrencyType, Currency>(CurrencyTypeComparer.CommInst);
			Event = new EventDispatcher<CurrencyEvent>();
		}
	}
}
