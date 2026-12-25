using System;
using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.Player.BeginnerCarnival
{
	public sealed class PlayerBeginnerCarnival : PlayerBase<PlayerBeginnerCarnival>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class BeginnerCarnivalSyncData
		{
			[JsonProperty("start_time")]
			public int startTime;

			[JsonProperty("remain_time")]
			public int remainTime;

			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("received_table")]
			public Dictionary<int, int> receivedTable;
		}

		private Dictionary<BeginnerCarnivalRpcRequestCmd, bool> _cmdSendFlag;

		public EventDispatcher<BeginnerCarnivalEvent> Event { get; private set; }

		public int StartTime { get; private set; }

		public int RemainTime { get; private set; }

		public Dictionary<int, int> ReceivedTable { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<BeginnerCarnivalEvent>();
			InitRpcCmdSendFlag();
		}

		public BeginnerCarnivalRpcReq SendSyncReq(float timeout = 0f)
		{
			return SendRPCRequest(BeginnerCarnivalRpcRequestCmd.Sync, null, timeout);
		}

		public BeginnerCarnivalRpcReq SendReceiveReq(int bcID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)bcID);
			List<uint> intArgs = list;
			return SendRPCRequest(BeginnerCarnivalRpcRequestCmd.Receive, intArgs, timeout);
		}

		public BeginnerCarnivalRpcReq SendStartReq(float timeout = 0f)
		{
			return SendRPCRequest(BeginnerCarnivalRpcRequestCmd.Start, null, timeout);
		}

		private BeginnerCarnivalRpcReq SendRPCRequest(BeginnerCarnivalRpcRequestCmd cmd, List<uint> intArgs, float timeout = 0f)
		{
			if (IsRpcCmdSending(cmd))
			{
				return null;
			}
			SetRpcCmdRequesting(cmd);
			BeginnerCarnivalRpcReq beginnerCarnivalRpcReq = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<BeginnerCarnivalRpcReq>(timeout, new object[0]);
			if (beginnerCarnivalRpcReq.Error == null)
			{
				beginnerCarnivalRpcReq.Execute(cmd, intArgs);
			}
			else
			{
				SetRpcCmdReceived(cmd);
			}
			return beginnerCarnivalRpcReq;
		}

		public void OnClientCmdReceived(BeginnerCarnivalRpcReplyCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			BeginnerCarnivalRpcErrno beginnerCarnivalRpcErrno = (BeginnerCarnivalRpcErrno)intArgs[0];
			if (beginnerCarnivalRpcErrno == BeginnerCarnivalRpcErrno.Success)
			{
				switch (cmd)
				{
				case BeginnerCarnivalRpcReplyCmd.Sync:
					HandleSyncReplyCmd(intArgs, strArgs);
					break;
				case BeginnerCarnivalRpcReplyCmd.Receive:
					HandleReceiveReplyCmd(intArgs, strArgs);
					break;
				case BeginnerCarnivalRpcReplyCmd.Start:
					HandleStartReplyCmd(intArgs, strArgs);
					break;
				default:
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			else
			{
				switch (beginnerCarnivalRpcErrno)
				{
				case BeginnerCarnivalRpcErrno.SyncError:
					OnSyncErrorReceived();
					break;
				case BeginnerCarnivalRpcErrno.ReceiveError:
					OnReceiveErrorReceived();
					break;
				case BeginnerCarnivalRpcErrno.StartError:
					OnStartErrorReceived();
					break;
				case BeginnerCarnivalRpcErrno.CooldownNotOver:
					OnCooldownNotOverReceived((int)cmd);
					break;
				default:
					OnUnknownRpcCmdReceived((int)cmd);
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			if (SingletonBase<AsyncOpManager>.Instance.HasManagedAsyncOp(id))
			{
				BeginnerCarnivalRpcReq managedAsyncOp = SingletonBase<AsyncOpManager>.Instance.GetManagedAsyncOp<BeginnerCarnivalRpcReq>(id);
				managedAsyncOp.Done(BeginnerCarnivalRpcReq.ToBeginnerCarnivalException(beginnerCarnivalRpcErrno));
			}
		}

		private void HandleSyncReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Sync);
			string json = strArgs[0];
			BeginnerCarnivalSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Conquering sync data deserializing error");
				return;
			}
			StartTime = obj.startTime;
			RemainTime = obj.remainTime;
			ReceivedTable = obj.receivedTable;
			Event.Dispatch(1, new BeginnerCarnivalEvent(new BeginnerCarnivalSyncEventArgs
			{
				Success = true
			}));
		}

		private void HandleReceiveReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Receive);
			int num = (int)intArgs[1];
			int value = (int)intArgs[2];
			ReceivedTable[num] = value;
			Event.Dispatch(2, new BeginnerCarnivalEvent(new BeginnerCarnivalReceiveEventArgs
			{
				Success = true,
				ID = num
			}));
		}

		private void HandleStartReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Start);
			string json = strArgs[0];
			BeginnerCarnivalSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Conquering sync data deserializing error");
				return;
			}
			StartTime = obj.startTime;
			RemainTime = obj.remainTime;
			ReceivedTable = obj.receivedTable;
			Event.Dispatch(3, new BeginnerCarnivalEvent(new BeginnerCarnivalStartEventArgs
			{
				Success = true
			}));
		}

		private void OnSyncErrorReceived()
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Sync);
			Event.Dispatch(1, new BeginnerCarnivalEvent(new BeginnerCarnivalSyncEventArgs
			{
				Success = false
			}));
		}

		private void OnReceiveErrorReceived()
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Receive);
			Event.Dispatch(2, new BeginnerCarnivalEvent(new BeginnerCarnivalReceiveEventArgs
			{
				Success = false,
				ID = 0
			}));
		}

		private void OnStartErrorReceived()
		{
			SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd.Start);
			Event.Dispatch(3, new BeginnerCarnivalEvent(new BeginnerCarnivalStartEventArgs
			{
				Success = false
			}));
		}

		private void OnCooldownNotOverReceived(int cmd)
		{
			SetRpcCmdReceived((BeginnerCarnivalRpcRequestCmd)cmd);
		}

		private void OnUnknownRpcCmdReceived(int cmd)
		{
		}

		private void InitRpcCmdSendFlag()
		{
			_cmdSendFlag = new Dictionary<BeginnerCarnivalRpcRequestCmd, bool>(BeginnerCarnivalRpcRequestCmdComparer.CommInst);
			IEnumerable<BeginnerCarnivalRpcRequestCmd> enumerable = (IEnumerable<BeginnerCarnivalRpcRequestCmd>)Enum.GetValues(typeof(BeginnerCarnivalRpcRequestCmd));
			IEnumerator<BeginnerCarnivalRpcRequestCmd> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_cmdSendFlag.Add(enumerator.Current, value: false);
			}
		}

		private bool IsRpcCmdSending(BeginnerCarnivalRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Request Cmd {0}", cmd);
				return false;
			}
			return _cmdSendFlag[cmd];
		}

		private bool SetRpcCmdRequesting(BeginnerCarnivalRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Cmd {0} to set Requesting", cmd);
				return false;
			}
			_cmdSendFlag[cmd] = true;
			return true;
		}

		private bool SetRpcCmdReceived(BeginnerCarnivalRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Cmd {0} Received", cmd);
				return false;
			}
			_cmdSendFlag[cmd] = false;
			return true;
		}
	}
}
