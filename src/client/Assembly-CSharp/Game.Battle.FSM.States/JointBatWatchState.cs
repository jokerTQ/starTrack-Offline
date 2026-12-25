using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class JointBatWatchState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
		}

		private bool _isPerforming;

		private PerformDataHandler _performDataHandler;

		public JointBatWatchState(StateMachineBase machine)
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
			Debug.Log("-------- Enter Joint Watch State --------");
			CheckIsNeedQuickPerform();
			_timeLineMng.GetFirst.Doll.Selected = true;
			_cameraCtrl.ChangeToNomalCenter();
			_cameraCtrl.IsAiMode = true;
			_condParams.IsPerform = false;
			base.Request.OnHandleCB = OnHandleCB;
			ExcuteHandler(0);
		}

		protected override void OnUpdate()
		{
			if (!_isPerforming && SingletonBase<PlayerBattle>.Instance.Cmds.Count > 0)
			{
				StartJointBatPerform();
			}
		}

		protected override void OnLeave()
		{
			Debug.Log("-------- Leave Joint Watch State --------");
			_timeLineMng.GetFirst.Doll.Selected = false;
			_cameraCtrl.IsAiMode = false;
			_condParams.IsJointBatAction = false;
			_condParams.IsPerformEnd = false;
			base.Request.OnHandleCB = null;
			base.OnLeave();
		}

		protected override void OnHandleCB()
		{
			Debug.Log("========= 收到RPC ==========");
			CheckIsNeedQuickPerform();
		}

		protected void OnPerformEnd()
		{
			Debug.Log("=======================演出完畢=====================");
			_isPerforming = false;
			PerformMng.IsAddCmdFinish = false;
			_condParams.IsJointBatAction = SingletonBase<PlayerBattle>.Instance.IsMyTurn();
			_condParams.IsPerformEnd = true;
			CheckCondition();
		}

		private void PreJointBatPerform()
		{
			_condParams.IsPerform = true;
		}

		private void StartJointBatPerform()
		{
			_isPerforming = true;
			PerformMng.OnPerformEnd = OnPerformEnd;
			BattleCmd battleCmd = SingletonBase<PlayerBattle>.Instance.Cmds.Dequeue();
			if (!SingletonBase<PlayerBattle>.Instance.IsMyTurn() && battleCmd.eventType == 10)
			{
				battleCmd = null;
				_isPerforming = false;
			}
			else
			{
				_performDataHandler.AddPerformCmd(battleCmd);
				PerformMng.ExecuteAllCmd();
				Debug.Log("=======================演出開始=====================");
			}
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
	}
}
