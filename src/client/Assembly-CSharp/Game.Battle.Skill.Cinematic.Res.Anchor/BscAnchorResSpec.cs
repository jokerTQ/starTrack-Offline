using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Battle.Skill.Cinematic.Res.Anchor
{
	public sealed class BscAnchorResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 18;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("data/battle/skill/anchor", folder, name, AssetType.PREFAB, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new BscAnchorResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
