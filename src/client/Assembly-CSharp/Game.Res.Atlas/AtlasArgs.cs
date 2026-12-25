namespace Game.Res.Atlas
{
	public struct AtlasArgs
	{
		public int spriteRowID;

		public string spriteName;

		public int searchTimes;

		public UISprite uiSprite;

		public LoadAtlasOptions loadOption;

		public AtlasLoader.CbNotify cbNotifyFinish;

		public AtlasLoader.CbNotify cbNotifyFail;

		public int maxHeight;

		public string pathWithFileName;

		public AtlasArgs(int iRowId, string strSpriteName, int iRedoTime, UISprite spriteTarget, LoadAtlasOptions eloadOpt, AtlasLoader.CbNotify cbFinish, AtlasLoader.CbNotify cbFail, int iMaxHeight, string strPathName)
		{
			spriteRowID = iRowId;
			spriteName = strSpriteName;
			searchTimes = iRedoTime;
			uiSprite = spriteTarget;
			loadOption = eloadOpt;
			cbNotifyFinish = cbFinish;
			cbNotifyFail = cbFail;
			maxHeight = iMaxHeight;
			pathWithFileName = strPathName;
		}
	}
}
