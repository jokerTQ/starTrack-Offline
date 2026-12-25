using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;

namespace Game.Player.Dungeon.Handler
{
	public class ExitGameHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			SingletonBase<PlayerBattle>.Instance.TeamRoles = null;
			SingletonBase<PlayerDungeon>.Instance.IsReconnect = false;
			SingletonBase<PlayerDungeon>.Instance.SalvageHolder.Clear();
			SingletonBase<PlayerDungeon>.Instance.RewardHolder.ClearReward();
			SingletonBase<PlayerDungeon>.FInstanced.BattleReq = null;
			SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo = SectionFloorInfo.Empty;
			PlayerDungeon.Dispatch(5);
		}
	}
}
