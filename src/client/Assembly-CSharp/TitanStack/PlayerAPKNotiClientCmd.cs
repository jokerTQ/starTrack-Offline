using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.APKNotification;

namespace TitanStack
{
	public sealed class PlayerAPKNotiClientCmd : PlayerAPKNotiClientCmdRT
	{
		protected override void Invoke(uint p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerAPKNotification>.Instance.OnClientCmdReceived((NotiRpcClientCmd)p1, p2, p3);
		}
	}
}
