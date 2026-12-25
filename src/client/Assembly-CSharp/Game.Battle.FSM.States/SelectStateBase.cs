using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Mouse;
using Game.Battle.Role;
using Game.Battle.SelectStrategy;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public abstract class SelectStateBase : BattleSimpleState
	{
		protected enum EnHook
		{
			EnterState,
			MouseDrag,
			MouseClick,
			ClickLock,
			ConfirmSuccess,
			MouseCancel,
			ButtonCancel,
			TargetCancel
		}

		protected class EnHookComparer : IEqualityComparer<EnHook>
		{
			private static EnHookComparer _inst;

			public static EnHookComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new EnHookComparer();
					}
					return _inst;
				}
			}

			public bool Equals(EnHook x, EnHook y)
			{
				return x == y;
			}

			public int GetHashCode(EnHook x)
			{
				return (int)x;
			}
		}

		private Dictionary<EnHook, List<HandlerSpec>> _handlerDic = new Dictionary<EnHook, List<HandlerSpec>>(EnHookComparer.CommInst);

		private Dictionary<EnHook, List<HandlerConditionBase>> _condDic = new Dictionary<EnHook, List<HandlerConditionBase>>(EnHookComparer.CommInst);

		protected BattleUnit NowUnit => _timeLineMng.GetFirst;

		protected BattleRoleProperty NowProperty => _timeLineMng.GetFirst.Property;

		protected SkillInfo NowSkill
		{
			get
			{
				return NowUnit.CurrSelectSkill;
			}
			set
			{
				NowUnit.CurrSelectSkill = value;
			}
		}

		protected Dictionary<EnHook, List<HandlerSpec>> HandlerDic => _handlerDic;

		protected Dictionary<EnHook, List<HandlerConditionBase>> CondDic => _condDic;

		protected HandlerRequest Request { get; set; }

		protected SelectStrategyCtrl SelectStrategy { get; set; }

		protected SelectAnswer Ans { get; set; }

		public SelectStateBase(StateMachineBase machine)
			: base(machine)
		{
			Request = new HandlerRequest();
			SelectStrategy = new SelectStrategyCtrl(base.UserData);
		}

		protected sealed override void OnEnter()
		{
			AddListener();
			OnEnterState();
		}

		protected override void OnUpdate()
		{
		}

		protected sealed override void OnLeave()
		{
			RemoveListener();
			_condParams.IsCancel = false;
			_condParams.IsPerform = false;
			NowSkill = null;
			OnLeaveState();
		}

		protected abstract void OnEnterState();

		protected abstract void OnLeaveState();

		protected abstract void On_BattleSelectState_MouseDrag(BattleMouseEvent e);

		protected abstract void On_BattleSelectState_MouseClick(BattleMouseEvent e);

		protected abstract void OnBattleSelectStateClickLock(BattleMouseEvent e);

		protected virtual void OnTargetCancel(BattleMouseEvent e)
		{
		}

		protected virtual void OnCancel(BattleMouseEvent e)
		{
		}

		protected virtual void OnHandleCB()
		{
		}

		protected AttackData ParseAttackData(MapTile tile)
		{
			if (!Ans.IsValidSelection(tile))
			{
				return AttackData.Empty;
			}
			if (NowSkill == SkillInfo.Move)
			{
				return _mapManager.GetMovePath(NowUnit, tile.Data.Point);
			}
			if (NowSkill.TargetInfo.SelectMap)
			{
				return _mapManager.GetAttackPath(NowUnit, tile.Data.Point, NowUnit.CurrRng);
			}
			return _mapManager.GetAttackPath(NowUnit, tile.Data.Unit, NowUnit.CurrRng);
		}

		protected void AddHandler(EnHook hook, EnHandler enHandler, params HandlerConditionBase[] conditions)
		{
			List<HandlerSpec> value = null;
			if (!HandlerDic.TryGetValue(hook, out value))
			{
				value = new List<HandlerSpec>();
				HandlerDic.Add(hook, value);
			}
			value.Add(new HandlerSpec(enHandler, conditions));
		}

		protected void AddCondition(EnHook hook, HandlerConditionBase conditions)
		{
			List<HandlerConditionBase> value = null;
			if (!CondDic.TryGetValue(hook, out value))
			{
				value = new List<HandlerConditionBase>();
				CondDic.Add(hook, value);
			}
			value.Add(conditions);
		}

		protected void RemoveCondition(EnHook hook, HandlerConditionBase conditions)
		{
			if (CondDic.ContainsKey(hook))
			{
				CondDic[hook].Remove(conditions);
			}
		}

		protected void ExcuteHandler(EnHook hook)
		{
			List<HandlerConditionBase> value = null;
			if (CondDic.TryGetValue(hook, out value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					value[i].UpdateRequest(Request);
				}
			}
			List<HandlerSpec> value2 = null;
			if (HandlerDic.TryGetValue(hook, out value2))
			{
				for (int j = 0; j < value2.Count; j++)
				{
					base.HandlerFactory.GetHandler(value2[j]).Excute(Request);
				}
			}
		}

		protected void AddListener()
		{
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.RIGHT_CLICK, OnCancel);
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.MOUSE_DRAG, On_BattleSelectState_MouseDrag);
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.LEFT_CLICK, On_BattleSelectState_MouseClick);
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.CLICK_LOCK, OnBattleSelectStateClickLock);
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.TARGET_CANCEL, OnTargetCancel);
		}

		protected void RemoveListener()
		{
			_mouseInput.Event.RemoveExistListener(BattleMouseEvent.RIGHT_CLICK, OnCancel);
			_mouseInput.Event.RemoveExistListener(BattleMouseEvent.MOUSE_DRAG, On_BattleSelectState_MouseDrag);
			_mouseInput.Event.RemoveExistListener(BattleMouseEvent.LEFT_CLICK, On_BattleSelectState_MouseClick);
			_mouseInput.Event.RemoveExistListener(BattleMouseEvent.CLICK_LOCK, OnBattleSelectStateClickLock);
			_mouseInput.Event.RemoveExistListener(BattleMouseEvent.TARGET_CANCEL, OnTargetCancel);
		}
	}
}
