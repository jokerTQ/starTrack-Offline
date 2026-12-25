namespace Game.Player.LimitedReward
{
	public enum LimitedRewardRpcErrno
	{
		Success = 0,
		SyncError = 17,
		ReceiveError = 18,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
