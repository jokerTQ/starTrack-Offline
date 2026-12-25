using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Mall;
using Game.Player.Acc;
using Game.Player.General;
using MovementEffects;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.BiliSdk
{
	public static class BiliApis
	{
		private const string JSON_KEY_SDK_TYPE = "sdk_type";

		private const string JSON_KEY_GOOD_ID = "good_id";

		private const string JSON_KEY_BUY_TIME = "buy_time";

		private const string JSON_KEY_CURRENCY_TYPE = "currency_type";

		private const string JSON_KEY_GAME_MONEY = "game_money";

		private const string JSON_KEY_GOOD_REGISTER_ID = "registerId";

		private const string PANEL_PREPAID = "PanelPrepaid";

		public const string WX_LOGIN = "wx_login";

		public const string QQ_LOGIN = "qq_login";

		public const string ON_PAY = "on_pay";

		private const float GAME_EVENT_CD = 0.5f;

		public static bool UoQQWXLogining;

		public static int payGoodsid;

		public static void InitSdk()
		{
			Log.Info("init bili sdk");
			PlatformGame.game().init(SingletonBase<BSCallbackListerner>.Instance.OnBSGameSdkCallback);
			SingletonBase<BSCallbackListerner>.Instance.InitWaiting = true;
			SingletonBase<BSCallbackListerner>.Instance.InitSuccess = true;
		}

		public static void InitSdkFail()
		{
			SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.SdkInitFail);
		}

		public static void Login()
		{
			Debug.Log("bili login...");
			if (SingletonBase<BSCallbackListerner>.Instance.LoginSuccess)
			{
				Debug.LogError("already logined!");
				return;
			}
			PanelLogin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelLogin>("panel_login");
			if ((bool)panel)
			{
				panel.ShowMask(active: true);
			}
			SetWaitLoginToken();
			PlatformGame.game().login(UOQQLoginType.Default);
		}

		public static void ShowUOQQLogin()
		{
			Debug.Log("show uo qq login...");
			PanelLogin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelLogin>("panel_login");
			if ((bool)panel)
			{
				panel.SetQQLoginButton(active: true);
				panel.SetServerSelectButton(isActive: false);
				panel.ShowMask(active: true, includeLoadingMinor: false);
			}
			SetWaitLoginToken();
		}

		public static void UOQQLogin(UOQQLoginType type)
		{
			if (IsQQUoLogin() && !UoQQWXLogining)
			{
				PanelLogin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelLogin>("panel_login");
				if ((bool)panel)
				{
					panel.ShowMask(active: true);
				}
				Debug.Log("uo qq login:" + type.ToString() + " ...");
				UoQQWXLogining = true;
				PlatformGame.game().login(type);
			}
		}

		public static void SetWaitLoginToken()
		{
			SingletonBase<BSCallbackListerner>.Instance.WaitBiliLoginToken = true;
		}

		public static void Register()
		{
			Debug.Log("bili register...");
			PlatformGame.game().register();
		}

		public static void CheckLogin()
		{
			Debug.Log("bili check login...");
			PlatformGame.game().checkLogin();
		}

		public static void Logout()
		{
			Debug.Log("bili logout...");
			PlatformGame.game().logout();
		}

		public static void Pay(int uid, string username, string role, string serverId, string productName, int productCount, int totalFee, int gameMoney, string outTradeNo, string subject, string body, string extensionInfo, string notifyUrl = "", string orderSign = "", string accessToken = "", string identifier = "")
		{
			Debug.Log("bili pay...");
			BR.GPanelMgr.RegPureNeedShow("on_pay");
			Timing.RunCoroutine(WaitTenSecondThenCloseClock());
			payGoodsid = uid;
			PlatformGame.game().pay(uid, username, role, serverId, productName, productCount, totalFee, gameMoney, outTradeNo, subject, body, extensionInfo, notifyUrl, orderSign, accessToken, identifier);
		}

		public static IEnumerator<float> RunPay(string id, string productName, int productCount, int totalFee, int gameMoney, string subject, string body, string extensionInfo, int goodID)
		{
			GameInterface gameInterface = PlatformGame.game();
			Debug.Log("run pay...");
			int uid = 1;
			if (gameInterface.GameSdkType != GameSdkType.BiliUO)
			{
				uid = Convert.ToInt32(BR.GPlayerAcc.BiliLoginData.uid);
			}
			SdkParamInterFace sdkParam = PlatformGame.game().SdkParam();
			string userName = BR.GPlayerAcc.BiliLoginData.userName;
			string role = BR.GPlayerAcc.BiliLoginData.userName;
			string acc = SingletonBase<PlayerGeneral>.Instance.Acc;
			GenerateOrderInfoRequest req = SingletonBase<PlayerAcc>.Instance.GenerateOrderInfo(acc, gameMoney.ToString(), goodID.ToString());
			while (!req.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (req.Error != null)
			{
				Debug.LogError("Failed toget order info:" + req.Error.ToString());
				yield break;
			}
			string outTradeNo = req.TradeNo;
			totalFee = req.TotalFee;
			string notifyUrl = req.NotifyUrl;
			string orderSign = req.OrderSign;
			if (GameSdkTypeUtil.IsIos(gameInterface.GameSdkType))
			{
				string accessToken = BR.GPlayerAcc.BiliLoginData.accessToken;
				Pay(uid, userName, role, sdkParam.SERVER_ID, productName, productCount, totalFee, gameMoney, outTradeNo, subject, body, extensionInfo, notifyUrl, orderSign, accessToken, id);
			}
			else
			{
				Pay(uid, userName, role, sdkParam.SERVER_ID, productName, productCount, totalFee, gameMoney, outTradeNo, subject, body, extensionInfo, notifyUrl, orderSign, string.Empty, string.Empty);
			}
		}

		public static void ShowToast(string content)
		{
			Debug.Log("bili show toast...");
			PlatformGame.game().showToast(content);
		}

		public static void InitDataSdk(string uid)
		{
			AndroidJavaClass androidJavaClass = null;
			if (GameSdkTypeUtil.IsUsingBili(BR.GPlayerAcc.GameSdkType))
			{
				androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			}
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				@static.Call("initDataSdk", PlatformGame.game().SdkParam().MERCHANT_ID, PlatformGame.game().SdkParam().APP_ID, PlatformGame.game().SdkParam().SERVER_ID, uid, PlatformGame.game().SdkParam().APP_KEY);
				PlatformGame.game().showToast("Init Data SDK >> MerchantID: " + PlatformGame.game().SdkParam().MERCHANT_ID + " AppID: " + PlatformGame.game().SdkParam().APP_ID + " ServerID: " + PlatformGame.game().SdkParam().SERVER_ID + " UserID: " + uid + " AppKey: " + PlatformGame.game().SdkParam().APP_KEY);
				Debug.Log("dataSDK init ... Init Data SDK >> MerchantID: " + PlatformGame.game().SdkParam().MERCHANT_ID + " AppID: " + PlatformGame.game().SdkParam().APP_ID + " ServerID: " + PlatformGame.game().SdkParam().SERVER_ID + " UserID: " + uid + " AppKey: " + PlatformGame.game().SdkParam().APP_KEY);
			}
		}

		public static void Stop()
		{
			PlatformGame.game().stop();
		}

		public static void IsRealNameAuth()
		{
			Debug.Log("bili check is real name auth...");
			PlatformGame.game().isRealNameAuth();
		}

		public static void GetUserInfo()
		{
			Debug.Log("bili get user info...");
			PlatformGame.game().getUserInfo();
		}

		public static void NotifyZone(string roleId, string roleName)
		{
			Debug.Log("bili notify zone...");
			SdkParamInterFace sdkParamInterFace = PlatformGame.game().SdkParam();
			PlatformGame.game().notifyZone(sdkParamInterFace.SERVER_ID, sdkParamInterFace.SERVER_NAME, roleId, roleName);
		}

		public static void CreateRole(string role_name, string role_id, int level, int balance, int create_role_time, int role_level_up_time)
		{
			Debug.Log("bili create role...");
			PlatformGame.game().createRole(role_name, role_id, level, balance, create_role_time, role_level_up_time);
		}

		public static void LevelUp(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
			Debug.Log("bili level up...");
			PlatformGame.game().levelUp(uid, name, level, balance, create_role_time, role_level_up_time);
		}

		public static void ChooseServer(long uid, string name, int level, int balance, int create_role_time, int role_level_up_time)
		{
			Debug.Log("bili choose server...");
			PlatformGame.game().chooseServer(uid, name, level, balance, create_role_time, role_level_up_time);
		}

		public static void AntiAddictionQuery()
		{
			Debug.Log("bili anti addiction query...");
			PlatformGame.game().antiAddictionQuery();
		}

		public static void Exit()
		{
			Debug.Log("bili Exit...");
			PlatformGame.game().exit();
		}

		public static int ChannelId()
		{
			GameInterface gameInterface = PlatformGame.game();
			switch (gameInterface.GameSdkType)
			{
			case GameSdkType.Bili:
			case GameSdkType.ShareJoy:
			case GameSdkType.UO:
			case GameSdkType.BiliUO:
			case GameSdkType.IOS_Bili:
				return PlatformGame.game().channelId();
			default:
				return 0;
			}
		}

		public static int SdkType()
		{
			return PlatformGame.game().sdkType();
		}

		public static void PayGoods(GoodsData goods)
		{
			string name = goods.Name;
			int productCount = 1;
			int price = goods.Price;
			string name2 = goods.Name;
			string desc = goods.Desc;
			string registrationId = goods.RegistrationId;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["1"] = (int)PlatformGame.game().GameSdkType;
			dictionary["2"] = goods.Id;
			dictionary["6"] = ClientPrefs.SERVER_SETTING.LastServerID;
			string extensionInfo = JsonConvert.SerializeObject(dictionary);
			Timing.RunCoroutine(RunPay(registrationId, name, productCount, price, 1, name2, desc, extensionInfo, goods.Id));
		}

		private static IEnumerator<float> WaitTenSecondThenCloseClock()
		{
			int time = 0;
			while (time != 10)
			{
				time++;
				yield return Timing.WaitForSeconds(1f);
			}
			BR.GPanelMgr.UnRegPureNeedShow("on_pay");
		}

		public static void EnterServer(int serverId, string serverName)
		{
		}

		public static void ShowUserCenter()
		{
		}

		public static void ShowServiceCenter()
		{
			CheckLogin();
		}

		public static void AskLogout()
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				Logout();
			};
			BR.GSceneMgr.ShowConfirmCacelMsg(7, confirmCb, null);
		}

		public static void AskSwitchUser()
		{
			Register();
		}

		public static void AskExit()
		{
			Logout();
		}

		public static bool IsQQUoLogin()
		{
			if (BR.GPlayerAcc.GameSdkType == GameSdkType.BiliUO && ChannelId() == 48)
			{
				return true;
			}
			return false;
		}

		public static bool IsYYBLogin()
		{
			return PlatformGame.game().isYYBLogin();
		}

		public static void YYBAskChangeAcc()
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				Logout();
			};
			BR.GSceneMgr.ShowConfirmCacelMsg(200004627, confirmCb, null);
		}

		public static string GetDeviceId()
		{
			return string.Empty;
		}

		public static string GetIp()
		{
			return null;
		}

		public static int GetSdkVersionCode()
		{
			return 0;
		}

		public static string GetSdkVersionName()
		{
			GameInterface gameInterface = PlatformGame.game();
			if (gameInterface.GameSdkType == GameSdkType.Bili)
			{
				return "2.6.1";
			}
			if (GameSdkTypeUtil.IsIos(gameInterface.GameSdkType))
			{
				return "3.1.1";
			}
			if (gameInterface.GameSdkType == GameSdkType.BiliUO)
			{
				return "1.9.0";
			}
			if (gameInterface.GameSdkType == GameSdkType.ShareJoy)
			{
				return "1.9.0";
			}
			if (gameInterface.GameSdkType == GameSdkType.IOS_Bili)
			{
				return "3.1.1";
			}
			return "2.6.1";
		}

		public static void CheckSaveGameEvent(int triggerId)
		{
			if (RTDesignUtil.TriggerForm.GetSaveGameEvent(triggerId) != 0)
			{
				GameEvent(RTDesignUtil.TriggerForm.GetSaveGameEvent(triggerId).ToString());
			}
		}

		public static void GameEvent(GameEvent gameEvent)
		{
			int num = (int)gameEvent;
			GameEvent(num.ToString());
		}

		private static void GameEvent(string eventId)
		{
			if (!SingletonBase<Timer>.Instance.IsCD(eventId, 0.5f))
			{
			}
		}

		public static void InitBugly()
		{
			string empty = string.Empty;
			empty = "46e36204ff";
			BuglyAgent.InitWithAppId(empty);
			BuglyAgent.EnableExceptionHandler();
			Log.Info("bugly init");
		}

		public static void SetBuglyUserId(string uid)
		{
			BuglyAgent.SetUserId(uid);
		}
	}
}
