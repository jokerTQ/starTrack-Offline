using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscCameraFovSnapshoter : BscSnapshoter<Camera>
	{
		private float _fov;

		protected override void OnSnapshot(Camera target)
		{
			_fov = target.fieldOfView;
		}

		protected override void OnApply(Camera target)
		{
			target.fieldOfView = _fov;
		}
	}
}
