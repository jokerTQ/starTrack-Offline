using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;
using Game.Core.Util;
using Game.Design;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasLoader : SingletonBase<AtlasLoader>
	{
		public delegate void CbNotify(UISprite uiSprite);

		private const int c_base2_idx = 0;

		private const int c_base3_idx = 1;

		private const int c_base_max = 2;

		private const int c_max_retry_fail = 3;

		private const float c_req_too_long_once_time = 300f;

		private static ArrayList s_base_atlas_names = new ArrayList(2) { "main_base2", "main_base3" };

		private UIAtlas[] _mBaseAtlas = new UIAtlas[2];

		private Dictionary<string, int> _mtNoMoreNameMap;

		private Dictionary<int, int> _mtNoMoreSpriteIdMap;

		private Dictionary<UIAtlas, List<Component>> _mtAtlasTrackList;

		public static UIAtlas GMainBase2
		{
			get
			{
				if (!SingletonBase<AtlasLoader>.FInstanced)
				{
					return null;
				}
				return SingletonBase<AtlasLoader>.FInstanced._mBaseAtlas[0];
			}
		}

		public static UIAtlas GMainBase3
		{
			get
			{
				if (!SingletonBase<AtlasLoader>.FInstanced)
				{
					return null;
				}
				return SingletonBase<AtlasLoader>.FInstanced._mBaseAtlas[1];
			}
		}

		public static bool IsBaseAtlasReady => (bool)SingletonBase<AtlasLoader>.FInstanced && (bool)SingletonBase<AtlasLoader>.FInstanced._mBaseAtlas[0] && (bool)SingletonBase<AtlasLoader>.FInstanced._mBaseAtlas[1];

		private void Start()
		{
			_mtNoMoreNameMap = new Dictionary<string, int>();
			_mtNoMoreSpriteIdMap = new Dictionary<int, int>();
			_mtAtlasTrackList = new Dictionary<UIAtlas, List<Component>>();
			TryCacheCommUIAtlas();
		}

		private void OnDestroy()
		{
			if (_mtAtlasTrackList != null)
			{
				_mtAtlasTrackList.Clear();
			}
			_mtAtlasTrackList = null;
			if (!BR.IsShuttingdown && _mBaseAtlas != null && _mBaseAtlas.Length > 0)
			{
				for (int i = 0; i < _mBaseAtlas.Length; i++)
				{
					if ((bool)_mBaseAtlas[i])
					{
						UnityEngine.Object.Destroy(_mBaseAtlas[i].gameObject);
					}
				}
			}
			_mBaseAtlas = null;
		}

		private void TryCacheCommUIAtlas()
		{
			if (!BR.IsInstallFirstPatched)
			{
				LoadResourceBase();
				return;
			}
			AtlasResSpecV2 atlasResSpecV = new AtlasResSpecV2();
			atlasResSpecV.DefaultUri = DefaultUris.Atlas;
			Timing.RunCoroutine(coLaunchCommUIAtlas(atlasResSpecV));
		}

		private void LoadResourceBase()
		{
			for (int i = 0; i < s_base_atlas_names.Count; i++)
			{
				string text = "PreAtlas/" + s_base_atlas_names[i];
				GameObject gameObject = Resources.Load<GameObject>(text);
				if (!gameObject)
				{
					Debug.LogError("[AtlasLoader.LoadResourceBase] " + text + " GameObject not exists!");
					continue;
				}
				UIAtlas component = gameObject.GetComponent<UIAtlas>();
				if ((bool)component)
				{
					_mBaseAtlas[i] = component;
					RecAtlasSprite(component, this, bMakeKey: true);
				}
			}
		}

		private ResOp<UnityEngine.Object> subCommAtlasOpAcq(AtlasResSpecV2 spec, string strTarName)
		{
			spec.SetPathToLoad("ui_commons/" + strTarName);
			return BR.GResMgr.Acquire<UnityEngine.Object>(spec, ResAcquireOptions.None, OnCommAtlasGet, new object[0]);
		}

		private IEnumerator<float> coLaunchCommUIAtlas(AtlasResSpecV2 spec)
		{
			ResOp<UnityEngine.Object> op1 = subCommAtlasOpAcq(spec, "main_base2");
			while (!op1.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			op1.Dispose();
			ResOp<UnityEngine.Object> op2 = subCommAtlasOpAcq(spec, "main_base3");
			while (!op2.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			op2.Dispose();
			spec.Dispose();
		}

		private void OnCommAtlasGet(UnityEngine.Object resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				return;
			}
			GameObject gameObject = resObj as GameObject;
			if (gameObject == null)
			{
				return;
			}
			UIAtlas component = gameObject.GetComponent<UIAtlas>();
			if (!(component == null))
			{
				if (component.name.Equals("main_base2", StringComparison.Ordinal))
				{
					_mBaseAtlas[0] = component;
					RecAtlasSprite(component, this, bMakeKey: true);
				}
				if (component.name.Equals("main_base3", StringComparison.Ordinal))
				{
					_mBaseAtlas[1] = component;
					RecAtlasSprite(component, this, bMakeKey: true);
				}
			}
		}

		private UIAtlas ResObjToAtlas(UnityEngine.Object resObj)
		{
			GameObject gameObject = null;
			if (resObj is GameObject)
			{
				gameObject = resObj as GameObject;
			}
			else if (resObj is Component)
			{
				gameObject = (resObj as Component).gameObject;
			}
			if (!gameObject)
			{
				return null;
			}
			return gameObject.GetComponent<UIAtlas>();
		}

		public void OpenAtlasRefRec(UnityEngine.Object resObj)
		{
			if ((bool)resObj && _mtAtlasTrackList != null)
			{
				UIAtlas uIAtlas = ResObjToAtlas(resObj);
				if ((bool)uIAtlas && !_mtAtlasTrackList.ContainsKey(uIAtlas))
				{
					_mtAtlasTrackList[uIAtlas] = new List<Component>(1);
				}
			}
		}

		public void CloseAtlasRefRec(UnityEngine.Object resObj)
		{
			if (!resObj || _mtAtlasTrackList == null)
			{
				return;
			}
			try
			{
				UIAtlas uIAtlas = ResObjToAtlas(resObj);
				if ((bool)uIAtlas && _mtAtlasTrackList.ContainsKey(uIAtlas))
				{
					_mtAtlasTrackList[uIAtlas].Clear();
					_mtAtlasTrackList.Remove(uIAtlas);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace);
			}
		}

		public void RecAtlasSprite(UIAtlas cAtlas, Component cComp, bool bMakeKey = false)
		{
			if (!cAtlas || !cComp)
			{
				return;
			}
			if (!_mtAtlasTrackList.ContainsKey(cAtlas))
			{
				if (!bMakeKey)
				{
					return;
				}
				_mtAtlasTrackList[cAtlas] = new List<Component>(1);
			}
			List<Component> list = _mtAtlasTrackList[cAtlas];
			if (!list.Contains(cComp))
			{
				list.Add(cComp);
			}
		}

		public bool CheckAtlasReferences(UnityEngine.Object resObj)
		{
			if (!resObj)
			{
				return false;
			}
			UIAtlas uIAtlas = ResObjToAtlas(resObj);
			if (!uIAtlas)
			{
				return false;
			}
			if (_mtAtlasTrackList == null)
			{
				return false;
			}
			if (!_mtAtlasTrackList.ContainsKey(uIAtlas))
			{
				return false;
			}
			List<Component> list = _mtAtlasTrackList[uIAtlas];
			if (list == null || list.Count <= 0)
			{
				return false;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (!list[num] || !list[num].gameObject)
				{
					list.RemoveAt(num);
				}
			}
			return list.Count > 0;
		}

		public bool CheckLoaded(int spriteRowID, UISprite uiSprite, LoadAtlasOptions option, int maxHeight)
		{
			if (!uiSprite || !uiSprite.atlas)
			{
				return false;
			}
			if (!RTDesignUtil.SpriteForm.HasRow(spriteRowID))
			{
				uiSprite.spriteName = string.Empty;
				Log.Warn("RTDesignUtil.SpriteForm.HasRow = false. ID : " + spriteRowID);
				return true;
			}
			R_DesignSpriteRow row = RTDesignUtil.SpriteForm.GetRow(spriteRowID);
			return CheckLoaded(row.Atlas, row.Sprite, uiSprite, option, maxHeight);
		}

		private static void subCheckSpriteName(UISprite cSp, string strTargetSpriteName, LoadAtlasOptions eOption, int iMaxHeight)
		{
			cSp.spriteName = strTargetSpriteName;
			AtlasArgsHandler.SetPixelPerfect(eOption, iMaxHeight, cSp);
		}

		private bool CheckLoaded(string atlasPath, string spriteName, UISprite uiSprite, LoadAtlasOptions option, int maxHeight)
		{
			if (!uiSprite)
			{
				return false;
			}
			string[] array = atlasPath.Split('/', '\\');
			string text = array[array.Length - 1];
			if (BR.GAtlasMainText != null && BR.GAtlasMainText.GetSprite(spriteName) != null)
			{
				if (uiSprite.atlas != BR.GAtlasMainText)
				{
					uiSprite.atlas = BR.GAtlasMainText;
				}
				RecAtlasSprite(uiSprite.atlas, uiSprite);
				subCheckSpriteName(uiSprite, spriteName, option, maxHeight);
				return true;
			}
			if (s_base_atlas_names.Contains(text))
			{
				string text2 = null;
				for (int i = 0; i < 2; i++)
				{
					text2 = s_base_atlas_names[i].ToString();
					if (string.Equals(text, text2, StringComparison.Ordinal) && (bool)_mBaseAtlas[i])
					{
						if (_mBaseAtlas[i].GetSprite(spriteName) != null)
						{
							uiSprite.atlas = _mBaseAtlas[i];
							if (!string.Equals(uiSprite.spriteName, spriteName, StringComparison.Ordinal))
							{
								uiSprite.spriteName = spriteName;
								AtlasArgsHandler.SetPixelPerfect(option, maxHeight, uiSprite);
							}
							return true;
						}
						break;
					}
				}
			}
			if ((bool)uiSprite.atlas && text.Equals(uiSprite.atlas.name))
			{
				if (!string.Equals(uiSprite.spriteName, spriteName, StringComparison.Ordinal))
				{
					uiSprite.spriteName = spriteName;
					AtlasArgsHandler.SetPixelPerfect(option, maxHeight, uiSprite);
				}
				return true;
			}
			for (int j = 0; j < 2; j++)
			{
				if ((bool)_mBaseAtlas[j] && _mBaseAtlas[j].GetSprite(spriteName) != null)
				{
					uiSprite.atlas = _mBaseAtlas[j];
					if (!string.Equals(uiSprite.spriteName, spriteName, StringComparison.Ordinal))
					{
						uiSprite.spriteName = spriteName;
						AtlasArgsHandler.SetPixelPerfect(option, maxHeight, uiSprite);
					}
					return true;
				}
			}
			return false;
		}

		internal void LoadAtlas(AtlasArgs atlasArgs, string[] searchPathes = null)
		{
			int value = 0;
			if ((!string.IsNullOrEmpty(atlasArgs.spriteName) && _mtNoMoreNameMap != null && _mtNoMoreNameMap.TryGetValue(atlasArgs.spriteName, out value) && value > 3) || (atlasArgs.spriteRowID > 0 && _mtNoMoreSpriteIdMap != null && _mtNoMoreSpriteIdMap.TryGetValue(atlasArgs.spriteRowID, out value) && value > 3))
			{
				return;
			}
			if (BitwiseFlagHelper.HasFlag((int)atlasArgs.loadOption, 2) && atlasArgs.uiSprite != null)
			{
				if (!string.IsNullOrEmpty(atlasArgs.uiSprite.spriteName))
				{
					atlasArgs.uiSprite.spriteName = null;
				}
				atlasArgs.uiSprite.gameObject.SetGoActive(bActive: true);
			}
			if (atlasArgs.spriteRowID != 0)
			{
				if (CheckLoaded(atlasArgs.spriteRowID, atlasArgs.uiSprite, atlasArgs.loadOption, atlasArgs.maxHeight))
				{
					if (atlasArgs.cbNotifyFinish != null)
					{
						atlasArgs.cbNotifyFinish(atlasArgs.uiSprite);
					}
					return;
				}
			}
			else if (!string.IsNullOrEmpty(atlasArgs.pathWithFileName) && !string.IsNullOrEmpty(atlasArgs.spriteName) && CheckLoaded(atlasArgs.pathWithFileName, atlasArgs.spriteName, atlasArgs.uiSprite, atlasArgs.loadOption, atlasArgs.maxHeight))
			{
				if (atlasArgs.cbNotifyFinish != null)
				{
					atlasArgs.cbNotifyFinish(atlasArgs.uiSprite);
				}
				return;
			}
			AtlasArgsHandler atlasArgsHandler = AtlasArgsHandler.Create(atlasArgs);
			if (searchPathes == null)
			{
				atlasArgsHandler.SetSearchPathBySpriteRowID();
			}
			else
			{
				atlasArgsHandler.SearchPathes = searchPathes;
			}
			Timing.RunCoroutine(WaitForSearchingAtlas(atlasArgsHandler));
		}

		private IEnumerator<float> WaitForSearchingAtlas(AtlasArgsHandler atlasArgsHandler)
		{
			try
			{
				CbNotify cbNotifyFail = atlasArgsHandler.Args.cbNotifyFail;
				for (int j = 0; j < atlasArgsHandler.SearchPathes.Length; j++)
				{
					string atlasPath = atlasArgsHandler.GetNextAtlasSearchPath();
					if (string.IsNullOrEmpty(atlasPath))
					{
						cbNotifyFail?.Invoke(atlasArgsHandler.Args.uiSprite);
						yield break;
					}
					atlasArgsHandler.LoadedUIAtlas = null;
					atlasArgsHandler.Spec.SetPathToLoad(atlasPath);
					ResOp<UnityEngine.Object> op = BR.GResMgr.Acquire<UnityEngine.Object>(atlasArgsHandler.Spec, ResAcquireOptions.None, CbAcquireFinished, new object[1] { atlasArgsHandler });
					float timer = 0f;
					while (!op.IsDone)
					{
						timer += Time.deltaTime;
						if (timer > 300f)
						{
							Log.Warn("wait too long to download atlas. atlas : " + atlasPath);
							cbNotifyFail?.Invoke(atlasArgsHandler.Args.uiSprite);
							yield break;
						}
						yield return Timing.WaitForOneFrame;
					}
					if (atlasArgsHandler.CheckAtlas())
					{
						yield break;
					}
				}
				cbNotifyFail?.Invoke(atlasArgsHandler.Args.uiSprite);
				if (atlasArgsHandler.Args.spriteRowID > 0)
				{
					if (_mtNoMoreSpriteIdMap.ContainsKey(atlasArgsHandler.Args.spriteRowID))
					{
						Dictionary<int, int> mtNoMoreSpriteIdMap;
						Dictionary<int, int> dictionary = (mtNoMoreSpriteIdMap = _mtNoMoreSpriteIdMap);
						int spriteRowID;
						int key = (spriteRowID = atlasArgsHandler.Args.spriteRowID);
						spriteRowID = mtNoMoreSpriteIdMap[spriteRowID];
						dictionary[key] = spriteRowID + 1;
					}
					else
					{
						_mtNoMoreSpriteIdMap[atlasArgsHandler.Args.spriteRowID] = 1;
					}
				}
				if (!string.IsNullOrEmpty(atlasArgsHandler.Args.spriteName))
				{
					if (_mtNoMoreNameMap.ContainsKey(atlasArgsHandler.Args.spriteName))
					{
						Dictionary<string, int> mtNoMoreNameMap;
						Dictionary<string, int> dictionary2 = (mtNoMoreNameMap = _mtNoMoreNameMap);
						string spriteName;
						string key2 = (spriteName = atlasArgsHandler.Args.spriteName);
						int spriteRowID = mtNoMoreNameMap[spriteName];
						dictionary2[key2] = spriteRowID + 1;
					}
					else
					{
						_mtNoMoreNameMap[atlasArgsHandler.Args.spriteName] = 1;
					}
				}
				string strLog = $"找不到 spriteName {atlasArgsHandler.Args.spriteName} 的atlas! spriteRowID : {atlasArgsHandler.Args.spriteRowID}";
				if (atlasArgsHandler.SearchPathes.Length > 0)
				{
					strLog += " 搜尋路徑: ";
					for (int i = 0; i < atlasArgsHandler.SearchPathes.Length; i++)
					{
						strLog += atlasArgsHandler.SearchPathes[i];
						if (i < atlasArgsHandler.SearchPathes.Length - 1)
						{
							strLog += ",";
						}
					}
				}
				Log.Warn(strLog);
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(atlasArgsHandler);
			}
		}

		private void CbAcquireFinished<Object>(Object resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Log.Warn(resException.Message + " in AtlasLoader");
				return;
			}
			if (args.Length != 1)
			{
				Log.Warn("args.Length != 1 in AtlasLoader");
				return;
			}
			GameObject gameObject = resObj as GameObject;
			if (gameObject == null)
			{
				if (resObj == null)
				{
					Log.Warn("resObj == null in AtlasLoader");
				}
				else
				{
					Log.Warn("atlasObj == null in AtlasLoader");
				}
				return;
			}
			UIAtlas component = gameObject.GetComponent<UIAtlas>();
			if (component == null)
			{
				Log.Warn("uiAtlas == null in AtlasLoader " + gameObject.name);
				return;
			}
			AtlasArgsHandler atlasArgsHandler = args[0] as AtlasArgsHandler;
			if (atlasArgsHandler == null)
			{
				Log.Warn("argsHandler == null in AtlasLoader " + gameObject.name);
			}
			else
			{
				atlasArgsHandler.LoadedUIAtlas = component;
			}
		}
	}
}
