using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Effect;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxTrailTimeline : BscTimeline
	{
		private FXTrail _trail;

		private BscColorTweener _colorTweener;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public float Period { get; set; }

		public BscTransformTarget TargetStart { get; set; }

		public BscTransformTarget TargetEnd { get; set; }

		public AnimationCurve Width { get; set; }

		public BscTweenableColor[] Colors { get; set; }

		public BscFxTrailTimeline(BscFxTrailTimelineData data = null)
			: base(BscTimelineType.FxTrail, data)
		{
			_trail = null;
			_colorTweener = null;
			Period = ((!(data != null)) ? 1f : data.Period);
			TargetStart = ((!(data != null) || data.TargetStart == null) ? new BscTransformTarget() : data.TargetStart.Deserialize());
			TargetEnd = ((!(data != null) || data.TargetEnd == null) ? new BscTransformTarget() : data.TargetEnd.Deserialize());
			Width = ((!(data != null) || data.Width == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Width));
			Colors = ((!(data != null) || data.Colors == null) ? new BscTweenableColor[0] : data.Colors.ToCloneArray());
		}

		public new FXTrail GetAffectedTarget()
		{
			FXTrail fXTrail = BscUtil.TryGetComponent<FXTrail>(base.GetAffectedTarget());
			if (fXTrail == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(FXTrail).Name, base.ParentTrack.AffectedTargetUid);
			}
			return fXTrail;
		}

		protected override void OnTimelineReset()
		{
			_trail = null;
		}

		protected override void OnTimelineEnter()
		{
			_trail = GetAffectedTarget();
			if (!(_trail == null) && TryGetTargetTransform(TargetStart, out var tran) && TryGetTargetTransform(TargetEnd, out var tran2))
			{
				_trail.hardpointStart = tran.gameObject;
				_trail.hardpointEnd = tran2.gameObject;
				_trail.generateTrail = true;
				_trail.gameObject.SetGoActive(bActive: true);
				_colorTweener = new BscColorTweener(Colors);
			}
		}

		protected override void OnTimelineTick()
		{
			if (!(_trail == null))
			{
				if (base.NormalizedTime >= Period)
				{
					_trail.generateTrail = false;
				}
				_trail.width = Width.Evaluate(base.NormalizedTime);
				if (_trail.renderer != null && _trail.renderer.material != null)
				{
					_trail.color = _colorTweener.Tween(base.NormalizedTime);
				}
			}
		}

		protected override void OnTimelineLeave()
		{
			if (!(_trail == null))
			{
				_trail.generateTrail = false;
				_trail.gameObject.SetGoActive(bActive: false);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscFxTrailTimelineData bscFxTrailTimelineData = ScriptableObject.CreateInstance<BscFxTrailTimelineData>();
			bscFxTrailTimelineData.Period = Period;
			bscFxTrailTimelineData.TargetStart = TargetStart.Serialize();
			bscFxTrailTimelineData.TargetEnd = TargetEnd.Serialize();
			bscFxTrailTimelineData.Width = BscUtil.CopyAnimationCurve(Width);
			bscFxTrailTimelineData.Colors = Colors.ToCloneArray();
			return bscFxTrailTimelineData;
		}
	}
}
