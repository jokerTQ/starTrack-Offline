#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Player;
using TitanStack;
using TitanUtil;

namespace Game.Player.ProgressiveData
{
	public sealed class PlayerProgressiveData : PlayerBase<PlayerProgressiveData>
	{
		public EventDispatcher<ProgressiveDataEvent> Dispatcher { get; private set; }

		public Dictionary<int, ProgressiveData> ProrgressiveDatas { get; private set; }

		public ProgressiveData GetData(int designId)
		{
			if (ProrgressiveDatas == null || !ProrgressiveDatas.ContainsKey(designId))
			{
				return null;
			}
			return ProrgressiveDatas[designId];
		}

		public AsyncOpBase SendSyncReq(float timeout)
		{
			ServerRpc.PlayerProgressiveDataServerCmd(1u, null, null);
			return WaitRpcEvents(timeout, 1);
		}

		public void SendUpdateReq(int designId)
		{
			ServerRpc.PlayerProgressiveDataServerCmd(2u, new List<uint> { (uint)designId }, null);
		}

		public void OnClientCmdReceived(ProgressiveDataRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			Log.Debug("Progressive data rpc received  cmd:{0}   inargs:{1}   strargs:{2}", cmd, IListExtension.ToString(intargs), IListExtension.ToString(strargs));
			switch (cmd)
			{
			case ProgressiveDataRpcClientCmd.SyncReply:
				HandleSyncCmd(intargs, strargs);
				break;
			case ProgressiveDataRpcClientCmd.UpdateReply:
				HandleUpdateCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		private EventWaiter<ProgressiveDataEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ProgressiveDataEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ProgressiveDataEvent>>(timeout, new object[0]);
			eventWaiter.Event = Dispatcher;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.Execute();
			return eventWaiter;
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string text = strargs[0];
			Dictionary<int, ProgressiveData> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj, new LuaTableConverter()))
			{
				Log.Error("Deserialize progressive data fail: {0}", text);
			}
			else
			{
				ProrgressiveDatas = obj;
				Dispatcher.Dispatch(1);
			}
		}

		private void HandleUpdateCmd(List<uint> intargs, List<string> strargs)
		{
			string text = strargs[0];
			ProgressiveData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("Update Deserialize progressive data fail: {0}", text);
				return;
			}
			if (ProrgressiveDatas == null)
			{
				ProrgressiveDatas = new Dictionary<int, ProgressiveData>();
			}
			ProrgressiveDatas[obj.Id] = obj;
			Dispatcher.Dispatch(2);
		}

		private void Awake()
		{
			Dispatcher = new EventDispatcher<ProgressiveDataEvent>();
		}
	}
}
