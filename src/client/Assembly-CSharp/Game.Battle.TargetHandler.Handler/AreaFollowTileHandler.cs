using Game.Battle.Skill;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class AreaFollowTileHandler : AreaFollowBaseHandler
	{
		public AreaFollowTileHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override bool OnCondition(HandlerRequest request)
		{
			return base.NowSkill.TargetInfo.SelectMap;
		}

		protected override IArea GetTarget(HandlerRequest request)
		{
			return request.CurrTile;
		}
	}
}
