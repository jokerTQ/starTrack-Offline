using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.Fx
{
	public class FxResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public AssetUri PrefabUri => base.ResUri;

		public override int Type => 10;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("art/fx", folder, name, AssetType.PREFAB, string.Empty);
		}

		public void SetDefaultPath(string path)
		{
			base.DefaultUri = ResUtil.ToAssetUri("art/fx", Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), AssetType.PREFAB, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new FxResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
