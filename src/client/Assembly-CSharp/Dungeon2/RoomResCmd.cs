using Game.Core.Res;
using UnityEngine;

namespace Dungeon2
{
	public class RoomResCmd : ResAgentCmd<GameObject>
	{
		public RoomResCmd(string name)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(name);
			base.Options = ResAcquireOptions.None;
		}

		public DungeonRoomSpec GetSpec(string name)
		{
			DungeonRoomSpec dungeonRoomSpec = new DungeonRoomSpec();
			dungeonRoomSpec.SetRoomToLoad(DungeonDefine.ROOM_SOURCE, name);
			return dungeonRoomSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
