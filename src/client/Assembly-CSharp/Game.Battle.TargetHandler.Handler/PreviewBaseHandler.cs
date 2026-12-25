using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class PreviewBaseHandler : HandlerBase
	{
		public PreviewBaseHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
