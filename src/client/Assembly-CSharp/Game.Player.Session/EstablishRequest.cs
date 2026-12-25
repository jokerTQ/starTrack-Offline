using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Session
{
	public sealed class EstablishRequest : AsyncOpBase
	{
		private string _host;

		private int _port;

		private string _username;

		private string _password;

		private float _timeout;

		private SessionException _sessionException;

		private bool _mbLoggedIn;

		public bool IsConnecting { get; private set; }

		public bool IsConnected { get; private set; }

		public bool IsLoggingIn { get; private set; }

		public bool IsLoggedIn
		{
			get
			{
				return _mbLoggedIn;
			}
			private set
			{
				_mbLoggedIn = value;
				BR.SetLogined(_mbLoggedIn);
			}
		}

		public SessionException SessionException
		{
			get
			{
				if (_sessionException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_sessionException = new SessionException(1);
					}
					else
					{
						_sessionException = new SessionException(2, base.InternalError.ToString());
					}
				}
				return _sessionException;
			}
		}

		public override ExceptionBase Error => SessionException;

		public EstablishRequest(ulong id, float timeout)
			: base(id, timeout)
		{
			_timeout = timeout;
			_sessionException = null;
			IsConnecting = false;
			IsConnected = false;
			IsLoggingIn = false;
			IsLoggedIn = false;
		}

		public void Done(SessionException exception)
		{
			_sessionException = exception;
			Done();
		}

		public void OnConnected(string addr)
		{
			IsConnecting = false;
			IsConnected = true;
			IsLoggingIn = true;
			ConfigVersion config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			ClientLoginData clientLoginData = new ClientLoginData();
			clientLoginData.mobile_os_type = CommonUtil.GetMobileOSType().ToString();
			clientLoginData.device_id = BiliApis.GetDeviceId();
			clientLoginData.sdk_version = BiliApis.GetSdkVersionName();
			clientLoginData.client_version = config.Version;
			clientLoginData.sdk_type = (int)BR.GPlayerAcc.GameSdkType;
			clientLoginData.sdk_uo_channel = BiliApis.ChannelId();
			ClientLoginData value = clientLoginData;
			string json_data = JsonConvert.SerializeObject(value);
			StackCore.Instance.SendLogin(_username, _password, json_data);
		}

		public void OnConnectTimeout(string addr)
		{
			IsConnecting = false;
			Done(new SessionException(18));
		}

		public void OnConnectError(string addr, int errno, string errmsg)
		{
			IsConnecting = false;
			Done(new SessionException(19, errno, errmsg));
		}

		public void OnLoginReply(bool success, LoginErrno errno)
		{
			IsLoggingIn = false;
			if (success)
			{
				IsLoggedIn = true;
				Done();
			}
			else
			{
				Done(ToSessionException(errno));
			}
		}

		public void OnQueueReply(QueueReplyStatus status, uint index, uint waitTime)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("PlayerSession::OnQueueReply: status = " + status);
			}
			switch (status)
			{
			case QueueReplyStatus.Waiting:
				ResetDeadline();
				return;
			case QueueReplyStatus.Ready:
				ResetDeadline();
				return;
			case QueueReplyStatus.ErrorClientChanged:
				Done();
				return;
			case QueueReplyStatus.ErrorInvalidStatus:
				Done(new SessionException(48));
				return;
			}
			Done(new SessionException(49));
			Log.Warn("unknown queue-reply status: {0}", status);
		}

		protected override void OnExecute(params object[] args)
		{
			_host = (string)args[0];
			_port = (int)args[1];
			_username = (string)args[2];
			_password = (string)args[3];
			IsConnecting = true;
			int timeout = (int)(_timeout * 1000f);
			StackCore.Instance.Connect(_host, _port, timeout);
		}

		private static SessionException ToSessionException(LoginErrno errno, params object[] args)
		{
			switch (errno)
			{
			case LoginErrno.LoginTimeout:
				return new SessionException(35);
			case LoginErrno.LoginLimitReached:
				return new SessionException(36);
			case LoginErrno.LoginAuthError:
				return new SessionException(37);
			default:
				return new SessionException(38, (int)errno);
			}
		}
	}
}
