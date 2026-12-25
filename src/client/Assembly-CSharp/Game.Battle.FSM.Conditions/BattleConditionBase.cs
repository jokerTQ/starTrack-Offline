using Game.Core.Common.FSM;

namespace Game.Battle.FSM.Conditions
{
	public abstract class BattleConditionBase : StateConditionBase
	{
		protected ConditionParams _condParams;

		public BattleConditionBase(StateUserData userData)
			: base(userData)
		{
			_condParams = base.UserData.Get<ConditionParams>("ConditionParams");
		}
	}
}
