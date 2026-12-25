using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscWorldSpeedTimeline : BscTimeline
	{
		private float _originalTimeScale;

		private float _originalFixedDeltaTime;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public AnimationCurve TimeScale { get; set; }

		public BscWorldSpeedTimeline(BscWorldSpeedTimelineData data = null)
			: base(BscTimelineType.WorldSpeed, data)
		{
			base.AutoRollback = data != null && data.AutoRollback;
			TimeScale = ((!(data != null) || data.TimeScale == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.TimeScale));
		}

		protected override void OnTimelineReset()
		{
		}

		protected override void OnTimelineEnter()
		{
			_originalTimeScale = UnityEngine.Time.timeScale;
			_originalFixedDeltaTime = UnityEngine.Time.fixedDeltaTime;
		}

		protected override void OnTimelineTick()
		{
			UnityEngine.Time.timeScale = _originalTimeScale * TimeScale.Evaluate(base.NormalizedTime);
			UnityEngine.Time.fixedDeltaTime = _originalFixedDeltaTime * UnityEngine.Time.timeScale;
		}

		protected override void OnTimelineLeave()
		{
			UnityEngine.Time.timeScale = _originalTimeScale;
			UnityEngine.Time.fixedDeltaTime = _originalFixedDeltaTime;
		}

		protected override void OnTimelineInterrupt()
		{
			OnTimelineLeave();
		}

		protected override BscTimelineData OnSerialize()
		{
			BscWorldSpeedTimelineData bscWorldSpeedTimelineData = ScriptableObject.CreateInstance<BscWorldSpeedTimelineData>();
			bscWorldSpeedTimelineData.TimeScale = BscUtil.CopyAnimationCurve(TimeScale);
			return bscWorldSpeedTimelineData;
		}
	}
}
