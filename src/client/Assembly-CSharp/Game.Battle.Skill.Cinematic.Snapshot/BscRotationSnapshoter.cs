using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscRotationSnapshoter : BscSnapshoter<Transform>
	{
		private Quaternion _parentRot;

		private Quaternion _rot;

		protected override void OnSnapshot(Transform target)
		{
			if (target.parent != null)
			{
				_parentRot = target.parent.transform.rotation;
			}
			_rot = target.rotation;
		}

		protected override void OnApply(Transform target)
		{
			if (target.parent != null)
			{
				target.parent.transform.rotation = _parentRot;
			}
			target.rotation = _rot;
		}
	}
}
