using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Orbment;

namespace TitanStack
{
	public sealed class PlayerOrbmentClientCmd : PlayerOrbmentClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerOrbment>.Instance.OnClientCmdReceived((OrbmentRpcClientCmd)p1, p2, p3);
		}
	}
}
