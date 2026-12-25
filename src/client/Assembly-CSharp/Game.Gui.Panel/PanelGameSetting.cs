using System;
using System.Collections.Generic;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Role;
using Game.Res.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelGameSetting : PanelBase
	{
		private const float C_Quality_High = 0.66f;

		private const float C_Quality_VeryHigh = 0.99f;

		private const float C_CheckSettingDelay = 0.1f;

		private const float C_ChangeWorkDelay = 0.1f;

		private const string PLAYER_REDEEN = "PlayerRedeem";

		private const string PLAYER_SYSTEM = "ServerSelect";

		public UIButton Ok;

		public UIButton Cancel;

		public UISlider BgmVolume;

		public UIToggle BgmMuted;

		public UISlider SfxVolume;

		public UIToggle SfxMuted;

		public UISlider VoiceVolume;

		public UIToggle VoiceMuted;

		public UISlider QualityVolume;

		public UIToggle Remote;

		public UIToggle SaveEnergy;

		public UIToggle AdaptEnable;

		public UISlider AdaptRatio;

		public UIButton ChangeAcc;

		public GameObject togglePRCode;

		public GameObject toggleSystem;

		private PanelDownload _panelDownload;

		[SerializeField]
		private GameObject _adaptSetting;

		[SerializeField]
		private UIGrid _settingGrid;

		private EventDispatcher<PanelGameSettingEvent> _event;

		private bool _bModified;

		private float _fBgmVol;

		private bool _bBgmMute;

		private float _fSfxVol;

		private bool _bSfxMute;

		private float _fVoiceVol;

		private bool _bVoiceMute;

		private float _fQualityVol = 1f;

		private bool _bRemote;

		private bool _bSaveEnergy;

		private bool _bAdaptEnable;

		private float _fAdaptRatio;

		public EventDispatcher<PanelGameSettingEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelGameSettingEvent>();
				}
				return _event;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => false;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			UIEventListener uIEventListener = UIEventListener.Get(Ok.gameObject);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OkOnClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(Cancel.gameObject);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(CancelOnClick));
			UIEventListener uIEventListener3 = UIEventListener.Get(ChangeAcc.gameObject);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(ChangeAccOnClick));
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			ChangeAcc.gameObject.SetGoActive(BiliApis.IsQQUoLogin());
			_adaptSetting.SetGoActive(BR.ClientPlatForm == RuntimePlatform.Android && NGUITools.IsFullScreen);
			_settingGrid.Reposition();
			_fBgmVol = ClientPrefs.AUDIO_SETTING.BgmVolume;
			_bBgmMute = ClientPrefs.AUDIO_SETTING.BgmMuted;
			_fSfxVol = ClientPrefs.AUDIO_SETTING.SfxVolume;
			_bSfxMute = ClientPrefs.AUDIO_SETTING.SfxMuted;
			_fVoiceVol = ClientPrefs.AUDIO_SETTING.VoiceVolume;
			_bVoiceMute = ClientPrefs.AUDIO_SETTING.VoiceMuted;
			_fQualityVol = ClientPrefs.QUALITY_SETTING.QualityLevel;
			_bRemote = ClientPrefs.REMOTE_SETTING.Remote;
			_bSaveEnergy = ClientPrefs.SAVE_ENERGY_SETTING.SaveEnergy;
			_bAdaptEnable = ClientPrefs.ADAPT_SETTING.AdaptEnable;
			_fAdaptRatio = ClientPrefs.ADAPT_SETTING.AdaptRatio;
			BgmVolume.SetVal(_fBgmVol);
			BgmMuted.SetVal(_bBgmMute);
			SfxVolume.SetVal(_fSfxVol);
			SfxMuted.SetVal(_bSfxMute);
			VoiceVolume.SetVal(_fVoiceVol);
			VoiceMuted.SetVal(_bVoiceMute);
			QualityVolume.SetVal(_fQualityVol);
			Remote.SetVal(_bRemote);
			SaveEnergy.SetVal(_bSaveEnergy);
			AdaptEnable.SetVal(_bAdaptEnable);
			AdaptRatio.SetVal(_fAdaptRatio);
			_bModified = false;
			InvokeRepeating("UpdateModification", 0.1f, 0.1f);
			CheckPRCodeEnable();
			CheckSystemEnable();
		}

		private void UpdateModification()
		{
			if (BgmVolume.CheckVal(ref _fBgmVol) || BgmMuted.CheckVal(ref _bBgmMute) || SfxVolume.CheckVal(ref _fSfxVol) || SfxMuted.CheckVal(ref _bSfxMute) || VoiceVolume.CheckVal(ref _fVoiceVol) || VoiceMuted.CheckVal(ref _bVoiceMute) || Remote.CheckVal(ref _bRemote) || AdaptEnable.CheckVal(ref _bAdaptEnable) || AdaptRatio.CheckVal(ref _fAdaptRatio))
			{
				_bModified = true;
				if (IsInvoking("UpToSettingOnce"))
				{
					CancelInvoke("UpToSettingOnce");
				}
				Invoke("UpToSettingOnce", 0.1f);
			}
		}

		private void UpToSettingOnce()
		{
			if (_bModified)
			{
				ClientPrefs.AUDIO_SETTING.BgmVolume = _fBgmVol;
				ClientPrefs.AUDIO_SETTING.BgmMuted = _bBgmMute;
				ClientPrefs.AUDIO_SETTING.SfxVolume = _fSfxVol;
				ClientPrefs.AUDIO_SETTING.SfxMuted = _bSfxMute;
				ClientPrefs.AUDIO_SETTING.VoiceVolume = _fVoiceVol;
				ClientPrefs.AUDIO_SETTING.VoiceMuted = _bVoiceMute;
				ClientPrefs.REMOTE_SETTING.Remote = _bRemote;
				ClientPrefs.ADAPT_SETTING.AdaptEnable = _bAdaptEnable;
				ClientPrefs.ADAPT_SETTING.AdaptRatio = _fAdaptRatio;
				_bModified = false;
			}
		}

		protected override void OnPanelDisable()
		{
			CancelInvoke();
			if (_bModified)
			{
				UpToSettingOnce();
			}
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void OkOnClick(GameObject go)
		{
			bool flag = true;
			if (QualityVolume.CheckVal(ref _fQualityVol))
			{
				bool flag2 = Mathf.Abs(ClientPrefs.QUALITY_SETTING.QualityLevel - _fQualityVol) >= float.Epsilon;
				ClientPrefs.QUALITY_SETTING.QualityLevel = _fQualityVol;
				if (_fQualityVol > 0.99f)
				{
					flag = CheckAndSetHighModelMode();
				}
				if (flag && flag2)
				{
					SingletonBase<PlayerRole>.Instance.ReLoadTeamRes();
					if (SingletonBase<PlayerBattle>.Instance.IsInBattle)
					{
						string text = RTDesignUtil.TextForm.GetText(200020350);
						SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(text, (Action<UnitSettingOption[]>)ConfrimCloseUI, (UnitSettingOption[])null);
						flag = false;
					}
				}
				int num = QualitySetting.GToGameQualityLevel(_fQualityVol);
				ClientPrefs.DEVICE_POLICY.CurrentUse = (E_LvHighLow)(num + 1);
			}
			if (SaveEnergy.CheckVal(ref _bSaveEnergy))
			{
				ClientPrefs.SAVE_ENERGY_SETTING.SaveEnergy = _bSaveEnergy;
				ClientPrefs.SAVE_ENERGY_SETTING.SetSaveEnergyMode(_bSaveEnergy);
			}
			if (flag)
			{
				DoDisableCommBackground();
				BR.GCorePanelMgr.ClosePanel("panel_game_setting");
			}
		}

		private bool CheckAndSetHighModelMode()
		{
			if (!AssetUtil.CheckDeviceCanUseHightModel())
			{
				string text = RTDesignUtil.TextForm.GetText(200020351);
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(text, (Action<UnitSettingOption[]>)ConfirmNotSupportHighModel, (UnitSettingOption[])null);
				return false;
			}
			if (!AssetUtil.CheckSystemSwitchHighModel())
			{
				Debug.LogWarning("開關表關閉高模功能");
				return true;
			}
			if (!ClientPrefs.DOWNLOAD_VERSION_SETTING.IsDownloadHighModel())
			{
				AssetUtil.GetHighModelDownloadList(out var HighModelUris, out var HighModelTotalSizeKB);
				Debug.Log("HighModelUris.Count=" + HighModelUris.Count + "   HighModelTotalSizeKB=" + HighModelTotalSizeKB);
				if (HighModelUris.Count > 0)
				{
					int num = (int)(HighModelTotalSizeKB / 1024);
					UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(num.ToString());
					string text2 = RTDesignUtil.TextForm.GetText(200020352);
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmAndCancelMsg(text2, ConfirmDownloadHighModel, CancelDownloadHighModel, unitSettingOption);
				}
				return false;
			}
			return true;
		}

		private void ConfrimCloseUI(params UnitSettingOption[] options)
		{
			DoDisableCommBackground();
			BR.GCorePanelMgr.ClosePanel("panel_game_setting");
		}

		private void ConfirmNotSupportHighModel(params UnitSettingOption[] options)
		{
			DisiableHighModelSetting();
		}

		private void ConfirmDownloadHighModel(params UnitSettingOption[] options)
		{
			if (SingletonBase<PlayerBattle>.Instance.IsInBattle)
			{
				string text = RTDesignUtil.TextForm.GetText(200020353);
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(text, (Action<UnitSettingOption[]>)ConfirmNotSupportHighModel, (UnitSettingOption[])null);
			}
			else
			{
				PanelUtil.LaunchPanel("panel_download", PanelAnchor.Center, OnLaunchedDownloadPanel, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
		}

		private void OnLaunchedDownloadPanel(PanelRes res, ExceptionBase resException, object[] args)
		{
			_panelDownload = BR.GCorePanelMgr.GetPanel<PanelDownload>("panel_download");
			if (!(_panelDownload == null))
			{
				Timing.RunCoroutine(DownloadAllHighModelAndSave());
			}
		}

		private void CancelDownloadHighModel(params UnitSettingOption[] options)
		{
			DisiableHighModelSetting();
		}

		private IEnumerator<float> DownloadAllHighModelAndSave()
		{
			Dictionary<string, int> bundleFilesVersion = null;
			Dictionary<string, AssetBundleInfo> bundleFilesInfo = null;
			AssetUtil.SubProcessRemoteHolder(out bundleFilesVersion, out bundleFilesInfo);
			AssetUtil.GetHighModelDownloadList(out var HighModelUris, out var _);
			IEnumerator<float> enumerator = AssetUtil.DownloadPath(HighModelUris, bundleFilesVersion, OnDownloadError, _panelDownload);
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			yield return Timing.WaitForSeconds(1f);
			BR.GCorePanelMgr.ClosePanel("panel_download");
			string msgDownloadCompleted = RTDesignUtil.TextForm.GetText(200020354);
			SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(msgDownloadCompleted, (Action<UnitSettingOption[]>)ConfirmDownloadFinish, (UnitSettingOption[])null);
			ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter = DownloadVersionSetting.AllowDownloadHighModelSetting.Allow;
			SingletonBase<PlayerRole>.Instance.ReLoadTeamRes();
		}

		private void OnDownloadError(string errorMessage)
		{
			string text = RTDesignUtil.TextForm.GetText(200020355);
			SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(text, (Action<UnitSettingOption[]>)ConfirmDownloadError, (UnitSettingOption[])null);
		}

		private void ConfirmDownloadError(params UnitSettingOption[] options)
		{
			DisiableHighModelSetting();
			BR.GCorePanelMgr.ClosePanel("panel_download");
		}

		private void ConfirmDownloadFinish(params UnitSettingOption[] options)
		{
		}

		private void DisiableHighModelSetting()
		{
			_fQualityVol = 0.66f;
			QualityVolume.SetVal(_fQualityVol);
			ClientPrefs.QUALITY_SETTING.QualityLevel = _fQualityVol;
		}

		private void CheckPRCodeEnable()
		{
			R_DesignSystemSwitcherForm systemSwitcherForm = RTDesignUtil.SystemSwitcherForm;
			togglePRCode.SetGoActive(systemSwitcherForm.LookUp.ContainsKey("PlayerRedeem"));
		}

		private void CheckSystemEnable()
		{
			bool flag = false;
			ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			if (config != null && config.AllGameServers != null && config.AllGameServers.Length > 1)
			{
				flag = true;
			}
			R_DesignSystemSwitcherForm systemSwitcherForm = RTDesignUtil.SystemSwitcherForm;
			toggleSystem.SetGoActive(flag && systemSwitcherForm.LookUp.ContainsKey("ServerSelect"));
			if (!systemSwitcherForm.LookUp.ContainsKey("PlayerRedeem"))
			{
				toggleSystem.transform.localPosition = togglePRCode.transform.localPosition;
			}
		}

		private void CancelOnClick(GameObject go)
		{
			DoDisableCommBackground();
			BR.GCorePanelMgr.ClosePanel("panel_game_setting");
		}

		public void TemporarilyMuteAll()
		{
			_bBgmMute = ClientPrefs.AUDIO_SETTING.BgmMuted;
			_bSfxMute = ClientPrefs.AUDIO_SETTING.SfxMuted;
			_bVoiceMute = ClientPrefs.AUDIO_SETTING.VoiceMuted;
			ClientPrefs.AUDIO_SETTING.BgmMuted = true;
			ClientPrefs.AUDIO_SETTING.SfxMuted = true;
			ClientPrefs.AUDIO_SETTING.VoiceMuted = true;
		}

		public void ReductionSetting()
		{
			ClientPrefs.AUDIO_SETTING.BgmMuted = _bBgmMute;
			ClientPrefs.AUDIO_SETTING.SfxMuted = _bSfxMute;
			ClientPrefs.AUDIO_SETTING.VoiceMuted = _bVoiceMute;
		}

		public void ChangeAccOnClick(GameObject go)
		{
			BiliApis.YYBAskChangeAcc();
		}
	}
}
