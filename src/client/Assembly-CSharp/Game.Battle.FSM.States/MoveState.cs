using Game.Battle.Cameras;
using Game.Battle.Mouse;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Conditions;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class MoveState : SelectStateBase
	{
		public MoveState(StateMachineBase machine)
			: base(machine)
		{
			ValidMoveableCond validMoveableCond = new ValidMoveableCond(base.UserData);
			AddHandler(EnHook.EnterState, EnHandler.MapShowHandler);
			AddHandler(EnHook.EnterState, EnHandler.MapMoveRangeHandler);
			AddHandler(EnHook.EnterState, EnHandler.MovePreviewHandler);
			AddHandler(EnHook.EnterState, EnHandler.CameraViewHandler);
			AddHandler(EnHook.MouseDrag, EnHandler.TileDragSelectHandler);
			AddHandler(EnHook.MouseDrag, EnHandler.MovePreviewHandler);
			AddCondition(EnHook.MouseClick, validMoveableCond);
			AddHandler(EnHook.MouseClick, EnHandler.RPCHandler, validMoveableCond);
			AddHandler(EnHook.ConfirmSuccess, EnHandler.MoveConfirmHandler);
			AddHandler(EnHook.MouseCancel, EnHandler.MoveCancelHandler);
			AddHandler(EnHook.TargetCancel, EnHandler.TargetCancelHandler);
		}

		protected override void OnEnterState()
		{
			_panelBattle.CancelBtnCtrl.OnShow();
			_mouseInput.MouseStatus = EnMouseStatus.On;
			EventDelegate.Add(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
			base.NowSkill = SkillInfo.Move;
			base.Ans = base.SelectStrategy[base.NowSkill.TargetInfo.Select];
			base.Request = new HandlerRequest();
			base.Request.EnCamera = EnBCState.MoveViewState;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(base.Ans.ClosestTile);
			base.Request.CurrTile = base.Ans.ClosestTile;
			_mouseInput.SetFirstSelectFrame(base.Ans.ClosestTile.gameObject);
			_mouseInput.SetBlock(isNeed: false);
			ExcuteHandler(EnHook.EnterState);
			_timeLineMng.ShowMovePreview(base.Request.AttackData);
		}

		protected override void OnLeaveState()
		{
			_panelBattle.CancelBtnCtrl.OnHide();
			_panelBattle.TargetCheck.OnHide();
			EventDelegate.Remove(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
		}

		protected override void On_BattleSelectState_MouseDrag(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.CameraTarget = e.ScreenCenter.transform;
			base.Request.AttackData = ParseAttackData(e.Tile);
			base.Request.CurrTile = e.Tile;
			ExcuteHandler(EnHook.MouseDrag);
		}

		protected override void OnBattleSelectStateClickLock(BattleMouseEvent e)
		{
			_mouseInput.CanHit = base.Request.AttackData.CanHit;
			if (!base.Request.AttackData.CanHit)
			{
				_panelBattle.TargetCheck.OnHide();
			}
			else
			{
				_panelBattle.TargetCheck.OnShow();
			}
		}

		protected override void On_BattleSelectState_MouseClick(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(e.Tile);
			base.Request.CurrTile = e.Tile;
			base.Request.BeganSendRPC = base.RemoveListener;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = StartPerform;
			base.Request.RPCType = RPCType.Move;
			if (base.Request.AttackData.CanHit)
			{
				ExcuteHandler(EnHook.MouseClick);
			}
		}

		protected override void OnCancel(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVLinearState;
			ExcuteHandler(EnHook.MouseCancel);
			StartCancel();
		}

		protected override void OnHandleCB()
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVDirectState;
			ExcuteHandler(EnHook.ConfirmSuccess);
		}

		private void OnCancelBtnClick()
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVLinearState;
			ExcuteHandler(EnHook.MouseCancel);
			StartCancel();
			_mouseInput.ResetSelectFrame();
		}

		private void StartCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}

		private void StartPerform()
		{
			_condParams.IsPerform = true;
			CheckCondition();
		}
	}
}
