using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscWorldSpeedSnapshoter : BscSnapshoter<Object>
	{
		private float _timeScale;

		private float _fixedDeltaTime;

		public BscWorldSpeedSnapshoter()
		{
			TargetGetter = null;
		}

		protected override void OnSnapshot(Object target)
		{
			_timeScale = Time.timeScale;
			_fixedDeltaTime = Time.fixedDeltaTime;
		}

		protected override void OnApply(Object target)
		{
			Time.timeScale = _timeScale;
			Time.fixedDeltaTime = _fixedDeltaTime;
		}
	}
}
