using Game.Core.Res;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonRoomResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			DungeonRoomSpec dungeonRoomSpec = (DungeonRoomSpec)base.Spec;
			return CloneAsset<GameObject>(dungeonRoomSpec.ResUri);
		}
	}
}
