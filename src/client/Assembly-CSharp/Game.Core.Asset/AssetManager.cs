using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Defines;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Util;
using Game.Gui.Panel;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Asset
{
	public sealed class AssetManager : SingletonBase<AssetManager>
	{
		[Serializable]
		public sealed class CacheAuthorization
		{
			[SerializeField]
			private string _name = string.Empty;

			[SerializeField]
			private string _domain = string.Empty;

			[SerializeField]
			private long _size;

			[SerializeField]
			private int _expiration;

			[SerializeField]
			private string _signature = string.Empty;

			public string Name
			{
				get
				{
					return _name;
				}
				set
				{
					_name = value;
				}
			}

			public string Domain
			{
				get
				{
					return _domain;
				}
				set
				{
					_domain = value;
				}
			}

			public long Size
			{
				get
				{
					return _size;
				}
				set
				{
					_size = value;
				}
			}

			public int Expiration
			{
				get
				{
					return _expiration;
				}
				set
				{
					_expiration = value;
				}
			}

			public string Signature
			{
				get
				{
					return _signature;
				}
				set
				{
					_signature = value;
				}
			}
		}

		public delegate void CbLoad(AssetData assetData, ExceptionBase assetException, params object[] args);

		private const string c_holder_tail_path = "holder/assetbundleHolder.unity3d";

		private const int c_base_max_redownload_count = 5;

		private static FStrCheckDeleg _checkBundleFromFunc;

		private static FStrProcOfInt _getBundleVerFunc;

		private HashSet<AssetLoader> _loaders;

		private HashSet<AssetLoader> _loadersOnHandling;

		private Queue<AssetOp> _requestsOnPending;

		private Dictionary<string, List<AssetOp>> _requestsOnHandling;

		private AssetRefCache _cache;

		private bool _bundleCacheEnabled = true;

		private CacheAuthorization _bundleCacheAuthorization;

		private string _bundlehost;

		private ConfigPatch _config;

		private int MAX_DOWNLOAD_COUNT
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

		public bool BundleCacheEnabled
		{
			get
			{
				return _bundleCacheEnabled && Caching.enabled;
			}
			set
			{
				_bundleCacheEnabled = value;
			}
		}

		public CacheAuthorization BundleCacheAuthoritation
		{
			get
			{
				return _bundleCacheAuthorization;
			}
			set
			{
				_bundleCacheAuthorization = value;
			}
		}

		public string BundleHost
		{
			get
			{
				return _bundlehost;
			}
			set
			{
				setbundlehost(value);
			}
		}

		internal bool IsDownloadAllPatch
		{
			get
			{
				if (!_config)
				{
					if ((bool)BR.GCfgMgr)
					{
						_config = BR.GCfgMgr.GetConfig<ConfigPatch>();
					}
					if (!_config)
					{
						return false;
					}
				}
				return _config.DownloadAllPatch;
			}
		}

		public AssetBundleHolder BundleHolder { get; private set; }

		public bool IsBundleHolderLoaded => BundleHolder != null;

		public Exception LoadHolderError { get; private set; }

		private void setbundlehost(string strhost)
		{
			_bundlehost = strhost;
		}

		public static void RegBundleVerFromCheckFun(FStrCheckDeleg funcChkNew, FStrProcOfInt funcGetVer)
		{
			if (_checkBundleFromFunc != funcChkNew)
			{
				_checkBundleFromFunc = funcChkNew;
			}
			if (_getBundleVerFunc != funcGetVer)
			{
				_getBundleVerFunc = funcGetVer;
			}
		}

		public static void ClearStaticRef()
		{
			_checkBundleFromFunc = null;
			_getBundleVerFunc = null;
		}

		public static string toFullBundleUri(string strAssetUri, AssetBundleHolder existsholder = null)
		{
			if (string.IsNullOrEmpty(strAssetUri))
			{
				return strAssetUri;
			}
			if (GameRuntime.IsShuttingDown)
			{
				return string.Empty;
			}
			if (!SingletonBase<AssetManager>.FInstanced)
			{
				if (!BR.IsInGame)
				{
					Debug.LogWarning(strAssetUri + " AssetManager NOT instanced.");
				}
				return string.Empty;
			}
			if (!existsholder)
			{
				if (!SingletonBase<AssetManager>.FInstanced.IsBundleHolderLoaded)
				{
					if (!BR.IsInGame)
					{
						Debug.Log(strAssetUri + " AssetManager holder NOT loaded");
					}
					return string.Empty;
				}
				existsholder = SingletonBase<AssetManager>.FInstanced.BundleHolder;
			}
			string mappingPath = existsholder.GetMappingPath(strAssetUri);
			if (string.IsNullOrEmpty(mappingPath))
			{
				Debug.LogWarning(strAssetUri + " has NO bundle path");
				return string.Empty;
			}
			int version = UriToFinalSavedBundleVersion(strAssetUri, existsholder);
			string bundleNameWithVersion = AssetUtil.GetBundleNameWithVersion(mappingPath, version);
			if (!SingletonBase<AssetManager>.FInstanced.IsDownloadAllPatch)
			{
				return GlobalFunc.CombineStr(SingletonBase<AssetManager>.FInstanced.BundleHost, bundleNameWithVersion);
			}
			string path = Application.persistentDataPath + "/" + bundleNameWithVersion;
			if (!BR.IsDownloadAllPatchInited && !File.Exists(path))
			{
				if (Application.platform == RuntimePlatform.Android)
				{
					return Application.streamingAssetsPath + "/" + bundleNameWithVersion;
				}
				return "file:///" + Application.streamingAssetsPath + "/" + bundleNameWithVersion;
			}
			if (!File.Exists(path) || IsStreamingNewer(mappingPath))
			{
				if (Application.platform == RuntimePlatform.Android)
				{
					return Application.streamingAssetsPath + "/" + bundleNameWithVersion;
				}
				return "file:///" + Application.streamingAssetsPath + "/" + bundleNameWithVersion;
			}
			path = Application.persistentDataPath + "/" + bundleNameWithVersion;
			if (!File.Exists(path) && !BR.IsDownloadAllPatchInited)
			{
				return SingletonBase<AssetManager>.FInstanced.BundleHost + bundleNameWithVersion;
			}
			return "file:///" + path;
		}

		public static bool HasBundleUrl(AssetUri uri)
		{
			return HasBundleUrl(uri.Uri);
		}

		public static bool HasBundleUrl(string strAssetUri, AssetBundleHolder existsHolder = null)
		{
			if (string.IsNullOrEmpty(strAssetUri))
			{
				return false;
			}
			if (GameRuntime.IsShuttingDown)
			{
				return false;
			}
			if (existsHolder == null && (!SingletonBase<AssetManager>.FInstanced || string.IsNullOrEmpty(SingletonBase<AssetManager>.FInstanced.BundleHost) || !SingletonBase<AssetManager>.FInstanced.IsBundleHolderLoaded))
			{
				return false;
			}
			if (existsHolder != null)
			{
				return existsHolder.HasMappingPath(strAssetUri);
			}
			return SingletonBase<AssetManager>.FInstanced.BundleHolder.HasMappingPath(strAssetUri);
		}

		private static int UriToFinalSavedBundleVersion(string strAssetUri, AssetBundleHolder existsHolder = null)
		{
			if (!HasBundleUrl(strAssetUri, existsHolder))
			{
				return 0;
			}
			if (existsHolder == null)
			{
				existsHolder = ((!SingletonBase<AssetManager>.FInstanced) ? null : SingletonBase<AssetManager>.FInstanced.BundleHolder);
				if (existsHolder == null)
				{
					return 0;
				}
			}
			string mappingPath = existsHolder.GetMappingPath(strAssetUri);
			if (string.IsNullOrEmpty(mappingPath))
			{
				return 0;
			}
			if (!BR.IsDownloadAllPatchInited)
			{
				int value = 0;
				Dictionary<string, int> patchBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetPatchBundleVerMap();
				if (patchBundleVerMap != null && patchBundleVerMap.Count > 0 && patchBundleVerMap.TryGetValue(mappingPath, out value))
				{
					return value;
				}
				patchBundleVerMap = ClientPrefs.DOWNLOAD_VERSION_SETTING.GetApkBundleVerMap();
				if (patchBundleVerMap.TryGetValue(mappingPath, out value))
				{
					return value;
				}
			}
			if (_getBundleVerFunc != null)
			{
				return _getBundleVerFunc(mappingPath);
			}
			return existsHolder.GetBundleVersion(mappingPath);
		}

		public IEnumerator<float> DownloadAndLoadBundleHolder()
		{
			return DownloadAndLoadBundleHolderInternal(null);
		}

		public IEnumerator<float> LoadBundleHolder()
		{
			return LoadBundleHolderInternal();
		}

		public AssetOp Load(AssetUri uri)
		{
			return LoadInternal(uri, null);
		}

		public void Load(AssetUri uri, CbLoad cb, params object[] args)
		{
			LoadInternal(uri, cb, args);
		}

		public object GetAssetFromCache(string uri)
		{
			return (!_cache.Has(uri)) ? null : _cache.Get(uri);
		}

		public void IncreaseAssetRefCount(string uri)
		{
			if (_cache.Has(uri))
			{
				_cache.IncreaseRefCount(uri);
			}
		}

		public void DecreaseAssetRefCount(string uri)
		{
			if (_cache != null && _cache.Has(uri))
			{
				_cache.DecreaseRefCount(uri);
			}
		}

		public void UnloadCache(string uri)
		{
			if (_cache.Has(uri))
			{
				_cache.Uncache(uri);
			}
		}

		public AsyncOperation UnloadUnusedAssets(bool enforeUnload = false)
		{
			_cache.Clear(enforeUnload);
			return Resources.UnloadUnusedAssets();
		}

		private void Awake()
		{
			InitLoaders();
			_requestsOnPending = new Queue<AssetOp>();
			_requestsOnHandling = new Dictionary<string, List<AssetOp>>();
			_cache = new AssetRefCache();
			BundleHost = null;
			BundleHolder = null;
			LoadHolderError = null;
		}

		private void Update()
		{
			HandleRequests();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (_loaders != null)
				{
					_loaders.Clear();
				}
				if (_loadersOnHandling != null)
				{
					_loadersOnHandling.Clear();
				}
				if (_requestsOnPending != null)
				{
					_requestsOnPending.Clear();
				}
				if (_requestsOnHandling != null)
				{
					_requestsOnHandling.Clear();
				}
				if (_cache != null)
				{
					_cache.Clear();
				}
				BundleHost = null;
				BundleHolder = null;
			}
		}

		private static bool IsStreamingNewer(string strUri)
		{
			if (_checkBundleFromFunc == null)
			{
				return false;
			}
			return _checkBundleFromFunc(strUri);
		}

		private void InitLoaders()
		{
			AssetLoader.ClearBundleLocks();
			_loaders = new HashSet<AssetLoader>();
			for (int i = 0; i < 5; i++)
			{
				AssetLoader assetLoader = GameObjectUtil.CreateAndAddComponent<AssetLoader>();
				assetLoader.name = GlobalFunc.CombineStr(assetLoader.name, i.ToString());
				assetLoader.OnAssetLoaderDone = OnAssetLoaded;
				base.transform.AddChild(assetLoader.transform, resetLocal: true);
				_loaders.Add(assetLoader);
			}
			_loadersOnHandling = new HashSet<AssetLoader>();
		}

		private AssetLoader GetAvailableLoader()
		{
			return _loaders.FirstOrDefault();
		}

		private IEnumerator<float> DownloadAndLoadBundleHolderInternal(CbLoad cb, params object[] args)
		{
			if (string.IsNullOrEmpty(BundleHost))
			{
				BR.GSceneMgr.ShowConfirmMsg("Bundle host is empty", null);
				throw new AssetException(1);
			}
			string bundleUri = string.Format("{0}{1}?v={2}", BundleHost, "holder/assetbundleHolder.unity3d", (int)EpochTime.Current);
			string error2 = string.Empty;
			string errStr = string.Empty;
			bool bComplete = false;
			WWW www2 = null;
			for (int _downloadCount = 0; _downloadCount < MAX_DOWNLOAD_COUNT; _downloadCount++)
			{
				PanelSysMsgUtil.CheckAndShowInternetOnce();
				while (BR.GIsInternetNotReachable)
				{
					yield return Timing.WaitForSeconds(1f);
				}
				www2 = new WWW(bundleUri);
				while (!www2.isDone)
				{
					yield return Timing.WaitForOneFrame;
				}
				error2 = ((!string.IsNullOrEmpty(www2.text)) ? www2.error : "www holder is empty");
				if (string.IsNullOrEmpty(error2))
				{
					bComplete = true;
					break;
				}
				errStr = string.Format("{1} LoadBundleHolderInternal error : {0}", bundleUri, error2);
				Debug.LogError(errStr);
				yield return Timing.WaitForOneFrame;
				if (_downloadCount + 1 < MAX_DOWNLOAD_COUNT)
				{
					if (MAX_DOWNLOAD_COUNT != 5 && (_downloadCount + 1) % 5 == 0 && BR.GPatchConfig.TrySwitchPatchLine())
					{
						bundleUri = string.Format("{0}{1}?v={2}", BundleHost, "holder/assetbundleHolder.unity3d", (int)EpochTime.Current);
					}
					www2.Dispose();
					www2 = null;
					Log.Info("retry download holder:" + _downloadCount);
				}
			}
			if (!bComplete)
			{
				SingletonBase<PanelSysMsgUtil>.Instance.ShowConfirmMsgAndReturnInit(SysMsgString.NetworkNotReachable);
				LoadHolderError = new Exception(errStr);
				yield break;
			}
			byte[] holderData = www2.bytes;
			string saveHolderPath = string.Format("{0}/{1}", Application.persistentDataPath, "holder/assetbundleHolder.unity3d");
			if (!Directory.Exists(Path.GetDirectoryName(saveHolderPath)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(saveHolderPath));
			}
			File.WriteAllBytes(saveHolderPath, holderData);
			www2.Dispose();
			www2 = null;
			IEnumerator<float> enumerator1 = LoadBundleHolderInternal();
			while (enumerator1.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		private IEnumerator<float> LoadBundleHolderInternal()
		{
			if (string.IsNullOrEmpty(BundleHost))
			{
				BR.GSceneMgr.ShowConfirmMsg("Bundle host is empty", null);
				throw new AssetException(1);
			}
			string holderAssetBundlePath = "holder/assetbundleHolder.unity3d";
			string saveHolderPath = $"{Application.persistentDataPath}/{holderAssetBundlePath}";
			string error3 = string.Empty;
			string errStr2 = string.Empty;
			string newHolderPath = string.Format("{0}{1}", "file:///", saveHolderPath);
			WWW downloadObj2 = new WWW(newHolderPath);
			while (!downloadObj2.isDone && string.IsNullOrEmpty(downloadObj2.error))
			{
				if (BR.GIsInternetNotReachable)
				{
					error3 = "Internet not reachable";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			error3 = ((!string.IsNullOrEmpty(error3)) ? error3 : downloadObj2.error);
			error3 = ((!string.IsNullOrEmpty(error3) || !(downloadObj2.assetBundle == null)) ? error3 : "Bundle is null");
			if (!string.IsNullOrEmpty(error3))
			{
				errStr2 = $"Www get local holder Fail err:{error3}";
				Debug.LogError(errStr2);
				throw new Exception(errStr2);
			}
			BundleHolder = (AssetBundleHolder)downloadObj2.assetBundle.Load("assetbundleHolder", AssetType.SCRIPTABLE_OBJECT);
			downloadObj2.assetBundle.Unload(unloadAllLoadedObjects: false);
			downloadObj2.Dispose();
			downloadObj2 = null;
			BR.OnCompleteAssetBundleHolder();
		}

		private AssetOp LoadInternal(AssetUri uri, CbLoad cb, params object[] args)
		{
			return AppendRequest(uri, BundleHost, BundleHolder, cb, args);
		}

		private AssetBundleHolder CreateDummyHolderForLoadingHolder(AssetUri uri)
		{
			AssetBundleHolder assetBundleHolder = ScriptableObject.CreateInstance<AssetBundleHolder>();
			string text = GlobalFunc.CombineStr(uri.Address, "/", uri.FileName, ".unity3d");
			assetBundleHolder.MappingPathSerializeDic.Add(uri.ToString(), text);
			AssetBundleInfo value = new AssetBundleInfo((int)EpochTime.Current);
			assetBundleHolder.AssetBundleVersionSerializeDic.Add(text, value);
			return assetBundleHolder;
		}

		private AssetOp AppendRequest(AssetUri uri, string bundleHost, AssetBundleHolder bundleHolder, CbLoad cb, params object[] args)
		{
			AssetOp assetOp = BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<AssetOp>(0f, new object[3] { uri, cb, args });
			assetOp.BundleHost = bundleHost;
			assetOp.BundleHolder = bundleHolder;
			assetOp.WarningThreshold = 60f;
			_requestsOnPending.Enqueue(assetOp);
			return assetOp;
		}

		private void HandleRequests()
		{
			int num = 0;
			while (num++ < 10 && _requestsOnPending.Count != 0)
			{
				AssetOp op = _requestsOnPending.First();
				if (HandleRequest(op))
				{
					_requestsOnPending.Dequeue();
				}
			}
		}

		private bool HandleRequest(AssetOp op)
		{
			BR.gMemStart("AssetManager.HandleRequest " + op.AssetUri.ToString());
			try
			{
				if (op.IsDone)
				{
					return true;
				}
				string uri = op.AssetUri.Uri;
				List<AssetOp> value = null;
				if (_requestsOnHandling.TryGetValue(uri, out value))
				{
					value.Add(op);
					return true;
				}
				object assetFromCache = GetAssetFromCache(uri);
				if (assetFromCache != null)
				{
					op.Done(assetFromCache, null);
					return true;
				}
				AssetLoader availableLoader = GetAvailableLoader();
				if (availableLoader != null)
				{
					_requestsOnHandling[uri] = new List<AssetOp> { op };
					_loaders.Remove(availableLoader);
					_loadersOnHandling.Add(availableLoader);
					availableLoader.BundleCacheEnabled = BundleCacheEnabled;
					availableLoader.LoadFromOperation(op);
					return true;
				}
				return false;
			}
			finally
			{
				BR.gMemStop("AssetManager.HandleRequest " + op.AssetUri.ToString());
			}
		}

		private void OnAssetLoaded(AssetLoader loader, AssetOp op, AssetLoader.AssetLoadResult result)
		{
			string uri = op.AssetUri.Uri;
			if (result.assetObj != null && !result.isDefaultAsset)
			{
				_cache.Cache(uri, result.assetObj, op.IsFromWWW);
			}
			List<AssetOp> value = null;
			if (_requestsOnHandling.TryGetValue(uri, out value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					value[i].Done(result.assetObj, result.assetException);
				}
				_requestsOnHandling.Remove(uri);
			}
			_loaders.Add(loader);
			_loadersOnHandling.Remove(loader);
		}
	}
}
