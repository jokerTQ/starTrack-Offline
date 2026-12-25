using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;

namespace Game.Battle.Skill.Cinematic
{
	public static class BscDefine
	{
		public const int FRAME_RATE = 30;

		public const float FRAME_IVAL = 1f / 30f;

		public const int FRAME_MIN = 1;

		public const int FRAME_MAX = 3600;

		public const int DEFAULT_RUNTIME_NUMFRAMES = 300;

		public const int DEFAULT_TIMELINE_NUMFRAMES = 90;

		public const int TAKES_MAX = 5;

		public const float PREVIEW_SPEED_MIN = 0.5f;

		public const float PREVIEW_SPEED_MAX = 2f;

		public const int PREVIEW_OPPONENTS_MIN = 0;

		public const int PREVIEW_OPPONENTS_MAX = 12;

		public const string POOL_UID_PREFIX_ANCHOR = "Anchor";

		public const string POOL_UID_PREFIX_TRACK_TARGET = "TrackTarget";

		public const string ROOT_ANCHOR_RES = "data/battle/skill/anchor";

		public const string ROOT_DATA_RES = "data/battle/skill/data";

		public static List<BscCinemaKind> GetValidCinemaKinds()
		{
			List<BscCinemaKind> list = new List<BscCinemaKind>(2);
			list.Add(BscCinemaKind.BoardSkill);
			list.Add(BscCinemaKind.SpaceSkill);
			return list;
		}

		public static List<BscTrackKind> GetAddableTrackKinds()
		{
			List<BscTrackKind> list = new List<BscTrackKind>(4);
			list.Add(BscTrackKind.Audio);
			list.Add(BscTrackKind.Char);
			list.Add(BscTrackKind.Cutin);
			list.Add(BscTrackKind.Fx);
			return list;
		}

		public static List<BscTimelineKind> GetAddableTimelineKinds(BscTrackKind tlKind)
		{
			switch (tlKind)
			{
			case BscTrackKind.Audio:
			{
				List<BscTimelineKind> list = new List<BscTimelineKind>(1);
				list.Add(BscTimelineKind.Audio);
				return list;
			}
			case BscTrackKind.Camera:
			{
				List<BscTimelineKind> list = new List<BscTimelineKind>(5);
				list.Add(BscTimelineKind.Animation);
				list.Add(BscTimelineKind.CameraCullingMask);
				list.Add(BscTimelineKind.CameraFov);
				list.Add(BscTimelineKind.Position);
				list.Add(BscTimelineKind.Rotation);
				return list;
			}
			case BscTrackKind.Caster:
			case BscTrackKind.Char:
			case BscTrackKind.Opponent:
			{
				List<BscTimelineKind> list = new List<BscTimelineKind>(8);
				list.Add(BscTimelineKind.Animation);
				list.Add(BscTimelineKind.CharMaterial);
				list.Add(BscTimelineKind.Hit);
				list.Add(BscTimelineKind.Knockback);
				list.Add(BscTimelineKind.Layer);
				list.Add(BscTimelineKind.Position);
				list.Add(BscTimelineKind.Rotation);
				list.Add(BscTimelineKind.Scaling);
				return list;
			}
			case BscTrackKind.Cutin:
			case BscTrackKind.Fx:
			{
				List<BscTimelineKind> list = new List<BscTimelineKind>(9);
				list.Add(BscTimelineKind.Fx);
				list.Add(BscTimelineKind.FxMask);
				list.Add(BscTimelineKind.FxProjector);
				list.Add(BscTimelineKind.FxTrail);
				list.Add(BscTimelineKind.Hit);
				list.Add(BscTimelineKind.Layer);
				list.Add(BscTimelineKind.Position);
				list.Add(BscTimelineKind.Rotation);
				list.Add(BscTimelineKind.Scaling);
				return list;
			}
			case BscTrackKind.World:
			{
				List<BscTimelineKind> list = new List<BscTimelineKind>(3);
				list.Add(BscTimelineKind.Tag);
				list.Add(BscTimelineKind.WorldRendering);
				list.Add(BscTimelineKind.WorldSpeed);
				return list;
			}
			default:
				return new List<BscTimelineKind>(0);
			}
		}

		public static List<BscTrackKind> GetRemovableTrackKinds()
		{
			return GetAddableTrackKinds();
		}

		public static List<BscTimelineKind> GetRemovableTimelineKinds(BscTrackKind tlKind)
		{
			return GetAddableTimelineKinds(tlKind);
		}

		public static int GetTrackPriority(BscTrackKind trKind)
		{
			BscTrackKind bscTrackKind = trKind;
			if (bscTrackKind == BscTrackKind.Caster)
			{
				return -1;
			}
			return 0;
		}

		public static List<BscTrackKind> GetTrackMultiplicities(BscTrackKind trKind)
		{
			List<BscTrackKind> list = new List<BscTrackKind>(1);
			list.Add(BscTrackKind.None);
			BscTrackKind bscTrackKind = trKind;
			if (bscTrackKind == BscTrackKind.Audio || bscTrackKind == BscTrackKind.Fx)
			{
				list.Add(BscTrackKind.Opponent);
			}
			return list;
		}

		public static int GetTrackMultiplicityLimit(BscTrackKind trKind)
		{
			BscTrackKind bscTrackKind = trKind;
			if (bscTrackKind == BscTrackKind.Audio)
			{
				return 1;
			}
			return 0;
		}

		public static List<BscTrackKind> GetTakeMultiplicities()
		{
			List<BscTrackKind> list = new List<BscTrackKind>();
			list.Add(BscTrackKind.None);
			list.Add(BscTrackKind.Opponent);
			return list;
		}

		public static bool ShouldTrackResBeLoaded(BscCinemaKind ciKind, BscTrackKind trKind)
		{
			switch (ciKind)
			{
			case BscCinemaKind.BoardSkill:
				switch (trKind)
				{
				case BscTrackKind.Camera:
				case BscTrackKind.Caster:
				case BscTrackKind.Cutin:
				case BscTrackKind.Opponent:
					return false;
				}
				break;
			case BscCinemaKind.SpaceSkill:
				switch (trKind)
				{
				case BscTrackKind.Caster:
				case BscTrackKind.Cutin:
				case BscTrackKind.Opponent:
					return false;
				}
				break;
			}
			return true;
		}

		public static bool ShouldTrackTargetBeOverridden(BscCinemaKind ciKind, BscTrackKind trKind)
		{
			switch (ciKind)
			{
			case BscCinemaKind.BoardSkill:
				switch (trKind)
				{
				case BscTrackKind.Camera:
				case BscTrackKind.Caster:
				case BscTrackKind.Cutin:
				case BscTrackKind.Opponent:
					return true;
				}
				break;
			case BscCinemaKind.SpaceSkill:
				switch (trKind)
				{
				case BscTrackKind.Caster:
				case BscTrackKind.Cutin:
				case BscTrackKind.Opponent:
					return true;
				}
				break;
			}
			return false;
		}

		public static bool ShouldTrackTargetTransformBeRestored(BscCinemaKind ciKind)
		{
			switch (ciKind)
			{
			case BscCinemaKind.BoardSkill:
				return false;
			case BscCinemaKind.SpaceSkill:
				return true;
			default:
				return false;
			}
		}

		public static bool ShouldAnchorBeOverridden(BscCinemaKind ciKind)
		{
			switch (ciKind)
			{
			case BscCinemaKind.BoardSkill:
				return true;
			case BscCinemaKind.SpaceSkill:
				return false;
			default:
				return false;
			}
		}

		public static BscTrackType ToTrackType(BscTrackKind trKind)
		{
			switch (trKind)
			{
			case BscTrackKind.Audio:
				return BscTrackType.Audio;
			case BscTrackKind.Camera:
				return BscTrackType.Camera;
			case BscTrackKind.Caster:
			case BscTrackKind.Char:
			case BscTrackKind.Opponent:
				return BscTrackType.Char;
			case BscTrackKind.Cutin:
			case BscTrackKind.Fx:
				return BscTrackType.Fx;
			case BscTrackKind.World:
				return BscTrackType.World;
			default:
				return BscTrackType.None;
			}
		}

		public static BscTimelineType ToTimelineType(BscTimelineKind tlKind)
		{
			switch (tlKind)
			{
			case BscTimelineKind.Animation:
				return BscTimelineType.Animation;
			case BscTimelineKind.Audio:
				return BscTimelineType.Audio;
			case BscTimelineKind.CameraCullingMask:
				return BscTimelineType.CameraCullingMask;
			case BscTimelineKind.CameraFov:
				return BscTimelineType.CameraFov;
			case BscTimelineKind.CharMaterial:
				return BscTimelineType.CharMaterial;
			case BscTimelineKind.Fx:
				return BscTimelineType.Fx;
			case BscTimelineKind.FxMask:
				return BscTimelineType.FxMask;
			case BscTimelineKind.FxProjector:
				return BscTimelineType.FxProjector;
			case BscTimelineKind.FxTrail:
				return BscTimelineType.FxTrail;
			case BscTimelineKind.Hit:
				return BscTimelineType.Hit;
			case BscTimelineKind.Knockback:
				return BscTimelineType.Knockback;
			case BscTimelineKind.Layer:
				return BscTimelineType.Layer;
			case BscTimelineKind.Position:
				return BscTimelineType.Position;
			case BscTimelineKind.Rotation:
				return BscTimelineType.Rotation;
			case BscTimelineKind.Scaling:
				return BscTimelineType.Scaling;
			case BscTimelineKind.Tag:
				return BscTimelineType.Tag;
			case BscTimelineKind.WorldRendering:
				return BscTimelineType.WorldRendering;
			case BscTimelineKind.WorldSpeed:
				return BscTimelineType.WorldSpeed;
			default:
				return BscTimelineType.None;
			}
		}

		public static BscTimelineKind ToTimelineKind(BscTimelineType tlType)
		{
			switch (tlType)
			{
			case BscTimelineType.Animation:
				return BscTimelineKind.Animation;
			case BscTimelineType.Audio:
				return BscTimelineKind.Audio;
			case BscTimelineType.CameraCullingMask:
				return BscTimelineKind.CameraCullingMask;
			case BscTimelineType.CameraFov:
				return BscTimelineKind.CameraFov;
			case BscTimelineType.CharMaterial:
				return BscTimelineKind.CharMaterial;
			case BscTimelineType.Fx:
				return BscTimelineKind.Fx;
			case BscTimelineType.FxMask:
				return BscTimelineKind.FxMask;
			case BscTimelineType.FxProjector:
				return BscTimelineKind.FxProjector;
			case BscTimelineType.FxTrail:
				return BscTimelineKind.FxTrail;
			case BscTimelineType.Hit:
				return BscTimelineKind.Hit;
			case BscTimelineType.Knockback:
				return BscTimelineKind.Knockback;
			case BscTimelineType.Layer:
				return BscTimelineKind.Layer;
			case BscTimelineType.Position:
				return BscTimelineKind.Position;
			case BscTimelineType.Rotation:
				return BscTimelineKind.Rotation;
			case BscTimelineType.Scaling:
				return BscTimelineKind.Scaling;
			case BscTimelineType.Tag:
				return BscTimelineKind.Tag;
			case BscTimelineType.WorldRendering:
				return BscTimelineKind.WorldRendering;
			case BscTimelineType.WorldSpeed:
				return BscTimelineKind.WorldSpeed;
			default:
				return BscTimelineKind.None;
			}
		}
	}
}
