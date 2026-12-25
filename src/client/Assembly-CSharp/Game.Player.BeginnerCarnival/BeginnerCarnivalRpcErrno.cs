namespace Game.Player.BeginnerCarnival
{
	public enum BeginnerCarnivalRpcErrno
	{
		Success = 0,
		SyncError = 17,
		ReceiveError = 18,
		StartError = 19,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
