namespace Game.Player.Session
{
	public enum LoginErrno
	{
		LoginTimeout = 1,
		LoginConcurrent = 4,
		LoginLimitReached = 5,
		LoginAuthError = 16
	}
}
