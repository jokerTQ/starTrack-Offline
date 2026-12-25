namespace Game.Player.Session
{
	public enum SessionRpcCmd
	{
		NotifySessionEstablished = 1,
		NotifySessionClosed = 2,
		HeartbeatRequest = 16,
		HeartbeatReply = 17
	}
}
