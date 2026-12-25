using System;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	[Flags]
	public enum BscSnapshoterType
	{
		Animation = 1,
		Audio = 2,
		CameraCullingMask = 4,
		CameraFov = 8,
		CharMaterial = 0x10,
		Layer = 0x20,
		Position = 0x40,
		Rotation = 0x80,
		Scaling = 0x100,
		WorldRendering = 0x200,
		WorldSpeed = 0x400
	}
}
