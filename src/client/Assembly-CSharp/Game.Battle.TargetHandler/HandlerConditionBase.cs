using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TimeLine;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler
{
	public abstract class HandlerConditionBase
	{
		protected TimeLineManager _timeLineMng;

		protected MapManager _mapMgr;

		protected HandlerRequest Request { get; set; }

		protected BattleUnit NowUnit => _timeLineMng.GetFirst;

		protected BattleRoleProperty NowProperty => _timeLineMng.GetFirst.Property;

		protected SkillInfo NowSkill => NowUnit.CurrSelectSkill;

		public abstract bool IsPassed { get; }

		public HandlerConditionBase(StateUserData userData)
		{
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_mapMgr = userData.Get<MapManager>("MapManager");
		}

		public void UpdateRequest(HandlerRequest request)
		{
			Request = request;
		}
	}
}
