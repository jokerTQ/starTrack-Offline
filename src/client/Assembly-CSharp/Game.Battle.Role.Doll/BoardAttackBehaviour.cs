using System.Collections.Generic;
using MovementEffects;

namespace Game.Battle.Role.Doll
{
	public class BoardAttackBehaviour : AttackBehavior
	{
		protected override void Awake()
		{
			base.Awake();
			base.PerformDuration = 0.1f;
		}

		protected override void OnSkillStart()
		{
			if (base.Args.Data.Skill.NameVisible)
			{
				base.PanelBattle.SkillName.Play(base.Args.Data.Skill.Name);
			}
		}

		protected override void OnSkillEnd()
		{
			base.PanelBattle.UIBattleInfo.Refresh();
			base.PanelBattle.ChallengeScore.Play(base.Args.Data.ChallengeScore);
			OnEndFx();
		}

		protected override IEnumerator<float> OnStop()
		{
			yield return Timing.WaitForSeconds(base.PerformDuration);
			base.Args.OnPlayEnd();
		}
	}
}
