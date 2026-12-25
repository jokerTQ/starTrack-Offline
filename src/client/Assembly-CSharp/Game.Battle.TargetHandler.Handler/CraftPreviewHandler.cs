using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class CraftPreviewHandler : PreviewBaseHandler
	{
		public CraftPreviewHandler(StateUserData userData, params HandlerConditionBase[] conditions)
			: base(userData, conditions)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			List<BattleUnit> hitTargets = _areaCtrl.CurrentArea.GetHitTargets();
			_timeLineMng.ShowCraftPreview(hitTargets, base.NowSkill);
		}
	}
}
