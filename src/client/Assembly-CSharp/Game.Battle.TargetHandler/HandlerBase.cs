using System;
using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Map;
using Game.Battle.Mouse;
using Game.Battle.Mouse.Cursor;
using Game.Battle.Perform;
using Game.Battle.Res;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;
using Game.Gui.Panel;
using Game.Item;

namespace Game.Battle.TargetHandler
{
	public abstract class HandlerBase : IDisposable
	{
		protected BattleResManager ResManager;

		protected MapManager _mapManager;

		protected TimeLineManager _timeLineMng;

		protected TeamCtrl _teamCtrl;

		protected BattleUnitManager _unitManager;

		protected BatCameraCtrl _cameraCtrl;

		protected MouseInputer _mouseInput;

		protected BatCursorCtrl _cursorCtrl;

		protected SkillAreaCtrl _areaCtrl;

		protected AttackRangeCtrl _rngCtrl;

		private List<HandlerConditionBase> _conditions;

		protected PanelBattle _panelBattle;

		protected PerformManager PerformMng;

		protected StateUserData UserData;

		protected BattleUnit NowUnit => _timeLineMng.GetFirst;

		protected BattleRoleProperty NowProperty => _timeLineMng.GetFirst.Property;

		protected SkillInfo NowSkill => NowUnit.CurrSelectSkill;

		protected ItemStruct NowItem => NowUnit.CurrSelectItem;

		protected bool _isItem
		{
			get
			{
				return NowUnit.IsUseItem;
			}
			set
			{
				NowUnit.IsUseItem = value;
			}
		}

		public HandlerBase(StateUserData userData, params HandlerConditionBase[] conditions)
		{
			UserData = userData;
			_conditions = new List<HandlerConditionBase>(conditions);
			ResManager = UserData.Get<BattleResManager>("ResManager");
			_mapManager = userData.Get<MapManager>("MapManager");
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_teamCtrl = userData.Get<TeamCtrl>("TeamCtrl");
			_unitManager = userData.Get<BattleUnitManager>("UnitManager");
			_cameraCtrl = userData.Get<BatCameraCtrl>("CameraCtrl");
			_mouseInput = userData.Get<MouseInputer>("MouseInputer");
			_cursorCtrl = userData.Get<BatCursorCtrl>("CursorCtrl");
			_areaCtrl = userData.Get<SkillAreaCtrl>("SkillAreaCtrl");
			_rngCtrl = userData.Get<AttackRangeCtrl>("AttackRangeCtrl");
			_panelBattle = UserData.Get<PanelBattle>("PanelBattle");
			PerformMng = userData.Get<PerformManager>("PerformMng");
		}

		public virtual void Dispose()
		{
			UserData = null;
			if (_conditions != null && _conditions.Count > 0)
			{
				_conditions.Clear();
			}
			_conditions = null;
			ResManager = null;
			_mapManager = null;
			_timeLineMng = null;
			_teamCtrl = null;
			_unitManager = null;
			_cameraCtrl = null;
			_mouseInput = null;
			_cursorCtrl = null;
			_areaCtrl = null;
			_rngCtrl = null;
			_panelBattle = null;
			PerformMng = null;
		}

		public void ResetConditions(params HandlerConditionBase[] conditions)
		{
			_conditions.Clear();
			for (int i = 0; i < conditions.Length; i++)
			{
				_conditions.Add(conditions[i]);
			}
		}

		public void Excute(HandlerRequest request)
		{
			for (int i = 0; i < _conditions.Count; i++)
			{
				if (!_conditions[i].IsPassed)
				{
					return;
				}
			}
			OnExcute(request);
		}

		protected abstract void OnExcute(HandlerRequest request);
	}
}
