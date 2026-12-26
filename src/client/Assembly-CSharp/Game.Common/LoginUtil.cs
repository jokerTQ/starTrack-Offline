#define LOG_DEBUG
using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.BiliSdk;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Acc;
using Game.Player.Session;
using Game.Scene;
using Game.WebApi;
using MovementEffects;
using Newtonsoft.Json.Linq;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	public static class LoginUtil
	{
		private const float _RELOGIN_INTERVAL = 3f;

		private const int _SHOW_MSG_THRESHOLD = 6;

		private const int _MAX_RELOGIN_TIMES = 10;

		private const int c_rnd_sec_min = 2;

		private const int c_rnd_sec_max = 5;

		private const float biliUo_chanel_url_timeout = 0f;

		private static List<string> _allowAccList = new List<string>();

		public static MaintainStatue maintainStatue = MaintainStatue.normal;

		private static int _loginTimes = 0;

		private static string _userName = string.Empty;

		private static string _password = string.Empty;

		private static ServerAddress _server = null;

		private static float _fRndTime = 0f;

		private static bool _openBulltinUrl = false;

		public static void InitMaintain()
		{
			_allowAccList.Clear();
			maintainStatue = MaintainStatue.normal;
		}

		public static void SetMaintainAllowAcc(JArray allowAccJArray)
		{
			if (allowAccJArray != null)
			{
				for (int i = 0; i < allowAccJArray.Count; i++)
				{
					_allowAccList.Add((string)allowAccJArray[i]);
				}
			}
		}

		public static IEnumerator<float> BiliLogin()
		{
			IEnumerator<float> enumerator = LoginAndWaitVerify();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
			if (SingletonBase<PlayerAcc>.Instance.Relogin)
			{
				BiliApis.GameEvent(GameEvent.Relogin);
			}
		}

		private static void ClosePanelLoginMask(bool bKillCor)
		{
			PanelLogin panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelLogin>("panel_login");
			if ((bool)panel)
			{
				panel.ShowMask(active: false);
				if (bKillCor)
				{
					panel.KillMaskCoroutine();
				}
			}
		}

		public static IEnumerator<float> UJLogin(string mars_token, string playerID, ServerAddress address = null, bool relogin = false, Action<SessionException> cb = null)
		{
			yield break;
		}

		public static ServerAddress GetServerAdddress(string serverName)
		{
			ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			GameServer gameServer = null;
			if (CommonUtil.MarsSDKEnabled())
			{
				serverName = config.GameServerDefault;
				gameServer = config.ChooseGameServer;
			}
			else
			{
				if (!config.HasGameServer(serverName))
				{
					Debug.LogError("SceneLogin:EstablishSession: Unknown server name: " + serverName);
					return null;
				}
				gameServer = config.GetGameServer(serverName);
			}
			if (gameServer == null)
			{
				Debug.LogError("SceneLogin:EstablishSession: choose server is null: " + serverName);
				return null;
			}
			if (gameServer.Addresses.Length == 0)
			{
				Debug.LogError("SceneLogin:EstablishSession: Invalid server address: " + serverName);
				return null;
			}
			int num = UnityEngine.Random.Range(0, gameServer.Addresses.Length);
			return gameServer.Addresses[num];
		}

		public static IEnumerator<float> LoginAndWaitVerify()
		{
			Debug.Log("PlayerAcc.Instance.BiliLoginData is null:" + (SingletonBase<PlayerAcc>.Instance.BiliLoginData == null));
			if (SingletonBase<PlayerAcc>.Instance.BiliLoginData == null && !BiliApis.IsYYBLogin())
			{
				Debug.Log("BSCallbackListerner.Instance.WaitBiliLoginToken:" + SingletonBase<BSCallbackListerner>.Instance.WaitBiliLoginToken);
				if (!SingletonBase<BSCallbackListerner>.Instance.WaitBiliLoginToken)
				{
					if (BiliApis.IsQQUoLogin())
					{
						BiliApis.ShowUOQQLogin();
						while (!SingletonBase<BSCallbackListerner>.Instance.LoginSuccess)
						{
							yield return Timing.WaitForOneFrame;
						}
					}
					else
					{
						BiliApis.Login();
					}
				}
			}
			IEnumerator<float> enumerator = WaitVerifyCyToken();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
		}

		public static bool CanLogin(string userName)
		{
			if (SingletonBase<PlayerSession>.Instance.IsSessionEstablishing || SingletonBase<PlayerSession>.Instance.IsSessionEstablished)
			{
				return false;
			}
			if (CommonUtil.BiliSDKEnabled())
			{
				if (SingletonBase<PlayerAcc>.Instance.BiliLoginData == null)
				{
					Debug.Log("BiliLoginData null");
					Timing.RunCoroutine(LoginAndWaitVerify());
					return false;
				}
			}
			else if (!CommonUtil.MarsSDKEnabled())
			{
			}
			if (maintainStatue == MaintainStatue.checkIp)
			{
				BR.GSceneMgr.ShowConfirmMsg(95, null);
				Debug.Log("維護模式");
				return false;
			}
			bool flag = false;
			if (maintainStatue == MaintainStatue.checkIpAcc)
			{
				flag = true;
			}
			if (maintainStatue == MaintainStatue.checkAcc)
			{
				flag = true;
			}
			if (flag)
			{
				bool flag2 = false;
				for (int i = 0; i < _allowAccList.Count; i++)
				{
					if (SingletonBase<PlayerAcc>.Instance.Acc == _allowAccList[i])
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					BR.GSceneMgr.ShowConfirmMsg(100020033, null);
					Debug.Log($"維護 + 白名單過濾模式, 此帳號不在白名單中, PlayerAcc.Instance.Acc = {SingletonBase<PlayerAcc>.Instance.Acc}, userName = {userName}, GameStartInfo.LoginSelectionEnabled = {GameStartInfo.LoginSelectionEnabled}, GameStartInfo.LoginToken = {GameStartInfo.LoginToken}, LoginUtil.maintainStatue = {maintainStatue}");
					Debug.Log("Acc:" + SingletonBase<PlayerAcc>.Instance.Acc);
					return false;
				}
			}
			return true;
		}

		public static IEnumerator<float> LoginWithTitanToken(string token, ServerAddress address, Action<SessionException> cb = null)
		{
			IEnumerator<float> ienuEst = EstablishSession(address, token, string.Empty, cb);
			while (ienuEst.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			SingletonBase<PlayerAcc>.Instance.Relogin = false;
			SingletonBase<PlayerAcc>.Instance.SwitchUser = false;
		}

		public static IEnumerator<float> LoginWithCyToken(ServerAddress address, Action<SessionException> cb = null)
		{
			if (SingletonBase<PlayerAcc>.Instance.BiliLoginData == null)
			{
				Debug.LogError("Failed bili token result");
				SingletonBase<PlayerAcc>.Instance.Token = null;
				SingletonBase<PlayerAcc>.Instance.Relogin = false;
				SingletonBase<PlayerAcc>.Instance.SwitchUser = false;
				CommonUtil.ShowErrorMsgAndReturnInit(104);
				yield break;
			}
			if (string.IsNullOrEmpty(SingletonBase<PlayerAcc>.Instance.Token))
			{
				IEnumerator<float> enumerator2 = WaitVerifyCyToken();
				while (enumerator2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			BiliApis.GameEvent(GameEvent.TokenLogin);
			IEnumerator<float> enumerator = EstablishSession(address, SingletonBase<PlayerAcc>.Instance.Token, string.Empty, cb);
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
			SingletonBase<PlayerAcc>.Instance.Relogin = false;
			SingletonBase<PlayerAcc>.Instance.SwitchUser = false;
		}

		public static IEnumerator<float> LoginWithUserNamePassword(ServerAddress address, string username, string password, Action<SessionException> cb = null)
		{
			IEnumerator<float> enumerator = EstablishSession(address, username, password, cb);
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
			SingletonBase<PlayerAcc>.Instance.Relogin = false;
		}

		public static void CyEnterServer()
		{
			if (CommonUtil.BiliSDKEnabled())
			{
				string serverName = "星之轨迹";
				int serverId = 1;
				BiliApis.EnterServer(serverId, serverName);
			}
		}

		public static void ReLogin(int msgId = 121)
		{
			if (SingletonBase<PlayerSession>.Instance.IsSessionEstablished || SingletonBase<PlayerSession>.Instance.IsSessionLoggingIn)
			{
				StackCore.Instance.Disconnect();
				return;
			}
			SingletonBase<PlayerAcc>.Instance.Acc = null;
			SingletonBase<PlayerAcc>.Instance.Token = null;
			Timing.KillCoroutines("LoginUtil.Login");
			Timing.KillCoroutines("LoginUtil.Sync");
			Timing.KillCoroutines("LoginUtil.ReLogin");
			if (SingletonBase<PlayerAcc>.Instance.Concurrent)
			{
				SingletonBase<PlayerAcc>.Instance.Concurrent = false;
				return;
			}
			SingletonBase<PlayerAcc>.Instance.Relogin = true;
			string curSceneName = BR.GSceneMgr.GetCurSceneName();
			if ((curSceneName != "exploration" || BR.GSceneMgr.SceneIsSwitching() || _loginTimes > 10) && curSceneName != "dungeon2")
			{
				_loginTimes = 0;
				CommonUtil.ShowErrorMsgAndReturnInit(msgId);
			}
			else if (_loginTimes > 6)
			{
				_loginTimes = 0;
				CommonUtil.ShowErrorMsgAndReturnInit(msgId);
			}
			else
			{
				Reconnect();
			}
		}

		public static Exception VersionCheck(string serverVersion, string compatibility)
		{
			ConfigVersion config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			switch (ServerCompatibilityVerifier.Verify(config.Version, serverVersion, compatibility))
			{
			case VersionCompatibility.Error:
				return new Exception("VersionCompatibility.Error");
			case VersionCompatibility.TooLow:
			{
				string downwardIncompatibleMsg = string.Format(SysMsgString.DownwardIncompatible, serverVersion, config.Version);
				OnUpdateNewApk(downwardIncompatibleMsg);
				return new Exception($"Incompatible version, client '{config.Version}', server '{serverVersion}', compatibility '{compatibility}' detected");
			}
			default:
				return null;
			}
		}

		private static IEnumerator<float> WaitVerifyCyToken()
		{
			IEnumerator<float> enumerator = VerifyCyToken();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
		}

		private static IEnumerator<float> VerifyCyToken()
		{
			if (!CommonUtil.BiliSDKEnabled())
			{
				yield break;
			}
			while (SingletonBase<BSCallbackListerner>.Instance.WaitBiliLoginToken)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!SingletonBase<BSCallbackListerner>.Instance.LoginSuccess)
			{
				Debug.LogError("SDK login fail to quit verify process");
				yield break;
			}
			if (SingletonBase<PlayerAcc>.Instance.BiliLoginData == null)
			{
				Debug.LogError("PlayerAcc.Instance.BiliLoginData is null");
				yield break;
			}
			BiliApis.GameEvent(GameEvent.AskCyTokenVerify);
			Debug.Log("verify bili token and get login token ...");
			IEnumerator<float> enumerator = AskTokenVerify();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
			if (string.IsNullOrEmpty(SingletonBase<PlayerAcc>.Instance.Token))
			{
				Debug.LogError("PlayerAcc.Instance.Token is null");
			}
		}

		private static IEnumerator<float> AskTokenVerify()
		{
			SingletonBase<PlayerAcc>.Instance.Acc = null;
			SingletonBase<PlayerAcc>.Instance.Token = null;
			AskTokenVerifyRequest tokenReq = SingletonBase<PlayerAcc>.Instance.AskLoginToken();
			while (!tokenReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (tokenReq.Error != null)
			{
				int reqErrorNo = tokenReq.Error.No;
				Debug.LogError("Failed to bili token verify and ask titan token:" + tokenReq.Error.ToString());
				if (tokenReq.CbAccNotActive)
				{
					reqErrorNo = 40;
				}
				if (!SingletonBase<PlayerAcc>.Instance.Relogin)
				{
					ShowWebApiErrorMsg(reqErrorNo);
				}
			}
			else
			{
				ClosePanelLoginMask(bKillCor: true);
				SingletonBase<PlayerAcc>.Instance.Acc = tokenReq.BiliOpenId;
				SingletonBase<PlayerAcc>.Instance.Token = tokenReq.LoginToken;
				Debug.Log("Get web server bili token verify success:" + SingletonBase<PlayerAcc>.Instance.Acc + "," + SingletonBase<PlayerAcc>.Instance.Token);
			}
		}

		private static IEnumerator<float> AskTokenVerifyWithArgs(params object[] args)
		{
			SingletonBase<PlayerAcc>.Instance.Acc = null;
			SingletonBase<PlayerAcc>.Instance.Token = null;
			AskTokenVerifyRequest tokenReq = SingletonBase<PlayerAcc>.Instance.AskLoginTokenWithArgs(args);
			while (!tokenReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (tokenReq.Error != null)
			{
				int reqErrorNo = tokenReq.Error.No;
				Debug.LogError("Failed to token verify and ask titan token:" + tokenReq.Error.ToString());
				if (!(bool)args[2])
				{
					ShowWebApiErrorMsg(reqErrorNo);
				}
			}
			else
			{
				ClosePanelLoginMask(bKillCor: true);
				SingletonBase<PlayerAcc>.Instance.Acc = tokenReq.BiliOpenId;
				SingletonBase<PlayerAcc>.Instance.Token = tokenReq.LoginToken;
				Debug.Log("Get web server token verify success:" + SingletonBase<PlayerAcc>.Instance.Acc + "," + SingletonBase<PlayerAcc>.Instance.Token);
			}
		}

		private static IEnumerator<float> EstablishSession(ServerAddress address, string username, string password, Action<SessionException> cb = null)
		{
			if (_loginTimes < 1 && !SingletonBase<PlayerAcc>.Instance.Relogin)
			{
				GetVersionRequest versionReq2 = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetVersionRequest>(0f, new object[0]);
				if (versionReq2.Error == null)
				{
					versionReq2.Execute();
				}
				while (!versionReq2.IsDone)
				{
					yield return Timing.WaitForOneFrame;
				}
				bool BREAK = false;
				if (versionReq2.Error != null && versionReq2.Error.No == 20)
				{
					if (versionReq2.MaintainUrl != null)
					{
						BR.GSceneMgr.CloseSysMsg();
						BR.GSceneMgr.ShowMaintainMsg(SysMsgString.ServerMaintaining, CloseGame, OpenBulltinUrl, versionReq2.MaintainUrl);
						while (!_openBulltinUrl)
						{
							yield return Timing.WaitForOneFrame;
						}
						Application.Quit();
						BREAK = true;
					}
				}
				else if (versionReq2.Error != null && versionReq2.Error.No == 21)
				{
					BR.GSceneMgr.CloseSysMsg();
					UnitSettingOption args = UnitSettingOption.TextFormatParam(versionReq2.MaintainUrl);
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(SysMsgString.ServerOverload, DoNothing, args);
					BREAK = true;
				}
				else if (versionReq2.Error == null && versionReq2.VersionCheck && VersionCheck(versionReq2.Version, versionReq2.Compatibility) != null)
				{
					BREAK = true;
				}
				versionReq2.Dispose();
				versionReq2 = null;
				ClosePanelLoginMask(bKillCor: false);
				if (BREAK)
				{
					yield break;
				}
			}
			if (!SingletonBase<PlayerAcc>.Instance.Relogin)
			{
				// 离线单机版：原版只显示 10 秒——本地离线服第一次登录要建号 + 初始化数据 + 全量同步，
				// 手机（32 位 ARM）上可能超过 10 秒；提示先消失会让人以为卡死没登录，这里放到 120 秒。
				// 拿到结果后由 SceneLogin.OnEstablishFinished 关掉：成功 CloseSysMsg()；
				// 失败也先 CloseSysMsg() 再弹错误提示（否则错误提示会排在这条消息的队列后面）。
				BR.GSceneMgr.ShowAutoCloseMsg(1174, 120f, null);
			}
			_loginTimes++;
			Debug.Log($"SceneLogin:EstablishSession: Game session establishing (host:{address.Host}, port:{address.Port}, username: {username})");
			EstablishRequest req = SingletonBase<PlayerSession>.Instance.Establish(address.Host, address.Port, username, password);
			while (!req.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			cb?.Invoke(req.SessionException);
		}

		private static void ShowWebApiErrorMsg(int errno)
		{
			int num = 99;
			switch (errno)
			{
			case 21:
				num = 89;
				break;
			case 20:
				num = 95;
				break;
			case 37:
				num = 96;
				break;
			case 38:
				num = 97;
				break;
			case 39:
				num = 98;
				break;
			case 40:
				num = 108;
				break;
			case 41:
				num = 244;
				break;
			default:
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(errno.ToString());
				CommonUtil.ShowErrorMsgAndReturnInit(101, unitSettingOption);
				return;
			}
			}
			CommonUtil.ShowErrorMsgAndReturnInit(num);
		}

		public static void SetLoginInfo(string userName, string password, ServerAddress server)
		{
			_userName = userName;
			_password = password;
			_server = server;
		}

		public static void Reconnect(params UnitSettingOption[] options)
		{
			Timing.RunCoroutine(WaitSceneAndReconnect(), "LoginUtil.Login");
		}

		private static IEnumerator<float> WaitSceneAndReconnect()
		{
			if (BR.GDeveLog)
			{
				Debug.Log("Start relogin : " + _loginTimes + " Relogin: " + SingletonBase<PlayerAcc>.FInstanced.Relogin.ToString());
			}
			string curSceneName = BR.GSceneMgr.GetCurSceneName();
			if (curSceneName != "exploration" && curSceneName != "dungeon2")
			{
				CommonUtil.ShowErrorMsgAndReturnInit(121);
				yield break;
			}
			IEnumerator<float> enumerator3 = ((!(curSceneName == "exploration")) ? BR.GSceneMgr.GetCurScene<SceneDungeon2>().WaitSceneAvailable() : BR.GSceneMgr.GetCurScene<SceneExploration>().WaitSceneAvailable());
			while (enumerator3.MoveNext())
			{
				yield return enumerator3.Current;
			}
			BR.GPanelMgr.RegPureNeedShow("ReLogin");
			PlayerSession playerSession = SingletonBase<PlayerSession>.Instance;
			playerSession.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			if (CommonUtil.BiliSDKEnabled())
			{
				enumerator3 = BiliLogin();
				while (enumerator3.MoveNext())
				{
					yield return enumerator3.Current;
				}
				enumerator3 = LoginWithCyToken(_server, OnEstablishFinished);
				while (enumerator3.MoveNext())
				{
					yield return enumerator3.Current;
				}
			}
			else if (CommonUtil.MarsSDKEnabled())
			{
				_fRndTime = UnityEngine.Random.Range(2, 5);
				yield return Timing.WaitForSeconds(_fRndTime);
				Log.Debug("WaitSceneAndReconnect : {0}", SingletonBase<PlayerAcc>.Instance.GameSdkType);
			}
			else if (_userName == string.Empty || _password == string.Empty || _server == null)
			{
				CommonUtil.RestartGame();
			}
			else
			{
				enumerator3 = LoginWithUserNamePassword(_server, _userName, _password, OnEstablishFinished);
				while (enumerator3.MoveNext())
				{
					yield return enumerator3.Current;
				}
			}
		}

		private static IEnumerator<float> SyncProcedure()
		{
			IEnumerator<float> enumerator = SyncUtil.SyncWithServer();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
			OnSyncProcedureFinished();
		}

		private static void OnSessionLoggedInEvent(SessionEvent e)
		{
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
			_loginTimes = 0;
			CyEnterServer();
			Timing.RunCoroutine(SyncProcedure(), "LoginUtil.Sync");
		}

		private static void OnSyncProcedureFinished()
		{
			BiliApis.GameEvent(GameEvent.CyStartGame);
			SyncUtil.BiliStartGame();
			SyncUtil.UJMarsStartGame();
			BR.GPanelMgr.UnRegPureNeedShow("ReLogin");
			string curSceneName = BR.GSceneMgr.GetCurSceneName();
			if (curSceneName == "exploration")
			{
				ReloadExplorationSubScene();
			}
			else if (curSceneName == "dungeon2")
			{
				ReloadDungeonSubScene();
			}
		}

		private static void ReloadExplorationSubScene()
		{
			SceneExploration curScene = BR.GSceneMgr.GetCurScene<SceneExploration>();
			if (curScene != null)
			{
				curScene.ReloadSubScene();
				if ((bool)SingletonBase<PlayerSession>.FInstanced)
				{
					SingletonBase<PlayerSession>.FInstanced.Event.Dispatch(9);
				}
			}
		}

		private static void ReloadDungeonSubScene()
		{
			SceneDungeon2 curScene = BR.GSceneMgr.GetCurScene<SceneDungeon2>();
			if (curScene != null)
			{
				curScene.ReloadSubScene();
				if ((bool)SingletonBase<PlayerSession>.FInstanced)
				{
					SingletonBase<PlayerSession>.FInstanced.Event.Dispatch(9);
				}
			}
		}

		private static void OnEstablishFinished(SessionException e)
		{
			if (e != null)
			{
				Debug.LogError("SceneLogin:EstablishSession: " + e);
				Timing.RunCoroutine(WaitAndReLogin(), "LoginUtil.ReLogin");
			}
		}

		private static IEnumerator<float> WaitAndReLogin()
		{
			yield return Timing.WaitForSeconds(3f);
			ReLogin();
		}

		private static void OnUpdateNewApk(string downwardIncompatibleMsg)
		{
			Action<UnitSettingOption[]> action = null;
			action = ((!CommonUtil.MarsSDKEnabled()) ? new Action<UnitSettingOption[]>(DoCNCheckApkUrl) : new Action<UnitSettingOption[]>(DoZHCheckApkUrl));
			BR.GSceneMgr.CloseSysMsg();
			BR.GSceneMgr.ShowConfirmMsg(downwardIncompatibleMsg, SysMsgString.Confirm, action);
		}

		private static void DoZHCheckApkUrl(params UnitSettingOption[] options)
		{
			GameInterface gameInterface = PlatformGame.game();
			if (GameSdkTypeUtil.IsIos(gameInterface.GameSdkType))
			{
				CallWebApiGetPatchUrl(2002);
			}
			if (gameInterface.GameSdkType == GameSdkType.UJMarsOfficial)
			{
				CallWebApiGetPatchUrl(2000);
			}
			else
			{
				CallWebApiGetPatchUrl(2001);
			}
		}

		private static void DoCNCheckApkUrl(params UnitSettingOption[] options)
		{
			GameInterface gameInterface = PlatformGame.game();
			if (GameSdkTypeUtil.IsIos(gameInterface.GameSdkType))
			{
				CallWebApiGetPatchUrl(1002);
			}
			if (gameInterface.GameSdkType == GameSdkType.BiliUO)
			{
				int channelID = GetChannelID();
				Debug.Log("==== 開啟聯運各渠道新版APK網址 ====");
				CallWebApiGetPatchUrl(channelID);
			}
			else if (gameInterface.GameSdkType == GameSdkType.ShareJoy)
			{
				Debug.Log("==== 開啟享遊新版APK網址 ====");
				CallWebApiGetPatchUrl(1001);
			}
			else
			{
				Debug.Log("==== 開啟B站官網新版APK網址 ====");
				CallWebApiGetPatchUrl(1000);
			}
		}

		private static void DoStandloneUpdate(params UnitSettingOption[] options)
		{
		}

		private static int GetChannelID()
		{
			return PlatformGame.game().channelId();
		}

		private static void CallWebApiGetPatchUrl(int channelId)
		{
			Timing.RunCoroutine(corGetPatchUrl(channelId));
		}

		private static IEnumerator<float> corGetPatchUrl(int channelId)
		{
			GetNewApkUrlRequest cReq = GetNewApktUrl(channelId);
			while (!cReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (cReq.Error == null)
			{
				string dataStr = cReq.dataStr;
				cReq.Dispose();
				if (!string.IsNullOrEmpty(dataStr))
				{
					Debug.Log("==== 開啟新版APK網址 ====");
					Application.OpenURL(dataStr);
				}
			}
		}

		private static GetNewApkUrlRequest GetNewApktUrl(int channelId)
		{
			GetNewApkUrlRequest getNewApkUrlRequest = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetNewApkUrlRequest>(0f, new object[1] { channelId });
			if (getNewApkUrlRequest.Error == null)
			{
				getNewApkUrlRequest.Execute();
			}
			return getNewApkUrlRequest;
		}

		private static void CloseGame(UnitSettingOption[] unitSettingOption)
		{
			Application.Quit();
		}

		private static void OpenBulltinUrl(UnitSettingOption[] unitSettingOption)
		{
			string[] array = unitSettingOption[0].value as string[];
			string url = array[0];
			Application.OpenURL(url);
			_openBulltinUrl = true;
		}

		private static void DoNothing(UnitSettingOption[] unitSettingOption)
		{
		}
	}
}
