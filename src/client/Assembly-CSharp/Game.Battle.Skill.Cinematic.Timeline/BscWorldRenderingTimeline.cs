using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscWorldRenderingTimeline : BscTimeline
	{
		public override bool AutoRollbackSupport => true;

		public override bool ConcurrencySupport => false;

		public bool Fog { get; set; }

		public Color FogColor { get; set; }

		public FogMode FogMode { get; set; }

		public float FogStartDistance { get; set; }

		public float FogEndDistance { get; set; }

		public AnimationCurve FogDensity { get; set; }

		public BscWorldRenderingTimeline(BscWorldRenderingTimelineData data = null)
			: base(BscTimelineType.WorldRendering, data)
		{
			base.AutoRollback = data != null && data.AutoRollback;
			Fog = !(data != null) || data.Fog;
			FogColor = ((!(data != null)) ? Color.white : data.FogColor);
			FogMode = ((!(data != null)) ? FogMode.ExponentialSquared : data.FogMode);
			FogStartDistance = ((!(data != null)) ? 0f : data.FogStartDistance);
			FogEndDistance = ((!(data != null)) ? 0f : data.FogEndDistance);
			FogDensity = ((!(data != null) || data.FogDensity == null) ? AnimationCurve.Linear(0f, 0f, 1f, 0f) : BscUtil.CopyAnimationCurve(data.FogDensity));
		}

		public override IList<IBscSnapshoter> GetRollbackSnapshoters()
		{
			return new IBscSnapshoter[1]
			{
				new BscWorldRenderingSnapshoter()
			};
		}

		protected override void OnTimelineReset()
		{
		}

		protected override void OnTimelineEnter()
		{
			RenderSettings.fog = Fog;
			if (Fog)
			{
				RenderSettings.fogColor = FogColor;
				RenderSettings.fogMode = FogMode;
				if (FogMode == FogMode.Linear)
				{
					RenderSettings.fogStartDistance = FogStartDistance;
					RenderSettings.fogEndDistance = FogEndDistance;
				}
			}
		}

		protected override void OnTimelineTick()
		{
			if (Fog)
			{
				RenderSettings.fogDensity = FogDensity.Evaluate(base.NormalizedTime);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscWorldRenderingTimelineData bscWorldRenderingTimelineData = ScriptableObject.CreateInstance<BscWorldRenderingTimelineData>();
			bscWorldRenderingTimelineData.Fog = Fog;
			bscWorldRenderingTimelineData.FogColor = FogColor;
			bscWorldRenderingTimelineData.FogMode = FogMode;
			bscWorldRenderingTimelineData.FogStartDistance = FogStartDistance;
			bscWorldRenderingTimelineData.FogEndDistance = FogEndDistance;
			bscWorldRenderingTimelineData.FogDensity = BscUtil.CopyAnimationCurve(FogDensity);
			return bscWorldRenderingTimelineData;
		}
	}
}
