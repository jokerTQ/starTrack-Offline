using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Dungeon;

namespace TitanStack
{
	public sealed class PlayerDungeonClientCmd : PlayerDungeonClientCmdRT
	{
		protected override void Invoke(int cmd, List<int> intargs, List<string> strargs)
		{
			SingletonBase<PlayerDungeon>.Instance.ReceiveServerRpc(cmd, intargs, strargs);
		}
	}
}
