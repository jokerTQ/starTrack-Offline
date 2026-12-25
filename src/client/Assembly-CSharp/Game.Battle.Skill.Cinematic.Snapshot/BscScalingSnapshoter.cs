using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscScalingSnapshoter : BscSnapshoter<Transform>
	{
		private Vector3 _parentLocalScale;

		private Vector3 _localScale;

		protected override void OnSnapshot(Transform target)
		{
			if (target.parent != null)
			{
				_parentLocalScale = target.parent.transform.localScale;
			}
			_localScale = target.localScale;
		}

		protected override void OnApply(Transform target)
		{
			if (target.parent != null)
			{
				target.parent.transform.localScale = _parentLocalScale;
			}
			target.localScale = _localScale;
		}
	}
}
