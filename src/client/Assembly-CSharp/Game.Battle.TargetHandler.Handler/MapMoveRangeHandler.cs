using System.Collections.Generic;
using Game.Battle.Map;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class MapMoveRangeHandler : HandlerBase
	{
		public MapMoveRangeHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			List<MapTile> moveRange = _mapManager.GetMoveRange(base.NowUnit, base.NowUnit.Property.Mov);
			for (int i = 0; i < moveRange.Count; i++)
			{
				moveRange[i].BeMove();
			}
		}
	}
}
