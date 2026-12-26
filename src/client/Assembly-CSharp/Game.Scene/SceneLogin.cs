using System;
using System.Collections.Generic;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Acc;
using Game.Player.Session;
using Game.Res;
using Game.Res.Audio;
using MovementEffects;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SceneLogin : MainSceneBase
	{
		private ResAgent _resAgent;

		private IResSpec _bgmSpec;

		private PanelLogin _panelLogin;

		private PanelQueuing _panelQueuing;

		private string _token;

		private PanelLogin PanelLogin
		{
			get
			{
				if (_panelLogin == null)
				{
					BR.GCorePanelMgr.OpenPanel("panel_login");
					_panelLogin = BR.GCorePanelMgr.GetPanel<PanelLogin>("panel_login");
				}
				return _panelLogin;
			}
		}

		private PanelQueuing PanelQueuing
		{
			get
			{
				if (_panelQueuing == null)
				{
					BR.GCorePanelMgr.OpenPanel("panel_queuing");
					_panelQueuing = BR.GCorePanelMgr.GetPanel<PanelQueuing>("panel_queuing");
				}
				return _panelQueuing;
			}
		}

		private void DeleteInitPanel()
		{
			GameObject gameObject = GameObject.Find("PanelManager/UIRoot/Camera/AnchorCenter");
			if ((bool)gameObject)
			{
				Transform cComp = gameObject.transform.FindChild("init_loading");
				cComp.KillMyGameObj();
				Transform cComp2 = gameObject.transform.FindChild("panel_download");
				cComp2.KillMyGameObj();
			}
		}

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
			BiliApis.GameEvent(GameEvent.LoginSceneStart);
			DeleteInitPanel();
			_resAgent = GameObjectUtil.CreateAndAddComponent<ResAgent>("SceneLoginResObj");
			if (BR.PanelBundleEnable)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_login", PanelControlOption.ActivePanel);
			}
			else
			{
				ResAgentCmdBase args = new PanelResCmd("panel_login");
				_resAgent.AddCommand(args);
			}
			ResAgentCmdBase resAgentCmdBase = new AudioResCmd(RTDesignUtil.BgmForm.GetRow(7).BgmName, Game.Res.Audio.AudioType.Bgm);
			_bgmSpec = resAgentCmdBase.Spec;
			_resAgent.AddCommand(resAgentCmdBase);
			_resAgent.ExecuteAllCmd(0f);
			Timing.RunCoroutine(LaunchSceneUntilResourceLoaded());
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
			RemoveSessionEventListeners();
			BR.GCorePanelMgr.RemovePanel("panel_login");
			BR.GCorePanelMgr.RemovePanel("panel_queuing");
			BR.GCorePanelMgr.RemovePanel("panel_useragreement");
			_resAgent = null;
			_bgmSpec = null;
			_panelLogin = null;
			_panelQueuing = null;
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneSwitched()
		{
			AddSessionEventListeners();
			PanelLogin.DoPlayAudio = delegate
			{
				AudioRes @object = _resAgent.GetObject<AudioRes>(_bgmSpec);
				@object.PlayCtrl.Loop = true;
				@object.PlayCtrl.Play();
			};
			PanelLogin.PlayAudio();
			PanelLogin.StartSwitched = OnStartButtonClicked;
			PanelLogin.gameObject.SetGoActive(bActive: true);
			PanelLogin.ShowLoginEnableInfo();
			Timing.RunCoroutine(PreLoginProcess());
		}

		internal void OnSelectedServerChanged()
		{
			Timing.RunCoroutine(corRePreLogin());
		}

		private IEnumerator<float> corRePreLogin()
		{
			if ((bool)PanelLogin)
			{
				PanelLogin.ShowMask(active: true);
			}
			IEnumerator<float> firstEnu = PreLoginProcess();
			while (firstEnu.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			if ((bool)PanelLogin)
			{
				PanelLogin.ShowMask(active: false);
			}
		}

		private IEnumerator<float> PreLoginProcess()
		{
			IEnumerator<float> enumerator2 = WaitUntilLoginEnable();
			while (enumerator2.MoveNext())
			{
				yield return enumerator2.Current;
			}
			if (CommonUtil.BiliSDKEnabled())
			{
				yield return Timing.WaitForSeconds(0.1f);
				enumerator2 = LoginUtil.BiliLogin();
				while (enumerator2.MoveNext())
				{
					yield return enumerator2.Current;
				}
			}
			else if (!CommonUtil.MarsSDKEnabled())
			{
			}
			// 注意顺序：必须先经 Instance 取一次 PlayerAcc（顺便把单例建出来）再进条件——
			// 原来 LoginAutoEnabled 短路在前，后面的 SingletonBase<PlayerAcc>.FInstanced 就是 null，
			// UserNamePassword 登录时 EstablishSession 里 FInstanced.Relogin 直接 NullReference。
			bool switchUser = SingletonBase<PlayerAcc>.Instance.SwitchUser;
			if (GameStartInfo.LoginAutoEnabled || switchUser || SingletonBase<PlayerAcc>.Instance.Relogin)
			{
				Debug.Log("Auto Click");
				PanelLogin.ButtonClickStart.DoLeftClick();
			}
		}

		private void LoginWithCyToken(ServerAddress serverAddress)
		{
			Timing.RunCoroutine(LoginUtil.LoginWithCyToken(serverAddress, OnEstablishFinished));
		}

		private void LoginWithUserNamePassword(ServerAddress serverAddress)
		{
			Timing.RunCoroutine(LoginUtil.LoginWithUserNamePassword(serverAddress, GetUsername(), GetPassword(), OnEstablishFinished));
		}

		private void OnSessionEstablished()
		{
			LoginUtil.CyEnterServer();
			SwitchToSceneSync();
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			SessionLoggedInEventArgs sessionLoggedInEventArgs = (SessionLoggedInEventArgs)e.EventArgs;
			Debug.Log($"SceneLogin:OnSessionLoggedInEvent: Game session established (server: '{GetServerName()}', version: '{sessionLoggedInEventArgs.ClientVersion}')");
			OnSessionEstablished();
		}

		private void OnSessionQueueNormalEvent(SessionEvent e)
		{
			PanelQueuing.SetWaitInfo((SessionQueueEventArgs)e.EventArgs);
		}

		private void OnSessionQueueClientChangedEvent(SessionEvent e)
		{
			PanelQueuing.StopWaiting();
			CommonUtil.ShowErrorMsgAndReturnInit(1172);
		}

		private void OnSessionQueueErrorEvent(SessionEvent e)
		{
			PanelQueuing.StopWaiting();
			CommonUtil.ShowErrorMsgAndReturnInit(1173);
		}

		private IEnumerator<float> WaitUntilLoginEnable()
		{
			while (!APKUserAgreeManager.IsUserAgree)
			{
				yield return Timing.WaitForOneFrame;
			}
			while (!PanelLogin.LogoEnd)
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		private IEnumerator<float> LaunchSceneUntilResourceLoaded()
		{
			if (BR.PanelBundleEnable && (BR.GCorePanelMgr.HasPanel("panel_login") || BR.GCorePanelMgr.PanelIsLoading("panel_login")))
			{
				yield return Timing.WaitForOneFrame;
			}
			while (_resAgent.IsAgentExecuting)
			{
				yield return Timing.WaitForOneFrame;
			}
			LaunchScene();
		}

		private void OnStartButtonClicked()
		{
			BiliApis.GameEvent(GameEvent.OnStartButtonClicked);
			if (!LoginUtil.CanLogin(GetUsername()))
			{
				return;
			}
			ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			string text = GetServerName();
			GameServer gameServer = null;
			if (CommonUtil.MarsSDKEnabled())
			{
				text = config.GameServerDefault;
				gameServer = config.ChooseGameServer;
			}
			else if (CommonUtil.BiliSDKEnabled())
			{
				int lastServerID = ClientPrefs.SERVER_SETTING.LastServerID;
				GameServer[] allGameServers = config.AllGameServers;
				for (int i = 0; i < allGameServers.Length; i++)
				{
					if (allGameServers[i].Id == lastServerID)
					{
						text = allGameServers[i].Name;
						gameServer = allGameServers[i];
						break;
					}
				}
			}
			else
			{
				if (!config.HasGameServer(text))
				{
					HideStartButton();
					Debug.LogError("SceneLogin:EstablishSession: Unknown server name: " + text);
					ShowErrorMsg(105, ShowStartButton);
					return;
				}
				gameServer = config.GetGameServer(text);
			}
			if (gameServer == null)
			{
				HideStartButton();
				Debug.LogError("SceneLogin:EstablishSession: choose server is null: " + text);
				ShowErrorMsg(105, ShowStartButton);
				return;
			}
			if (gameServer.Addresses.Length == 0)
			{
				HideStartButton();
				Debug.LogError("SceneLogin:EstablishSession: Invalid server address: " + text);
				ShowErrorMsg(105, ShowStartButton);
				return;
			}
			int num = UnityEngine.Random.Range(0, gameServer.Addresses.Length);
			ServerAddress serverAddress = gameServer.Addresses[num];
			LoginUtil.SetLoginInfo(GetUsername(), GetPassword(), serverAddress);
			PanelLogin.GetClicktostart.duration = 0.25f;
			if (CommonUtil.BiliSDKEnabled())
			{
				BiliApis.GameEvent(GameEvent.LoginWithCyToken);
				LoginWithCyToken(serverAddress);
			}
			else if (!CommonUtil.MarsSDKEnabled())
			{
				LoginWithUserNamePassword(serverAddress);
			}
			PanelLogin.ShowMask(active: true, includeLoadingMinor: false);
		}

		private void OnEstablishFinished(SessionException e)
		{
			if (e != null)
			{
				HideStartButton();
				Debug.LogError("SceneLogin:EstablishSession: " + e.ToString());
				// 离线单机版：「登入游戏中」提示现在会挂到登录结束（最长 120 秒，见 LoginUtil.EstablishSession）。
				// 失败时要先把它关掉——否则错误提示会排进 SysMsgHandler 的队列，要等它超时才弹出来。
				SingletonBase<SceneManager>.Instance.CloseSysMsg();
				switch (e.No)
				{
				case 18:
				case 35:
					ShowErrorMsg(102, ShowStartButton);
					return;
				case 36:
					ShowErrorMsg(103, ShowStartButton);
					return;
				case 37:
					// 认证失败（账号或密码不符/空密码）：服务端 Errno=16 → 37。留在登录页弹
					// 「无效的ID或者密码。」并在确认后恢复 Start；不走移动端 ShowErrorMsg 的 RestartGame，
					// 免得输错一次密码就重载整个客户端。
					BR.GSceneMgr.ShowConfirmMsg(104, ShowStartButton);
					return;
				}
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(e.Message);
				ShowErrorMsg(101, ShowStartButton, unitSettingOption);
			}
			else
			{
				SingletonBase<SceneManager>.Instance.CloseSysMsg();
			}
		}

		private void ShowStartButton(UnitSettingOption[] options)
		{
			PanelLogin.GetClicktostart.gameObject.SetGoActive(bActive: true);
			PanelLogin.GetClicktostart.duration = 3f;
			PanelLogin.GetClicktostart.tweenFactor = 0f;
		}

		private void HideStartButton()
		{
			PanelLogin.GetClicktostart.gameObject.SetGoActive(bActive: false);
		}

		private string GetServerName()
		{
			return (!GameStartInfo.LoginSelectionEnabled) ? GameStartInfo.LoginServer : PanelLogin.Server.text;
		}

		private string GetUsername()
		{
			return (!GameStartInfo.LoginSelectionEnabled) ? GameStartInfo.LoginToken : PanelLogin.Account.value;
		}

		private string GetPassword()
		{
			return (!GameStartInfo.LoginSelectionEnabled) ? string.Empty : PanelLogin.Password.value;
		}

		private void ShowErrorMsg(int contentId, Action<UnitSettingOption[]> confirmCb, params UnitSettingOption[] contentArgs)
		{
			if (GameStartInfo.StartFromWeb || GameStartInfo.StartFromLauncher || GameStartInfo.StartFromMobile)
			{
				CommonUtil.ShowErrorMsgAndReturnInit(contentId, contentArgs);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(contentId, confirmCb, contentArgs);
			}
		}

		private void SwitchToSceneSync()
		{
			BiliApis.GameEvent(GameEvent.SwitchToSceneSync);
			BR.GSceneMgr.SwitchScene("sync", showLoading: true, 1f);
		}

		private void AddSessionEventListeners()
		{
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
		}

		private void RemoveSessionEventListeners()
		{
			PlayerSession instance = SingletonBase<PlayerSession>.Instance;
			instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
		}
	}
}
