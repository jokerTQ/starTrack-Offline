using System;
using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Player.LimitedReward
{
	public sealed class PlayerLimitedReward : PlayerBase<PlayerLimitedReward>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class LimitedRewardSyncData
		{
			[JsonProperty("received_time")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, int> receive_time;
		}

		private Dictionary<LimitedRewardRpcRequestCmd, bool> _cmdSendFlag;

		public EventDispatcher<LimitedRewardEvent> Event { get; private set; }

		public Dictionary<int, int> ReceivedTime { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<LimitedRewardEvent>();
			InitRpcCmdSendFlag();
		}

		public LimitedRewardRpcReq SendSyncReq(float timeout = 0f)
		{
			return SendRPCRequest(LimitedRewardRpcRequestCmd.Sync, null, timeout);
		}

		public LimitedRewardRpcReq SendReceiveReq(int rewardID, float timeout = 0f)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)rewardID);
			List<uint> intArgs = list;
			return SendRPCRequest(LimitedRewardRpcRequestCmd.Receive, intArgs, timeout);
		}

		private LimitedRewardRpcReq SendRPCRequest(LimitedRewardRpcRequestCmd cmd, List<uint> intArgs, float timeout = 0f)
		{
			if (IsRpcCmdSending(cmd))
			{
				return null;
			}
			SetRpcCmdRequesting(cmd);
			LimitedRewardRpcReq limitedRewardRpcReq = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<LimitedRewardRpcReq>(timeout, new object[0]);
			if (limitedRewardRpcReq.Error == null)
			{
				limitedRewardRpcReq.Execute(cmd, intArgs);
			}
			else
			{
				SetRpcCmdReceived(cmd);
			}
			return limitedRewardRpcReq;
		}

		public void OnClientCmdReceived(LimitedRewardRpcReplyCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			LimitedRewardRpcErrno limitedRewardRpcErrno = (LimitedRewardRpcErrno)intArgs[0];
			if (limitedRewardRpcErrno == LimitedRewardRpcErrno.Success)
			{
				try
				{
					switch (cmd)
					{
					case LimitedRewardRpcReplyCmd.Sync:
						HandleSyncReplyCmd(intArgs, strArgs);
						break;
					case LimitedRewardRpcReplyCmd.Receive:
						HandleReceiveReplyCmd(intArgs, strArgs);
						break;
					default:
						Log.Warn("Unknown RPC cmd '{0}' received", cmd);
						break;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message + ex.StackTrace, this);
				}
			}
			else
			{
				try
				{
					if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
					{
						switch (limitedRewardRpcErrno)
						{
						case LimitedRewardRpcErrno.SyncError:
							OnSyncErrorReceived();
							break;
						case LimitedRewardRpcErrno.ReceiveError:
							OnReceiveErrorReceived();
							break;
						case LimitedRewardRpcErrno.CooldownNotOver:
							OnCooldownNotOverReceived((int)cmd);
							break;
						default:
							OnUnknownRpcCmdReceived((int)cmd);
							Log.Warn("Unknown RPC cmd '{0}' received", cmd);
							break;
						}
					}
				}
				catch (Exception ex2)
				{
					Debug.LogError(ex2.Message + ex2.StackTrace, this);
				}
			}
			try
			{
				if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
				{
					LimitedRewardRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<LimitedRewardRpcReq>(id);
					managedAsyncOp.Done(LimitedRewardRpcReq.ToLimitedRewardException(limitedRewardRpcErrno));
				}
			}
			catch (Exception ex3)
			{
				Debug.LogError(ex3.Message + ex3.StackTrace, this);
			}
		}

		private void HandleSyncReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(LimitedRewardRpcRequestCmd.Sync);
			string json = strArgs[0];
			LimitedRewardSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Conquering sync data deserializing error");
				return;
			}
			ReceivedTime = obj.receive_time;
			Event.Dispatch(1, new LimitedRewardEvent(new LimitedRewardSyncEventArgs
			{
				Success = true
			}));
		}

		private void HandleReceiveReplyCmd(List<uint> intArgs, List<string> strArgs)
		{
			SetRpcCmdReceived(LimitedRewardRpcRequestCmd.Receive);
			int key = (int)intArgs[1];
			int value = (int)intArgs[2];
			ReceivedTime[key] = value;
			Event.Dispatch(2, new LimitedRewardEvent(new LimitedRewardReceiveEventArgs
			{
				Success = true
			}));
		}

		private void OnSyncErrorReceived()
		{
			SetRpcCmdReceived(LimitedRewardRpcRequestCmd.Sync);
			Event.Dispatch(1, new LimitedRewardEvent(new LimitedRewardSyncEventArgs
			{
				Success = false
			}));
		}

		private void OnReceiveErrorReceived()
		{
			SetRpcCmdReceived(LimitedRewardRpcRequestCmd.Receive);
			Event.Dispatch(2, new LimitedRewardEvent(new LimitedRewardReceiveEventArgs
			{
				Success = false
			}));
		}

		private void OnCooldownNotOverReceived(int cmd)
		{
			SetRpcCmdReceived((LimitedRewardRpcRequestCmd)cmd);
			Event.Dispatch(cmd, new LimitedRewardEvent(new LimitedRewardReceiveEventArgs
			{
				Success = false
			}));
		}

		private void OnUnknownRpcCmdReceived(int cmd)
		{
		}

		private void InitRpcCmdSendFlag()
		{
			_cmdSendFlag = new Dictionary<LimitedRewardRpcRequestCmd, bool>(LimitedRewardRpcRequestCmdComparer.CommInst);
			IEnumerable<LimitedRewardRpcRequestCmd> enumerable = (IEnumerable<LimitedRewardRpcRequestCmd>)Enum.GetValues(typeof(LimitedRewardRpcRequestCmd));
			IEnumerator<LimitedRewardRpcRequestCmd> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_cmdSendFlag.Add(enumerator.Current, value: false);
			}
		}

		private bool IsRpcCmdSending(LimitedRewardRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Request Cmd {0}", cmd);
				return false;
			}
			return _cmdSendFlag[cmd];
		}

		private bool SetRpcCmdRequesting(LimitedRewardRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Cmd {0} to set Requesting", cmd);
				return false;
			}
			_cmdSendFlag[cmd] = true;
			return true;
		}

		private bool SetRpcCmdReceived(LimitedRewardRpcRequestCmd cmd)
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
