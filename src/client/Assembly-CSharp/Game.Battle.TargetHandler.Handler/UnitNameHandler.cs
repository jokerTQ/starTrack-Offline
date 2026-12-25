using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class UnitNameHandler : HandlerBase
	{
		public UnitNameHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			if (request.CurrTile.Data.Unit != null && request.CurrTile.Data.Unit.GameTeam != EnTeam.Obstacle)
			{
				_panelBattle.RoleName.Show(request.CurrTile.Data.Unit);
			}
		}
	}
}
