using Game.Battle.Cameras;
using Game.Battle.Mouse;
using Game.Battle.Role;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Conditions;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class AttackState : SelectStateBase
	{
		public AttackState(StateMachineBase machine)
			: base(machine)
		{
			ValidSelectionCond validSelectionCond = new ValidSelectionCond(base.UserData);
			AddHandler(EnHook.EnterState, EnHandler.MapShowHandler);
			AddHandler(EnHook.EnterState, EnHandler.MapMoveRangeHandler);
			AddHandler(EnHook.EnterState, EnHandler.CursorHandler);
			AddHandler(EnHook.EnterState, EnHandler.RngHandler);
			AddHandler(EnHook.EnterState, EnHandler.AddGrayMaskHandler);
			AddHandler(EnHook.EnterState, EnHandler.CreateAreaHandler);
			AddHandler(EnHook.EnterState, EnHandler.AreaFollowUnitHandler);
			AddHandler(EnHook.EnterState, EnHandler.AttackPreviewHandler);
			AddHandler(EnHook.EnterState, EnHandler.CameraViewHandler);
			AddHandler(EnHook.MouseDrag, EnHandler.TileDragSelectHandler);
			AddHandler(EnHook.MouseClick, EnHandler.UnitNameHandler);
			AddCondition(EnHook.MouseClick, validSelectionCond);
			AddHandler(EnHook.MouseClick, EnHandler.RPCHandler, validSelectionCond);
			AddCondition(EnHook.ClickLock, validSelectionCond);
			AddHandler(EnHook.ClickLock, EnHandler.UnitNameHandler);
			AddHandler(EnHook.ClickLock, EnHandler.CursorHandler, validSelectionCond);
			AddHandler(EnHook.ClickLock, EnHandler.AreaFollowTileHandler);
			AddHandler(EnHook.ClickLock, EnHandler.AreaFollowUnitHandler);
			AddHandler(EnHook.ClickLock, EnHandler.UnitSelectHpBarHandler);
			AddHandler(EnHook.ConfirmSuccess, EnHandler.ConfirmResetHandler);
			AddHandler(EnHook.MouseCancel, EnHandler.CancelResetHandler);
			AddHandler(EnHook.TargetCancel, EnHandler.TargetCancelHandler);
		}

		protected override void OnEnterState()
		{
			_panelBattle.CancelBtnCtrl.OnShow();
			_panelBattle.TargetCheck.OnShow();
			_mouseInput.MouseStatus = EnMouseStatus.On;
			EventDelegate.Add(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
			base.NowSkill = base.NowProperty.NormalAttack;
			base.Ans = base.SelectStrategy[base.NowSkill.TargetInfo.Select];
			base.Request = new HandlerRequest();
			base.Request.EnCamera = EnBCState.AttackViewState;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(base.Ans.ClosestTile);
			base.Request.Delay = base.NowSkill.Delay;
			base.Request.CurrTile = base.Ans.ClosestTile;
			base.Request.Rng = ((!_mapManager.Moveable(base.NowUnit, base.NowProperty.Mov)) ? base.NowUnit.CurrRng : (base.NowProperty.Mov + base.NowUnit.CurrRng));
			ExcuteHandler(EnHook.EnterState);
			_mouseInput.SetFirstSelectFrame(base.Ans.ClosestTile.gameObject);
			_mouseInput.SetBlock(isNeed: false);
			_panelBattle.RoleName.Show(base.Ans.ClosestTile.Data.Unit);
			_panelBattle.BattleHpBarCtrl.ShowHpBar(base.Ans.ClosestTile.Data.Unit);
			_timeLineMng.ShowAttackPreview(_areaCtrl.CurrentArea.GetHitTargets(), base.NowSkill, base.Request.AttackData.CanHit, base.Request.Delay);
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
			base.Request.Delay = base.NowSkill.Delay;
			base.Request.CurrTile = e.Tile;
			ExcuteHandler(EnHook.MouseDrag);
		}

		protected override void OnBattleSelectStateClickLock(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(e.Tile);
			base.Request.Delay = base.NowSkill.Delay;
			base.Request.CurrTile = e.Tile;
			BattleUnit unit = base.Request.CurrTile.Data.Unit;
			bool flag = false;
			if (unit != null && unit.GameTeam == EnTeam.Enemy)
			{
				flag = true;
			}
			if (!base.Request.AttackData.CanHit && !flag)
			{
				_mouseInput.CanHit = false;
				return;
			}
			if ((bool)_mouseInput)
			{
				_panelBattle.TargetCheck.OnShow();
				_mouseInput.CanHit = true;
			}
			ExcuteHandler(EnHook.ClickLock);
		}

		protected override void On_BattleSelectState_MouseClick(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.EnCamera = EnBCState.NVLinearState;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(e.Tile);
			base.Request.CurrTile = e.Tile;
			base.Request.CastTargets = _areaCtrl.CurrentArea.GetHitTargets();
			base.Request.BeganSendRPC = base.RemoveListener;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = StartPerform;
			base.Request.RPCType = ((!base.Request.AttackData.CanHit) ? RPCType.Move : RPCType.Attack);
			ExcuteHandler(EnHook.MouseClick);
		}

		protected override void OnCancel(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVLinearState;
			ExcuteHandler(EnHook.MouseCancel);
			StartCancel();
		}

		protected override void OnTargetCancel(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.AttackViewState;
			ExcuteHandler(EnHook.TargetCancel);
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
