using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCItem : RPCBase
	{
		protected override int EventType => 0;

		public RPCItem(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			base._isItem = true;
			List<int> list = new List<int>();
			list.Add(base.NowUnit.Property.Order);
			List<int> list2 = new List<int>();
			for (int i = 0; i < request.CastTargets.Count; i++)
			{
				list2.Add(request.CastTargets[i].Property.Order);
			}
			SingletonBase<PlayerBattle>.Instance.Use(list, list2, base.NowUnit.CurrSelectItem, request.CurrTile.Data.Point);
		}

		protected override void OnRPCReceive(BattleEvent e)
		{
			Log.Error("RPC Item Receive ?! It's Wrong!!");
		}
	}
}
