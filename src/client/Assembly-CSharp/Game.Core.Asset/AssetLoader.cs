using System;
using System.Collections.Generic;
using System.IO;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Extension;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Asset
{
	public sealed class AssetLoader : MonoBehaviour
	{
		public sealed class AssetLoadResult
		{
			public UnityEngine.Object assetObj;

			public ExceptionBase assetException;

			public bool isDefaultAsset;
		}

		private static HashSet<string> _loadingBundles = new HashSet<string>();

		private AssetOp _op;

		private UnityEngine.Object _assetObj;

		private ExceptionBase _assetException;

		private static Dictionary<string, bool> _resourceBook;

		private static bool _resourceBookEnabled = false;

		private static string[] _refMainbaseAtlas = null;

		private static CStreamManager _streamMgr = null;

		public Action<AssetLoader, AssetOp, AssetLoadResult> OnAssetLoaderDone { get; set; }

		public bool IsLoading => _op != null;

		public bool BundleCacheEnabled { get; set; }

		private static CStreamManager wwwMgr
		{
			get
			{
				if (_streamMgr == null)
				{
					_streamMgr = BR.StreamMgr;
				}
				return _streamMgr;
			}
		}

		public void LoadFromOperation(AssetOp op)
		{
			if (!IsLoading)
			{
				Reset();
				_op = op;
			}
		}

		public static void AcquireBundleLock(string bundleUri)
		{
			_loadingBundles.Add(bundleUri);
		}

		public static void ReleaseBundleLock(string bundleUri)
		{
			if (_loadingBundles.Contains(bundleUri))
			{
				_loadingBundles.Remove(bundleUri);
			}
		}

		public static void ClearBundleLocks()
		{
			if (_loadingBundles != null)
			{
				_loadingBundles.Clear();
			}
		}

		public static void ReadResourceBook()
		{
		}

		private static void ReadExtraData()
		{
			TextAsset textAsset = Resources.Load<TextAsset>("refmainbaseatlas");
			if (!(textAsset == null) && !string.IsNullOrEmpty(textAsset.text))
			{
				_refMainbaseAtlas = textAsset.text.Split(',');
			}
		}

		public static void WriteResourceBook(string text)
		{
		}

		private void Awake()
		{
			Reset();
			ReadResourceBook();
			Timing.RunCoroutine(Tick(), GetInstanceID(), "AssetLoader.Tick");
			ReadExtraData();
		}

		private void OnDestroy()
		{
			Reset();
			if (_loadingBundles != null && _loadingBundles.Count > 0)
			{
				_loadingBundles.Clear();
			}
			if (_resourceBook != null && _resourceBook.Count > 0)
			{
				_resourceBook.Clear();
			}
			_resourceBook = null;
			Timing.KillCoroutines(GetInstanceID());
		}

		private IEnumerator<float> Tick()
		{
			while (true)
			{
				IEnumerator<float> enumerator = Load();
				while (enumerator.MoveNext())
				{
					yield return enumerator.Current;
				}
			}
		}

		private IEnumerator<float> Load()
		{
			while (_op == null)
			{
				yield return Timing.WaitForSeconds(Time.deltaTime);
			}
			AssetOp op = _op;
			bool bWWW = false;
			if (!IsRefMainbaseAtlas(op.AssetUri.Uri) && ShouldLoadFromBundle(op))
			{
				int retry = 0;
				while (true)
				{
					IEnumerator<float> enumerator = LoadFromBundle(op.AssetUri, op.BundleUri, op.BundleVersion);
					while (enumerator.MoveNext())
					{
						yield return Timing.WaitForOneFrame;
					}
					if (_assetException == null)
					{
						bWWW = true;
						break;
					}
					if (retry++ >= 6)
					{
						break;
					}
					float sec = 3f;
					Debug.LogWarning($"AssetLoader::Load: Retry to download bundle after {sec}s because of an error occurred: {_assetException.ToString()}");
					yield return Timing.WaitForSeconds(sec);
				}
			}
			else
			{
				LoadFromResources(op.AssetUri);
			}
			bool isDefaultAsset = false;
			if (_assetException != null && op.AssetUri.Default != null)
			{
				Debug.LogWarning("AssetLoader::Load: Retry to load default asset because of an error occurred: " + _assetException.ToString());
				LoadFromResources(op.AssetUri.Default);
				isDefaultAsset = true;
			}
			AssetLoadResult result = new AssetLoadResult
			{
				assetObj = _assetObj,
				assetException = _assetException,
				isDefaultAsset = isDefaultAsset
			};
			op.IsFromWWW = bWWW && _assetException == null;
			Reset();
			OnAssetLoaderDone.SafeInvoke(this, op, result);
		}

		private IEnumerator<float> LoadFromBundle(AssetUri assetUri, string bundleUri, int bundleVersion)
		{
			UnityEngine.Object oPrefab = null;
			ExceptionBase assetException = null;
			string error = null;
			while (_loadingBundles.Contains(bundleUri))
			{
				yield return Timing.WaitForSeconds(Time.deltaTime);
			}
			AcquireBundleLock(bundleUri);
			bool bUseKeeper = wwwMgr.UrlHasKeeper(bundleUri);
			WWW downloadObj2 = wwwMgr.GetDownloadedWWW(bundleUri);
			if (downloadObj2 == null)
			{
				ConfigPatch config = BR.GCfgMgr.GetConfig<ConfigPatch>();
				if (config.DownloadAllPatch)
				{
					downloadObj2 = new WWW(bundleUri);
					while (!downloadObj2.isDone && string.IsNullOrEmpty(downloadObj2.error))
					{
						yield return Timing.WaitForOneFrame;
					}
					error = ((!string.IsNullOrEmpty(error)) ? error : downloadObj2.error);
					error = ((!string.IsNullOrEmpty(error) || !(downloadObj2.assetBundle == null)) ? error : "Bundle is null");
					if (!string.IsNullOrEmpty(error))
					{
						string errStr = $"AssetLoader::LoadFromBundle: {error}, {bundleUri}, {assetUri.Uri}, {assetUri.FileType}";
						Debug.LogError(errStr);
						throw new Exception(errStr);
					}
				}
				else
				{
					if (BR.GDeveLogDownload)
					{
						Debug.Log("AssetLoader::LoadFromBundle: " + bundleUri);
					}
					if (BundleCacheEnabled)
					{
						while (!Caching.ready)
						{
							yield return Timing.WaitForOneFrame;
						}
						downloadObj2 = WWW.LoadFromCacheOrDownload(bundleUri, bundleVersion);
					}
					else
					{
						downloadObj2 = new WWW(bundleUri);
					}
					WriteResourceBook(assetUri.Uri);
					while (!downloadObj2.isDone && string.IsNullOrEmpty(downloadObj2.error))
					{
						if (BR.GIsInternetNotReachable)
						{
							error = "AssetLoader::LoadFromBundle: Internet not reachable";
							break;
						}
						yield return Timing.WaitForOneFrame;
					}
					error = ((!string.IsNullOrEmpty(error)) ? error : downloadObj2.error);
					error = ((!string.IsNullOrEmpty(error) || !(downloadObj2.assetBundle == null)) ? error : "Bundle is null");
				}
				if (bUseKeeper)
				{
					wwwMgr.DoKeepOne(bundleUri, downloadObj2);
				}
			}
			if (bUseKeeper)
			{
				downloadObj2 = null;
			}
			if (string.IsNullOrEmpty(error))
			{
				UnityEngine.Object aliveObj = null;
				oPrefab = (bUseKeeper ? wwwMgr.LoadObjInStream(bundleUri, assetUri.FileName, assetUri.FileType, aliveObj) : downloadObj2.assetBundle.Load(assetUri.FileName, assetUri.FileType));
				assetException = null;
			}
			else
			{
				oPrefab = null;
				assetException = new AssetException(2, bundleUri, error);
			}
			if (!bUseKeeper && downloadObj2 != null)
			{
				if (string.IsNullOrEmpty(error) && downloadObj2.assetBundle != null)
				{
					downloadObj2.assetBundle.Unload(unloadAllLoadedObjects: false);
				}
				downloadObj2.Dispose();
				downloadObj2 = null;
			}
			_assetObj = oPrefab;
			_assetException = assetException;
			ReleaseBundleLock(bundleUri);
		}

		private void LoadFromResources(AssetUri assetUri)
		{
			UnityEngine.Object @object = null;
			ExceptionBase assetException = null;
			string empty = string.Empty;
			if (@object == null)
			{
				empty = assetUri.Uri;
				if (Path.HasExtension(empty))
				{
					empty = Path.ChangeExtension(empty, null);
				}
				@object = Resources.Load(empty, assetUri.FileType);
			}
			if (@object == null)
			{
				assetException = new AssetException(4, assetUri.Uri);
			}
			_assetObj = @object;
			_assetException = assetException;
		}

		private bool ShouldLoadFromBundle(AssetOp op)
		{
			if (string.IsNullOrEmpty(op.BundleUri))
			{
				return false;
			}
			if (op.AssetUri.Address.Equals("ngui/prefabs/panels", StringComparison.Ordinal) && !BR.PanelBundleEnable)
			{
				return false;
			}
			return true;
		}

		private bool IsRefMainbaseAtlas(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return false;
			}
			if (_refMainbaseAtlas == null || _refMainbaseAtlas.Length == 0)
			{
				return false;
			}
			if (assetname.Contains("main_base"))
			{
				return true;
			}
			for (int i = 0; i < _refMainbaseAtlas.Length; i++)
			{
				if (assetname.Contains(_refMainbaseAtlas[i]))
				{
					return true;
				}
			}
			return false;
		}

		private void Reset()
		{
			_op = null;
			_assetObj = null;
			_assetException = null;
		}
	}
}
