using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.MonsterBook;

namespace TitanStack
{
	public sealed class PlayerMonsterBookClientCmd : PlayerMonsterBookClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerMonsterBook>.Instance.OnClientCmdReceived((MonsterBookRpcClientCmd)p1, p2, p3);
		}
	}
}
