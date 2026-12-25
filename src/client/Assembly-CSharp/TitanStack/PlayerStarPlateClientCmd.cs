using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.StarPlate;

namespace TitanStack
{
	public sealed class PlayerStarPlateClientCmd : PlayerStarPlateClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerStarPlate>.Instance.OnClientCmdReceived((StarPlateCleintRpcCmd)p1, p2, p3);
		}
	}
}
