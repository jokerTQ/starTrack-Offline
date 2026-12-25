using System;
using Game.Battle.Cameras;
using Game.Battle.Map;
using Game.Battle.Mouse;
using Game.Battle.Mouse.Cursor;
using Game.Battle.Perform;
using Game.Battle.Res;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.FSM.States
{
	public abstract class BattleSimpleState : StateBase
	{
		protected ConditionParams _condParams;

		protected BattleResManager ResManager;

		protected MapManager _mapManager;

		protected TimeLineManager _timeLineMng;

		protected TeamCtrl _teamCtrl;

		protected BattleUnitManager _unitManager;

		protected AppearSetter _appearSetter;

		protected BatCameraCtrl _cameraCtrl;

		protected MouseInputer _mouseInput;

		protected BatCursorCtrl _cursorCtrl;

		protected PanelBattle _panelBattle;

		protected SkillAreaCtrl _areaCtrl;

		protected AttackRangeCtrl _rngCtrl;

		protected PerformManager PerformMng;

		protected HandlerFactory HandlerFactory { get; set; }

		public BattleSimpleState(StateMachineBase machine)
			: base(machine)
		{
			_condParams = base.UserData.Get<ConditionParams>("ConditionParams");
			ResManager = base.UserData.Get<BattleResManager>("ResManager");
			_mapManager = base.UserData.Get<MapManager>("MapManager");
			_timeLineMng = base.UserData.Get<TimeLineManager>("TimeLineManager");
			_teamCtrl = base.UserData.Get<TeamCtrl>("TeamCtrl");
			_unitManager = base.UserData.Get<BattleUnitManager>("UnitManager");
			_appearSetter = base.UserData.Get<AppearSetter>("AppearSetter");
			_cameraCtrl = base.UserData.Get<BatCameraCtrl>("CameraCtrl");
			_mouseInput = base.UserData.Get<MouseInputer>("MouseInputer");
			_cursorCtrl = base.UserData.Get<BatCursorCtrl>("CursorCtrl");
			_panelBattle = base.UserData.Get<PanelBattle>("PanelBattle");
			_areaCtrl = base.UserData.Get<SkillAreaCtrl>("SkillAreaCtrl");
			_rngCtrl = base.UserData.Get<AttackRangeCtrl>("AttackRangeCtrl");
			PerformMng = base.UserData.Get<PerformManager>("PerformMng");
			HandlerFactory = base.UserData.Get<HandlerFactory>("HandlerFactory");
		}

		protected override void DoChildDispose()
		{
			ResManager = null;
			_mapManager = null;
			_timeLineMng = null;
			_teamCtrl = null;
			_unitManager = null;
			_appearSetter = null;
			_cameraCtrl = null;
			_mouseInput = null;
			_cursorCtrl = null;
			_panelBattle = null;
			_areaCtrl = null;
			_rngCtrl = null;
			PerformMng = null;
			HandlerFactory = null;
		}

		protected void Deinitialize()
		{
			base.UserData.Get<Action>("Deinitialize")();
		}
	}
}
