using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class ArtCastConfirmHandler : HandlerBase
	{
		public ArtCastConfirmHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_areaCtrl.RemoveCurrArea();
			base.NowUnit.ArtCastRemoveSpellFx();
		}
	}
}
