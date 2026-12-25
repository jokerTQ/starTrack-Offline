using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.BeginnerCarnival;

namespace TitanStack
{
	public sealed class PlayerBeginnerCarnivalClientCmd : PlayerBeginnerCarnivalClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerBeginnerCarnival>.Instance.OnClientCmdReceived((BeginnerCarnivalRpcReplyCmd)p1, p2, p3, p4);
		}
	}
}
