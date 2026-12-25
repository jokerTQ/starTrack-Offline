using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.ProgressiveData;

namespace TitanStack
{
	public sealed class PlayerProgressiveDataClientCmd : PlayerProgressiveDataClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerProgressiveData>.Instance.OnClientCmdReceived((ProgressiveDataRpcClientCmd)p1, p2, p3);
		}
	}
}
