using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.EndlessTower;

namespace TitanStack
{
	public sealed class PlayerEndlessTowerClientCmd : PlayerEndlessTowerClientCmdRT
	{
		protected override void Invoke(int p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerEndlessTower>.Instance.ReceieveServerRpc(p1, p2, p3);
		}
	}
}
