using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.Cutin
{
	public class CutInResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 21;

		public CutInResSpec(string path)
		{
			base.DefaultUri = DefaultUris.CutIn;
			SetPathToLoad(path);
		}

		public void SetPathToLoad(string path)
		{
			SetPathToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPathToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("ngui/atlases", folder, name, AssetType.PREFAB, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new CutInResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
