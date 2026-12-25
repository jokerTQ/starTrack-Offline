using System;
using System.Text;
using TitanUtil;
using UnityEngine;
using rpc;
using titan;

namespace TitanStack
{
	public class StackCore : MonoBehaviour, NetCoreEvent
	{
		public const byte MessageTypeLogin = 121;

		public const byte MessageTypeQueue = 122;

		public const byte MessageTypeRPC = 131;

		private static StackCore instance;

		private NetCore net;

		private ClientRpc client_rpc;

		private ClientEvent client_events;

		private float _nextUpdate;

		public static StackCore Instance
		{
			get
			{
				if (instance == null)
				{
					instance = UnityEngine.Object.FindObjectOfType<StackCore>();
					if (instance == null)
					{
						GameObject gameObject = new GameObject(typeof(StackCore).Name);
						instance = gameObject.AddComponent<StackCore>();
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
				}
				return instance;
			}
			private set
			{
			}
		}

		public bool IsConnected => net != null && net.is_connected;

		private void init()
		{
			net = new NetCore(this);
			client_rpc = new ClientRpc();
		}

		private void fini()
		{
			if (net != null && net.is_connected)
			{
				net.disconnect();
			}
		}

		private bool event_handler_check()
		{
			if (client_events == null)
			{
				Log.Error("unregistered event handler, please call the RegisterClientEventHandler() fisrt");
				return false;
			}
			return true;
		}

		private void poll()
		{
			if (net == null)
			{
				return;
			}
			try
			{
				net.poll();
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "event execution error");
			}
			finally
			{
			}
		}

		public void RegisterClientEventHandler(ClientEvent ev_handler)
		{
			client_events = ev_handler;
		}

		public void Connect(string host, int port, int timeout)
		{
			if (net != null && event_handler_check())
			{
				net.connect(host, port, timeout);
			}
		}

		public void Disconnect()
		{
			fini();
		}

		public void SendLogin(string username, string password, string json_data)
		{
			if (net != null && event_handler_check())
			{
				Client client = new Client();
				client.login = new Login
				{
					username = username,
					password = Encoding.ASCII.GetBytes(password),
					json_data = json_data
				};
				Client msg = client;
				net.send_message(121, msg);
			}
		}

		public void SendRpc(Rpc r)
		{
			if (net != null)
			{
				Client client = new Client();
				client.rpc_pack.Add(r);
				net.send_message(131, client);
			}
		}

		public void on_connected()
		{
			client_events.OnConnected(net.addr);
		}

		public void on_connect_timeout()
		{
			client_events.OnConnectTimeout(net.addr);
		}

		public void on_connect_error(int errno, string errmsg)
		{
			client_events.OnConnectError(net.addr, errno, errmsg);
		}

		public void on_closed()
		{
			client_events.OnDisconnected(net.addr);
		}

		public void on_message(byte type, Client msg)
		{
			switch (type)
			{
			case 121:
				client_events.OnLoginReply(msg.login_reply.success, msg.login_reply.errno);
				break;
			case 122:
				client_events.OnQueueReply(msg.queue_reply.status, msg.queue_reply.index, msg.queue_reply.wait_time);
				break;
			case 131:
				client_rpc.dispatch(msg.rpc_pack[0]);
				break;
			default:
				Log.Warn("unknown message type: {0}", type);
				break;
			}
		}

		public void on_message_error(MessageError type, int errno, string errmsg)
		{
			Log.Error("{0} - {1} ({2})", type, errmsg, errno);
			client_events.OnMessageError(type, errno, errmsg);
		}

		private void Awake()
		{
			init();
		}

		private void LateUpdate()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 0.1f;
				poll();
			}
		}

		private void OnDestroy()
		{
			fini();
		}
	}
}
