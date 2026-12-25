using Game.Core.Async;
using TitanStack;

namespace Game.Player.Session
{
	public class SessionRpcRequest : AsyncOpBase
	{
		public SessionRpcRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected static void SendSessionServerCmd(SessionRpcCmd cmd, ulong id)
		{
			ServerRpc.PlayerSessionServerCmd((uint)cmd, id);
		}
	}
}
