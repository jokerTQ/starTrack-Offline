using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.FSM.States
{
	public class ContinuePerformState : PerformState
	{
		public ContinuePerformState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			base.OnEnter();
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
			_condParams.IsTurnStart = false;
		}

		protected override void OnPerformEnd()
		{
			if (SingletonBase<PlayerBattle>.Instance.IsBattleFinish)
			{
				_condParams.IsPerformEnd = true;
			}
			else
			{
				_condParams.IsTurnStart = true;
			}
			CheckCondition();
		}
	}
}
