namespace Game.Player.Notification
{
	public enum NotificationRpcErrno
	{
		Success = 0,
		SyncError = 17,
		AddError = 18,
		RemoveError = 19,
		ReadError = 20,
		UnknownRpcCmd = 145,
		CooldownNotOver = 255
	}
}
