using System.Collections.Generic;
using MovementEffects;

namespace Game.Battle.Role.Doll
{
	public class SpaceAttackBehaviour : AttackBehavior
	{
		protected override void Awake()
		{
			base.Awake();
			base.PerformDuration = 1f;
		}

		protected override void OnSkillStart()
		{
			if (base.Args.Data.Skill.NameVisible)
			{
				base.PanelBattle.SkillName.Play(base.Args.Data.Skill.Name);
			}
			base.Args.Data.Attacker.Doll.HideFx();
			for (int i = 0; i < base.Args.Data.Damages.Count; i++)
			{
				base.Args.Data.Damages[i].Defender.Doll.HideFx();
			}
			base.PanelBattle.SkillSkip.Show(base.Args.Director);
		}

		protected override void OnSkillEnd()
		{
		}

		protected override IEnumerator<float> OnStop()
		{
			base.PanelBattle.SkillSkip.Hide();
			base.PanelBattle.UIBattleInfo.Refresh();
			base.PanelBattle.ChallengeScore.Play(base.Args.Data.ChallengeScore);
			ShowFloatingText();
			OnEndFx();
			base.Args.Data.Attacker.Doll.ShowFx();
			for (int i = 0; i < base.Args.Data.Damages.Count; i++)
			{
				base.Args.Data.Damages[i].Defender.Doll.ShowFx();
				ShowHpBar(base.Args.Data.Damages[i]);
				LookAttacker(base.Args.Data.Damages[i]);
				PlayInjured(base.Args.Data.Damages[i]);
			}
			yield return Timing.WaitForSeconds(base.PerformDuration);
			base.Args.OnPlayEnd();
		}
	}
}
