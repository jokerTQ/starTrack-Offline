using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscPositionSnapshoter : BscSnapshoter<Transform>
	{
		private Vector3 _parentPos;

		private Vector3 _pos;

		protected override void OnSnapshot(Transform target)
		{
			if (target.parent != null)
			{
				_parentPos = target.parent.transform.position;
			}
			_pos = target.position;
		}

		protected override void OnApply(Transform target)
		{
			if (target.parent != null)
			{
				target.parent.transform.position = _parentPos;
			}
			target.position = _pos;
		}
	}
}
