using Game.Battle.FSM;
using Game.Battle.Role;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;

namespace Game.Battle.Situation
{
	public abstract class SituationBase
	{
		protected ConditionParams _condParams;

		protected TimeLineManager _timeLineMng;

		protected BattleUnit NowUnit => _timeLineMng.GetFirst;

		protected SituationBase Successor { get; set; }

		public SituationBase(StateUserData userData)
		{
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_condParams = userData.Get<ConditionParams>("ConditionParams");
		}

		public void SetSuccessor(SituationBase successor)
		{
			Successor = successor;
		}

		public virtual void Handle()
		{
			if (HandleCondition())
			{
				OnHandle();
			}
			else if (Successor != null)
			{
				Successor.Handle();
			}
		}

		protected abstract bool HandleCondition();

		protected abstract void OnHandle();
	}
}
