using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.Data
{
	public class DataPrefabResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public AssetUri PrefabUri => base.ResUri;

		public override bool CloneAsset => false;

		public override int Type => 9;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("data", folder, name, AssetType.PREFAB, string.Empty);
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
