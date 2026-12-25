using System;
using System.Collections.Generic;
using System.Threading;
using ProtoBuf;
using TitanUtil;
using UnityEngine;
using titan;

namespace TitanStack
{
	public class NetCore : AsyncSockEvent
	{
		private enum ReadState
		{
			Header = 1,
			Body
		}

		private class SendTask
		{
			public const int SendBody = 1;

			public const int ClearBuffer = 8;

			public const int Quit = 9;

			public int cmd;

			public byte type;

			public byte[] body;

			public int size;
		}

		public static readonly uint MsgBufferMax = 2147483647u;

		private static byte[] KeyC2S = new byte[8] { 222, 49, 181, 25, 122, 248, 4, 44 };

		private static byte[] KeyS2C = new byte[8] { 90, 184, 98, 252, 21, 9, 125, 62 };

		private AsyncSock async_sock;

		private FIFOBuffer read_buf;

		private ReadState read_state;

		private Header header;

		private RC4 key_s2c;

		private Queue<SendTask> send_queue;

		private Queue<Action> event_queue;

		private NetCoreEvent event_cb;

		private bool is_close_called = true;

		public bool is_connected => async_sock.is_connected;

		public string addr => async_sock.addr;

		public NetCore(NetCoreEvent callback)
		{
			async_sock = new AsyncSock(this);
			read_buf = new FIFOBuffer();
			read_state = ReadState.Header;
			header = new Header();
			key_s2c = new RC4(KeyS2C);
			send_queue = new Queue<SendTask>();
			event_queue = new Queue<Action>();
			event_cb = callback;
		}

		private void send_queue_put(SendTask s)
		{
			lock (send_queue)
			{
				send_queue.Enqueue(s);
				if (send_queue.Count == 1)
				{
					Monitor.PulseAll(send_queue);
				}
			}
		}

		private SendTask send_queue_get(bool wait)
		{
			lock (send_queue)
			{
				if (send_queue.Count == 0)
				{
					if (!wait)
					{
						return null;
					}
					Monitor.Wait(send_queue);
				}
				return send_queue.Dequeue();
			}
		}

		private void send_queue_clear()
		{
			lock (send_queue)
			{
				send_queue.Clear();
			}
		}

		private void event_queue_put(Action act)
		{
			lock (event_queue)
			{
				event_queue.Enqueue(act);
			}
		}

		private Action event_queue_get()
		{
			lock (event_queue)
			{
				if (event_queue.Count == 0)
				{
					return null;
				}
				return event_queue.Dequeue();
			}
		}

		private static void launch_thread(ThreadStart fn)
		{
			Thread thread = new Thread(fn);
			thread.IsBackground = true;
			thread.Start();
		}

		private void thread_connect(string host, int port, int timeout)
		{
			IAsyncResult asyncResult = async_sock.connect(host, port);
			if (asyncResult != null && !asyncResult.AsyncWaitHandle.WaitOne(timeout) && async_sock.cancel_connect())
			{
				event_queue_put(delegate
				{
					event_cb.on_connect_timeout();
				});
			}
		}

		private void thread_sending()
		{
			FIFOBuffer fIFOBuffer = new FIFOBuffer();
			RC4 rC = new RC4(KeyC2S);
			while (true)
			{
				SendTask sendTask = send_queue_get(wait: false);
				if (sendTask == null)
				{
					if (fIFOBuffer.length > 0)
					{
						byte[] array = new byte[fIFOBuffer.length];
						int size = fIFOBuffer.read(array, 0, fIFOBuffer.length);
						rC.crypt(array, 0, size);
						async_sock.write(array, 0, size);
						continue;
					}
					sendTask = send_queue_get(wait: true);
				}
				switch (sendTask.cmd)
				{
				case 1:
				{
					byte[] buf = Header.encode(sendTask.type, (uint)sendTask.size);
					fIFOBuffer.write(buf, 0, Header.Length);
					fIFOBuffer.write(sendTask.body, 0, sendTask.size);
					break;
				}
				case 8:
					fIFOBuffer.clear();
					Debug.Log("NetCore:thread_sending: write buffer cleared");
					break;
				case 9:
					Debug.Log("NetCore:thread_sending: exit sending thread");
					return;
				default:
					Debug.LogWarning("NetCore:thread_sending: unknown task cmd: " + sendTask.cmd);
					break;
				}
			}
		}

		public void connect(string host, int port, int timeout)
		{
			launch_thread(delegate
			{
				thread_connect(host, port, timeout);
			});
		}

		public void disconnect()
		{
			async_sock.disconnect();
		}

		public void send_message(byte type, Client msg)
		{
			if (!async_sock.is_connected)
			{
				event_cb.on_message_error(MessageError.SendNotConnected, 0, "not connected, cannot send message now");
				try_close();
			}
			else if (msg != null)
			{
				byte[] array = null;
				int size = 0;
				try
				{
					array = Protocol.encode(msg, out size);
				}
				catch (ProtoException ex)
				{
					event_cb.on_message_error(MessageError.SendEncode, 0, ex.Message);
					return;
				}
				if (size > MsgBufferMax)
				{
					event_cb.on_message_error(MessageError.SendLengthExceeded, 0, $"message length({size}) limit({MsgBufferMax}) exceeded");
					return;
				}
				send_queue_put(new SendTask
				{
					cmd = 1,
					type = type,
					body = array,
					size = size
				});
			}
		}

		public void poll()
		{
			while (true)
			{
				Action action = event_queue_get();
				if (action == null)
				{
					break;
				}
				action();
			}
		}

		public void on_connected()
		{
			if (read_buf.length > 0)
			{
				Debug.LogWarning("NetCore:on_connected: read-buffer is not empty, miscarriage may occur");
			}
			launch_thread(thread_sending);
			event_queue_put(delegate
			{
				event_cb.on_connected();
			});
			is_close_called = false;
		}

		public void on_closed()
		{
			send_queue_clear();
			send_queue_put(new SendTask
			{
				cmd = 9
			});
			event_queue_put(delegate
			{
				event_cb.on_closed();
			});
			is_close_called = true;
		}

		public void on_read(byte[] data, int size)
		{
			key_s2c.crypt(data, 0, size);
			read_buf.write(data, 0, size);
			while (read_buf.length > 0)
			{
				bool flag = false;
				switch (read_state)
				{
				case ReadState.Header:
					flag = read_hdr();
					break;
				case ReadState.Body:
					flag = read_body();
					break;
				default:
					event_queue_put(delegate
					{
						event_cb.on_message_error(MessageError.RecvUnknown, 0, "unknown read state");
					});
					return;
				}
				if (!flag)
				{
					break;
				}
			}
		}

		public void on_connect_error(int errno, string errmsg)
		{
			event_queue_put(delegate
			{
				event_cb.on_connect_error(errno, errmsg);
			});
		}

		public void on_read_error(int errno, string errmsg)
		{
			event_queue_put(delegate
			{
				event_cb.on_message_error(MessageError.RecvSocketRead, errno, errmsg);
			});
		}

		public void on_write_error(int errno, string errmsg)
		{
			event_queue_put(delegate
			{
				event_cb.on_message_error(MessageError.SendSocketWrite, errno, errmsg);
			});
		}

		private bool read_hdr()
		{
			if (read_buf.length < Header.Length)
			{
				return false;
			}
			byte[] buf = new byte[Header.Length];
			if (read_buf.read(buf, 0, Header.Length) != Header.Length)
			{
				event_queue_put(delegate
				{
					event_cb.on_message_error(MessageError.RecvHeaderRead, 0, "cannot read from buffer");
				});
				return false;
			}
			if (!header.decode(buf))
			{
				event_queue_put(delegate
				{
					event_cb.on_message_error(MessageError.RecvHeaderDecode, 0, "checksum mismatch");
				});
				return false;
			}
			if (header.message_size != 0)
			{
				read_state = ReadState.Body;
			}
			return true;
		}

		private bool read_body()
		{
			if (read_buf.length < header.message_size)
			{
				return false;
			}
			byte[] array = new byte[header.message_size];
			if (read_buf.read(array, 0, (int)header.message_size) != header.message_size)
			{
				event_queue_put(delegate
				{
					event_cb.on_message_error(MessageError.RecvBodyRead, 0, "cannot read from buffer");
				});
				return false;
			}
			read_state = ReadState.Header;
			Client msg = null;
			try
			{
				msg = Protocol.decode(array, array.Length);
			}
			catch (ProtoException ex2)
			{
				ProtoException ex3 = ex2;
				ProtoException ex = ex3;
				event_queue_put(delegate
				{
					event_cb.on_message_error(MessageError.RecvBodyDecode, 0, ex.Message);
				});
				return false;
			}
			byte msg_type = header.message_type;
			event_queue_put(delegate
			{
				event_cb.on_message(msg_type, msg);
			});
			return true;
		}

		private void try_close()
		{
			if (!is_close_called)
			{
				on_closed();
			}
		}
	}
}
