using System;
using System.Collections.Generic;
using System.IO;
using DiskSpaceUtil;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Gui.Panel;
using Game.Pandora;
using Game.Res.Common;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class DownloadPatchInitiator : InitiatorBase
	{
		private const int c_auto_save_prefs_split = 10;

		private const int c_base_max_redownload_count = 5;

		private const string c_character_high_model_path = "charhigh";

		private const string c_install_prefs_key = "IsInstallFirstPatched";

		private bool skip_download = true;

		private static bool _FInitDone;

		private bool _confirmDownloadFlag;

		private PanelDownload _panelDownload;

		private Dictionary<string, int> _downlaodDic = new Dictionary<string, int>();

		private bool downloadError;

		private DownloadVersionSetting.AllowDownloadHighModelSetting _allowDownloadHighModel;

		public static bool IsCompletePatchAll
		{
			get
			{
				return _FInitDone;
			}
			private set
			{
				_FInitDone = value;
				if (value && !IsInstallFirstPatched)
				{
					IsInstallFirstPatched = true;
				}
			}
		}

		public static bool IsInstallFirstPatched
		{
			get
			{
				return PlayerPrefs.GetInt("IsInstallFirstPatched") != 0;
			}
			private set
			{
				try
				{
					if (value)
					{
						PlayerPrefs.SetInt("IsInstallFirstPatched", 1);
						PlayerPrefs.Save();
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("DnlPatchInit PlayerPrefs Err " + ex.Message);
				}
			}
		}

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

		public static void ClearStaticFlag()
		{
			IsCompletePatchAll = false;
		}

		public void SetPanelDownload(PanelDownload pnl)
		{
			_panelDownload = pnl;
		}

		protected override IEnumerator<float> OnExecute()
		{
			BiliApis.GameEvent(GameEvent.DownloadAB);
			if (_panelDownload == null)
			{
				Log.Error("DownloadPatchInitiator:PanelDownload is null");
				SceneInit.OpenInitLoading();
				yield break;
			}
			_panelDownload.SetActive(active: true);
			_panelDownload.SetLoadingFile("Checking", 1, 1);
			SingletonBase<PandoraManager>.Instance.GetPandoraData();
			while (!SingletonBase<PandoraManager>.Instance.IsDownloadBoardDataDone())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!string.IsNullOrEmpty(BR.GAssetMgr.BundleHost))
			{
				ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
				if (!config.DownloadAllPatch)
				{
					_panelDownload.UpdateProgressBar(1f);
					yield return Timing.WaitForOneFrame;
					_panelDownload.SetActive(active: false);
					SceneInit.OpenInitLoading();
					yield break;
				}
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
			}
			BiliApis.GameEvent(GameEvent.DownloadABDone);
			if (skip_download)
			{
				_panelDownload.SetActive(active: false);
			}
			IsCompletePatchAll = true;
			SceneInit.OpenInitLoading();
		}

		private IEnumerator<float> DownloadAllAndSave(ConfigPatch config)
		{
			Dictionary<string, int> _apkDic = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetApkBundleVerMap();
			_downlaodDic = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetPatchBundleVerMap();
			AssetManager.RegBundleVerFromCheckFun(ClientPrefs.DOWNLOAD_VERSION_SETTING.CheckIsApkBundleNewer, ClientPrefs.DOWNLOAD_VERSION_SETTING.GetFixedBundleVersion);
			string address = string.Empty;
			int iVerDn = 0;
			int size = 0;
			ulong totalSizeKB = 0uL;
			List<string> patchUris = new List<string>();
			Dictionary<string, int> bundleFilesVersion = null;
			Dictionary<string, AssetBundleInfo> bundleFilesInfo = null;
			ulong charHighModelSizeKB = 0uL;
			List<string> charHighModelUris = new List<string>();
			AssetUtil.SubProcessRemoteHolder(out bundleFilesVersion, out bundleFilesInfo);
			_panelDownload.SetLoadingInfo(SysMsgString.CheckDownloadList);
			using (Dictionary<string, AssetBundleInfo>.Enumerator tEnu = bundleFilesInfo.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					bool needDownload = false;
					address = tEnu.Current.Key;
					int version = tEnu.Current.Value.Version;
					size = tEnu.Current.Value.FileSize;
					if (!_downlaodDic.TryGetValue(address, out iVerDn))
					{
						if (!_apkDic.ContainsKey(address) || _apkDic[address] < version)
						{
							needDownload = true;
						}
					}
					else if (iVerDn < version)
					{
						needDownload = true;
						if (_apkDic.ContainsKey(address) && _apkDic[address] >= version)
						{
							needDownload = false;
						}
					}
					if (needDownload)
					{
						if (AssetUtil.CheckAddressIsHightModel(address))
						{
							charHighModelUris.Add(address);
							charHighModelSizeKB += (ulong)size;
						}
						else
						{
							patchUris.Add(address);
							totalSizeKB += (ulong)size;
						}
						continue;
					}
					if (_downlaodDic.ContainsKey(address))
					{
						string fileName2 = Application.persistentDataPath + "/" + address;
						if (File.Exists(fileName2))
						{
							string newFileName = AssetUtil.GetBundleNameWithVersion(fileName2, iVerDn);
							if (!File.Exists(newFileName))
							{
								File.Move(fileName2, newFileName);
							}
							else
							{
								File.Delete(fileName2);
							}
						}
					}
					if (_apkDic.ContainsKey(address))
					{
						string fileName2 = Application.streamingAssetsPath + "/" + address;
						if (File.Exists(fileName2))
						{
							Log.Error("StreamingAssets has old filename bundle : " + address);
						}
					}
				}
			}
			if (patchUris.Count <= 0)
			{
				skip_download = true;
				yield break;
			}
			skip_download = false;
			Debug.Log("patchUris.Count = " + patchUris.Count + "   charHighModelUris.Count=" + charHighModelUris.Count);
			_confirmDownloadFlag = false;
			ulong freeDiskSpace = (ulong)DiskSpace.FreeSpece;
			ulong totalSize = totalSizeKB * 1024;
			ulong totalSizeHighModel = charHighModelSizeKB * 1024;
			int sizeMB2 = (int)(totalSize / 1024 / 1024);
			int sizeMBHighModel2 = (int)(totalSizeHighModel / 1024 / 1024);
			sizeMB2++;
			sizeMBHighModel2++;
			if (patchUris.Count > 0)
			{
				if (totalSize > freeDiskSpace)
				{
					ulong freeDiskSpaceMB = freeDiskSpace / 1024 / 1024;
					string needSpace = string.Format(SysMsgString.SpaceNotEnough, sizeMB2, freeDiskSpaceMB);
					SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(needSpace);
					Log.Error("disk space not enough:download {0} MB > {1} MB", sizeMB2, freeDiskSpaceMB);
					downloadError = true;
					throw new Exception(needSpace);
				}
				UnitSettingOption intargs = UnitSettingOption.TextFormatParam(sizeMB2.ToString());
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsg(SysMsgString.ShowDownloadSize, ConfirmDownload, intargs);
				while (!_confirmDownloadFlag)
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			IEnumerator<float> enumerator = AssetUtil.DownloadPath(patchUris, bundleFilesVersion, OnDownloadError, _panelDownload, 10, MAX_RETRY_DOWNLOAD_COUNT);
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			Log.Info("download patch finish");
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

		private bool CanDownloadAllPatch()
		{
			if (ClientPrefs.DOWNLOAD_VERSION_SETTING.EverDownloadAllPatch)
			{
				return true;
			}
			if (!ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle)
			{
				return false;
			}
			return true;
		}

		private bool DownloadAllPatch(ConfigPatch config)
		{
			return config.DownloadAllPatch;
		}
	}
}
