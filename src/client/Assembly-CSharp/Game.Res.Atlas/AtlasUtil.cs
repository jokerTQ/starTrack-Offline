using Game.Core.Common;

namespace Game.Res.Atlas
{
	public static class AtlasUtil
	{
		private const int c_default_search_times = 3;

		public static void LoadAtlasWithSearchTimes(int spriteRowID, UISprite uiSprite, string searchSpriteName, int searchTimes = 3, LoadAtlasOptions option = LoadAtlasOptions.None, AtlasLoader.CbNotify cbNotifyFinish = null, int maxHeight = -1, AtlasLoader.CbNotify cbNotifyFail = null)
		{
			if ((bool)uiSprite)
			{
				AtlasArgs atlasArgs = new AtlasArgs(spriteRowID, searchSpriteName, searchTimes, uiSprite, option, cbNotifyFinish, cbNotifyFail, maxHeight, null);
				SingletonBase<AtlasLoader>.Instance.LoadAtlas(atlasArgs);
			}
		}

		public static void LoadAtlas(int spriteRowID, UISprite uiSprite, LoadAtlasOptions option = LoadAtlasOptions.None, AtlasLoader.CbNotify cbNotifyFinish = null, int maxHeight = -1, AtlasLoader.CbNotify cbNotifyFail = null)
		{
			if ((bool)uiSprite)
			{
				AtlasArgs atlasArgs = new AtlasArgs(spriteRowID, null, 3, uiSprite, option, cbNotifyFinish, cbNotifyFail, maxHeight, null);
				SingletonBase<AtlasLoader>.Instance.LoadAtlas(atlasArgs);
			}
		}

		public static void LoadAtlas(string pathWithFileName, string spriteName, UISprite uiSprite, LoadAtlasOptions option = LoadAtlasOptions.None, AtlasLoader.CbNotify cbNotifyFinish = null, int maxHeight = -1, AtlasLoader.CbNotify cbNotifyFail = null)
		{
			if ((bool)uiSprite)
			{
				AtlasArgs atlasArgs = new AtlasArgs(0, spriteName, 3, uiSprite, option, cbNotifyFinish, cbNotifyFail, maxHeight, pathWithFileName);
				SingletonBase<AtlasLoader>.Instance.LoadAtlas(atlasArgs, new string[1] { pathWithFileName });
			}
		}
	}
}
