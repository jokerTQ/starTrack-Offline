using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Gacha;

namespace TitanStack
{
	public sealed class PlayerGachaClientCmd : PlayerGachaClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerGacha>.Instance.OnClientCmdReceived((GachaRpcCmd)p1, p2, p3);
		}
	}
}
