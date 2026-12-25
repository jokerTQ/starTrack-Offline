using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class SBreakUIBeginState : SBreakUIState
	{
		public SBreakUIBeginState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnLeave()
		{
			base.OnLeave();
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
		}

		protected override void OnCancel()
		{
			StartCancel();
		}

		protected override void OnRPCSuccess()
		{
			StartJudgeSBreak();
		}

		protected override void OnRPCFail()
		{
			StartCancel();
		}
	}
}
