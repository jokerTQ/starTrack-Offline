using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class MapShowHandler : HandlerBase
	{
		public MapShowHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_mapManager.MapShow(isShow: true);
		}
	}
}
