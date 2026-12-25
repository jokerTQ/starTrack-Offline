using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.Situation.Handler
{
	public class JointBatSituation : SituationBase
	{
		public JointBatSituation(StateUserData userData)
			: base(userData)
		{
		}

		protected override bool HandleCondition()
		{
			if (!SingletonBase<PlayerBattle>.Instance.IsMyTurn())
			{
				return true;
			}
			return false;
		}

		protected override void OnHandle()
		{
			_condParams.IsJointBatWatch = true;
		}
	}
}
