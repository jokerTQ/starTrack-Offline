using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Referee;

namespace TitanStack
{
	public sealed class PlayerRefereeClientCmd : PlayerRefereeClientCmdRT
	{
		protected override void Invoke(int p1, List<int> p2, List<string> p3, List<string> p4)
		{
			SingletonBase<PlayerReferee>.Instance.OnClientCmdReceived((RefereeRpcClientCmd)p1, p2, p3, p4);
		}
	}
}
