using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.CharacterBust
{
	public class ChatacterBustSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 7;

		public ChatacterBustSpec(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("ngui/atlases/character_bust", folder, name, AssetType.PREFAB, string.Empty);
		}

		public void SetPathToLoad(string path)
		{
			SetPathToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPathToLoad(string path, string prefabName)
		{
			base.ResUri = ResUtil.ToAssetUri("ngui/atlases/character_bust", path, prefabName, AssetType.PREFAB, string.Empty);
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new PrefabResBuilder();
		}
	}
}
