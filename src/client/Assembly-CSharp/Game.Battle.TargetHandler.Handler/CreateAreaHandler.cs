using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class CreateAreaHandler : HandlerBase
	{
		private EnMask GetMask => (!base.NowSkill.TargetInfo.CastEnemy) ? EnMask.BeSupport : EnMask.BeAttack;

		public CreateAreaHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			SkillAreaSpec areaSpec = new SkillAreaSpec(base.NowUnit, _unitManager);
			_areaCtrl.CreateArea(UserData, areaSpec);
			_areaCtrl.CurrentArea.Mask = GetMask;
		}
	}
}
