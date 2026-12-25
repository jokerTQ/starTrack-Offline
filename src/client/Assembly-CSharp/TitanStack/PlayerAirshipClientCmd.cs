using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Airship;

namespace TitanStack
{
	public sealed class PlayerAirshipClientCmd : PlayerAirshipClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerAirship>.Instance.OnClientCmdReceived((AirshipRpcClientCmd)p1, p2, p3);
		}
	}
}
