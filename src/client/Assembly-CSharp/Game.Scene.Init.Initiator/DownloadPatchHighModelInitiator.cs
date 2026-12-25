using System;
using System.Collections.Generic;
using DiskSpaceUtil;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Design;
using Game.Gui.Panel;
using Game.Res.Common;
using MovementEffects;
using TitanUtil;

namespace Game.Scene.Init.Initiator
{
	public class DownloadPatchHighModelInitiator : InitiatorBase
	{
		private const int c_auto_save_prefs_split = 10;

		private const int c_base_max_redownload_count = 5;

		private bool downloadError;

		private DownloadVersionSetting.AllowDownloadHighModelSetting _allowDownloadHighModel;

		private DownloadVersionSetting.SystemSwitchHighModelSetting _systemSwitchHighModel;

		private PanelDownload _panelDownload;

		private bool _confirmDownloadFlag;

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		private int MAX_RETRY_DOWNLOAD_COUNT
		{
			get
			{
				if (!BR.GPatchConfig)
				{
					return 5;
				}
				return BR.GPatchConfig.ToMaxReTryCount(5);
			}
		}

		public void SetPanelDownload(PanelDownload pnl)
		{
			_panelDownload = pnl;
		}

		protected override IEnumerator<float> OnExecute()
		{
			// 走 AssetUtil.CheckSystemSwitchHighModel（本项目统一返回 false，禁用高清模型下载）
			bool systemSwitchHighModel = AssetUtil.CheckSystemSwitchHighModel();
			_allowDownloadHighModel = ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter;
			_systemSwitchHighModel = ClientPrefs.DOWNLOAD_VERSION_SETTING.SystemSwitchHighModel;
			if (systemSwitchHighModel && _systemSwitchHighModel == DownloadVersionSetting.SystemSwitchHighModelSetting.Close)
			{
				ClientPrefs.QUALITY_SETTING.QualityLevel = 0.66f;
			}
			if (systemSwitchHighModel)
			{
				_systemSwitchHighModel = DownloadVersionSetting.SystemSwitchHighModelSetting.Open;
			}
			else
			{
				_systemSwitchHighModel = DownloadVersionSetting.SystemSwitchHighModelSetting.Close;
			}
			ClientPrefs.DOWNLOAD_VERSION_SETTING.SystemSwitchHighModel = _systemSwitchHighModel;
			if (_allowDownloadHighModel == DownloadVersionSetting.AllowDownloadHighModelSetting.NotSet && !AssetUtil.CheckDeviceCanUseHightModel())
			{
				_allowDownloadHighModel = DownloadVersionSetting.AllowDownloadHighModelSetting.NotAllowed;
				ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter = _allowDownloadHighModel;
			}
			if (!systemSwitchHighModel || _allowDownloadHighModel == DownloadVersionSetting.AllowDownloadHighModelSetting.NotAllowed)
			{
				BR.GCorePanelMgr.ClosePanel(_panelDownload.name);
			}
			else if (!string.IsNullOrEmpty(BR.GAssetMgr.BundleHost))
			{
				ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
				IEnumerator<float> enumerator = DownloadAllAndSave(config);
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				_panelDownload.SetLoadingInfo(SysMsgString.Finish);
				if (!downloadError)
				{
					_panelDownload.UpdateProgressBar(1f);
				}
				_panelDownload.SetActive(active: false);
			}
		}

		private IEnumerator<float> DownloadAllAndSave(ConfigPatch config)
		{
			ulong freeDiskSpace = (ulong)DiskSpace.FreeSpece;
			Dictionary<string, int> bundleFilesVersion = null;
			Dictionary<string, AssetBundleInfo> bundleFilesInfo = null;
			AssetUtil.SubProcessRemoteHolder(out bundleFilesVersion, out bundleFilesInfo);
			AssetUtil.GetHighModelDownloadList(out var HighModelUris, out var HighModelTotalSizeKB);
			ulong HighModelTotalSize = HighModelTotalSizeKB * 1024;
			int HighModelTotalSizeMB = (int)(HighModelTotalSize / 1024 / 1024);
			HighModelTotalSizeMB++;
			_confirmDownloadFlag = false;
			_panelDownload.SetActive(active: true);
			if (_allowDownloadHighModel == DownloadVersionSetting.AllowDownloadHighModelSetting.NotSet)
			{
				if (_systemSwitchHighModel != DownloadVersionSetting.SystemSwitchHighModelSetting.Close)
				{
					UnitSettingOption hightModelArgs = UnitSettingOption.TextFormatParam(HighModelTotalSizeMB.ToString());
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmAndCancelMsg(SysMsgString.ShowHighModelDownloadCheck, ConfirmDownloadHighModel, CancelDownloadHighModel, hightModelArgs);
				}
				else
				{
					_confirmDownloadFlag = true;
				}
			}
			else if (HighModelUris.Count > 0 && _allowDownloadHighModel == DownloadVersionSetting.AllowDownloadHighModelSetting.Allow)
			{
				UnitSettingOption intargs = UnitSettingOption.TextFormatParam(HighModelTotalSizeMB.ToString());
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(SysMsgString.ShowHighModelDownloadSize, ConfirmDownload, intargs);
			}
			else
			{
				_confirmDownloadFlag = true;
			}
			while (!_confirmDownloadFlag)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (_systemSwitchHighModel == DownloadVersionSetting.SystemSwitchHighModelSetting.Close || HighModelUris.Count <= 0 || _allowDownloadHighModel == DownloadVersionSetting.AllowDownloadHighModelSetting.NotAllowed)
			{
				BR.GCorePanelMgr.ClosePanel(_panelDownload.name);
				yield break;
			}
			if (HighModelTotalSize > freeDiskSpace)
			{
				ulong freeDiskSpaceMB = freeDiskSpace / 1024 / 1024;
				string needSpace = string.Format(SysMsgString.SpaceNotEnough, HighModelTotalSizeMB, freeDiskSpaceMB);
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(needSpace);
				Log.Warn("disk space not enough:download {0} MB > {1} MB", HighModelTotalSizeMB, freeDiskSpaceMB);
				downloadError = true;
				throw new Exception(needSpace);
			}
			IEnumerator<float> enumerator = AssetUtil.DownloadPath(HighModelUris, bundleFilesVersion, OnDownloadError, _panelDownload, 10, MAX_RETRY_DOWNLOAD_COUNT);
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			yield return Timing.WaitForSeconds(1f);
			BR.GCorePanelMgr.ClosePanel("panel_download");
			ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter = DownloadVersionSetting.AllowDownloadHighModelSetting.Allow;
			ClientPrefs.QUALITY_SETTING.QualityLevel = 1f;
		}

		private void OnDownloadError(string errorMsg)
		{
			SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.NetworkNotReachable);
			ClientPrefs.DOWNLOAD_VERSION_SETTING.SavePatchBundleVerPref();
			downloadError = true;
			throw new Exception(errorMsg);
		}

		private void ConfirmDownload(params UnitSettingOption[] options)
		{
			_confirmDownloadFlag = true;
		}

		private void ConfirmDownloadHighModel(params UnitSettingOption[] options)
		{
			_allowDownloadHighModel = DownloadVersionSetting.AllowDownloadHighModelSetting.Allow;
			_confirmDownloadFlag = true;
			ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter = _allowDownloadHighModel;
		}

		private void CancelDownloadHighModel(params UnitSettingOption[] options)
		{
			_allowDownloadHighModel = DownloadVersionSetting.AllowDownloadHighModelSetting.NotAllowed;
			_confirmDownloadFlag = true;
			ClientPrefs.DOWNLOAD_VERSION_SETTING.AllowDownloadHighModelCharacter = _allowDownloadHighModel;
		}
	}
}
