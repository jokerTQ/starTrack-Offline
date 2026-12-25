using System;
using Defines;
using Game.BiliSdk;
using UnityEngine;

namespace BiliSdk
{
	public class GameInterfaceImplAndroid : GameInterface
	{
		private AndroidJavaClass javaClass;

		private SdkParamInterFace _sdkParamInterFace;

		public GameInterfaceImplAndroid()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				javaClass = new AndroidJavaClass("com.bsgamesdk.android.BSGameSdkCenter");
			}
			else if (base.GameSdkType == GameSdkType.BiliUO)
			{
				javaClass = new AndroidJavaClass("com.bilibili.xzgj.GameActivity");
			}
		}

		public override void init(OnResultCallback resultCallback)
		{
			base.callback = resultCallback;
			ResultCallback.InitCallback();
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("init", false, SdkParam().MERCHANT_ID, SdkParam().APP_ID, SdkParam().SERVER_ID, SdkParam().APP_KEY);
			}
			else if (base.GameSdkType != GameSdkType.BiliUO)
			{
			}
		}

		public override void login(UOQQLoginType type = UOQQLoginType.Default)
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("login");
			}
			else if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("login", (int)type);
			}
		}

		public override void checkLogin()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.BiliUO || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("checkLogin");
			}
		}

		public override void isRealNameAuth()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.BiliUO || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("isRealNameAuth");
			}
		}

		public override void stop()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				@static.Call("Stop");
				Debug.Log("dataSDK stop ...");
			}
		}

		public override void logout()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.BiliUO || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("logout");
			}
		}

		public override void getUserInfo()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.BiliUO || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("getUserInfo");
			}
		}

		public override void register()
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("register");
			}
		}

		public override void notifyZone(string server_id, string server_name, string role_id, string role_name)
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("notifyZone", server_id, server_name, role_id, role_name);
			}
		}

		public override void createRole(string role_name, string role_id, int level, int balance, int create_role_time, int role_level_up_time)
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				callSdkApi("createRole", role_name, role_id);
			}
			else if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("createRole", long.Parse(role_id), role_name, level, balance, create_role_time, role_level_up_time);
			}
		}

		public override void levelUp(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
			if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("levelUp", uid, name, level, balance, create_role_time, role_level_up_time);
			}
		}

		public override void chooseServer(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
			if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("chooseServer", uid, name, level, balance, create_role_time, role_level_up_time);
			}
		}

		public override void pay(int uid, string username, string role, string serverId, string productName, int productCount, int totalFee, int gameMoney, string outTradeNo, string subject, string body, string extensionInfo, string notifyUrl = "", string orderSign = "", string accessKey = "", string identifier = "")
		{
			if (base.GameSdkType == GameSdkType.Bili || base.GameSdkType == GameSdkType.ShareJoy)
			{
				Debug.Log("Bili Pay!");
				callSdkApi("pay", uid, username, role, serverId, totalFee, gameMoney, outTradeNo, subject, body, extensionInfo, notifyUrl, orderSign);
			}
			else if (base.GameSdkType == GameSdkType.BiliUO)
			{
				Debug.Log("BiliUO Pay!");
				callSdkApi("pay", totalFee, productName, productCount, outTradeNo, subject, extensionInfo);
			}
		}

		public override void exit()
		{
			if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("exit");
			}
		}

		public override int channelId()
		{
			if (base.GameSdkType == GameSdkType.BiliUO)
			{
				return callSdkApiReturnInt("channelid");
			}
			return 0;
		}

		public override int sdkType()
		{
			return callSdkApiReturnInt("sdkType");
		}

		public override void antiAddictionQuery()
		{
			if (base.GameSdkType == GameSdkType.BiliUO)
			{
				callSdkApi("antiAddictionQuery");
			}
		}

		public override void showToast(string content)
		{
			callSdkApi("showToast", content);
		}

		public void callSdkApi(string method, params object[] param)
		{
			try
			{
				javaClass.CallStatic(method, param);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}

		public int callSdkApiReturnInt(string method, params object[] param)
		{
			try
			{
				return javaClass.CallStatic<int>(method, param);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
				return 0;
			}
		}

		public override SdkParamInterFace SdkParam()
		{
			if (_sdkParamInterFace == null)
			{
				switch (base.GameSdkType)
				{
				case GameSdkType.Bili:
					_sdkParamInterFace = new SdkParamAndroid();
					break;
				case GameSdkType.ShareJoy:
					_sdkParamInterFace = new SdkParamShareJoy();
					break;
				case GameSdkType.UO:
					_sdkParamInterFace = new SdkParamUO();
					break;
				case GameSdkType.BiliUO:
					_sdkParamInterFace = new SdkParamBiliUO();
					break;
				case GameSdkType.IOS_Bili:
					_sdkParamInterFace = new SdkParamIOS();
					break;
				default:
					_sdkParamInterFace = new SdkParamAndroid();
					break;
				}
			}
			return _sdkParamInterFace;
		}

		public override bool isYYBLogin()
		{
			bool result = false;
			if (BiliApis.IsQQUoLogin())
			{
				try
				{
					result = javaClass.CallStatic<bool>("isYYBLogin", new object[0]);
				}
				catch (Exception message)
				{
					Debug.LogError(message);
				}
			}
			return result;
		}
	}
}
