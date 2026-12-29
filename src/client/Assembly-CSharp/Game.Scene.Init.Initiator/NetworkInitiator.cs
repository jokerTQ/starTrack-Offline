using System;
using System.Collections.Generic;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.WebApi;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class NetworkInitiator : InitiatorBase
	{
		private const string _BUNDLE_FOLDER_NAME = "AssetBundles";

		private const string _MIDDLE_NAME_PATCH_FILE = "patch_middle_name";

		private const int c_max_retry_webapi_count = 2;

		private static int _iTrySerIdCnt;

		private string _mstrRunState;

		private E_InitErrLv _meErrLv;

		private GetWebServerUrlRequest _webServerUrlReq;

		private GetAllLoginServersRequest _allLoginSerReq;

		private GetLoginServerRequest _loginSerReq;

		public string FRunState => (_mstrRunState != null) ? _mstrRunState : string.Empty;

		public override E_InitErrLv ErrorLevel => _meErrLv;

		public static void ResetModifyCount()
		{
			_iTrySerIdCnt = 0;
		}

		public static void ManualChangeSelectedServerID(int iValue, Action SuccCallback)
		{
			int lastServerID = ClientPrefs.SERVER_SETTING.LastServerID;
			if (iValue != -1 && iValue == lastServerID)
			{
				SuccCallback?.Invoke();
			}
			else
			{
				Timing.RunCoroutine(corRunSerChange(iValue, SuccCallback));
			}
		}

		private static IEnumerator<float> corRunSerChange(int iSetId, Action OnChangeSuccCallback)
		{
			bool bSucc = false;
			NetworkInitiator methodContainer = BR.gameObject.GetComponent<NetworkInitiator>();
			if ((bool)methodContainer)
			{
				UnityEngine.Object.DestroyImmediate(methodContainer);
			}
			methodContainer = BR.gameObject.AddComponent<NetworkInitiator>();
			while (!bSucc)
			{
				methodContainer.ResetWebApis();
				IEnumerator<float> IEnuF = methodContainer.ExecuteWebApis(iSetId);
				while (IEnuF.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				if (methodContainer.Error != null)
				{
					if (++_iTrySerIdCnt > 2)
					{
						UnityEngine.Object.DestroyImmediate(methodContainer);
						SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.GetWebServerDataError);
						yield break;
					}
					continue;
				}
				bSucc = true;
				if (OnChangeSuccCallback != null)
				{
					yield return Timing.WaitForOneFrame;
					try
					{
						OnChangeSuccCallback();
					}
					catch (Exception ex)
					{
						Exception E = ex;
						Debug.LogError("LastSerID Change Callback Error : " + E.Message + E.StackTrace);
					}
				}
			}
			UnityEngine.Object.DestroyImmediate(methodContainer);
		}

		public void ResetWebApis()
		{
			base.Error = null;
			_meErrLv = E_InitErrLv.PASS;
			_webServerUrlReq = null;
			_allLoginSerReq = null;
			_loginSerReq = null;
		}

		protected override IEnumerator<float> OnExecute()
		{
			_mstrRunState = "Launch PanelSysMsg";
			BR.GCorePanelMgr.LaunchPanel("panel_sysmsg", PanelAnchor.Center, PanelControlOption.DontDo);
			while (!SetSysMsgUI())
			{
				yield return Timing.WaitForOneFrame;
			}
			_mstrRunState = "Launch PanelSysMsg complete";
			_mstrRunState = "Handle DownloadFirstPatchHolder";
			IEnumerator<float> enu2 = DownloadFirstPatchInitiator.Instance.HandleInternalHolder();
			while (enu2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_mstrRunState = "Handle DownloadFirstPatchHolder complete";
			_mstrRunState = "Pure check internet once";
			base.Error = PanelSysMsgUtil.CheckAndShowInternetOnce();
			while (BR.GIsInternetNotReachable)
			{
				yield return Timing.WaitForSeconds(1f);
			}
			_mstrRunState = "Pure check internet once complete";
			_mstrRunState = "GameStartInfo ParseAndroidServerParameter";
			GameStartInfo.ParseServerParameter();
			// 离线单机版：本地离线服务（:offline 进程）冷启动要释放 patchroot + 初始化 .NET 运行时，
			// 首次约 10~15 秒；锁屏 / 权限弹窗盖住应用时系统会拒绝启动前台 Service，得等回到前台再重试。
			// 这里在协程里逐帧 yield 着等（最长 90 秒），绝不能在主线程上 Sleep——那样 Unity 30 秒就崩。
			if (Application.platform == RuntimePlatform.Android)
			{
				_mstrRunState = "GameStartInfo WaitLocalServer";
				float localServerWaitStart = Time.realtimeSinceStartup;
				while (!GameStartInfo.PollLocalServer() && Time.realtimeSinceStartup - localServerWaitStart < 90f)
				{
					yield return Timing.WaitForOneFrame;
				}
				OfflineApkUpdateUi.EnsureStarted();
			}
			_mstrRunState = "GameStartInfo ParseAndroidServerParameter complete";
			if (!string.IsNullOrEmpty(GameStartInfo.WebServer))
			{
				_mstrRunState = "GameStartInfo Change WebSer";
				ConfigWebApis configWebapis = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
				configWebapis.WebUrl = new string[1] { GameStartInfo.WebServer };
				_mstrRunState = "GameStartInfo Change WebSer complete";
			}
			ConfigLogin loginConfig = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			if (!string.IsNullOrEmpty(GameStartInfo.LoginServer))
			{
				_mstrRunState = "GameStartInfo Change default server";
				loginConfig.GameServerDefault = GameStartInfo.LoginServer;
				_mstrRunState = "GameStartInfo Change default server complete";
			}
			ConfigPatch cfgPatch = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
			CheckGamePlatformGameStartInfo();
			_mstrRunState = "Bundle Cache";
			if (GameStartInfo.StartFromStandalone)
			{
				BR.GAssetMgr.BundleCacheEnabled = false;
			}
			else
			{
				BR.GAssetMgr.BundleCacheEnabled = cfgPatch.AssetBundleCacheEnabled;
				BR.GAssetMgr.BundleCacheAuthoritation = cfgPatch.AssetBundleCacheAuthorization;
			}
			_mstrRunState = "Bundle Cache complete";
			CheckGameStartInfoPatchServer(cfgPatch);
			_mstrRunState = "ChangeHostPath";
			IEnumerator<float> enumerator3 = ChangeHostPath(cfgPatch);
			while (enumerator3.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_mstrRunState = "ChangeHostPath complete";
			_mstrRunState = "ExecuteWebApis";
			enumerator3 = ExecuteWebApis();
			while (enumerator3.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_mstrRunState = "ExecuteWebApis complete";
			if (base.Error != null)
			{
				yield break;
			}
			if (CommonUtil.BiliSDKEnabled())
			{
				_mstrRunState = "Init Bili";
				while (!SingletonBase<BSCallbackListerner>.Instance.InitSuccess)
				{
					if (!SingletonBase<BSCallbackListerner>.Instance.InitWaiting)
					{
						try
						{
							BiliApis.InitSdk();
						}
						catch (Exception ex)
						{
							Exception E2 = ex;
							Debug.LogError("BiliApis.InitSdk() ERROR : " + E2.Message + E2.StackTrace);
						}
					}
					yield return Timing.WaitForOneFrame;
				}
				try
				{
					BiliApis.InitBugly();
				}
				catch (Exception ex2)
				{
					Exception E = ex2;
					Debug.LogError(E.Message + E.StackTrace);
				}
				if (BiliApis.IsQQUoLogin() && BiliApis.IsYYBLogin())
				{
					yield return Timing.WaitForOneFrame;
				}
				_mstrRunState = "Init Bili complete";
			}
			_mstrRunState = "InitPatchHost";
			enumerator3 = InitPatchHost(cfgPatch);
			while (enumerator3.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_mstrRunState = "InitPatchHost complete";
			_mstrRunState = "ALL Complete!";
		}

		private IEnumerator<float> InitPatchHost(ConfigPatch cfgPatch)
		{
			BR.GAssetMgr.BundleHost = GetAssetBundleHost(cfgPatch);
			yield return Timing.WaitForOneFrame;
			if (string.IsNullOrEmpty(BR.GAssetMgr.BundleHost))
			{
				yield break;
			}
			Debug.Log("Asset bundle cache enabled: " + BR.GAssetMgr.BundleCacheEnabled);
			Debug.Log("Asset bundle host: " + BR.GAssetMgr.BundleHost);
			yield return Timing.WaitForOneFrame;
			IEnumerator<float> enumerator = BR.GAssetMgr.DownloadAndLoadBundleHolder();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			while (!BR.GAssetMgr.IsBundleHolderLoaded)
			{
				if (BR.GAssetMgr.LoadHolderError != null)
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.NetworkNotReachable);
					_meErrLv = E_InitErrLv.HALT;
					throw BR.GAssetMgr.LoadHolderError;
				}
				yield return Timing.WaitForOneFrame;
			}
		}

		public IEnumerator<float> ExecuteWebApis(int iSerId = -1)
		{
			if (iSerId < 0)
			{
				iSerId = ClientPrefs.SERVER_SETTING.LastServerID;
			}
			IEnumerator<float> enumerator2 = GetWebServerUrlReq(iSerId);
			while (enumerator2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (base.Error != null)
			{
				_meErrLv = E_InitErrLv.HALT;
				yield break;
			}
			ConfigLogin loginConfig = ConfigLogin.Instance;
			enumerator2 = null;
			if (loginConfig != null)
			{
				if (loginConfig.VersionCheck)
				{
					base.Error = LoginUtil.VersionCheck(loginConfig.ServerVersion, loginConfig.Compatibility);
					if (base.Error != null)
					{
						_meErrLv = E_InitErrLv.HALT;
						yield break;
					}
				}
				loginConfig.ClearRuntimeData();
				if (CommonUtil.MarsSDKEnabled())
				{
					if (!string.IsNullOrEmpty(loginConfig.GameServerDefault))
					{
						enumerator2 = GetLoginServerReq();
					}
				}
				else
				{
					enumerator2 = GetAllLoginServersReq();
				}
			}
			while (enumerator2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (base.Error != null)
			{
				_meErrLv = E_InitErrLv.HALT;
			}
			else
			{
				InitWebApiUrls();
			}
		}

		private void CheckGamePlatformGameStartInfo()
		{
			ConfigGeneral config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigGeneral>();
			if (!string.IsNullOrEmpty(GameStartInfo.GamePlatformType))
			{
				_mstrRunState = "GameStartInfo Change GamePlatformType";
				config.GamePlatformType = (PlatformsType)int.Parse(GameStartInfo.GamePlatformType);
				_mstrRunState = "GameStartInfo Change GamePlatformType complete";
			}
		}

		private void CheckGameStartInfoPatchServer(ConfigPatch config)
		{
			if (!string.IsNullOrEmpty(GameStartInfo.PatchServer))
			{
				_mstrRunState = "GameStartInfo Change PatchServerDefault";
				config.PatchServerDefault = GameStartInfo.PatchServer;
				_mstrRunState = "GameStartInfo Change PatchServerDefault complete";
			}
		}

		private IEnumerator<float> ChangeHostPath(ConfigPatch config)
		{
			if (string.IsNullOrEmpty(config.PatchServerDefault))
			{
				yield break;
			}
			PatchServer server = config.GetDefaultPatchServer();
			if (server != null && !string.IsNullOrEmpty(server.PatchMiddleNameHost))
			{
				string error = null;
				string wwwPath = string.Format("http://{0}{1}", server.PatchMiddleNameHost, "patch_middle_name");
				WWW www = new WWW(wwwPath);
				while (!www.isDone && string.IsNullOrEmpty(www.error))
				{
					yield return Timing.WaitForOneFrame;
				}
				error = ((!string.IsNullOrEmpty(www.error)) ? error : www.error);
				error = ((!string.IsNullOrEmpty(error) || !string.IsNullOrEmpty(www.text)) ? error : "middle name patch is empty");
				if (!string.IsNullOrEmpty(error))
				{
					Log.Warn("Www Get Patch Middle Name Fail err:{0}", error);
				}
				else
				{
					string middleName2 = www.text;
					middleName2 = middleName2.Trim();
					server.Host = server.Host.Replace("AssetBundles", string.Format("{0}/{1}", middleName2, "AssetBundles"));
				}
			}
		}

		private bool SetSysMsgUI()
		{
			PanelBase panel = BR.GCorePanelMgr.GetPanel("panel_sysmsg");
			if (!panel || !(panel is PanelSysMsg))
			{
				return false;
			}
			BR.GPanelMgr.AddNoPolicyRemove("panel_sysmsg");
			SingletonBase<PanelSysMsgUtil>.Instance.OnCreate(panel as PanelSysMsg);
			return true;
		}

		private static void InitWebApiUrls(string[] webServerUrl = null)
		{
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			if (webServerUrl != null)
			{
				config.WebUrl = webServerUrl;
			}
		}

		private IEnumerator<float> GetWebServerUrlReq(int iSelectedServerId)
		{
			if (_webServerUrlReq != null)
			{
				_webServerUrlReq.Dispose();
				_webServerUrlReq = null;
			}
			_webServerUrlReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetWebServerUrlRequest>(0f, new object[0]);
			if (_webServerUrlReq.Error == null)
			{
				ConfigVersion configVersion = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
				_webServerUrlReq.Execute(configVersion.Version, iSelectedServerId);
			}
			while (!_webServerUrlReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_webServerUrlReq.Error != null)
			{
				if (_webServerUrlReq.Error.No == 20)
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowMaintainMsg(SysMsgString.ServerMaintaining, _webServerUrlReq.MaintainUrl);
				}
				else
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.GetWebServerDataError);
					Debug.LogError(_webServerUrlReq.Error.Message);
				}
				_meErrLv = E_InitErrLv.HALT;
				string strMsg = _webServerUrlReq.Error.Message;
				_webServerUrlReq.Dispose();
				_webServerUrlReq = null;
				throw new Exception(strMsg);
			}
			if (_webServerUrlReq.WebServerUrl != null)
			{
				ConfigWebApis configWebapis = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
				configWebapis.WebUrl = _webServerUrlReq.WebServerUrl;
			}
			ConfigLogin configLogin = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			configLogin.VersionCheck = _webServerUrlReq.VersionCheckEnable;
			configLogin.ServerVersion = _webServerUrlReq.ServerVersion;
			configLogin.Compatibility = _webServerUrlReq.Compatibility;
			if (iSelectedServerId != _webServerUrlReq.SetID)
			{
				Debug.Log("Change selected from " + iSelectedServerId + " to " + _webServerUrlReq.SetID);
			}
			ClientPrefs.SERVER_SETTING.WebUrlSetSelectedServerID(_webServerUrlReq.SetID);
			_webServerUrlReq.Dispose();
			_webServerUrlReq = null;
		}

		private IEnumerator<float> GetAllLoginServersReq()
		{
			if (_allLoginSerReq != null)
			{
				_allLoginSerReq.Dispose();
				_allLoginSerReq = null;
			}
			ConfigLogin configLogin = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			ConfigPatch configPatch = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
			_allLoginSerReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetAllLoginServersRequest>(0f, new object[0]);
			if (_allLoginSerReq.Error == null)
			{
				_allLoginSerReq.Execute(configPatch.PatchServerDefault);
			}
			while (!_allLoginSerReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_allLoginSerReq.Error != null)
			{
				if (_allLoginSerReq.Error.No == 20)
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowMaintainMsg(SysMsgString.ServerMaintaining, _allLoginSerReq.MaintainUrl);
				}
				else
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.GetWebServerDataError);
					Debug.LogError(_allLoginSerReq.Error.Message);
				}
				_meErrLv = E_InitErrLv.HALT;
				string strMsg = _allLoginSerReq.Error.Message;
				_allLoginSerReq.Dispose();
				_allLoginSerReq = null;
				throw new Exception(strMsg);
			}
			configLogin.AllGameServers = _allLoginSerReq.Servers;
			configLogin.IosSandBoxKey = _allLoginSerReq.IosSandBoxKey;
			if (_allLoginSerReq.PatchServer == string.Empty)
			{
				_allLoginSerReq.Dispose();
				_allLoginSerReq = null;
			}
			else
			{
				configPatch.ParseAndSetPatch(_allLoginSerReq.PatchServer);
				_allLoginSerReq.Dispose();
				_allLoginSerReq = null;
			}
		}

		private IEnumerator<float> GetLoginServerReq()
		{
			if (_loginSerReq != null)
			{
				_loginSerReq.Dispose();
				_loginSerReq = null;
			}
			ConfigLogin configLogin = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			ConfigPatch configPatch = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
			_loginSerReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<GetLoginServerRequest>(0f, new object[0]);
			if (_loginSerReq.Error == null)
			{
				_loginSerReq.Execute(configLogin.GameServerDefault, configPatch.PatchServerDefault);
			}
			while (!_loginSerReq.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_loginSerReq.Error != null)
			{
				if (_loginSerReq.Error.No == 20)
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowMaintainMsg(SysMsgString.ServerMaintaining, _loginSerReq.MaintainUrl);
				}
				else
				{
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.GetWebServerDataError);
					Debug.LogError(_loginSerReq.Error.Message);
				}
				_meErrLv = E_InitErrLv.HALT;
				string strMsg = _loginSerReq.Error.Message;
				_loginSerReq.Dispose();
				_loginSerReq = null;
				throw new Exception(strMsg);
			}
			configLogin.ChooseGameServer = _loginSerReq.Server;
			if (_loginSerReq.PatchServer == string.Empty)
			{
				_loginSerReq.Dispose();
				_loginSerReq = null;
			}
			else
			{
				configPatch.ParseAndSetPatch(_loginSerReq.PatchServer);
				_loginSerReq.Dispose();
				_loginSerReq = null;
			}
		}

		private string GetAssetBundleHost(ConfigPatch config)
		{
			string result = string.Empty;
			if (CommonUtil.BiliSDKEnabled())
			{
				if (config.HasPatchServer(config.PatchServerDefault))
				{
					PatchServer defaultPatchServer = config.GetDefaultPatchServer();
					result = defaultPatchServer.Uri;
				}
			}
			else if (config.HasPatchServer(config.PatchServerDefault))
			{
				PatchServer defaultPatchServer2 = config.GetDefaultPatchServer();
				result = defaultPatchServer2.Uri;
			}
			return result;
		}
	}
}
