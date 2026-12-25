using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Camping;

namespace TitanStack
{
	public sealed class PlayerCampingClientCmd : PlayerCampingClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerCamping>.Instance.OnClientCmdReceived((CampingRpcClientCmd)p1, p2, p3);
		}
	}
}
