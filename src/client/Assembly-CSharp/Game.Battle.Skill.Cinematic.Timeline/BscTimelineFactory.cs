using TitanUtil;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public static class BscTimelineFactory
	{
		public static BscTimeline Create(BscTimelineType type)
		{
			BscTimeline result = null;
			switch (type)
			{
			case BscTimelineType.Animation:
				result = new BscAnimationTimeline();
				break;
			case BscTimelineType.Audio:
				result = new BscAudioTimeline();
				break;
			case BscTimelineType.CameraCullingMask:
				result = new BscCameraCullingMaskTimeline();
				break;
			case BscTimelineType.CameraFov:
				result = new BscCameraFovTimeline();
				break;
			case BscTimelineType.CharMaterial:
				result = new BscCharMaterialTimeline();
				break;
			case BscTimelineType.Fx:
				result = new BscFxTimeline();
				break;
			case BscTimelineType.FxMask:
				result = new BscFxMaskTimeline();
				break;
			case BscTimelineType.FxProjector:
				result = new BscFxProjectorTimeline();
				break;
			case BscTimelineType.FxTrail:
				result = new BscFxTrailTimeline();
				break;
			case BscTimelineType.Hit:
				result = new BscHitTimeline();
				break;
			case BscTimelineType.Knockback:
				result = new BscKnockbackTimeline();
				break;
			case BscTimelineType.Layer:
				result = new BscLayerTimeline();
				break;
			case BscTimelineType.Position:
				result = new BscPositionTimeline();
				break;
			case BscTimelineType.Rotation:
				result = new BscRotationTimeline();
				break;
			case BscTimelineType.Scaling:
				result = new BscScalingTimeline();
				break;
			case BscTimelineType.Tag:
				result = new BscTagTimeline();
				break;
			case BscTimelineType.WorldRendering:
				result = new BscWorldRenderingTimeline();
				break;
			case BscTimelineType.WorldSpeed:
				result = new BscWorldSpeedTimeline();
				break;
			default:
				Log.Warn("Trying to create unsupported timeline type '{0}'", type);
				break;
			}
			return result;
		}
	}
}
