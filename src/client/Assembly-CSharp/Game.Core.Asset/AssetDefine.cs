namespace Game.Core.Asset
{
	public static class AssetDefine
	{
		public const string ASSET_ROOT = "Assets/Game/";

		public const int ASSET_REQUEST_HANDLING_RATE = 10;

		public const int ASSET_LOADER_COUNT = 5;

		public const float ASSET_LOADING_WARNING_THRESHOLD = 60f;

		public const int ASSET_BUNDLE_DOWNLOAD_RETRY_LIMIT = 6;

		public const float ASSET_BUNDLE_DOWNLOAD_RETRY_IVAL = 3f;

		public const string FnVersionHolder = "assetbundleHolder";

		public const string FnAssetbundleHolder = "assetbundleHolder.unity3d";

		public const string FnAssetbundleHolderVersion = "holderVersion.txt";
	}
}
