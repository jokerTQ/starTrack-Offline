using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.TrainingEvent;

namespace TitanStack
{
	public sealed class PlayerTrainingEventClientCmd : PlayerTrainingEventClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			SingletonBase<PlayerTrainingEvent>.Instance.OnClientCmdReceived((TrainingEventRpcReplyCmd)p1, p2, p3, p4);
		}
	}
}
