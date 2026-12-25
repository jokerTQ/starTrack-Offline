using Game.Core.Res;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonBgResCmd : ResAgentCmd<GameObject>
	{
		public DungeonBgResCmd(string name)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(name);
			base.Options = ResAcquireOptions.None;
		}

		public DungeonBgResSpec GetSpec(string name)
		{
			DungeonBgResSpec dungeonBgResSpec = new DungeonBgResSpec();
			dungeonBgResSpec.SetTileToLoad(name);
			return dungeonBgResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
