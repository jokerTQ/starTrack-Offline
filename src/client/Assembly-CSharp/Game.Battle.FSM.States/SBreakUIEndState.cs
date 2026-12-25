using Game.Battle.Cameras;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class SBreakUIEndState : SBreakUIState
	{
		public SBreakUIEndState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnLeave()
		{
			base.OnLeave();
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
		}

		protected override void OnCancel()
		{
			StartNextTurn();
		}

		protected override void OnRPCSuccess()
		{
			StartNextTurn();
		}

		protected override void OnRPCFail()
		{
			StartNextTurn();
		}
	}
}
