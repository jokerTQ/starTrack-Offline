namespace BiliSdk
{
	public class GameInterfaceImplEmpty : GameInterface
	{
		private SdkParamInterFace _sdkParamInterFace;

		public override void init(OnResultCallback resultCallback)
		{
		}

		public override void login(UOQQLoginType type = UOQQLoginType.Default)
		{
		}

		public override void checkLogin()
		{
		}

		public override void isRealNameAuth()
		{
		}

		public override void stop()
		{
		}

		public override void logout()
		{
		}

		public override void getUserInfo()
		{
		}

		public override void register()
		{
		}

		public override void notifyZone(string server_id, string server_name, string role_id, string role_name)
		{
		}

		public override void createRole(string role_name, string role_id, int level, int balance, int create_role_time, int role_level_up_time)
		{
		}

		public override void levelUp(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
		}

		public override void chooseServer(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
		}

		public override void pay(int uid, string username, string role, string serverId, string productName, int productCount, int totalFee, int gameMoney, string outTradeNo, string subject, string body, string extensionInfo, string notifyUrl, string orderSign, string accessKey, string identifier)
		{
		}

		public override void exit()
		{
		}

		public override int channelId()
		{
			return -1;
		}

		public override int sdkType()
		{
			return -1;
		}

		public override void antiAddictionQuery()
		{
		}

		public override void showToast(string content)
		{
		}

		public override SdkParamInterFace SdkParam()
		{
			return null;
		}

		public override bool isYYBLogin()
		{
			return false;
		}
	}
}
