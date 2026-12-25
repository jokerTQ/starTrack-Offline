using titan;

namespace TitanStack
{
	public interface NetCoreEvent
	{
		void on_connected();

		void on_connect_timeout();

		void on_connect_error(int errno, string errmsg);

		void on_closed();

		void on_message(byte type, Client msg);

		void on_message_error(MessageError type, int errno, string errmsg);
	}
}
