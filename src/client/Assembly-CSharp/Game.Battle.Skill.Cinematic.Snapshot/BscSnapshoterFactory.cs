namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public static class BscSnapshoterFactory
	{
		public static IBscSnapshoter Create(BscSnapshoterType type)
		{
			IBscSnapshoter bscSnapshoter = null;
			switch (type)
			{
			case BscSnapshoterType.Animation:
				return new BscAnimationSnapshoter();
			case BscSnapshoterType.Audio:
				return new BscAudioSnapshoter();
			case BscSnapshoterType.CameraCullingMask:
				return new BscCameraCullingMaskSnapshoter();
			case BscSnapshoterType.CameraFov:
				return new BscCameraFovSnapshoter();
			case BscSnapshoterType.CharMaterial:
				return new BscCharMaterialSnapshoter();
			case BscSnapshoterType.Layer:
				return new BscLayerSnapshoter();
			case BscSnapshoterType.Position:
				return new BscPositionSnapshoter();
			case BscSnapshoterType.Rotation:
				return new BscRotationSnapshoter();
			case BscSnapshoterType.Scaling:
				return new BscScalingSnapshoter();
			case BscSnapshoterType.WorldRendering:
				return new BscWorldRenderingSnapshoter();
			case BscSnapshoterType.WorldSpeed:
				return new BscWorldSpeedSnapshoter();
			default:
				return new BscEmptySnapshoter();
			}
		}
	}
}
