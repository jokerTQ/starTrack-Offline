using Game.Core.Common;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class SalvageAnimFinishHandler : InteractAnimeHandler
	{
		public override void DoAction(params object[] args)
		{
			SingletonBase<PlayerDungeon>.Instance.SalvageHolder.Display(interact.GetUId());
			SetMovable(args);
		}
	}
}
