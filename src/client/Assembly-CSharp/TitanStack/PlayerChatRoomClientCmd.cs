using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.ChatRoom;

namespace TitanStack
{
	public sealed class PlayerChatRoomClientCmd : PlayerChatRoomClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerChatRoom>.Instance.OnClientCmdReceived((ChatRoomRpcClientCmd)p1, p2, p3);
		}
	}
}
