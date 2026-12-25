using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Level;

namespace TitanStack
{
	public sealed class PlayerLevelClientCmd : PlayerLevelClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerLevel>.Instance.OnClientCmdReceived((LevelRpcClientCmd)p1, p2, p3);
		}
	}
}
