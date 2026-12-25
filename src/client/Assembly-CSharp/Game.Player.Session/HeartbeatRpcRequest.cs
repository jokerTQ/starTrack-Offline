namespace Game.Player.Session
{
	public sealed class HeartbeatRpcRequest : SessionRpcRequest
	{
		public HeartbeatRpcRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			SessionRpcRequest.SendSessionServerCmd(SessionRpcCmd.HeartbeatRequest, base.Id);
		}
	}
}
