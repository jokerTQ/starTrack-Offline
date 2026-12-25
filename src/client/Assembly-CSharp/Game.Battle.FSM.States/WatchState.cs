using Game.Battle.Cameras;
using Game.Battle.Mouse;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Conditions;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class WatchState : SelectStateBase
	{
		public WatchState(StateMachineBase machine)
			: base(machine)
		{
			ValidSelectionCond validSelectionCond = new ValidSelectionCond(base.UserData);
			AddHandler(EnHook.EnterState, EnHandler.MapShowHandler);
			AddHandler(EnHook.EnterState, EnHandler.CursorHandler);
			AddHandler(EnHook.EnterState, EnHandler.AddGrayMaskHandler);
			AddHandler(EnHook.EnterState, EnHandler.CreateAreaHandler);
			AddHandler(EnHook.EnterState, EnHandler.AreaFollowUnitHandler);
			AddHandler(EnHook.EnterState, EnHandler.CameraViewHandler);
			AddCondition(EnHook.MouseDrag, validSelectionCond);
			AddHandler(EnHook.MouseDrag, EnHandler.TileDragSelectHandler);
			AddCondition(EnHook.MouseClick, validSelectionCond);
			AddHandler(EnHook.MouseClick, EnHandler.CameraViewHandler, validSelectionCond);
			AddHandler(EnHook.MouseClick, EnHandler.WatchHandler, validSelectionCond);
			AddHandler(EnHook.ClickLock, EnHandler.UnitNameHandler);
			AddHandler(EnHook.ClickLock, EnHandler.CursorHandler, validSelectionCond);
			AddHandler(EnHook.ClickLock, EnHandler.AreaFollowUnitHandler);
			AddHandler(EnHook.ClickLock, EnHandler.UnitSelectHpBarHandler);
			AddHandler(EnHook.MouseCancel, EnHandler.CancelResetHandler);
			AddHandler(EnHook.TargetCancel, EnHandler.TargetCancelHandler);
		}

		protected override void OnEnterState()
		{
			_panelBattle.CancelBtnCtrl.OnShow();
			_panelBattle.TargetCheck.OnShow();
			_mouseInput.MouseStatus = EnMouseStatus.On;
			EventDelegate.Add(_panelBattle.CancelBtnCtrl.CancelBtn.onClick, OnCancelBtnClick);
			base.NowSkill = SkillInfo.Watch;
			base.Ans = base.SelectStrategy[base.NowSkill.TargetInfo.Select];
			base.Request = new HandlerRequest();
			base.Request.WatchMode = true;
			base.Request.EnCamera = EnBCState.AttackViewState;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(base.Ans.ClosestTile);
			base.Request.CurrTile = base.Ans.ClosestTile;
			ExcuteHandler(EnHook.EnterState);
			_mouseInput.SetFirstSelectFrame(base.Ans.ClosestTile.gameObject);
			_mouseInput.SetBlock(isNeed: false);
			_panelBattle.RoleName.Show(base.Ans.ClosestTile.Data.Unit);
			_panelBattle.BattleHpBarCtrl.ShowHpBar(base.Ans.ClosestTile.Data.Unit);
		}

		protected override void OnUpdate()
		{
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
			base.Request.WatchMode = true;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(e.Tile);
			base.Request.CameraTarget = e.ScreenCenter.transform;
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
			_mouseInput.CanHit = base.Request.AttackData.CanHit;
			if (base.Request.AttackData.CanHit)
			{
				ExcuteHandler(EnHook.ClickLock);
			}
		}

		protected override void On_BattleSelectState_MouseClick(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.EnCamera = EnBCState.NVLinearState;
			base.Request.Answer = base.Ans;
			base.Request.AttackData = ParseAttackData(e.Tile);
			if (e.Tile.Data.Unit == null)
			{
				base.Request.CurrTile = e.Tile;
			}
			else
			{
				base.Request.CurrTile = _mapManager.GetTile(e.Tile.Data.Unit.Deployment.Center);
			}
			base.Request.BeganSendRPC = base.RemoveListener;
			base.Request.OnRPCEndCB = base.AddListener;
			ExcuteHandler(EnHook.MouseClick);
		}

		protected override void OnCancel(BattleMouseEvent e)
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVLinearState;
			ExcuteHandler(EnHook.MouseCancel);
			SwitchCancel();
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
		}

		private void OnCancelBtnClick()
		{
			base.Request = new HandlerRequest();
			base.Request.Answer = base.Ans;
			base.Request.EnCamera = EnBCState.NVLinearState;
			ExcuteHandler(EnHook.MouseCancel);
			SwitchCancel();
			_mouseInput.ResetSelectFrame();
		}

		private void SwitchCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}
	}
}
