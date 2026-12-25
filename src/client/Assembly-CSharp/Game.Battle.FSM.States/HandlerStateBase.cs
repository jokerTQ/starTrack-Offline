using System;
using System.Collections.Generic;
using Game.Battle.Common;
using Game.Battle.TargetHandler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public abstract class HandlerStateBase : BattleSimpleState
	{
		protected class Hook
		{
			public const int EnterState = 0;
		}

		private Dictionary<int, List<HandlerSpec>> _handlerDic = new Dictionary<int, List<HandlerSpec>>();

		private Dictionary<int, List<HandlerSpec>> HandlerDic => _handlerDic;

		protected HandlerRequest Request { get; set; }

		public HandlerStateBase(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void DoChildDispose()
		{
			if (_handlerDic != null)
			{
				_handlerDic.Clear();
			}
			_handlerDic = null;
			if (Request != null)
			{
				Request.Dispose();
			}
			Request = null;
			base.DoChildDispose();
		}

		protected override void OnEnter()
		{
		}

		protected override void OnUpdate()
		{
			StateTimer.Update();
		}

		protected override void OnLeave()
		{
			StateTimer.Quit();
			_condParams.IsPerform = false;
		}

		protected virtual void OnHandleCB()
		{
		}

		protected void StartPerform()
		{
			_condParams.IsPerform = true;
			CheckCondition();
		}

		protected void AddHandler(int hook, EnHandler enHandler, params HandlerConditionBase[] conditions)
		{
			List<HandlerSpec> value = null;
			if (!HandlerDic.TryGetValue(hook, out value))
			{
				value = new List<HandlerSpec>();
				HandlerDic.Add(hook, value);
			}
			value.Add(new HandlerSpec(enHandler, conditions));
		}

		protected void ExcuteHandler(int hook)
		{
			List<HandlerSpec> value = null;
			if (HandlerDic.TryGetValue(hook, out value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					base.HandlerFactory.GetHandler(value[i]).Excute(Request);
				}
			}
		}

		protected void WaitForSeconds(float time, Action callBack)
		{
			StateTimer.WaitForSeconds(time, callBack);
		}
	}
}
