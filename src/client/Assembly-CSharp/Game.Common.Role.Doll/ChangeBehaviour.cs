using Game.Battle.Cameras;
using Game.Battle.Skill.Cinematic;
using Game.Battle.Skill.Cinematic.Timeline;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class ChangeBehaviour : DollBehaviour<ChangeArgs>
	{
		private Vector3 CatchPosition = Vector3.zero;

		public BatCameraCtrl BatCamera { get; set; }

		protected override void OnExecute()
		{
			BatCamera.OnApproachStopCB = PlayStart;
			BatCamera.Target = base.Args.Current.CameraHP;
			if (BatCamera.IsApproachStop)
			{
				PlayStart();
			}
		}

		private void PlayStart()
		{
			CatchPosition = base.Args.Current.transform.position;
			CatchPosition.y = 15f;
			base.Args.Target.transform.position = CatchPosition;
			base.Args.Target.gameObject.SetGoActive(bActive: true);
			BatCamera.enabled = false;
			BatCamera.OnApproachStopCB = null;
			BscPlayCmd bscPlayCmd = new BscPlayCmd();
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Caster, base.Args.Current);
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Opponent, base.Args.Target);
			bscPlayCmd.OnTakeBegan = Began;
			bscPlayCmd.OnTag = Tag;
			bscPlayCmd.OnStopped = Stopped;
			base.Args.Director.Play(bscPlayCmd);
		}

		private void Began(BscDirector bsc, bool isFirstTake, bool isLastTake)
		{
		}

		private void Tag(BscDirector bsc, BscTagKind kind, BscTagData data)
		{
			if (kind == BscTagKind.SkillEnd)
			{
				OnSkillEnd();
			}
		}

		private void OnSkillEnd()
		{
			BatCamera.Target = base.Args.Target.CameraHP;
			BatCamera.enabled = true;
		}

		private void Stopped(BscDirector bsc)
		{
			base.Args.Current.gameObject.SetGoActive(bActive: false);
			base.Args.Current.transform.position = Vector3.zero;
			base.Args.OnPlayEnd();
		}
	}
}
