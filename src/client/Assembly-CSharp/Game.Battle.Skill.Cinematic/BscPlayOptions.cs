using System;

namespace Game.Battle.Skill.Cinematic
{
	[Flags]
	public enum BscPlayOptions
	{
		None = 0,
		Loop = 1,
		MakeAnchorNonOverridable = 2,
		KeepAnchorActive = 4,
		RestoreTrackTargetTransform = 8,
		DontCacheTrackWhilePlaying = 0x10
	}
}
