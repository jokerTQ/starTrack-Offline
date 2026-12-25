using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Skill.Cinematic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Common.Role.Doll;
using Game.Core.Extension;
using MovementEffects;

namespace Game.Battle.Role.Doll
{
	public class RunawayBehaviour : DollBehaviour<RunawayArgs>
	{
		public BatCameraCtrl BatCamera { get; set; }

		protected override void OnExecute()
		{
			BatCamera.Target = base.Args.Doll.CameraHP;
			if (BatCamera.IsApproachStop)
			{
				PlayStart();
			}
			else
			{
				BatCamera.OnApproachStopCB = PlayStart;
			}
		}

		private void PlayStart()
		{
			BatCamera.OnApproachStopCB = null;
			Timing.RunCoroutine(Play());
		}

		private IEnumerator<float> Play()
		{
			while (base.Args.Director.IsPlaying)
			{
				yield return Timing.WaitForOneFrame;
			}
			BscPlayCmd playCmd = new BscPlayCmd(typeof(RunawayBehaviour));
			playCmd.SetTrackTargetsToOverride(BscTrackKind.Caster, base.Args.Doll);
			playCmd.OnTag = BscTag;
			playCmd.OnStopped = BscStopped;
			base.Args.Director.Play(playCmd);
		}

		private void BscTag(BscDirector bsc, BscTagKind kind, BscTagData data)
		{
			if (kind == BscTagKind.SkillEnd)
			{
				OnSkillEnd();
			}
		}

		private void OnSkillEnd()
		{
			base.Args.OnPlayEnd.SafeInvoke();
		}

		private void BscStopped(BscDirector bsc)
		{
		}
	}
}
