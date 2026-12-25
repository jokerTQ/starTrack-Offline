using Game.Player.Dungeon;

namespace Dungeon2
{
	public class EntranceAnimFinishHandler : InteractAnimeHandler
	{
		public override void DoAction(params object[] args)
		{
			PlayerDungeon.CheckGoToNextFloor();
			SetMovable(args);
		}
	}
}
