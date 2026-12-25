using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Redeem;

namespace TitanStack
{
	public sealed class PlayerRedeemClientCmd : PlayerRedeemClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerRedeem>.Instance.OnClientCmdReceived((RedeemRpcCmd)p1, p2, p3);
		}
	}
}
