using Game.Core.Asset;
using Game.Core.Res;

namespace Dungeon2
{
	public sealed class DungeonBgResSpec : SimpleResSpecBase
	{
		public string Name { get; set; }

		public override string SpecName => base.ResUri.ToString();

		public override int Type => 7;

		public void SetTileToLoad(string name)
		{
			Name = name;
			base.ResUri = new AssetUri($"{DungeonDefine.ART_TILE_PATH}/{name}_00_set", $"{name}_bg_01", AssetType.PREFAB);
		}
	}
}
