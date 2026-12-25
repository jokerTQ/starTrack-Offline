using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class ArtCastState : BattleSimpleState
	{
		private enum EnHook
		{
			EnterState,
			ConfirmSuccess
		}

		private class EnHookComparer : IEqualityComparer<EnHook>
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

		private BattleUnit NowUnit => _timeLineMng.GetFirst;

		private BattleRoleProperty NowProperty => _timeLineMng.GetFirst.Property;

		private SkillInfo NowSkill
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

		private Dictionary<EnHook, List<HandlerSpec>> HandlerDic => _handlerDic;

		private HandlerRequest Request { get; set; }

		public ArtCastState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(EnHook.EnterState, EnHandler.RPCHandler);
			AddHandler(EnHook.ConfirmSuccess, EnHandler.ArtCastConfirmHandler);
		}

		protected override void OnEnter()
		{
			_cameraCtrl.OnApproachStopCB = OnCameraStop;
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
			_condParams.IsPerform = false;
			_condParams.IsWin = false;
			_condParams.IsLose = false;
		}

		private void OnCancel()
		{
			if (!SingletonBase<PlayerBattle>.Instance.IsBattleFinish)
			{
				Debug.LogWarning("戰鬥還沒結束前不應該取消這個狀態");
				CommonUtil.ShowErrorMsgAndReturnInit(2000132);
			}
			if (SingletonBase<PlayerBattle>.Instance.IsGameWin)
			{
				_condParams.IsWin = true;
			}
			else
			{
				_condParams.IsLose = true;
			}
			CheckCondition();
		}

		private void OnCameraStop()
		{
			_cameraCtrl.OnApproachStopCB = null;
			_areaCtrl.GetSpellArea(NowUnit);
			NowSkill = _areaCtrl.CurrentArea.Spec.Skill;
			OnEnterState();
		}

		private void OnEnterState()
		{
			Request = new HandlerRequest();
			Request.AttackData = new AttackData(value: true);
			Request.Delay = NowSkill.Delay;
			Request.CurrTile = GetAreaFocusTile();
			Request.CastTargets = _areaCtrl.CurrentArea.GetHitTargets();
			Request.OnHandleCB = OnRPCSuccessCB;
			Request.OnRPCEndCB = StartPerform;
			Request.RPCType = RPCType.Attack;
			ExcuteHandler(EnHook.EnterState);
		}

		private void OnRPCSuccessCB()
		{
			ExcuteHandler(EnHook.ConfirmSuccess);
		}

		private void StartPerform()
		{
			_condParams.IsPerform = true;
			CheckCondition();
		}

		private MapTile GetAreaFocusTile()
		{
			if (NowSkill.TargetInfo.SelectMap)
			{
				return (MapTile)_areaCtrl.CurrentArea.Target;
			}
			BattleUnit battleUnit = (BattleUnit)_areaCtrl.CurrentArea.Target;
			return _mapManager.GetTile(battleUnit.Deployment.Center);
		}

		private void AddHandler(EnHook hook, EnHandler enHandler, params HandlerConditionBase[] conditions)
		{
			List<HandlerSpec> value = null;
			if (!HandlerDic.TryGetValue(hook, out value))
			{
				value = new List<HandlerSpec>();
				HandlerDic.Add(hook, value);
			}
			value.Add(new HandlerSpec(enHandler, conditions));
		}

		private void ExcuteHandler(EnHook hook)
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
	}
}
