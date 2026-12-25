namespace TitanStack
{
	public interface ClientEvent
	{
		void OnConnected(string addr);

		void OnConnectTimeout(string addr);

		void OnConnectError(string addr, int errno, string errmsg);

		void OnDisconnected(string addr);

		void OnMessageError(MessageError type, int errno, string errmsg);

		void OnLoginReply(bool success, uint errno);

		void OnQueueReply(uint status, uint index, uint wait_time);
	}
}
