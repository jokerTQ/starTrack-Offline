using BiliSdk;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Gui.Panel;
using Game.WebApi;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Player.Acc
{
	public sealed class AskTokenVerifyRequest : FrontendWebRequest
	{
		private const int _ERRNO_MAINTAINED = 3;

		private const int _ERRNO_ACC_NOT_FOUND = 33;

		private const int _ERRNO_TOKEN_VERIFY_FAIL = 37;

		private const int _ERRNO_CREATE_ACC_FAIL = 38;

		private const int _ERRNO_ASK_TITAN_TOKEN_FAIL = 39;

		private const int _ERRNO_REGISTRANT_ACC_QUOTA_FULL = 41;

		private const int _ERRNO_FIND_ACC_ERROR = 42;

		private const int ERRNO_APPID_NOT_EXIST = -1;

		private const int ERRNO_ACCESS_KEY_ERROR = -2;

		private const int ERRNO_TOKEN_VERIFY_ERROR = -3;

		private const int ERRNN_USER_AGENT_ERROR = -4;

		private const int ERRNO_ACC_NOT_LOGIN = -101;

		private const int ERRNO_ACC_BAN = -102;

		private const int ERRNO_PARAM_ERROR = -400;

		private const int ERRNO_SERVER_ERROR = -500;

		private const string _ERRNO_JSONKEY = "errno";

		private const string _ERRMSG_JSONKEY = "errmsg";

		private const string _REQUEST_JSONKEY_ACCESS_TOKEN = "access_token";

		private const string _REQUEST_JSONKEY_UID = "bili_uid";

		private const string _REQUEST_JSONKEY_CHANNEL_TOKEN = "channelToken";

		private const string _REQUEST_JSONKEY_SESSIONID = "sessionid";

		private const string _REQUEST_JSONKEY_BILIUO_UID = "uid";

		private const string _REQUEST_JSONKEY_SDK_TYPE = "sdk_type";

		private const string _REQUEST_JSONKEY_OS_TYPE = "mobile_os_type";

		private const string _REQUEST_JSONKEY_SDK_VERSION = "sdk_version";

		private const string _REQUEST_JSONKEY_DEVICE_ID = "device_id";

		private const string _REQUEST_JSONKEY_CLIENT_VERSION = "client_version";

		private const string _RESPONSE_JSONKEY_OPEN_ID = "open_id";

		private const string _RESPONSE_JSONKEY_USER_NAME = "user_name";

		private const string _RESPONSE_JSONKEY_LOGIN_TOKEN = "token";

		private const string _RESPONSE_JSONKEY_FIRST_LOGIN = "first_login";

		private const string _RESPONSE_JSONKEY_SESSION_STATUS = "session_status";

		private bool _dirty;

		private GameSdkType _sdkType = GameSdkType.Bili;

		public GameSdkType GameSdkType
		{
			get
			{
				if (!_dirty)
				{
					GameInterface gameInterface = PlatformGame.game();
					_sdkType = gameInterface.GameSdkType;
					_dirty = true;
				}
				return _sdkType;
			}
		}

		public string UserName { get; set; }

		public string BiliOpenId { get; set; }

		public string LoginToken { get; set; }

		public bool CbAccNotActive { get; set; }

		public AskTokenVerifyRequest(ulong id, float timeout)
			: base(id, timeout)
		{
			BiliOpenId = string.Empty;
			UserName = string.Empty;
			LoginToken = string.Empty;
			CbAccNotActive = false;
		}

		protected override void OnExecute(params object[] args)
		{
			JObject jObject = new JObject();
			ConfigVersion config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			jObject["mobile_os_type"] = CommonUtil.GetMobileOSType().ToString();
			jObject["sdk_version"] = BiliApis.GetSdkVersionName();
			jObject["device_id"] = BiliApis.GetDeviceId();
			jObject["client_version"] = config.Version;
			if (GameSdkType == GameSdkType.Bili || GameSdkType == GameSdkType.IOS_Bili || GameSdkType == GameSdkType.ShareJoy)
			{
				jObject["access_token"] = (string)args[0];
				jObject["bili_uid"] = (string)args[1];
				jObject["sdk_type"] = (int)args[2];
				Send(ConfigWebApis.WebApiID.BiliTokenVerifyAndGetLoginToken, ConfigWebApis.WebModule.Login, jObject);
			}
			else if (GameSdkType == GameSdkType.BiliUO)
			{
				jObject["channelToken"] = (string)args[0];
				jObject["sessionid"] = (string)args[1];
				jObject["uid"] = (string)args[2];
				Send(ConfigWebApis.WebApiID.BiliUOTokenVerifyAndLoginApi, ConfigWebApis.WebModule.Login, jObject);
			}
			else if (CommonUtil.MarsSDKEnabled())
			{
				jObject["access_token"] = (string)args[0];
				jObject["bili_uid"] = (string)args[1];
				Send(ConfigWebApis.WebApiID.UJMarsSDKTokenVerifyAndLogin, ConfigWebApis.WebModule.Login, jObject);
			}
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkType == GameSdkType.IOS_Bili || GameSdkType == GameSdkType.ShareJoy)
			{
				if (data.Property("open_id") == null || data.Property("user_name") == null || data.Property("token") == null)
				{
					return new AccException(19);
				}
				BiliOpenId = data["open_id"].ToString();
				UserName = data["user_name"].ToString();
				LoginToken = data["token"].ToString();
				Log.Info("收到web server token 驗證:{0}, {1}, {2}", BiliOpenId, UserName, LoginToken);
				return null;
			}
			if (GameSdkType == GameSdkType.BiliUO)
			{
				if (data.Property("session_status") == null || data.Property("token") == null)
				{
					return new AccException(19);
				}
				BiliOpenId = SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid;
				LoginToken = data["token"].ToString();
				Log.Info("收到web server token 驗證:{0}, {1}", BiliOpenId, LoginToken);
				return null;
			}
			if (CommonUtil.MarsSDKEnabled())
			{
				if (data.Property("token") == null)
				{
					return new AccException(19);
				}
				if (data.Property("first_login") != null && data["first_login"].Value<int>() == 1)
				{
					if (BR.Edition == E_Edition.ZHTW)
					{
						FacebooksdkLogEvent.CompletedRegistration();
						GoogleAdsLogEvent.instance.CompletedRegistration();
					}
					else if (BR.Edition == E_Edition.JAPAN)
					{
						AppsFlyerLogEvent.CompletedRegistration();
					}
				}
				LoginToken = data["token"].ToString();
				Log.Info("收到web server token 驗證:{0}, {1}", BiliOpenId, LoginToken);
				return null;
			}
			return null;
		}

		private void OnMaintainError(JArray data)
		{
			string url = (string)data[1];
			SingletonBase<PanelSysMsgUtil>.Instance.ShowMaintainMsg(SysMsgString.ServerMaintaining, url);
		}

		protected override WebApiException OnApiError(int errno, JArray data)
		{
			if (errno == 3)
			{
				OnMaintainError(data);
			}
			return null;
		}

		protected override WebApiException OnApiError(int errno, JObject data)
		{
			switch (errno)
			{
			case 33:
				return new AccException(33);
			case 37:
			{
				int num = (int)data["errno"];
				if (num == 500001)
				{
					CbAccNotActive = true;
				}
				return new AccException(37, (string)data["errno"]);
			}
			case 38:
				return new AccException(38, (string)data["errno"], (string)data["errmsg"]);
			case 41:
				return new AccException(41);
			case 39:
				return new AccException(39, (string)data["errno"], (string)data["errmsg"]);
			case 42:
				return new AccException(42, (string)data["errno"], (string)data["errmsg"]);
			default:
				return new AccException(16, errno);
			}
		}
	}
}
