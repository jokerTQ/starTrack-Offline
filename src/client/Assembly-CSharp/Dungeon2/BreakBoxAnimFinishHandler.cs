using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class BreakBoxAnimFinishHandler : InteractAnimeHandler
	{
		private List<int> _enemyInjure = new List<int>();

		public override void DoStatusTrigAction(params object[] args)
		{
			string uId = interact.GetUId();
			Dictionary<string, InteractData> breakBoxMobs = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.BreakBoxMobs;
			bool flag = breakBoxMobs.ContainsKey(uId);
			string uid = string.Empty;
			DungeonDoll dungeonDoll = null;
			if (flag)
			{
				uid = breakBoxMobs[uId].Uid;
				dungeonDoll = (DungeonDoll)SingletonBase<DungeonManager>.Instance.GetEnemyDoll(uid);
			}
			bool flag2 = false;
			if (breakBoxMobs != null && flag && interact.GetStatus() && dungeonDoll.GetStatus())
			{
				flag2 = dungeonDoll.GetEnable();
				SingletonBase<DungeonManager>.Instance.SetDollShow(1, breakBoxMobs[uId].Uid, flag2);
				if (flag2)
				{
					int dollOrder = SingletonBase<DungeonManager>.Instance.GetDollOrder(1, uid);
					_enemyInjure.Clear();
					_enemyInjure.Add(dollOrder);
					SingletonBase<DungeonManager>.Instance.EnemyInjured(_enemyInjure);
				}
			}
		}

		public override void DoAction(params object[] args)
		{
			PlayerDungeonEvent playerDungeonEvent = new PlayerDungeonEvent();
			playerDungeonEvent.SetContent(interact.GetIId());
			PlayerDungeon.Dispatch(50, playerDungeonEvent);
			SetMovable(args);
		}
	}
}
