namespace Game.Player.Session
{
	public enum LogoutReason
	{
		None = -1,
		NormalLogout,
		ServerNotBootedYet,
		ServerInShutdown,
		PlayerLimitExceeded,
		AccNotYetEnabled,
		AccBanned,
		AccKicked,
		SessionIdleTimeout
	}
}
