using System;

namespace Game.Res.Atlas
{
	[Flags]
	public enum LoadAtlasOptions
	{
		None = 0,
		MakePixelPerfect = 1,
		ClearSpriteAtlas = 2
	}
}
