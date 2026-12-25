using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Quest;

namespace TitanStack
{
	public sealed class PlayerQuestClientCmd : PlayerQuestClientCmdRT
	{
		protected override void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			SingletonBase<PlayerQuest>.Instance.OnClientCmdReceived((QuestRpcClientCmd)p1, p2, p3);
		}
	}
}
