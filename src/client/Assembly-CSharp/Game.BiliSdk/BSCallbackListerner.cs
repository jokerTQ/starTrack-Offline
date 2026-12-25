using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Acc;
using Game.Player.Mall;
using LitJson;
using UnityEngine;

namespace Game.BiliSdk
{
	public class BSCallbackListerner : SingletonBase<BSCallbackListerner>
	{
		public const int StatusCode_Success = 10010;

		public const int StatusCode_Failed = 200;

		public const int StatusCode_Error = 300;

		public const string CALLBACKTYPE_IsLogin = "IsLogin";

		public const string CALLBACKTYPE_Login = "Login";

		public const string CALLBACKTYPE_Logout = "Logout";

		public const string CALLBACKTYPE_Register = "Register";

		public const string CALLBACKTYPE_UserCenter = "UserCenter";

		public const string CALLBACKTYPE_GetUserInfo = "GetUserInfo";

		public const string CALLBACKTYPE_Pay = "Pay";

		public const string CALLBACKTYPE_Init = "Init";

		public const string CALLBACKTYPE_AccountInvalid = "AccountInvalid";

		public const string CALLBACKTYPE_isRealNameAuth = "IsRealNameAuth";

		public const string CALLBACKTYPE_antiAddictionQuery = "antiAddictionQuery";

		public const string CALLBACKTYPE_NotPayExit = "NotPayExit";

		public const string CALLBACKTYPE_Exit = "Exit";

		public const string CALLBACKTYPE_KEY = "callbackType";

		public const string CODE_KEY = "code";

		public const string DATA_KEY = "data";

		private bool _dirty;

		private GameSdkType _sdkType = GameSdkType.Bili;

		public bool InitSuccess;

		public bool InitWaiting;

		public bool WaitBiliLoginToken;

		public bool LoginSuccess;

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

		public void Reset()
		{
			WaitBiliLoginToken = false;
			LoginSuccess = false;
			BiliApis.UoQQWXLogining = false;
		}

		public void OnBSGameSdkCallback(string jsonstr)
		{
			Debug.Log("sdk callback:" + jsonstr);
			try
			{
				JsonData jsonData = JsonMapper.ToObject(jsonstr);
				ICollection<string> keys = jsonData.Keys;
				if (!keys.Contains("callbackType"))
				{
					return;
				}
				string text = (string)jsonData["callbackType"];
				try
				{
					int code = (keys.Contains("code") ? ((int)jsonData["code"]) : 0);
					JsonData jsonData2 = ((!keys.Contains("data")) ? null : jsonData["data"]);
					switch (text)
					{
					case "Login":
						OnLoginCallback(code, (string)jsonData2);
						break;
					case "IsLogin":
						OnIsLoginCallback(code, jsonData2);
						break;
					case "Logout":
						OnLogoutCallback(code, (string)jsonData2);
						break;
					case "GetUserInfo":
						OnGetUserInfoCallback(code, (string)jsonData2);
						break;
					case "Register":
						OnRegisterCallback(code, (string)jsonData2);
						break;
					case "Pay":
						OnPayCallback(code, (string)jsonData2);
						break;
					case "Init":
						OnInitCallback(code, (string)jsonData2);
						break;
					case "AccountInvalid":
						OnAccountInvalidCallback(code, (string)jsonData2);
						break;
					case "IsRealNameAuth":
						OnIsRealNameAuthCallback(code, jsonData2);
						break;
					case "antiAddictionQuery":
						OnAntiAddictionQuery(code, (string)jsonData2);
						break;
					case "Exit":
						OnExit();
						break;
					case "NotPayExit":
						OnNotPayExitCallback();
						break;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("OnBSGameSdkCallback " + text + " ERROR: " + ex.Message + ex.StackTrace);
				}
			}
			catch (Exception ex2)
			{
				Debug.LogError("OnBSGameSdkCallback ERR: " + ex2.Message + ex2.StackTrace);
			}
		}

		public void OnLoginCallback(int code, string data)
		{
			log("OnLoginCallback" + data);
			PanelLogin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelLogin>("panel_login");
			if (code == 10010)
			{
				JsonData jsonData = JsonMapper.ToObject(data);
				if (SingletonBase<PlayerAcc>.Instance.BiliLoginData != null || !string.IsNullOrEmpty(SingletonBase<PlayerAcc>.Instance.Token))
				{
					string prop_name = ((GameSdkType != GameSdkType.BiliUO) ? "uid" : "userID");
					if (SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid != (string)jsonData[prop_name])
					{
						CommonUtil.ShowErrorMsgAndReturnInit(109);
						return;
					}
				}
				if (GameSdkType == GameSdkType.Bili || GameSdkType == GameSdkType.ShareJoy)
				{
					SingletonBase<PlayerAcc>.Instance.BiliLoginData = new BiliLoginData();
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid = (string)jsonData["uid"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.userName = (string)jsonData["username"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.accessToken = (string)jsonData["access_token"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.refreshToken = (string)jsonData["refresh_token"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.expireTimes = (string)jsonData["expire_times"];
					PlatformGame.game().showToast("OnLoginCallbackSuccess  uid: " + SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid + " username: " + SingletonBase<PlayerAcc>.Instance.BiliLoginData.userName);
				}
				else if (GameSdkTypeUtil.IsIos(GameSdkType))
				{
					SingletonBase<PlayerAcc>.Instance.BiliLoginData = new BiliLoginData();
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid = (string)jsonData["uid"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.accessToken = (string)jsonData["access_token"];
				}
				else if (GameSdkType == GameSdkType.BiliUO)
				{
					SingletonBase<PlayerAcc>.Instance.BiliLoginData = new BiliLoginData();
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid = (string)jsonData["userID"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.sessionid = (string)jsonData["sessionid"];
					SingletonBase<PlayerAcc>.Instance.BiliLoginData.channelToken = (string)jsonData["channelToken"];
				}
				if ((bool)panel)
				{
					if (BiliApis.IsQQUoLogin())
					{
						panel.SetQQLoginButton(active: false);
						panel.SetServerSelectButton(isActive: true);
						BiliApis.UoQQWXLogining = false;
					}
					panel.ShowMask(active: true);
				}
				LoginSuccess = true;
				BiliApis.InitDataSdk(SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid);
				BiliApis.SetBuglyUserId(SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid);
			}
			else
			{
				string text = "OnLoginCallbackError  code: " + code + " message: +" + data;
				LoginSuccess = false;
				switch (code)
				{
				case 1004:
					BR.GSceneMgr.ShowConfirmMsg(193, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case 1005:
					BR.GSceneMgr.ShowConfirmMsg(194, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case 2000:
					BR.GSceneMgr.ShowConfirmMsg(195, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case 2001:
					BR.GSceneMgr.ShowConfirmMsg(196, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case 3101:
					BR.GSceneMgr.ShowConfirmMsg(197, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				case 1001:
				case 2002:
				case 2003:
					BR.GSceneMgr.ShowConfirmMsg(198, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				default:
					BR.GSceneMgr.ShowConfirmMsg(199, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					PlatformGame.game().showToast(text);
					Debug.LogWarning(text);
					break;
				}
				if (BiliApis.IsQQUoLogin())
				{
					BiliApis.UoQQWXLogining = false;
				}
				else if ((bool)panel)
				{
					panel.ShowMask(active: false);
				}
				BR.GPanelMgr.SetCommObjView(PanelCommObj.Loading, isShow: false);
			}
			WaitBiliLoginToken = false;
		}

		public void OnIsLoginCallback(int code, JsonData data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.BiliUO || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnIsLoginCallback" + data);
				if (code == 10010)
				{
					bool flag = (bool)data;
					PlatformGame.game().showToast("OnIsLoginCallbackSuccess  isLogin: " + flag);
					return;
				}
				string text = (string)data;
				PlatformGame.game().showToast("OnIsLoginCallbackError  code: " + code + " message: +" + text);
			}
		}

		public void OnIsRealNameAuthCallback(int code, JsonData data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.BiliUO || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnIsRealNameAuthCallback" + data);
				if (code == 10010)
				{
					bool flag = (bool)data;
					PlatformGame.game().showToast("OnIsRealNameAuthCallback  isRealName: " + flag);
					return;
				}
				string text = (string)data;
				PlatformGame.game().showToast("OnIsRealNameAuthCallback  code: " + code + " message: +" + text);
			}
		}

		public void OnLogoutCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.BiliUO || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnLogoutCallback" + data);
				if (code == 10010)
				{
					PlatformGame.game().showToast("OnLogoutCallbackSuccess  logout: " + data);
					SingletonBase<PlayerAcc>.Instance.BiliLoginData = null;
					CommonUtil.RestartGame();
				}
				else
				{
					PlatformGame.game().showToast("OnLogoutCallbackError  code: " + code + " message: +" + data);
				}
			}
		}

		public void OnGetUserInfoCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType))
			{
				log("OnGetUserInfoCallback" + data);
				if (code == 10010)
				{
					JsonData jsonData = JsonMapper.ToObject(data);
					string text = (string)jsonData["username"];
					string text2 = (string)jsonData["lastLoginTime"];
					string text3 = (string)jsonData["avatar"];
					string text4 = (string)jsonData["s_avatar"];
					PlatformGame.game().showToast("OnGetUserInfoCallbackSuccess  username: " + text + " lastLoginTime: " + text2 + " avatar: " + text3 + " s_avatar:" + text4);
				}
				else
				{
					PlatformGame.game().showToast("OnGetUserInfoCallbackError  code: " + code + " message: +" + data);
				}
			}
			else if (GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnGetUserInfoCallback" + data);
				if (code == 10010)
				{
					JsonData jsonData2 = JsonMapper.ToObject(data);
					string text5 = (string)jsonData2["uid"];
					string text6 = (string)jsonData2["username"];
					string text7 = (string)jsonData2["access_token"];
					string text8 = (string)jsonData2["expire_times"];
					string text9 = (string)jsonData2["refresh_token"];
					string text10 = (string)jsonData2["last_login_time"];
					PlatformGame.game().showToast("OnGetUserInfoCallbackSuccess  uid: " + text5 + " username: " + text6 + " access_token: " + text7 + " expire_times: " + text8 + " refresh_token:" + text9 + " last_login_time:" + text10);
				}
				else
				{
					PlatformGame.game().showToast("OnGetUserInfoCallbackError  code: " + code + " message: +" + data);
				}
			}
		}

		public void OnRegisterCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnRegisterCallback" + data);
				if (code == 10010)
				{
					PlatformGame.game().showToast("OnRegisterCallbackSuccess  result: " + data);
					return;
				}
				PlatformGame.game().showToast("OnRegisterCallbackError  code: " + code + " message: +" + data);
			}
		}

		private void ShowIosPayErrorMsg(int code)
		{
			switch (code)
			{
			}
		}

		private void ShowPayErrorMsg(int code)
		{
			int num = 301;
			switch (code)
			{
			case -203:
			case -201:
			case -5:
			case -3:
			case -2:
			case 1:
			case 3:
			case 4:
			case 7:
			case 1000:
			case 7005:
			case 500018:
			case 600000:
				num = 302;
				break;
			case -202:
			case 5:
			case 9002:
				num = 303;
				break;
			case 2:
			case 6:
				num = 304;
				break;
			case -15:
			case -14:
				num = 305;
				break;
			case 80001:
			case 900000:
				num = 306;
				break;
			default:
				num = 301;
				break;
			}
			BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		public void OnPayCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnPayCallback" + data);
				if (code == 10010)
				{
					SingletonBase<PlayerMall>.Instance.RequestRecord();
					JsonData jsonData = JsonMapper.ToObject(data);
					string text = (string)jsonData["out_trade_no"];
					string text2 = (string)jsonData["bs_trade_no"];
					PlatformGame.game().showToast("OnPayCallbackSuccess  out_trade_no: " + text + " bs_out_trade_no: " + text2);
				}
				else
				{
					JsonData jsonData2 = JsonMapper.ToObject(data);
					string text3 = (string)jsonData2["message"];
					string text4 = (string)jsonData2["out_trade_no"];
					PlatformGame.game().showToast("OnPayCallbackError  code: " + code + "out_trade_no" + text4 + " message: +" + text3);
					ShowPayErrorMsg(code);
				}
			}
			else if (GameSdkType == GameSdkType.BiliUO)
			{
				log("OnPayCallback" + data);
				if (code == 10010)
				{
					SingletonBase<PlayerMall>.Instance.RequestRecord();
					PlatformGame.game().showToast("OnPayCallbackSuccess  out_trade_no: " + data);
				}
				else
				{
					PlatformGame.game().showToast("OnPayCallbackError  code: " + code + " message: +" + data);
					ShowPayErrorMsg(code);
				}
			}
			BR.GPanelMgr.UnRegPureNeedShow("on_pay");
		}

		public void OnAccountInvalidCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnAccountInvalidCallback" + data);
				if (code == 10010)
				{
					PlatformGame.game().showToast("OnAccountInvalidCallbackSuccess " + data);
					CommonUtil.ShowErrorMsgAndReturnInit(115);
				}
			}
		}

		public virtual void OnInitCallback(int code, string data)
		{
			if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.BiliUO || GameSdkType == GameSdkType.ShareJoy)
			{
				log("OnInitCallback" + data);
				if (code == 10010)
				{
					PlatformGame.game().showToast("OnInitCallbackSuccess " + data);
					return;
				}
				PlatformGame.game().showToast("OnInitCallbackError  code: " + code + " message: +" + data);
				InitSuccess = false;
				BiliApis.InitSdkFail();
			}
		}

		public void OnAntiAddictionQuery(int code, string data)
		{
			if (GameSdkType != GameSdkType.BiliUO)
			{
				return;
			}
			if (code == 10010)
			{
				switch (data)
				{
				case "0":
					PlatformGame.game().showToast("code " + data + "User no data.");
					break;
				case "1":
					PlatformGame.game().showToast("code " + data + "User is not an adult.");
					break;
				case "2":
					PlatformGame.game().showToast("code " + data + "User is an adult.");
					break;
				}
			}
			else
			{
				PlatformGame.game().showToast("OnAntiAddictionQueryError  code: " + code + " message: +" + data);
				InitSuccess = false;
			}
		}

		public void OnExit()
		{
			if (PlatformGame.game().GameSdkType == GameSdkType.BiliUO)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(107, (Action<UnitSettingOption[]>)QuitGame, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				QuitGame();
			}
		}

		public void OnNotPayExitCallback()
		{
			if (PlatformGame.game().GameSdkType == GameSdkType.BiliUO)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(107, (Action<UnitSettingOption[]>)QuitGame, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				QuitGame();
			}
		}

		public void log(string str)
		{
		}

		private void QuitGame(UnitSettingOption[] unitSettingOption = null)
		{
			Application.Quit();
		}
	}
}
