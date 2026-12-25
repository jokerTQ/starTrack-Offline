using Game.Core.Common;
using Game.Player.Achievement;

namespace TitanStack
{
	public sealed class PlayerAchievementClientCmd : PlayerAchievementClientCmdRT
	{
		protected override void Invoke(uint p1, ulong p2, uint p3, string p4)
		{
			SingletonBase<PlayerAchievement>.Instance.OnClientCmdReceived((AchievementRpcReplyCmd)p1, p2, p3, p4);
		}
	}
}
