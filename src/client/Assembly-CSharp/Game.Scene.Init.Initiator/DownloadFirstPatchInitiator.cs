#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.IO;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Gui.Panel;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class DownloadFirstPatchInitiator : InitiatorBase
	{
		private PanelDownload _panelDownload;

		private float _progress;

		private bool _readyToDownload;

		private bool _openBulltinUrl;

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

		public static DownloadFirstPatchInitiator Instance { get; private set; }

		public void SetPanelDownload(PanelDownload pnl)
		{
			_panelDownload = pnl;
		}

		private void Awake()
		{
			Instance = this;
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			SceneInit.CloseInitLoading();
			_openBulltinUrl = false;
			if (_panelDownload == null)
			{
				Log.Error("DownloadFirstPatchInitiator:_panelDownload is null");
				SceneInit.OpenInitLoading();
				yield break;
			}
			_panelDownload.SetActive(active: true);
			_panelDownload.Reset();
			_panelDownload.SetLoadingInfo(SysMsgString.Init);
			_panelDownload.SetLoadingFile("Checking", 0, 0);
			yield return Timing.WaitForOneFrame;
			IEnumerator<float> enumerator = HandleInternalHolder();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			Log.Info("over first patch");
			BiliApis.GameEvent(GameEvent.ResourceCheckingDone);
		}

		private void OnApplicationFocus(bool isFocus)
		{
			if (isFocus && SingletonBase<PanelSysMsgUtil>.Instance.ConfirmOpenBulltinFlag)
			{
				Debug.Log("open bulltin url back");
				_openBulltinUrl = true;
				Application.Quit();
			}
		}

		private bool CheckFirstPatchWasDownloaded(ConfigPatch config)
		{
			if (config.PatchServerDefault == null)
			{
				return true;
			}
			string path = $"{Application.persistentDataPath}/FristPatchFinish";
			return File.Exists(path);
		}

		private void CheckGamePlatformGameStartInfo()
		{
			ConfigGeneral config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigGeneral>();
			if (!string.IsNullOrEmpty(GameStartInfo.GamePlatformType))
			{
				config.GamePlatformType = (PlatformsType)int.Parse(GameStartInfo.GamePlatformType);
			}
		}

		private void CheckGameStartInfoPatchServer(ConfigPatch config)
		{
			if (!string.IsNullOrEmpty(GameStartInfo.PatchServer))
			{
				config.PatchServerDefault = GameStartInfo.PatchServer;
			}
		}

		private string GetStreamingAssetsHolderPath()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return string.Format("{0}/holder/{1}", Application.streamingAssetsPath, "assetbundleHolder.unity3d");
			}
			return string.Format("file://{0}/holder/{1}", Application.streamingAssetsPath, "assetbundleHolder.unity3d");
		}

		private string GetStreamingAssetsHolderVersionPath()
		{
			return string.Format("{0}/holder/{1}", Application.streamingAssetsPath, "holderVersion.txt");
		}

		private IEnumerator<float> CopyHolder(int version = 0)
		{
			string origin = GetStreamingAssetsHolderPath();
			string target = string.Format("{0}/holder/{1}", Application.persistentDataPath, "assetbundleHolder.unity3d");
			if (!Directory.Exists(Path.GetDirectoryName(target)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(target));
				yield return Timing.WaitForOneFrame;
			}
			WWW www2 = new WWW(origin);
			while (!www2.isDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!string.IsNullOrEmpty(www2.error))
			{
				Debug.LogError("無法讀取streamingAssets holder:" + www2.error);
				yield break;
			}
			File.WriteAllBytes(target, www2.bytes);
			yield return Timing.WaitForOneFrame;
			AssetBundleHolder holder = (AssetBundleHolder)www2.assetBundle.Load("assetbundleHolder", typeof(AssetBundleHolder));
			if (www2.assetBundle != null)
			{
				www2.assetBundle.Unload(unloadAllLoadedObjects: false);
			}
			RecordDownloadedFilesVersion(holder);
			int newHolderVersion = version;
			if (newHolderVersion == 0)
			{
				string newHolderVersionPath = GetStreamingAssetsHolderVersionPath();
				if (Application.platform == RuntimePlatform.Android)
				{
					www2 = new WWW(newHolderVersionPath);
					while (!www2.isDone)
					{
						yield return Timing.WaitForOneFrame;
					}
					if (!string.IsNullOrEmpty(www2.error))
					{
						Debug.LogError("無法讀取streamingAssets holder version:" + www2.error);
						yield break;
					}
					newHolderVersion = Convert.ToInt32(www2.text);
				}
				else
				{
					if (!File.Exists(newHolderVersionPath))
					{
						Debug.LogError("無法讀取streamingAssets holder");
						yield break;
					}
					newHolderVersion = Convert.ToInt32(File.ReadAllText(newHolderVersionPath));
				}
			}
			ClientPrefs.DOWNLOAD_VERSION_SETTING.HolderVersion = newHolderVersion;
			www2.Dispose();
			www2 = null;
			yield return Timing.WaitForOneFrame;
		}

		public IEnumerator<float> HandleInternalHolder()
		{
			int holderVersion = ClientPrefs.DOWNLOAD_VERSION_SETTING.HolderVersion;
			if (holderVersion == 0)
			{
				IEnumerator<float> enumerator = CopyHolder();
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				yield break;
			}
			int newHolderVersion2 = 0;
			string holderVersionPath = GetStreamingAssetsHolderVersionPath();
			if (Application.platform == RuntimePlatform.Android)
			{
				WWW www2 = new WWW(holderVersionPath);
				while (!www2.isDone)
				{
					yield return Timing.WaitForOneFrame;
				}
				if (!string.IsNullOrEmpty(www2.error))
				{
					Debug.LogError("無法讀取streamingAssets holder version:" + www2.error);
					yield break;
				}
				newHolderVersion2 = Convert.ToInt32(www2.text);
				www2.Dispose();
				www2 = null;
			}
			else
			{
				if (!File.Exists(holderVersionPath))
				{
					Debug.LogError("無法讀取streamingAssets holder version, 檔案不存在" + holderVersionPath);
					yield break;
				}
				newHolderVersion2 = Convert.ToInt32(File.ReadAllText(holderVersionPath));
			}
			if (holderVersion != newHolderVersion2)
			{
				IEnumerator<float> enumerator = CopyHolder(newHolderVersion2);
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private void DeleteAllFiles(string saveInfo)
		{
			string[] files = Directory.GetFiles(Application.persistentDataPath);
			for (int i = 0; i < files.Length; i++)
			{
				string text = files[i].Replace("\\", "/");
				if (text.CompareTo(saveInfo) != 0)
				{
					File.Delete(files[i]);
					Log.Debug("delete file:{0}", files[i]);
				}
			}
		}

		private IEnumerator<float> RecordDownloadedFilesVersion()
		{
			string holderPath = string.Format("{0}/holder/{1}", Application.persistentDataPath, "assetbundleHolder.unity3d");
			Log.Debug("try open holder:{0}", holderPath);
			Log.Debug("File.Exists:{0}", File.Exists(holderPath));
			string error = string.Empty;
			string newHolderPath = string.Format("{0}{1}", "file:///", holderPath);
			WWW downloadObj2 = new WWW(newHolderPath);
			while (!downloadObj2.isDone && string.IsNullOrEmpty(downloadObj2.error))
			{
				if (BR.GIsInternetNotReachable)
				{
					error = "Internet not reachable";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			error = ((!string.IsNullOrEmpty(error)) ? error : downloadObj2.error);
			error = ((!string.IsNullOrEmpty(error) || !(downloadObj2.assetBundle == null)) ? error : "Bundle is null");
			if (!string.IsNullOrEmpty(error))
			{
				string errStr = $"Www Get first patch Holder Fail err:{error}, {holderPath}";
				Log.Error(errStr);
				throw new Exception(errStr);
			}
			AssetBundleHolder holder = (AssetBundleHolder)downloadObj2.assetBundle.Load("assetbundleHolder", AssetType.SCRIPTABLE_OBJECT);
			if (downloadObj2.assetBundle != null)
			{
				downloadObj2.assetBundle.Unload(unloadAllLoadedObjects: false);
			}
			downloadObj2.Dispose();
			downloadObj2 = null;
			RecordDownloadedFilesVersion(holder);
		}

		private void RecordDownloadedFilesVersion(AssetBundleHolder holder)
		{
			List<string> allDownloadObjectAddress = holder.GetAllDownloadObjectAddress();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			for (int i = 0; i < allDownloadObjectAddress.Count; i++)
			{
				string text = allDownloadObjectAddress[i];
				if (BR.GHighModelCloudTest || !AssetUtil.CheckAddressIsHightModel(text))
				{
					dictionary[text] = holder.GetAssetBundleInfo(text).Version;
				}
			}
			ClientPrefs.DOWNLOAD_VERSION_SETTING.DoOverrideApkBundleVersion(dictionary);
		}

		private void DeleteZipFiles(List<string> files)
		{
			for (int i = 0; i < files.Count; i++)
			{
				File.Delete(files[i]);
				Log.Debug("delete zip file:{0}", files[i]);
			}
		}

		private void OpenBulltinUrl(UnitSettingOption[] unitSettingOption = null)
		{
			Application.OpenURL("http://www.google.com.tw");
		}

		private void CloseGame(UnitSettingOption[] unitSettingOption = null)
		{
			BiliApis.Exit();
			Application.Quit();
		}
	}
}
