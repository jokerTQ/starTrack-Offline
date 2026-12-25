using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Conditions
{
	public class ValidMoveableCond : HandlerConditionBase
	{
		public override bool IsPassed => base.Request.Answer.IsValidSelection(base.Request.CurrTile);

		public ValidMoveableCond(StateUserData userData)
			: base(userData)
		{
		}
	}
}
