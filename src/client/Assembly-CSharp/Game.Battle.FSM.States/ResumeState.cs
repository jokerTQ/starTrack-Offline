using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.FSM.States
{
	public class ResumeState : BattleSimpleState
	{
		public ResumeState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			if (SingletonBase<PlayerBattle>.Instance.IsResume)
			{
				if (SingletonBase<PlayerBattle>.Instance.IsBattleFinish)
				{
					TurnEnd();
				}
				else if (SingletonBase<PlayerBattle>.Instance.ResumeOpening)
				{
					ResumeStartSkill();
				}
				else
				{
					TurnStart();
				}
			}
			else
			{
				NewGameStart();
			}
			_timeLineMng.RefreshMainQueue();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
			_condParams.IsGameStart = false;
			_condParams.IsStartSkill = false;
			_condParams.IsTurnStart = false;
			_condParams.IsPerformEnd = false;
		}

		private void NewGameStart()
		{
			_condParams.IsGameStart = true;
			CheckCondition();
		}

		private void ResumeStartSkill()
		{
			_condParams.IsStartSkill = true;
			CheckCondition();
		}

		private void TurnStart()
		{
			_condParams.IsTurnStart = true;
			CheckCondition();
		}

		private void TurnEnd()
		{
			_condParams.IsPerformEnd = true;
			CheckCondition();
		}
	}
}
