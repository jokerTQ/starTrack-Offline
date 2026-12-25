using Game.Battle.Skill;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class AreaFollowBaseHandler : HandlerBase
	{
		public AreaFollowBaseHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected sealed override void OnExcute(HandlerRequest request)
		{
			if (OnCondition(request))
			{
				FollowTarget(request);
			}
		}

		protected void FollowTarget(HandlerRequest request)
		{
			if (request.CurrTile == null)
			{
				_areaCtrl.CurrentArea.Hide();
				return;
			}
			_areaCtrl.CurrentArea.Show();
			_areaCtrl.CurrentArea.Target = GetTarget(request);
		}

		protected abstract bool OnCondition(HandlerRequest request);

		protected abstract IArea GetTarget(HandlerRequest request);
	}
}
