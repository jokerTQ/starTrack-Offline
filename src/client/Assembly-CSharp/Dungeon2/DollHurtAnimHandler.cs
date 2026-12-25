using Game.Core.Common;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class DollHurtAnimHandler : InteractAnimeHandler
	{
		private DungeonEvent _evt;

		public DollHurtAnimHandler()
		{
			_evt = new DungeonEvent();
		}

		public override void DoAction(params object[] args)
		{
			DebugTool.Log("Doll hurt anim finished...........{0}", (string)args[0]);
			SingletonBase<PlayerDungeon>.FInstanced.BattleReq.CheckMob((string)args[0]);
			SingletonBase<PlayerDungeon>.FInstanced.BattleReq.CheckFireInteract();
			SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
			SingletonBase<PlayerDungeon>.Instance.SceneFloorStatusFlag |= 1;
		}
	}
}
