using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Notification;

namespace TitanStack
{
	public sealed class PlayerNotificationClientCmd : PlayerNotificationClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerNotification>.Instance.OnClientCmdReceived((NotificationReplyRpcCmd)p1, p2, p3, p4);
		}
	}
}
