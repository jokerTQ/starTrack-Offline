using System;
using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Login;
using Game.Pandora;
using Game.Scene;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelLogin : PanelBase
	{
		private const string LOGIN_MASK_TAG = "LoginMaskTag";

		[SerializeField]
		private TweenAlpha _clicktostart;

		[SerializeField]
		private UIClickDelegate _ButtonClickStart;

		[SerializeField]
		private GameObject _inputUser;

		[SerializeField]
		private UILabel _versionLabel;

		[SerializeField]
		private GameObject _mask;

		[SerializeField]
		private GameObject _qqWxLogin;

		[SerializeField]
		private UIButton _qqLogin;

		[SerializeField]
		private UIButton _wxLogin;

		[SerializeField]
		private UIButton _gameMenuBtn;

		[SerializeField]
		private UIButton _btnServerSelect;

		[SerializeField]
		private ServerButton _nowServerBtn;

		private GameServer[] _serverList;

		private bool _logoEnd;

		[SerializeField]
		private UIInput _account;

		[SerializeField]
		private UIInput _password;

		[SerializeField]
		private UILabel _server;

		[SerializeField]
		private UIToggle _recordStatus;

		[SerializeField]
		private UIClickDelegate _changeServer;

		[SerializeField]
		private UIClickDelegate _confirm;

		[SerializeField]
		private GameObject _serverLabelsMain;

		[SerializeField]
		private GameObject _serverGrid;

		[SerializeField]
		private UISlider _serverScroll;

		[SerializeField]
		private UILabel _serverLabel;

		[SerializeField]
		private UIButton _bulletin;

		private List<UILabel> _labelServerList;

		private bool _useChangeServer;

		private bool _wait;

		private LoginStatusData _recordData;

		private LoginRecordStatus _uesRecord = new LoginRecordStatus();

		public UIPanel uiPanel { get; private set; }

		public TweenAlpha GetClicktostart => _clicktostart;

		public UIClickDelegate ButtonClickStart => _ButtonClickStart;

		public Action DoPlayAudio { get; set; }

		public Action StartSwitched { get; set; }

		public bool LogoEnd => _logoEnd;

		public GameObject Mask => _mask;

		public UIInput Account => _account;

		public UIInput Password => _password;

		public UILabel Server => _server;

		public void PlayAudio()
		{
			if (DoPlayAudio != null)
			{
				DoPlayAudio();
			}
			_logoEnd = true;
		}

		public void ShowLoginEnableInfo()
		{
			if (APKUserAgreeManager.IsUserAgree)
			{
				ShowMask(active: false, includeLoadingMinor: false);
				AutoOpenNewBulletin();
				if (GameStartInfo.LoginSelectionEnabled)
				{
					PasswordOnAwake();
					settingPrefServerInfo();
				}
			}
			else
			{
				ShowMask(active: true, includeLoadingMinor: false);
				BR.GCorePanelMgr.LaunchPanel("panel_useragreement", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
		}

		private void PreStartGame()
		{
			if (CommonUtil.BiliSDKEnabled())
			{
				StartGame();
			}
			else
			{
				StartGame();
			}
		}

		public void StartGame()
		{
			if (_logoEnd && APKUserAgreeManager.IsUserAgree)
			{
				if (StartSwitched != null)
				{
					StartSwitched();
				}
				if (GameStartInfo.LoginSelectionEnabled)
				{
					SetStatus();
				}
			}
		}

		private void ShowVersion()
		{
			if (!(_versionLabel == null))
			{
				if (SingletonBase<ConfigManager>.Instance.HasConfig<ConfigVersion>())
				{
					_versionLabel.gameObject.SetGoActive(bActive: true);
					_versionLabel.text += SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>().Version;
				}
				else
				{
					_versionLabel.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void AutoOpenNewBulletin()
		{
			if (SingletonBase<PandoraManager>.Instance.IsNewData(DownloadPandoraStep.DownloadBoardData))
			{
				OpenBulletin();
			}
		}

		private void OpenBulletin()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_bulletin_login", PanelControlOption.ActivePanel);
		}

		public void SetQQLoginButton(bool active)
		{
			_qqWxLogin.SetGoActive(active);
		}

		private void ClickQQLogin()
		{
			BiliApis.UOQQLogin(UOQQLoginType.QQ);
		}

		private void ClickWXLogin()
		{
			BiliApis.UOQQLogin(UOQQLoginType.WX);
		}

		private void ClickGameMenu()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_game_menu", PanelControlOption.ActivePanel);
		}

		public void SetServerSelectButton(bool isActive)
		{
			_btnServerSelect.gameObject.SetGoActive(_serverList != null && _serverList.Length > 1 && RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("ServerSelect") && isActive);
		}

		private void ClickUJMarsLogin()
		{
		}

		public void AutoOpenCloseMask()
		{
			Timing.RunCoroutine(RunOpenCloseMask(), "LoginMaskTag");
		}

		public void ShowMask(bool active, bool includeLoadingMinor = true)
		{
			if (includeLoadingMinor)
			{
				if (active)
				{
					BR.GPanelMgr.RegPureNeedShow("SdkLogin");
				}
				else
				{
					BR.GPanelMgr.UnRegPureNeedShow("SdkLogin");
				}
			}
			_mask.SetGoActive(active);
		}

		public void KillMaskCoroutine()
		{
			Timing.KillCoroutines("LoginMaskTag");
		}

		private IEnumerator<float> RunOpenCloseMask()
		{
			_mask.SetGoActive(bActive: true);
			yield return Timing.WaitForSeconds(20f);
			_mask.SetGoActive(bActive: false);
		}

		protected override void OnPanelAwake()
		{
			ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			_serverList = config.AllGameServers;
			uiPanel = GetComponent<UIPanel>();
			_inputUser.SetGoActive(bActive: false);
			ShowMask(active: false);
			_mask.SetGoActive(bActive: true);
			SetQQLoginButton(active: false);
			SetServerSelectButton(isActive: true);
			_ButtonClickStart.DoLeftClick = PreStartGame;
			ShowVersion();
			SetGameMenuBtnActivity();
		}

		protected override void OnPanelStart()
		{
		}

		private void Update()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (GameStartInfo.LoginSelectionEnabled)
			{
				PasswordOnEnable();
			}
			EventDelegate.Add(_bulletin.onClick, OpenBulletin);
			if ((bool)_qqLogin)
			{
				EventDelegate.Add(_qqLogin.onClick, ClickQQLogin);
			}
			if ((bool)_wxLogin)
			{
				EventDelegate.Add(_wxLogin.onClick, ClickWXLogin);
			}
			if ((bool)_gameMenuBtn)
			{
				EventDelegate.Add(_gameMenuBtn.onClick, ClickGameMenu);
			}
			if ((bool)_btnServerSelect)
			{
				EventDelegate.Add(_btnServerSelect.onClick, OnClickServerSelect);
			}
		}

		protected override void OnPanelDisable()
		{
			EventDelegate.Remove(_bulletin.onClick, OpenBulletin);
			EventDelegate.Remove(_qqLogin.onClick, ClickQQLogin);
			EventDelegate.Remove(_wxLogin.onClick, ClickWXLogin);
			EventDelegate.Remove(_gameMenuBtn.onClick, ClickGameMenu);
			EventDelegate.Remove(_btnServerSelect.onClick, OnClickServerSelect);
		}

		protected override void OnPanelDestroy()
		{
			KillMaskCoroutine();
			BR.GPanelMgr.UnRegPureNeedShow("SdkLogin");
			BR.GCorePanelMgr.ClosePanel("panel_game_menu");
			BR.GCorePanelMgr.ClosePanel("panel_bulletin_login");
			BR.GCorePanelMgr.ClosePanel("panel_useragreement");
		}

		private void settingPrefServerInfo()
		{
			GameServer prefsLastSelectedServer = ConfigLogin.Instance.GetPrefsLastSelectedServer();
			if (prefsLastSelectedServer != null)
			{
				_nowServerBtn.SetData(prefsLastSelectedServer.Id, prefsLastSelectedServer.Name);
			}
		}

		private void OnClickServerSelect()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_server_select", PanelAnchor.Center, InitServerList, PanelControlOption.ActivePanel);
		}

		private void InitServerList(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelServerSelect panel = BR.GCorePanelMgr.GetPanel<PanelServerSelect>();
			if (!(panel == null))
			{
				panel.Init(settingPrefServerInfo);
			}
		}

		public string GetAccountString()
		{
			return _account.value;
		}

		public string GetPasswordString()
		{
			return _password.value;
		}

		public string GetServerString()
		{
			return _server.text;
		}

		private void PasswordOnAwake()
		{
			if (!CommonUtil.BiliSDKEnabled() && !CommonUtil.MarsSDKEnabled())
			{
				_inputUser.SetGoActive(bActive: true);
				_serverLabelsMain.gameObject.SetGoActive(bActive: false);
				_changeServer.DoLeftClick = ChangeServerDoClick;
				_useChangeServer = false;
			}
		}

		private void PasswordOnEnable()
		{
			if (!CommonUtil.BiliSDKEnabled() && !CommonUtil.MarsSDKEnabled())
			{
				InitStatus();
			}
		}

		private void SetGameMenuBtnActivity()
		{
			_gameMenuBtn.gameObject.SetGoActive(BR.Edition == E_Edition.ZHTW || BR.Edition == E_Edition.JAPAN);
		}

		private void InitStatus()
		{
			_recordData = _uesRecord.GetStatus();
			if (_recordData.useRecord)
			{
				_recordStatus.value = true;
				_account.value = _recordData.account;
				_password.value = _recordData.password;
				_server.text = ((!string.IsNullOrEmpty(GameStartInfo.LoginServer)) ? GameStartInfo.LoginServer : _recordData.server);
			}
			else
			{
				_recordStatus.value = false;
				ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
				_account.value = config.EditorLoginUsername;
				_password.value = config.EditorLoginPassword;
				_server.text = ((!string.IsNullOrEmpty(GameStartInfo.LoginServer)) ? GameStartInfo.LoginServer : config.GameServerDefault);
			}
			// 离线单机版：首次安装（没有任何记住的账号 / 预置账号）时预填默认本地账号 player / player
			// 并勾上「记住账号」，玩家直接点 START / 登入 就能进；想换账号就点一下账号或密码框，
			// 由 UIInput 弹 Android 原生输入对话框改（见 OfflineNativeInput），可建多个账号。
			if (string.IsNullOrEmpty(_account.value) && !CommonUtil.BiliSDKEnabled() && !CommonUtil.MarsSDKEnabled())
			{
				_account.value = GameStartInfo.OFFLINE_DEFAULT_ACCOUNT;
				_password.value = GameStartInfo.OFFLINE_DEFAULT_PASSWORD;
				_recordStatus.value = true;
			}
			BRLabel component = _server.GetComponent<BRLabel>();
			if (component != null)
			{
				component.enabled = false;
				if (string.IsNullOrEmpty(_server.text))
				{
					_server.text = CommonUtil.GetText(component.textID);
				}
			}
			_confirm.DoLeftClick = StartGame;
		}

		private void SetStatus()
		{
			_recordData = new LoginStatusData();
			_recordData.useRecord = _recordStatus.value;
			_recordData.account = _account.value;
			_recordData.password = _password.value;
			_recordData.server = _server.text;
			_uesRecord.SetStatus(_recordData);
		}

		private void ChangeServerDoClick()
		{
			if (!_useChangeServer)
			{
				_useChangeServer = true;
				_serverLabelsMain.gameObject.SetGoActive(bActive: true);
				LabelsServerData();
			}
			else
			{
				_useChangeServer = false;
				_serverLabelsMain.gameObject.SetGoActive(bActive: false);
			}
		}

		private void LabelsServerData()
		{
			if (_labelServerList != null)
			{
				return;
			}
			_labelServerList = new List<UILabel>();
			for (int i = 0; i < _serverList.Length; i++)
			{
				if (i == 0)
				{
					_serverLabel.name = Convert.ToString(i);
					_serverLabel.GetComponent<UIClickPart>().DoClick = LabelsServerDoClick;
					_labelServerList.Add(_serverLabel);
					_labelServerList[i].text = _serverList[i].Name;
				}
				else
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_serverLabel.gameObject);
					gameObject.name = Convert.ToString(i);
					gameObject.transform.parent = _serverGrid.transform;
					gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
					_labelServerList.Add(gameObject.GetComponent<UILabel>());
					_labelServerList[i].text = _serverList[i].Name;
					_labelServerList[i].GetComponent<UIClickPart>().DoClick = LabelsServerDoClick;
				}
			}
			_serverGrid.GetComponent<UIGrid>().repositionNow = true;
			_wait = true;
			Timing.RunCoroutine(SetScrollBarValue());
		}

		private IEnumerator<float> SetScrollBarValue()
		{
			while (_wait)
			{
				_wait = false;
				yield return Timing.WaitForOneFrame;
			}
			_serverScroll.value = 0.5f;
			_serverScroll.value = 0f;
		}

		private void LabelsServerDoClick(int LabelNumber)
		{
			_server.text = _labelServerList[LabelNumber].text;
			_useChangeServer = false;
			_serverLabelsMain.gameObject.SetGoActive(bActive: false);
		}
	}
}
