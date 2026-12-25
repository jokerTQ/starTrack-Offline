using System;
using System.Collections.Generic;
using System.Text;
using Game.Common.Setting;
using Game.Utility;
using UnityEngine;

namespace Game.Res.Common
{
	public sealed class DownloadVersionSetting : SettingBase
	{
		public enum AllowDownloadHighModelSetting
		{
			NotSet,
			Allow,
			NotAllowed
		}

		public enum SystemSwitchHighModelSetting
		{
			NotSet,
			Open,
			Close
		}

		public const string KEY_STREAMING_BUNDLE_VER = "DVStreamingBundleVer";

		public const string KEY_DOWNLOAD_BUNDLE_VER = "DVPersistentBundleVer";

		public const string KEY_PASS_NEWBIE_BATTLE = "DVPassNewbieBattle";

		public const string KEY_EVER_DOWNLOAD_ALL_PATCH = "DVEverDownloadAllPatch";

		public const string KEY_HOLDER_VERSION = "DVHolderVersion";

		public const string KEY_ALLOW_DOWNLOAD_HIGH_MODEL_CHARACTER = "DVAllowDownloadHighModelCharacter";

		public const string KEY_SYSTEM_SWITCH_HIGH_MODEL = "DVSystemSwitchHighModel";

		private const int c_dn_ver_pref_save_ver = 1;

		private const string c_split_ver_key = ",,";

		private const string c_split_file_key = ";;";

		private bool _mbVerModified;

		private Dictionary<string, int> _tApkBundleVerMap;

		private Dictionary<string, int> _tPatchBundleVerMap;

		public bool PassNewbieBattle
		{
			get
			{
				return GetPassNewbieBattle("DVPassNewbieBattle");
			}
			set
			{
				SetPassNewbieBattle("DVPassNewbieBattle", value);
			}
		}

		public bool EverDownloadAllPatch
		{
			get
			{
				return GetEverDownloadAllPatch("DVEverDownloadAllPatch");
			}
			set
			{
				SetEverDownloadAllPatch("DVEverDownloadAllPatch", value);
			}
		}

		public int HolderVersion
		{
			get
			{
				return GetHolderVersion("DVHolderVersion");
			}
			set
			{
				SetHolderVersion("DVHolderVersion", value);
			}
		}

		public AllowDownloadHighModelSetting AllowDownloadHighModelCharacter
		{
			get
			{
				return GetAllowDownloadHighModelCharacter("DVAllowDownloadHighModelCharacter");
			}
			set
			{
				SetAllowDownloadHighModelCharacter("DVAllowDownloadHighModelCharacter", value);
			}
		}

		public SystemSwitchHighModelSetting SystemSwitchHighModel
		{
			get
			{
				return GetSystemSwitchHighModel("DVSystemSwitchHighModel");
			}
			set
			{
				SetSystemSwitchHighModel("DVSystemSwitchHighModel", value);
			}
		}

		public bool IsDownloadHighModel()
		{
			return AllowDownloadHighModelCharacter == AllowDownloadHighModelSetting.Allow;
		}

		public override SettingType GetSettingType()
		{
			return SettingType.DownloadVersionSetting;
		}

		private Dictionary<string, int> InitVersionMapFromPlayerPref(string strKey)
		{
			Dictionary<string, int> dictionary = null;
			string strText = GetBundleVerPrefStr(strKey);
			if (strText == null)
			{
				dictionary = new Dictionary<string, int>(0);
			}
			else
			{
				try
				{
					GlobalFunc.CutStrBeforeKey(ref strText, ";;");
					string[] array = strText.Split(new string[1] { ";;" }, StringSplitOptions.RemoveEmptyEntries);
					int result = 0;
					dictionary = new Dictionary<string, int>(array.Length);
					string text = null;
					for (int i = 0; i < array.Length; i++)
					{
						string strText2 = array[i];
						text = GlobalFunc.CutStrBeforeKey(ref strText2, ",,");
						if (!string.IsNullOrEmpty(text) && int.TryParse(strText2, out result))
						{
							dictionary.Add(text, result);
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("DownloadVersionSetting InitVersionMapFromPlayerPref ERROR: " + ex.Message);
				}
			}
			return dictionary;
		}

		private void SaveBundleVerPref(string strKey, Dictionary<string, int> tarMap, bool bForceDo = false)
		{
			if (!_mbVerModified && !bForceDo)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(1).Append(";;");
			if (tarMap != null && tarMap.Count > 0 && tarMap != null)
			{
				using (Dictionary<string, int>.Enumerator enumerator = tarMap.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!string.IsNullOrEmpty(enumerator.Current.Key))
						{
							stringBuilder.Append(enumerator.Current.Key);
							stringBuilder.Append(",,");
							stringBuilder.Append(enumerator.Current.Value);
							stringBuilder.Append(";;");
						}
					}
				}
			}
			SetBundleVerPrefStr(strKey, stringBuilder.ToString());
			PlayerPrefs.Save();
			_mbVerModified = false;
		}

		public Dictionary<string, int> GetApkBundleVerMap()
		{
			if (_tApkBundleVerMap == null)
			{
				_tApkBundleVerMap = InitVersionMapFromPlayerPref("DVStreamingBundleVer");
			}
			return _tApkBundleVerMap;
		}

		public Dictionary<string, int> GetPatchBundleVerMap()
		{
			if (_tPatchBundleVerMap == null)
			{
				_tPatchBundleVerMap = InitVersionMapFromPlayerPref("DVPersistentBundleVer");
			}
			return _tPatchBundleVerMap;
		}

		public void DoOverrideApkBundleVersion(Dictionary<string, int> tDict)
		{
			if (_tApkBundleVerMap != tDict)
			{
				if (_tApkBundleVerMap != null)
				{
					_tApkBundleVerMap.Clear();
				}
				_tApkBundleVerMap = tDict;
				MarkVerDirty();
				if (_tApkBundleVerMap == null || _tApkBundleVerMap.Count <= 0)
				{
					SetBundleVerPrefStr("DVStreamingBundleVer", string.Empty);
					return;
				}
			}
			SaveBundleVerPref("DVStreamingBundleVer", _tApkBundleVerMap);
		}

		public void MarkVerDirty()
		{
			if (!_mbVerModified)
			{
				_mbVerModified = true;
			}
		}

		public void SavePatchBundleVerPref()
		{
			SaveBundleVerPref("DVPersistentBundleVer", _tPatchBundleVerMap);
		}

		public void ClearPatchBundleVerPref()
		{
			SaveBundleVerPref("DVPersistentBundleVer", null, bForceDo: true);
		}

		public bool CheckIsApkBundleNewer(string strUri)
		{
			if (_tApkBundleVerMap == null || _tPatchBundleVerMap == null)
			{
				return true;
			}
			bool flag = false;
			int value = 0;
			_tPatchBundleVerMap.TryGetValue(strUri, out value);
			_tApkBundleVerMap.TryGetValue(strUri, out var value2);
			flag = value2 >= value;
			if (flag && BR.GDeveLog)
			{
				Debug.Log(strUri + "本地檔案比較新");
			}
			return flag;
		}

		public int GetFixedBundleVersion(string strUri)
		{
			int value = 0;
			int value2 = 0;
			if (_tPatchBundleVerMap != null && _tPatchBundleVerMap.Count > 0)
			{
				_tPatchBundleVerMap.TryGetValue(strUri, out value2);
			}
			if (_tApkBundleVerMap != null && _tApkBundleVerMap.Count > 0)
			{
				_tApkBundleVerMap.TryGetValue(strUri, out value);
			}
			return (value < value2) ? value2 : value;
		}

		private string GetBundleVerPrefStr(string k)
		{
			return (!HasKey(k)) ? null : GetStringValue(k);
		}

		private void SetBundleVerPrefStr(string k, string v)
		{
			SetStringValue(k, v, GetSettingType());
			_mbVerModified = true;
		}

		private bool GetPassNewbieBattle(string k)
		{
			return HasKey(k) && GetBoolValue(k);
		}

		private void SetPassNewbieBattle(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
			PlayerPrefs.Save();
		}

		private bool GetEverDownloadAllPatch(string k)
		{
			return HasKey(k) && GetBoolValue(k);
		}

		private void SetEverDownloadAllPatch(string k, bool v)
		{
			SetBoolValue(k, v, GetSettingType());
			PlayerPrefs.Save();
		}

		private int GetHolderVersion(string k)
		{
			return HasKey(k) ? GetIntValue(k) : 0;
		}

		private void SetHolderVersion(string k, int v)
		{
			SetIntValue(k, v, GetSettingType());
			PlayerPrefs.Save();
		}

		private AllowDownloadHighModelSetting GetAllowDownloadHighModelCharacter(string k)
		{
			return HasKey(k) ? ((AllowDownloadHighModelSetting)GetIntValue(k)) : AllowDownloadHighModelSetting.NotSet;
		}

		private void SetAllowDownloadHighModelCharacter(string k, AllowDownloadHighModelSetting v)
		{
			SetIntValue(k, (int)v, GetSettingType());
			PlayerPrefs.Save();
		}

		private SystemSwitchHighModelSetting GetSystemSwitchHighModel(string k)
		{
			return HasKey(k) ? ((SystemSwitchHighModelSetting)GetIntValue(k)) : SystemSwitchHighModelSetting.NotSet;
		}

		private void SetSystemSwitchHighModel(string k, SystemSwitchHighModelSetting v)
		{
			SetIntValue(k, (int)v, GetSettingType());
			PlayerPrefs.Save();
		}
	}
}
