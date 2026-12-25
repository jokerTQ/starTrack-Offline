using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Player.TrainingEvent
{
	public sealed class PlayerTrainingEvent : PlayerBase<PlayerTrainingEvent>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class TrainingEventSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("hidden")]
			public Dictionary<int, int> hiddenData;

			[JsonProperty("reward")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> rewardData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("reset")]
			public Dictionary<int, int> resetData;

			[JsonProperty("entrance")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> entranceData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("purchase")]
			public Dictionary<int, int> purchaseData;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class TrainingEventRushGiftData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("currency")]
			public Dictionary<int, int> currencyData;

			[JsonProperty("item")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> itemData;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("role")]
			public Dictionary<int, int> roleData;
		}

		private Dictionary<TrainingEventRpcRequestCmd, bool> _cmdSendFlag;

		private Dictionary<int, int> _hiddenData;

		private Dictionary<int, int> _rewardData;

		private Dictionary<int, int> _resetData;

		private Dictionary<int, int> _entranceData;

		private Dictionary<int, int> _purchaseData;

		private float _getServerReplyTime;

		private int _serverReplySec;

		private DateTime _SinceTime = new DateTime(1970, 1, 1);

		public TrainingEventRushGiftEventArgs trainingEventRushGiftEventArgsCache;

		public EventDispatcher<TrainingEventEvent> Event { get; private set; }

		public Dictionary<int, int> HiddenData => _hiddenData;

		public Dictionary<int, int> RewardData => _rewardData;

		public Dictionary<int, int> ReserData => _resetData;

		public Dictionary<int, int> EntranceData => _entranceData;

		public Dictionary<int, int> PurchaseData => _purchaseData;

		public DateTime RealTime
		{
			get
			{
				double num = Time.realtimeSinceStartup - _getServerReplyTime;
				return _SinceTime.AddSeconds((double)_serverReplySec + num);
			}
		}

		private void Awake()
		{
			Event = new EventDispatcher<TrainingEventEvent>();
			SetRpcCmdSendFlag();
		}

		public TrainingEventRpcReq SendSyncReq(float timeout = 0f)
		{
			if (IsRpcCmdSending(TrainingEventRpcRequestCmd.Sync))
			{
				return null;
			}
			_cmdSendFlag[TrainingEventRpcRequestCmd.Sync] = true;
			TrainingEventRpcReq trainingEventRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<TrainingEventRpcReq>(timeout, new object[0]);
			if (trainingEventRpcReq.Error == null)
			{
				trainingEventRpcReq.Execute(TrainingEventRpcRequestCmd.Sync, null);
			}
			return trainingEventRpcReq;
		}

		public TrainingEventRpcReq SendExecuteReq(int trainingEventID, float timeout = 0f)
		{
			if (IsRpcCmdSending(TrainingEventRpcRequestCmd.Execute))
			{
				return null;
			}
			_cmdSendFlag[TrainingEventRpcRequestCmd.Execute] = true;
			List<uint> list = new List<uint>();
			list.Add((uint)trainingEventID);
			TrainingEventRpcReq trainingEventRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<TrainingEventRpcReq>(timeout, new object[0]);
			if (trainingEventRpcReq.Error == null)
			{
				trainingEventRpcReq.Execute(TrainingEventRpcRequestCmd.Execute, list);
			}
			return trainingEventRpcReq;
		}

		public TrainingEventRpcReq SendPurchaseReq(int purchaseGroup, float timeout = 0f)
		{
			if (IsRpcCmdSending(TrainingEventRpcRequestCmd.Purchase))
			{
				return null;
			}
			_cmdSendFlag[TrainingEventRpcRequestCmd.Purchase] = true;
			List<uint> list = new List<uint>();
			list.Add((uint)purchaseGroup);
			TrainingEventRpcReq trainingEventRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<TrainingEventRpcReq>(timeout, new object[0]);
			if (trainingEventRpcReq.Error == null)
			{
				trainingEventRpcReq.Execute(TrainingEventRpcRequestCmd.Purchase, list);
			}
			return trainingEventRpcReq;
		}

		public TrainingEventRpcReq SendRushReq(int trainingEventID, int executeCount, float timeout = 0f)
		{
			if (IsRpcCmdSending(TrainingEventRpcRequestCmd.Rush))
			{
				return null;
			}
			_cmdSendFlag[TrainingEventRpcRequestCmd.Rush] = true;
			List<uint> list = new List<uint>();
			list.Add((uint)trainingEventID);
			list.Add((uint)executeCount);
			TrainingEventRpcReq trainingEventRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<TrainingEventRpcReq>(timeout, new object[0]);
			if (trainingEventRpcReq.Error == null)
			{
				trainingEventRpcReq.Execute(TrainingEventRpcRequestCmd.Rush, list);
			}
			return trainingEventRpcReq;
		}

		public void OnClientCmdReceived(TrainingEventRpcReplyCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			TrainingEventRpcErrno trainingEventRpcErrno = (TrainingEventRpcErrno)intArgs[0];
			if (trainingEventRpcErrno == TrainingEventRpcErrno.Success)
			{
				switch (cmd)
				{
				case TrainingEventRpcReplyCmd.Sync:
					HandleSyncReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.Execute:
					HandleExecuteReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.Purchase:
					HandlePurchaseReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.Rush:
					HandleRushReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.BattleEnd:
					HandleBattleEndReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.Activate:
					HandleActivateReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcReplyCmd.Inactivate:
					HandleInactivateReplyCmd(intArgs, strArgs);
					break;
				default:
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			else
			{
				switch (trainingEventRpcErrno)
				{
				case TrainingEventRpcErrno.SyncError:
					HandleSyncReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcErrno.ExecuteError:
					HandleExecuteReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcErrno.PurchaseError:
					HandlePurchaseReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcErrno.RushError:
					HandleRushReplyCmd(intArgs, strArgs);
					break;
				case TrainingEventRpcErrno.CooldownNotOver:
					OnCooldownNotOverReceived((int)cmd);
					break;
				case TrainingEventRpcErrno.UnknownRpcCmd:
					OnUnknownRpcCmdReceived((int)cmd);
					break;
				}
			}
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				TrainingEventRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<TrainingEventRpcReq>(id);
				managedAsyncOp.Done(TrainingEventRpcReq.ToTrainingEventException(trainingEventRpcErrno));
			}
		}

		private void HandleSyncReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			_cmdSendFlag[TrainingEventRpcRequestCmd.Sync] = false;
			bool flag = intArgs[0] == 0;
			_getServerReplyTime = Time.realtimeSinceStartup;
			_serverReplySec = (int)intArgs[1];
			if (flag)
			{
				string json = strArgs[0];
				TrainingEventSyncData obj = null;
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					Log.Error("Training event sync data deserializing error");
					return;
				}
				_hiddenData = obj.hiddenData;
				_rewardData = obj.rewardData;
				_resetData = obj.resetData;
				_entranceData = obj.entranceData;
				_purchaseData = obj.purchaseData;
			}
			Event.Dispatch(1, new TrainingEventEvent(new TrainingEventSyncEventArgs
			{
				Success = flag
			}));
		}

		private void HandleExecuteReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			_cmdSendFlag[TrainingEventRpcRequestCmd.Execute] = false;
			bool flag = intArgs[0] == 0;
			int num = 0;
			if (flag)
			{
				num = (int)intArgs[1];
				int value = (int)intArgs[2];
				int num2 = (int)intArgs[3];
				_entranceData[num] = value;
				if (num2 != 0)
				{
					_rewardData[num] = num2;
				}
			}
			Event.Dispatch(2, new TrainingEventEvent(new TrainingEventExecuteEventArgs
			{
				Success = flag,
				ID = num
			}));
		}

		private void HandlePurchaseReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			_cmdSendFlag[TrainingEventRpcRequestCmd.Purchase] = false;
			bool flag = intArgs[0] == 0;
			int num = 0;
			if (flag)
			{
				num = (int)intArgs[1];
				if (_entranceData.ContainsKey(num))
				{
					Dictionary<int, int> entranceData;
					Dictionary<int, int> dictionary = (entranceData = _entranceData);
					int key;
					int key2 = (key = num);
					key = entranceData[key];
					dictionary[key2] = key - 1;
				}
				R_DesignTrainingEventRow trainingEventRow = TrainingEventUtil.GetTrainingEventRow(num);
				if (trainingEventRow.ExtraResetType == 1)
				{
					int extraResetParam = trainingEventRow.ExtraResetParam;
					if (_purchaseData.ContainsKey(extraResetParam))
					{
						Dictionary<int, int> purchaseData;
						Dictionary<int, int> dictionary2 = (purchaseData = _purchaseData);
						int key;
						int key3 = (key = extraResetParam);
						key = purchaseData[key];
						dictionary2[key3] = key + 1;
					}
					else
					{
						_purchaseData.Add(extraResetParam, 1);
					}
				}
			}
			Event.Dispatch(3, new TrainingEventEvent(new TrainingEventPurchaseEventArgs
			{
				Success = flag,
				ID = num
			}));
		}

		private void HandleRushReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			_cmdSendFlag[TrainingEventRpcRequestCmd.Rush] = false;
			bool flag = intArgs[0] == 0;
			int num = 0;
			int exp = 0;
			GiftBoxResultInfo obj = null;
			if (flag)
			{
				num = (int)intArgs[1];
				exp = (int)intArgs[2];
				int value = (int)intArgs[3];
				int value2 = (int)intArgs[4];
				if (_entranceData.ContainsKey(num))
				{
					_entranceData[num] = value;
				}
				else
				{
					_entranceData.Add(num, value);
				}
				if (_purchaseData.ContainsKey(num))
				{
					_purchaseData[num] = value2;
				}
				else
				{
					_purchaseData.Add(num, value2);
				}
				string json = strArgs[0];
				if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
				{
					Log.Error("Training event rush data deserializing error");
					return;
				}
			}
			if (trainingEventRushGiftEventArgsCache != null)
			{
				trainingEventRushGiftEventArgsCache.Dispose();
				trainingEventRushGiftEventArgsCache = null;
			}
			trainingEventRushGiftEventArgsCache = new TrainingEventRushGiftEventArgs
			{
				Success = flag,
				ID = num,
				Exp = exp,
				GiftResult = obj
			};
			Event.Dispatch(4, new TrainingEventEvent(trainingEventRushGiftEventArgsCache));
		}

		private void HandleBattleEndReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			Event.Dispatch(5, new TrainingEventEvent());
		}

		private void HandleActivateReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			int num = (int)intArgs[1];
			int value = (int)intArgs[2];
			_hiddenData[num] = value;
			Event.Dispatch(6, new TrainingEventEvent(new TrainingEventActivateEventArgs
			{
				ID = num
			}));
		}

		private void HandleInactivateReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			int num = (int)intArgs[1];
			if (_hiddenData.ContainsKey(num))
			{
				_hiddenData.Remove(num);
			}
			Event.Dispatch(7, new TrainingEventEvent(new TrainingEventInactivateEventArgs
			{
				ID = num
			}));
		}

		private void OnUnknownRpcCmdReceived(int cmd)
		{
		}

		private void OnCooldownNotOverReceived(int cmd)
		{
			_cmdSendFlag[(TrainingEventRpcRequestCmd)cmd] = false;
		}

		private void SetRpcCmdSendFlag()
		{
			_cmdSendFlag = new Dictionary<TrainingEventRpcRequestCmd, bool>(new TrainingEventRpcRequestCmdComparer());
			Array values = Enum.GetValues(typeof(TrainingEventRpcRequestCmd));
			for (int i = 0; i < values.Length; i++)
			{
				TrainingEventRpcRequestCmd key = (TrainingEventRpcRequestCmd)(int)values.GetValue(i);
				_cmdSendFlag.Add(key, value: false);
			}
		}

		private bool IsRpcCmdSending(TrainingEventRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Request Cmd {0}", cmd);
				return false;
			}
			if (_cmdSendFlag[cmd])
			{
				Log.Warn("Rpc Request Cmd {0} is sending", cmd);
				return true;
			}
			return false;
		}

		public void ResetRpcCmdSendFlag()
		{
			if (_cmdSendFlag != null)
			{
				_cmdSendFlag.Clear();
				Array values = Enum.GetValues(typeof(TrainingEventRpcRequestCmd));
				for (int i = 0; i < values.Length; i++)
				{
					TrainingEventRpcRequestCmd key = (TrainingEventRpcRequestCmd)(int)values.GetValue(i);
					_cmdSendFlag.Add(key, value: false);
				}
			}
		}
	}
}
