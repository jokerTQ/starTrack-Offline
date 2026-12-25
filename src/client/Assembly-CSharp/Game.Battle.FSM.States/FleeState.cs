using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class FleeState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
			public const int OnClick = 1;
		}

		public FleeState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(0, EnHandler.FleePreviewHandler);
			AddHandler(1, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			base.Request = new HandlerRequest();
			ExcuteHandler(0);
			_panelBattle.FleeMenu.OnClickCB = OnClick;
			int num = SingletonBase<PlayerBattle>.Instance.RetreatRate + _timeLineMng.GetFirst.Property.Data.retreatRate;
			if (num > 100)
			{
				num = 100;
			}
			_panelBattle.FleeMenu.Show(num);
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
			if (Input.GetMouseButtonDown(1))
			{
				OnClick(value: false);
			}
		}

		protected override void OnLeave()
		{
			_condParams.IsCancel = false;
			_condParams.IsPerformEnd = false;
			base.OnLeave();
		}

		private void OnClick(bool value)
		{
			if (_panelBattle.FleeMenu.IsShow)
			{
				_panelBattle.FleeMenu.OnClickCB = null;
				_panelBattle.FleeMenu.Hide();
				if (value)
				{
					OnMouseClick();
				}
				else
				{
					OnCancel();
				}
			}
		}

		private void OnMouseClick()
		{
			base.Request = new HandlerRequest();
			base.Request.RPCType = RPCType.Flee;
			base.Request.OnHandleCB = OnHandleCB;
			base.Request.OnRPCEndCB = OnRPCEndCB;
			ExcuteHandler(1);
		}

		private void OnCancel()
		{
			_timeLineMng.PreviewCancel();
			StartCancel();
		}

		protected override void OnHandleCB()
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
		}

		private void OnRPCEndCB()
		{
			_panelBattle.FleeMsg.Show(OnMsgClose);
		}

		private void OnMsgClose()
		{
			if (SingletonBase<PlayerBattle>.Instance.IsRetreat)
			{
				if (ResManager.FleeSfxAudioRes != null)
				{
					ResManager.FleeSfxAudioRes.PlayCtrl.Play(base.Deinitialize);
				}
				else
				{
					Deinitialize();
				}
			}
			else
			{
				StartPerform();
			}
		}

		private void StartCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}
	}
}
