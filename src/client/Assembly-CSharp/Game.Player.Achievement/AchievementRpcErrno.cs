namespace Game.Player.Achievement
{
	public enum AchievementRpcErrno
	{
		Success = 0,
		InitError = 1,
		PollError = 2,
		RewardError = 3,
		RewardAllError = 4,
		RoleExchangeError = 5,
		SharingError = 6,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
