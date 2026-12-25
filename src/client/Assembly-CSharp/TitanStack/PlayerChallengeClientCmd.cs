using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Challenge;

namespace TitanStack
{
	public sealed class PlayerChallengeClientCmd : PlayerChallengeClientCmdRT
	{
		protected override void Invoke(uint p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerChallenge>.Instance.OnClientCmdReceived((ChallengeRpcClientCmd)p1, p2, p3);
		}
	}
}
