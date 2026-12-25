using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.FSM.States
{
	public class PerformState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
		}

		private PerformDataHandler _performDataHandler;

		private bool _isPerforming;

		public PerformState(StateMachineBase machine)
			: base(machine)
		{
			base.Request = new HandlerRequest();
			base.Request.RPCType = RPCType.None;
			AddHandler(0, EnHandler.RPCHandler);
			HandlerSpec spec = new HandlerSpec(EnHandler.PerformDataHandler);
			_performDataHandler = (PerformDataHandler)base.HandlerFactory.GetHandler(spec);
		}

		protected override void OnEnter()
		{
			base.Request.OnHandleCB = OnHandleCB;
			ExcuteHandler(0);
			if (SingletonBase<PlayerBattle>.Instance.Cmds.Count > 0)
			{
				PrePerform();
			}
		}

		protected override void OnUpdate()
		{
			if (!_isPerforming && SingletonBase<PlayerBattle>.Instance.Cmds.Count > 0)
			{
				PrePerform();
			}
		}

		protected override void OnLeave()
		{
			_timeLineMng.PreviewCancel();
			base.Request.OnHandleCB = null;
			PerformMng.OnPerformEnd = null;
			_condParams.IsPerformEnd = false;
		}

		protected override void OnHandleCB()
		{
			CheckIsNeedQuickPerform();
		}

		protected virtual void OnPerformEnd()
		{
			_isPerforming = false;
			_condParams.IsPerformEnd = true;
			CheckCondition();
		}

		private void CheckIsNeedQuickPerform()
		{
			if (SingletonBase<PlayerBattle>.Instance.Cmds.Count >= PerformMng.NeedQuickCount)
			{
				PerformMng.IsNeedForcedEnd = true;
			}
			else
			{
				PerformMng.IsNeedForcedEnd = false;
			}
		}

		private void PrePerform()
		{
			CheckIsNeedQuickPerform();
			PerformFromQueue();
		}

		private void PerformFromQueue()
		{
			BattleCmd battleCmd = SingletonBase<PlayerBattle>.Instance.Cmds.Dequeue();
			if (!SingletonBase<PlayerBattle>.Instance.IsMyTurn() && battleCmd.eventType == 10)
			{
				battleCmd = null;
				OnPerformEnd();
				return;
			}
			_isPerforming = true;
			PerformMng.OnPerformEnd = OnPerformEnd;
			_performDataHandler.AddPerformCmd(battleCmd);
			PerformMng.ExecuteAllCmd();
		}
	}
}
