using Game.Core.Asset;
using Game.Core.Res;

namespace Dungeon2
{
	public sealed class DungeonRoomSpec : SimpleResSpecBase
	{
		public override int Type => 27;

		public override string SpecName => base.ResUri.ToString();

		public void SetRoomToLoad(string folder, string name)
		{
			string root = string.Format("{0}/{1}", "art", folder);
			base.ResUri = ResUtil.ToAssetUri(root, name, AssetType.PREFAB, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new DungeonRoomResBuilder();
		}
	}
}
