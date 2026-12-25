#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.IO;
using Game.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Panel;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Asset
{
	public static class AssetUtil
	{
		private static string c_high_model_path = "high";

		private static int c_android_high_model_ram_require = 3000;

		public static string TypeToExt(Type type)
		{
			if (type == AssetType.ANIMATION_CLIP)
			{
				return ".anim";
			}
			if (type == AssetType.ANIMATOR_CONTROLLER)
			{
				return ".controller";
			}
			if (type == AssetType.AUDIO_CLIP)
			{
				return ".ogg";
			}
			if (type == AssetType.MATERIAL)
			{
				return ".mat";
			}
			if (type == AssetType.PREFAB)
			{
				return ".prefab";
			}
			if (type == AssetType.SCRIPTABLE_OBJECT)
			{
				return ".asset";
			}
			if (type == AssetType.TEXT)
			{
				return ".txt";
			}
			if (type == AssetType.TEXT_ASSET)
			{
				return ".json";
			}
			if (type == AssetType.TEXTURE)
			{
				return ".png";
			}
			if (type == AssetType.TEXTURE_2D)
			{
				return ".png";
			}
			return null;
		}

		public static string GetBundleNameWithVersion(string bundleName, int version)
		{
			int num = bundleName.LastIndexOf(".", StringComparison.InvariantCultureIgnoreCase);
			if (num != -1)
			{
				return bundleName.Insert(num, "_" + version);
			}
			Debug.LogWarning(bundleName + " has no filename extension");
			return bundleName + "_" + version;
		}

		public static string GetRevertedBundleName(string bundleNameWithVersion)
		{
			int num = bundleNameWithVersion.LastIndexOf("_", StringComparison.InvariantCultureIgnoreCase);
			int num2 = bundleNameWithVersion.LastIndexOf(".", StringComparison.InvariantCultureIgnoreCase);
			if (num2 == -1)
			{
				num2 = bundleNameWithVersion.Length - 1;
			}
			if (num == -1 || num2 - num <= 0)
			{
				return bundleNameWithVersion;
			}
			return bundleNameWithVersion.Remove(num, num2 - num);
		}

		public static string GetBundleNameWithWildcard(string bundleNameWithVersion)
		{
			int num = bundleNameWithVersion.LastIndexOf("_", StringComparison.InvariantCultureIgnoreCase);
			int num2 = bundleNameWithVersion.LastIndexOf(".", StringComparison.InvariantCultureIgnoreCase);
			if (num2 == -1)
			{
				num2 = bundleNameWithVersion.Length - 1;
			}
			if (num == -1 || num2 - num <= 0)
			{
				return bundleNameWithVersion;
			}
			return bundleNameWithVersion.Remove(num + 1, num2 - num - 1).Insert(num + 1, "*");
		}

		public static string GetPatchContentText(string path)
		{
			if (path.StartsWith("art"))
			{
				return "Art resources, please wait...";
			}
			if (path.StartsWith("audio"))
			{
				return "Audio resources, please wait...";
			}
			if (path.StartsWith("data"))
			{
				return "Game data resources, please wait...";
			}
			if (path.StartsWith("design"))
			{
				return "Game data resources, please wait...";
			}
			if (path.StartsWith("ngui"))
			{
				return "UI resources, please wait...";
			}
			return "Game data resources, please wait...";
		}

		public static bool CheckDeviceCanUseHightModel()
		{
			bool flag = false;
			int deviceTotalRam = CDevicesPolicy.GetDeviceTotalRam();
			flag = deviceTotalRam >= c_android_high_model_ram_require;
			Debug.Log("CheckDeviceCanUseHightModel DeviceRam =" + deviceTotalRam);
			Debug.Log("CheckDeviceCanUseHightModel isSupportHighModel =" + flag);
			if (BR.GHighModelCloudTest)
			{
				flag = true;
			}
			if (flag)
			{
				Debug.Log("檢查裝置是否支援高模 :" + flag);
			}
			return flag;
		}

		public static bool CheckSystemSwitchHighModel()
		{
			// 高清模型包（art/charhigh，338 项）不在本地分发资源里，客户端统一关闭高清模型：
			// 启动不再弹下载确认，设置页也不会触发下载，角色/场景按普通模型加载。
			return false;
		}

		public static bool CheckAssetDownlad(AssetUri assetUri)
		{
			string file = assetUri?.Uri;
			AssetBundleHolder bundleHolder = BR.GAssetMgr.BundleHolder;
			string mappingPath = bundleHolder.GetMappingPath(file);
			Dictionary<string, int> patchBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetPatchBundleVerMap();
			if (BR.GHighModelCloudTest)
			{
				Dictionary<string, int> apkBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetApkBundleVerMap();
				return patchBundleVerMap.ContainsKey(mappingPath) || apkBundleVerMap.ContainsKey(mappingPath);
			}
			return patchBundleVerMap.ContainsKey(mappingPath);
		}

		public static bool CheckAddressIsHightModel(string address)
		{
			return address.IndexOf(c_high_model_path, StringComparison.OrdinalIgnoreCase) != -1;
		}

		public static void SubProcessRemoteHolder(out Dictionary<string, int> tVerMap, out Dictionary<string, AssetBundleInfo> tBundleMap)
		{
			tVerMap = new Dictionary<string, int>();
			tBundleMap = new Dictionary<string, AssetBundleInfo>();
			AssetBundleHolder bundleHolder = BR.GAssetMgr.BundleHolder;
			List<string> allDownloadObjectAddress = bundleHolder.GetAllDownloadObjectAddress();
			for (int i = 0; i < allDownloadObjectAddress.Count; i++)
			{
				string text = allDownloadObjectAddress[i];
				AssetBundleInfo assetBundleInfo = bundleHolder.GetAssetBundleInfo(text);
				tVerMap[text] = assetBundleInfo.Version;
				tBundleMap[text] = assetBundleInfo;
			}
		}

		public static void GetHighModelDownloadList(out List<string> HighModelUris, out ulong HighModelTotalSizeKB)
		{
			HighModelUris = new List<string>();
			HighModelTotalSizeKB = 0uL;
			Dictionary<string, int> apkBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetApkBundleVerMap();
			Dictionary<string, int> patchBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetPatchBundleVerMap();
			string empty = string.Empty;
			int value = 0;
			int num = 0;
			Dictionary<string, int> tVerMap = null;
			Dictionary<string, AssetBundleInfo> tBundleMap = null;
			SubProcessRemoteHolder(out tVerMap, out tBundleMap);
			using (Dictionary<string, AssetBundleInfo>.Enumerator enumerator = tBundleMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					bool flag = false;
					empty = enumerator.Current.Key;
					int version = enumerator.Current.Value.Version;
					num = enumerator.Current.Value.FileSize;
					if (!patchBundleVerMap.TryGetValue(empty, out value))
					{
						if (!apkBundleVerMap.ContainsKey(empty) || apkBundleVerMap[empty] < version)
						{
							flag = true;
						}
					}
					else if (value < version)
					{
						flag = true;
						if (apkBundleVerMap.ContainsKey(empty) && apkBundleVerMap[empty] >= version)
						{
							flag = false;
						}
					}
					if (flag && CheckAddressIsHightModel(empty))
					{
						HighModelUris.Add(empty);
						HighModelTotalSizeKB += (ulong)num;
					}
				}
			}
		}

		public static IEnumerator<float> DownloadPath(List<string> pathUriList, Dictionary<string, int> bundleFilesVersion, Action<string> cbError, PanelDownload panelDownload = null, int autoSavePrefsSplitNumber = 10, int retryDownloadCount = 5, bool switchPatchLine = true, int trySwitchPatchLineTime = 5)
		{
			if (pathUriList == null || pathUriList.Count <= 0)
			{
				yield break;
			}
			if (bundleFilesVersion == null)
			{
				Debug.LogError("lost bundleFileVersion(is null)");
				cbError.SafeInvoke("lost bundleFileVersion(is null)");
				yield break;
			}
			float downloadStartTime = Time.realtimeSinceStartup;
			int downloadCount = 0;
			int downloadToTal = pathUriList.Count;
			int downloadNow = 0;
			int iVerDn = 0;
			string error3 = string.Empty;
			Dictionary<string, int> downloadDic = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetPatchBundleVerMap();
			panelDownload.SetLoadingInfo(SysMsgString.DownloadPatch);
			panelDownload.Reset();
			PanelSysMsgUtil.CheckAndShowInternetOnce();
			while (BR.GIsInternetNotReachable)
			{
				yield return Timing.WaitForSeconds(1f);
			}
			int iSavePer = Mathf.FloorToInt(pathUriList.Count / autoSavePrefsSplitNumber);
			string patchContext2 = string.Empty;
			while (pathUriList.Count > 0)
			{
				string bundlePath = pathUriList[0];
				string bundlePathWithVersion = GetBundleNameWithVersion(bundlePath, bundleFilesVersion[bundlePath]);
				pathUriList.RemoveAt(0);
				patchContext2 = GetPatchContentText(bundlePath);
				if (panelDownload != null)
				{
					panelDownload.SetLoadingFile(patchContext2, downloadNow, downloadToTal);
					float progress = (float)downloadNow / (float)downloadToTal;
					panelDownload.UpdateProgressBar(progress);
				}
				string saveBundlePath = Application.persistentDataPath + "/" + bundlePathWithVersion;
				string bundleUri = BR.GAssetMgr.BundleHost + bundlePathWithVersion;
				if (!Directory.Exists(Path.GetDirectoryName(saveBundlePath)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(saveBundlePath));
				}
				bool bCompleteWWW = false;
				WWW www2 = null;
				string errStr = string.Empty;
				for (int retryCount = 0; retryCount < retryDownloadCount; retryCount++)
				{
					PanelSysMsgUtil.CheckAndShowInternetOnce();
					if (BR.GIsInternetNotReachable)
					{
						yield return Timing.WaitForSeconds(1f);
					}
					if (retryCount > 0)
					{
						Log.Info("retry download:" + retryDownloadCount + "," + bundleUri);
						yield return Timing.WaitForOneFrame;
					}
					error3 = null;
					www2 = new WWW(bundleUri);
					while (!www2.isDone)
					{
						yield return Timing.WaitForOneFrame;
					}
					error3 = ((!string.IsNullOrEmpty(www2.text)) ? www2.error : "patch bundle is Empty");
					if (string.IsNullOrEmpty(error3))
					{
						bCompleteWWW = true;
						break;
					}
					errStr = $"Www patch {bundleUri} err: {error3}";
					Log.Error(errStr);
					yield return Timing.WaitForOneFrame;
					www2.Dispose();
					www2 = null;
					if (switchPatchLine && (retryCount + 1) % trySwitchPatchLineTime == 0 && BR.GPatchConfig.TrySwitchPatchLine())
					{
						bundleUri = BR.GAssetMgr.BundleHost + bundlePathWithVersion;
					}
				}
				if (!bCompleteWWW)
				{
					cbError?.Invoke(errStr);
				}
				if (downloadDic.TryGetValue(bundlePath, out iVerDn))
				{
					string oldBundlePath2 = Application.persistentDataPath + "/" + GetBundleNameWithVersion(bundlePath, iVerDn);
					if (File.Exists(oldBundlePath2))
					{
						File.Delete(oldBundlePath2);
					}
					oldBundlePath2 = Application.persistentDataPath + "/" + bundlePath;
					if (File.Exists(oldBundlePath2))
					{
						File.Delete(oldBundlePath2);
					}
				}
				byte[] abs = www2.bytes;
				File.WriteAllBytes(saveBundlePath, abs);
				Debug.Log("download and save: " + bundleUri + "  to:" + saveBundlePath);
				downloadDic[bundlePath] = bundleFilesVersion[bundlePath];
				ClientPrefs.DOWNLOAD_VERSION_SETTING.MarkVerDirty();
				www2.Dispose();
				www2 = null;
				downloadCount++;
				downloadNow++;
				if (iSavePer >= autoSavePrefsSplitNumber && downloadCount >= iSavePer)
				{
					ClientPrefs.DOWNLOAD_VERSION_SETTING.SavePatchBundleVerPref();
					downloadCount = 0;
				}
				yield return Timing.WaitForOneFrame;
			}
			Log.Debug("下載時間:{0}", (Time.realtimeSinceStartup - downloadStartTime).ToString());
			ClientPrefs.DOWNLOAD_VERSION_SETTING.SavePatchBundleVerPref();
			ClientPrefs.DOWNLOAD_VERSION_SETTING.EverDownloadAllPatch = true;
			panelDownload.UpdateProgressBar(1f);
			yield return Timing.WaitForSeconds(1f);
		}
	}
}
