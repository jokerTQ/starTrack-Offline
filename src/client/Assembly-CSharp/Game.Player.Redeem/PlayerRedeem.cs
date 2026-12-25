using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Player;
using TitanStack;
using TitanUtil;

namespace Game.Player.Redeem
{
	public sealed class PlayerRedeem : PlayerBase<PlayerRedeem>
	{
		public EventDispatcher<RedeemEvent> Event { get; private set; }

		public void OnClientCmdReceived(RedeemRpcCmd cmd, List<uint> intargs, List<string> strargs)
		{
			if (cmd == RedeemRpcCmd.Redeem)
			{
				HandleRedeem(intargs, strargs);
				return;
			}
			Log.Warn("Unknown RPC cmd '{0}' received", cmd);
		}

		public void SendRedeemCmd(string sn)
		{
			List<string> list = new List<string>();
			list.Add(sn);
			ServerRpc.PlayerRedeemServerCmd(1u, null, list);
		}

		public AsyncOpBase SendRedeemCmd(string sn, float timeout)
		{
			SendRedeemCmd(sn);
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleRedeem(List<uint> intargs, List<string> strargs)
		{
			RedeemRpcErrno redeemRpcErrno = (RedeemRpcErrno)intargs[0];
			Event.Dispatch(1, new RedeemEvent(redeemRpcErrno));
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			RedeemRpcErrno errno = (RedeemRpcErrno)intargs[0];
			RedeemRpcErrorEventArgs redeemRpcErrorEventArgs = new RedeemRpcErrorEventArgs();
			redeemRpcErrorEventArgs.Errno = errno;
			RedeemRpcErrorEventArgs eventArgs = redeemRpcErrorEventArgs;
			Event.Dispatch(255, new RedeemEvent(eventArgs));
		}

		private EventWaiter<RedeemEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<RedeemEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<RedeemEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerRedeem>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(RedeemEvent evt)
			{
				RedeemRpcErrorEventArgs redeemRpcErrorEventArgs = (RedeemRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(redeemRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private RedeemException RpcErrorToException(RedeemRpcErrno errno)
		{
			if (errno == RedeemRpcErrno.CooldownNotOver)
			{
				return new RedeemException(16);
			}
			return new RedeemException(17, errno);
		}

		private void Awake()
		{
			Event = new EventDispatcher<RedeemEvent>();
		}

		public void RedeemSerialNumber(string sn)
		{
			SendRedeemCmd(sn, 0f);
		}
	}
}
