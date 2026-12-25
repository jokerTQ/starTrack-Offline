using Defines;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;

namespace BiliSdk
{
	public abstract class GameInterface
	{
		private SdkParamInterFace _sdkParamInterFace;

		private GameSdkType _sdkType = GameSdkType.BiliUO;

		private ConfigSdk sdk;

		public GameSdkType GameSdkType
		{
			get
			{
				if (sdk == null)
				{
					sdk = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigSdk>();
				}
				_sdkType = sdk.GameSdkType;
				return _sdkType;
			}
			set
			{
				_sdkType = value;
			}
		}

		public OnResultCallback callback { get; set; }

		public abstract void init(OnResultCallback resultCallback);

		public abstract void login(UOQQLoginType type);

		public abstract void checkLogin();

		public abstract void isRealNameAuth();

		public abstract void stop();

		public abstract void logout();

		public abstract void getUserInfo();

		public abstract void register();

		public abstract void notifyZone(string serverId, string serverName, string roleId, string roleName);

		public abstract void createRole(string role_name, string role_id, int level, int balance, int create_role_time, int role_level_up_time);

		public abstract void levelUp(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time);

		public abstract void chooseServer(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time);

		public abstract void pay(int uid, string username, string role, string serverId, string productName, int productCount, int totalFee, int gameMoney, string outTradeNo, string subject, string body, string extensionInfo, string notifyUrl, string orderSign, string accessKey, string identifier);

		public abstract void exit();

		public abstract int channelId();

		public abstract int sdkType();

		public abstract void antiAddictionQuery();

		public abstract void showToast(string content);

		public abstract SdkParamInterFace SdkParam();

		public abstract bool isYYBLogin();
	}
}
