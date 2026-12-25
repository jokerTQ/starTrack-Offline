using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Conditions
{
	public class CanHitCond : HandlerConditionBase
	{
		public override bool IsPassed => base.Request.AttackData.CanHit;

		public CanHitCond(StateUserData userData)
			: base(userData)
		{
		}
	}
}
