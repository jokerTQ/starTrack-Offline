using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.General;

namespace TitanStack
{
	public sealed class PlayerGeneralClientCmd : PlayerGeneralClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerGeneral>.Instance.OnClientCmdReceived((GeneralRpcClientCmd)p1, p2, p3);
		}
	}
}
