using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Defines;
using Game.Common;
using Game.Common.Setting;
using Game.Core.Asset;
using Game.Core.Common;
using UnityEngine;

namespace Game.Utility
{
	public static class AssetIntUtil
	{
		private static readonly string _ASSET_DESIGN_TEXT = "design/dat/text.bytes";

		private static readonly string _ASSET_DESIGN_TEXT_FMT = "design/dat/text_{0}.bytes";

		private static readonly Regex _RX_DESIGN_TEXT_LANG = new Regex("text_(\\w+).bytes");

		private static readonly string _ASSET_DESIGN_AVGROLE = "design/dat/avg_role.bytes";

		private static readonly string _ASSET_DESIGN_AVGROLE_FMT = "design/dat/avg_role_{0}.bytes";

		private static readonly Regex _RX_DESIGN_AVGROLE_LANG = new Regex("avg_role_(\\w+).bytes");

		private static readonly string _ASSET_ATLAS_PATH = "ngui/atlases/ui_text/";

		private static readonly string _ASSET_ATLAS_PATH_FMT = "ngui/atlases/ui_text_{0}";

		private static readonly char[] _TRIM_CHARS = new char[1] { '/' };

		private static readonly E_Lang _DEFAULT = E_Lang.Cn;

		private static E_Lang _lang;

		private static List<string> _FQuickTextSpriteNames = null;

		private static UIAtlas _intMainTextAtlas = null;

		private static UIAtlas FIntMainTextAtlas
		{
			get
			{
				if (_intMainTextAtlas == null)
				{
					_intMainTextAtlas = BR.GAtlasMainText;
					if (_intMainTextAtlas != null)
					{
						List<UISpriteData> spriteList = _intMainTextAtlas.spriteList;
						if (_FQuickTextSpriteNames == null)
						{
							_FQuickTextSpriteNames = new List<string>(spriteList.Count);
						}
						for (int i = 0; i < spriteList.Count; i++)
						{
							UISpriteData uISpriteData = spriteList[i];
							_FQuickTextSpriteNames.Add(uISpriteData.name);
						}
					}
				}
				return _intMainTextAtlas;
			}
		}

		private static void OnLangChanged(SettingEvent e)
		{
			SettingChangedEventArgs settingChangedEventArgs = e.EventArgs as SettingChangedEventArgs;
			if (settingChangedEventArgs.Type == SettingType.LangSetting)
			{
				E_Lang lang = BR.Lang;
				if (_lang != lang)
				{
					_lang = lang;
				}
			}
		}

		private static UIAtlas ReplaceAtlas(string spriteName, UIAtlas defaultAtlas)
		{
			if (string.IsNullOrEmpty(spriteName))
			{
				return defaultAtlas;
			}
			if ((bool)defaultAtlas && defaultAtlas == FIntMainTextAtlas)
			{
				return defaultAtlas;
			}
			if (FIntMainTextAtlas != null && _FQuickTextSpriteNames.Contains(spriteName))
			{
				return FIntMainTextAtlas;
			}
			if (BR.GLangShowMissAtlasError)
			{
				if (defaultAtlas == null)
				{
					Debug.LogError("[AssetIntUtil.ReplaceAtlas] GAtlasMainText NOT found :" + spriteName);
				}
				else if (defaultAtlas.name.Equals("main_text", StringComparison.OrdinalIgnoreCase))
				{
					Debug.LogError("[AssetIntUtil.ReplaceAtlas] " + defaultAtlas.name + " NOT found :" + spriteName);
				}
			}
			return defaultAtlas;
		}

		public static bool CheckFileExist(AssetUri assetUri, bool isFromResources)
		{
			string text = assetUri?.Uri;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (isFromResources)
			{
				return true;
			}
			if (SingletonBase<AssetManager>.FInstanced == null || !SingletonBase<AssetManager>.FInstanced.IsBundleHolderLoaded)
			{
				return false;
			}
			return SingletonBase<AssetManager>.FInstanced.BundleHolder.HasMappingPath(text);
		}

		public static AssetUri ReplaceAssetUri(AssetUri assetUri)
		{
			E_Lang lang = BR.Lang;
			if (lang == _DEFAULT)
			{
				return assetUri;
			}
			AssetUri assetUri2 = null;
			string uri = assetUri.Uri;
			bool isFromResources = false;
			if (uri.IndexOf(_ASSET_ATLAS_PATH, StringComparison.OrdinalIgnoreCase) == 0)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(uri);
				string address = Path.GetDirectoryName(uri).Replace(_ASSET_ATLAS_PATH.Trim(_TRIM_CHARS), string.Format(_ASSET_ATLAS_PATH_FMT, lang.ToString().ToLower()));
				assetUri2 = new AssetUri(address, fileNameWithoutExtension, AssetType.PREFAB);
				isFromResources = true;
			}
			if (assetUri2 != null && !CheckFileExist(assetUri2, isFromResources))
			{
				assetUri2 = null;
			}
			return (assetUri2 != null) ? assetUri2 : assetUri;
		}

		public static string ReplaceAssetPath(string path)
		{
			E_Lang lang = BR.Lang;
			if (lang == _DEFAULT)
			{
				return path;
			}
			string text = null;
			if (path.EndsWith(_ASSET_DESIGN_TEXT, StringComparison.OrdinalIgnoreCase))
			{
				text = path.Replace(_ASSET_DESIGN_TEXT, string.Format(_ASSET_DESIGN_TEXT_FMT, lang.ToString().ToLower()));
			}
			else if (path.EndsWith(_ASSET_DESIGN_AVGROLE, StringComparison.OrdinalIgnoreCase))
			{
				text = path.Replace(_ASSET_DESIGN_AVGROLE, string.Format(_ASSET_DESIGN_AVGROLE_FMT, lang.ToString().ToLower()));
			}
			return (text == null) ? path : text;
		}

		public static void ResetUIReferences(GameObject ui)
		{
			if (ui == null)
			{
				return;
			}
			UISprite[] componentsInChildren = ui.GetComponentsInChildren<UISprite>(includeInactive: true);
			UIPopupList[] componentsInChildren2 = ui.GetComponentsInChildren<UIPopupList>(includeInactive: true);
			UILabel[] componentsInChildren3 = ui.GetComponentsInChildren<UILabel>(includeInactive: true);
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				UISprite uISprite = null;
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					uISprite = componentsInChildren[i];
					if (!string.IsNullOrEmpty(uISprite.name))
					{
						uISprite.atlas = ReplaceAtlas(uISprite.spriteName, uISprite.atlas);
					}
				}
			}
			if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
			{
				UIPopupList uIPopupList = null;
				UIAtlas uIAtlas = null;
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					uIPopupList = componentsInChildren2[j];
					if (uIPopupList.items.Count == 0)
					{
						continue;
					}
					uIAtlas = uIPopupList.atlas;
					for (int k = 0; k < uIPopupList.items.Count; k++)
					{
						uIPopupList.atlas = ReplaceAtlas(uIPopupList.items[k], uIPopupList.atlas);
						if (uIPopupList.atlas != uIAtlas)
						{
							break;
						}
					}
				}
			}
			if (componentsInChildren3 != null && componentsInChildren3.Length > 0)
			{
				for (int l = 0; l < componentsInChildren3.Length; l++)
				{
					componentsInChildren3[l].font = BR.GDefaultFont;
				}
			}
		}

		public static void EventListen(bool listener)
		{
			if (listener)
			{
				ClientPrefs.LANG_SETTING.Event.AddNotExistListener(0, OnLangChanged);
			}
			else
			{
				ClientPrefs.LANG_SETTING.Event.RemoveExistListener(0, OnLangChanged);
			}
		}
	}
}
