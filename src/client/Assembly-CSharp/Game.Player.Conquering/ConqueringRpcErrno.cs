namespace Game.Player.Conquering
{
	public enum ConqueringRpcErrno
	{
		Success = 0,
		SyncError = 17,
		NewRoundError = 18,
		BattleStartError = 19,
		BattleEndError = 20,
		RewardError = 21,
		RestartError = 22,
		TeamEditError = 23,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
