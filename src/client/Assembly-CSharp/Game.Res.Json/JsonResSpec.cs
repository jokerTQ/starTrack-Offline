using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.Json
{
	public sealed class JsonResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 12;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			string root = string.Format("{0}/{1}", "data", folder);
			base.ResUri = ResUtil.ToAssetUri(root, name, AssetType.TEXT_ASSET, string.Empty);
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.None;
		}
	}
}
