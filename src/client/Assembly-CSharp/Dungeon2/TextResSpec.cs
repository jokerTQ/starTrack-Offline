using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Dungeon2
{
	public sealed class TextResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 15;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			string root = string.Format("{0}/{1}", "data", folder);
			base.ResUri = ResUtil.ToAssetUri(root, name, AssetType.TEXT_ASSET, ".txt");
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.None;
		}
	}
}
