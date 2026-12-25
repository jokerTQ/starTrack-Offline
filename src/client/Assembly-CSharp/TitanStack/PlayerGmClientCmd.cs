using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Gm;

namespace TitanStack
{
	public sealed class PlayerGmClientCmd : PlayerGmClientCmdRT
	{
		protected override void Invoke(string p1, uint p2, List<string> p3, List<string> p4)
		{
			SingletonBase<PlayerGm>.Instance.OnRecvServerGmCmd(p1, p2, p3, p4);
		}
	}
}
