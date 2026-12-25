using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscKnockbackTimeline : BscTimeline
	{
		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public BscKnockbackTimeline(BscKnockbackTimelineData data = null)
			: base(BscTimelineType.Knockback, data)
		{
		}

		protected override void OnTimelineReset()
		{
		}

		protected override void OnTimelineEnter()
		{
			Object affectedTarget = GetAffectedTarget();
			if (!(affectedTarget == null))
			{
				KnockbackDetectedEventArgs knockbackDetectedEventArgs = new KnockbackDetectedEventArgs();
				knockbackDetectedEventArgs.Duration = BscUtil.FrameToTime(base.NumFrames);
				knockbackDetectedEventArgs.Target = affectedTarget;
				base.ParentRuntime.Event.Dispatch(17, new BscRuntimeEvent(knockbackDetectedEventArgs));
			}
		}

		protected override void OnTimelineLeave()
		{
			OnTimelineReset();
		}

		protected override BscTimelineData OnSerialize()
		{
			return ScriptableObject.CreateInstance<BscKnockbackTimelineData>();
		}
	}
}
