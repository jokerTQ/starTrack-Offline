using Game.Core.Common;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class DungeonGate : DungeonInteract
	{
		public bool loop = true;

		public bool defaultOn;

		protected override void Awake()
		{
			base.Awake();
			if (!SingletonBase<PlayerDungeon>.Instance.IsReconnect)
			{
				PlayAnime(defaultOn);
			}
		}
	}
}
