namespace Game.Player.TrainingEvent
{
	public enum TrainingEventRpcErrno
	{
		Success = 0,
		SyncError = 17,
		ExecuteError = 18,
		PurchaseError = 19,
		RushError = 20,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
