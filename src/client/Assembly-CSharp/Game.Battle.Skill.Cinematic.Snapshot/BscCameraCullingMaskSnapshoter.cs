using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscCameraCullingMaskSnapshoter : BscSnapshoter<Camera>
	{
		private int _cullingMask;

		protected override void OnSnapshot(Camera target)
		{
			_cullingMask = target.cullingMask;
		}

		protected override void OnApply(Camera target)
		{
			target.cullingMask = _cullingMask;
		}
	}
}
