using System;

namespace Game.Battle.Skill.Cinematic
{
	[Flags]
	public enum BscLoadOptions
	{
		None = 0,
		DontLoadData = 1,
		KeepAnchorActive = 2,
		IgnoreLoadAnchorResError = 4,
		LoadAllTrackRes = 8
	}
}
