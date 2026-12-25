using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Energy;

namespace TitanStack
{
	public sealed class PlayerEnergyClientCmd : PlayerEnergyClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerEnergy>.Instance.OnClientCmdReceived((EnergyRpcClientCmd)p1, p2, p3);
		}
	}
}
