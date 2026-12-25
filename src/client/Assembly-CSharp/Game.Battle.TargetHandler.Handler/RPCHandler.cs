using System.Collections.Generic;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCHandler : HandlerBase
	{
		private Dictionary<RPCType, RPCBase> _pool = new Dictionary<RPCType, RPCBase>(RPCTypeComparer.CommInst);

		private bool IsOnRPC;

		public RPCHandler(StateUserData userData)
			: base(userData)
		{
			_pool.Add(RPCType.AI, new RPCAI(RemoveAllListener, userData));
			_pool.Add(RPCType.Art, new RPCArt(RemoveAllListener, userData));
			_pool.Add(RPCType.Attack, new RPCAttack(RemoveAllListener, userData));
			_pool.Add(RPCType.ATBonus, new RPCATBonus(RemoveAllListener, userData));
			_pool.Add(RPCType.Continue, new RPCContinue(RemoveAllListener, userData));
			_pool.Add(RPCType.Change, new RPCChange(RemoveAllListener, userData));
			_pool.Add(RPCType.Flee, new RPCFlee(RemoveAllListener, userData));
			_pool.Add(RPCType.Item, new RPCItem(RemoveAllListener, userData));
			_pool.Add(RPCType.Move, new RPCMove(RemoveAllListener, userData));
			_pool.Add(RPCType.Standby, new RPCStandby(RemoveAllListener, userData));
			_pool.Add(RPCType.StartStatus, new RPCStartStatus(RemoveAllListener, userData));
			_pool.Add(RPCType.Runaway, new RPCRunaway(RemoveAllListener, userData));
		}

		protected override void OnExcute(HandlerRequest request)
		{
			ListenerAll(request);
			SendRPC(request);
		}

		public override void Dispose()
		{
			base.Dispose();
			RemoveAllListener();
		}

		private void ListenerAll(HandlerRequest request)
		{
			IsOnRPC = true;
			foreach (KeyValuePair<RPCType, RPCBase> item in _pool)
			{
				item.Value.AddListener(request);
			}
		}

		private void SendRPC(HandlerRequest request)
		{
			if (request.RPCType == RPCType.None)
			{
				if (BR.GDeveLogBattle)
				{
					Debug.Log("is null RPCType");
				}
			}
			else
			{
				_pool[request.RPCType].Excute(request);
			}
		}

		private void RemoveAllListener()
		{
			foreach (KeyValuePair<RPCType, RPCBase> item in _pool)
			{
				item.Value.RemoveListener();
			}
			IsOnRPC = false;
		}
	}
}
