using System;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Core.Extension;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class RPCBase : HandlerBase
	{
		private Action _onReceive;

		protected HandlerRequest Request { get; private set; }

		protected RPCType Type { get; private set; }

		protected abstract int EventType { get; }

		public RPCBase(Action onReceive, StateUserData userData)
			: base(userData)
		{
			_onReceive = onReceive;
		}

		public void AddListener(HandlerRequest request)
		{
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(EventType, RPCReceive);
			Request = request;
			Type = Request.RPCType;
		}

		public void RemoveListener()
		{
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(EventType, RPCReceive);
		}

		protected override void OnExcute(HandlerRequest request)
		{
			Request.BeganSendRPC.SafeInvoke();
			OnSendRPC(Request);
		}

		protected abstract void OnSendRPC(HandlerRequest request);

		protected abstract void OnRPCReceive(BattleEvent e);

		private void RPCReceive(BattleEvent e)
		{
			if (Request != null)
			{
				Request.OnHandleCB.SafeInvoke();
			}
			_onReceive.SafeInvoke();
			OnRPCReceive(e);
			if (Request != null)
			{
				Request.OnRPCEndCB.SafeInvoke();
				Request = null;
			}
		}
	}
}
