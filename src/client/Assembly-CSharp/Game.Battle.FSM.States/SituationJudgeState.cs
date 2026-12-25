using Game.Battle.Cameras;
using Game.Battle.Situation;
using Game.Battle.Situation.Handler;
using Game.Core.Common.FSM;

namespace Game.Battle.FSM.States
{
	public class SituationJudgeState : BattleSimpleState
	{
		private SituationCtrl SituationCtrl { get; set; }

		public SituationJudgeState(StateMachineBase machine)
			: base(machine)
		{
			SituationCtrl = new SituationCtrl();
			SituationCtrl.AddSituation(new ArtSituation(base.UserData));
			SituationCtrl.AddSituation(new NerfSituation(base.UserData));
			SituationCtrl.AddSituation(new SBreakSituation(base.UserData));
			SituationCtrl.AddSituation(new AISituation(base.UserData));
			SituationCtrl.AddSituation(new JointBatSituation(base.UserData));
			SituationCtrl.AddSituation(new EntrustAISituation(base.UserData));
			SituationCtrl.AddSituation(new PlayerSituation(base.UserData));
		}

		protected override void OnEnter()
		{
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
			_panelBattle.SpeedMod.RefreshBattleSpeed();
			SituationCtrl.Execute();
			CheckCondition();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
			_condParams.IsSBreak = false;
			_condParams.IsArtCast = false;
			_condParams.IsPlayer = false;
			_condParams.IsAI = false;
		}
	}
}
