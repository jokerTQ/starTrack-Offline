using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Mail;

namespace TitanStack
{
	public sealed class PlayerMailClientCmd : PlayerMailClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerMail>.Instance.OnClientCmdReceived((MailRpcCmd)p1, p2, p3, p4);
		}
	}
}
