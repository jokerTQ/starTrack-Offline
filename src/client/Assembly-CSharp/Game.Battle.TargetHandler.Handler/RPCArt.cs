using System;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCArt : RPCBattleCmdBase
	{
		protected override int EventType => 5;

		protected override bool NeedDeath => true;

		public RPCArt(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
			base.NowUnit.ResetCheerUp();
			SingletonBase<PlayerBattle>.Instance.Spell(base.NowUnit.Property.Order, base.NowSkill.ID, request.CurrTile.Data.Point);
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
			SkillInfo skill = GetSkill(cmd.spellingInfo.skillId);
			skill.SetSkillInfoEffect(base.NowUnit.Property.Data.GetSkillInfoEffect());
			AICreateArea(skill, cmd);
			UpdateTimeLine(skill.SpellDelay);
		}

		private void UpdateTimeLine(float spellDelay)
		{
			_timeLineMng.PreviewCancel();
			_timeLineMng.PreView(GetTarry(spellDelay));
		}

		private void AICreateArea(SkillInfo skill, BattleCmd cmd)
		{
			if (base.Type == RPCType.AI)
			{
				base.NowUnit.CurrSelectSkill = skill;
				SkillAreaSpec areaSpec = new SkillAreaSpec(base.NowUnit, _unitManager);
				_areaCtrl.CreateArea(UserData, areaSpec);
				_areaCtrl.CurrentArea.Mask = ((!skill.TargetInfo.CastEnemy) ? EnMask.BeSupport : EnMask.BeAttack);
				_areaCtrl.CurrentArea.StopMask();
				if (cmd.spellingInfo.targetPoint == null)
				{
					_areaCtrl.CurrentArea.Target = GetUnit(cmd.spellingInfo.targetBattleOrder);
				}
				else
				{
					_areaCtrl.CurrentArea.Target = _mapManager.GetTile(cmd.spellingInfo.targetPoint);
				}
				_areaCtrl.KeepArea();
				base.NowUnit.CurrSelectSkill = null;
			}
		}
	}
}
