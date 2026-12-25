using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Friend;

namespace TitanStack
{
	public sealed class PlayerFriendClientCmd : PlayerFriendClientCmdRT
	{
		protected override void Invoke(uint p1, List<string> p2, List<string> p3)
		{
			SingletonBase<PlayerFriend>.Instance.OnClientCmdReceived((FriendRpcClientCmd)p1, p2, p3);
		}
	}
}
