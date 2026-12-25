using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCAttack : RPCBattleCmdBase
	{
		private Dictionary<RPCType, Action<BattleCmd>> _typeHandlers;

		protected override int EventType => 3;

		protected override bool NeedDeath => true;

		protected override bool NeedAcceptPreview => false;

		public RPCAttack(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
			_typeHandlers = new Dictionary<RPCType, Action<BattleCmd>>(RPCTypeComparer.CommInst);
			_typeHandlers.Add(RPCType.Attack, OnHandleAttack);
			_typeHandlers.Add(RPCType.Item, OnHandleItem);
			_typeHandlers.Add(RPCType.AI, OnHandleAttack);
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			base._isItem = false;
			List<int> list = new List<int>();
			list.Add(base.NowUnit.Property.Order);
			List<int> list2 = new List<int>();
			for (int i = 0; i < request.CastTargets.Count; i++)
			{
				list2.Add(request.CastTargets[i].Property.Order);
			}
			SingletonBase<PlayerBattle>.Instance.Attack(list, list2, base.NowSkill.ID, request.CurrTile.Data.Point);
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			AddMovePerformCmd(cmd);
			Action<BattleCmd> value = null;
			if (_typeHandlers.TryGetValue(base.Type, out value))
			{
				value(cmd);
			}
		}

		private void OnHandleItem(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AttackData attackData = GetAttackData(cmd.battleAttackInfo[i], BattleAttackInfoOption.Item(cmd.battleAttackInfo[i].isMainSkill));
				AddTimelinePerformCmd(attackData, cmd.battleAttackInfo[i].isMainSkill);
				AddAttackPerformCmd(attackData);
				AddWatchPerformCmd(attackData);
			}
			AddUpdateStatusPerformCmd();
		}

		private void OnHandleAttack(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AttackData attackData = GetAttackData(cmd.battleAttackInfo[i]);
				AddTimelinePerformCmd(attackData, cmd.battleAttackInfo[i].isMainSkill);
				AddAttackPerformCmd(attackData);
				AddWatchPerformCmd(attackData);
			}
			AddUpdateStatusPerformCmd();
		}
	}
}
