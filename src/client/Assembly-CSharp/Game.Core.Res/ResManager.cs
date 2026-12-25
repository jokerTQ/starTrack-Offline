using System;
using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Res.Tracker;
using Game.Core.Util;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Res
{
	public sealed class ResManager : SingletonBase<ResManager>
	{
		public sealed class ResUnloadSetting
		{
			public bool gcEnabled;

			public int gcGeneration = GC.MaxGeneration;
		}

		private sealed class AssetUriEqualityComparer : EqualityComparer<AssetUri>
		{
			private static AssetUriEqualityComparer _inst;

			internal static AssetUriEqualityComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new AssetUriEqualityComparer();
					}
					return _inst;
				}
			}

			public override bool Equals(AssetUri uri1, AssetUri uri2)
			{
				return uri1.ToString() == uri2.ToString();
			}

			public override int GetHashCode(AssetUri uri)
			{
				return uri.ToString().GetHashCode();
			}
		}

		private ResLoader _loader;

		private Queue<ResOpBase> _requestsOnPending;

		private HashSet<ResOpBase> _requestsOnHandling;

		private Dictionary<int, ResTrackerSet> _trackerRepo;

		private IEnumerator<float> _unloadCoroutine;

		public bool IsLoading => HasHandlingRequest();

		public bool IsUnloading => _unloadCoroutine != null;

		public ResOp<T> Acquire<T>(IResSpec spec) where T : UnityEngine.Object
		{
			return AcquireInternal<T>(spec, ResAcquireOptions.None, null, new object[0]);
		}

		public ResOp<T> Acquire<T>(IResSpec spec, ResAcquireOptions options) where T : UnityEngine.Object
		{
			return AcquireInternal<T>(spec, options, null, new object[0]);
		}

		public ResOp<T> Acquire<T>(IResSpec spec, ResCbAcquire<T> cb, params object[] args) where T : UnityEngine.Object
		{
			return AcquireInternal(spec, ResAcquireOptions.None, cb, args);
		}

		public ResOp<T> Acquire<T>(IResSpec spec, ResAcquireOptions options, ResCbAcquire<T> cb, params object[] args) where T : UnityEngine.Object
		{
			return AcquireInternal(spec, options, cb, args);
		}

		public void UnloadUnusedResources()
		{
			if (BR.IsShuttingdown)
			{
				PurgeTrackers();
				if ((bool)BR.GAssetMgr)
				{
					BR.GAssetMgr.UnloadUnusedAssets();
				}
				else
				{
					Resources.UnloadUnusedAssets();
				}
			}
			else
			{
				UnloadUnusedResources(new ResUnloadSetting());
			}
		}

		public void UnloadUnusedResources(ResUnloadSetting setting)
		{
			StartUnloadCoroutine(setting);
		}

		public void ExtraTrack(IResSpec spec, UnityEngine.Object resObj, bool bIsWWW)
		{
			Track(spec, resObj, null, bIsWWW);
		}

		private void Awake()
		{
			_loader = new ResLoader();
			_requestsOnPending = new Queue<ResOpBase>();
			_requestsOnHandling = new HashSet<ResOpBase>();
			_trackerRepo = new Dictionary<int, ResTrackerSet>();
		}

		private void Update()
		{
			HandleRequests();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_loader = null;
				_requestsOnPending.Clear();
				_requestsOnHandling.Clear();
				PurgeTrackers(purgeAll: true);
			}
		}

		private ResOp<T> AcquireInternal<T>(IResSpec spec, ResAcquireOptions options, ResCbAcquire<T> cb, params object[] args) where T : UnityEngine.Object
		{
			ResOp<T> result = AppendRequest(spec, options, cb, args);
			HandleRequests();
			return result;
		}

		private bool HasPendingRequest()
		{
			return _requestsOnPending.Count > 0;
		}

		private bool HasHandlingRequest()
		{
			return _requestsOnHandling.Count > 0;
		}

		private ResOp<T> AppendRequest<T>(IResSpec spec, ResAcquireOptions options, ResCbAcquire<T> cb, params object[] args) where T : UnityEngine.Object
		{
			ResOp<T> resOp = BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<ResOp<T>>(spec.GetLoadingTimeout(), new object[4] { spec, options, cb, args });
			resOp.WarningThreshold = spec.GetLoadingWarningThreshold();
			_requestsOnPending.Enqueue(resOp);
			return resOp;
		}

		private void HandleRequests()
		{
			if (!IsUnloading)
			{
				while (HasPendingRequest())
				{
					ResOpBase resOpBase = _requestsOnPending.Dequeue();
					_requestsOnHandling.Add(resOpBase);
					LoadAndBuild(resOpBase);
				}
			}
		}

		private void ResolveRequest(ResOpBase op, UnityEngine.Object resObj, ExceptionBase resException)
		{
			if (_requestsOnHandling.Contains(op))
			{
				_requestsOnHandling.Remove(op);
				op.Done(resObj, resException);
			}
		}

		private void LoadAndBuild(ResOpBase op)
		{
			AssetUri[] uris = FilterDuplicateUris(op.ResSpec.GetUris());
			ResLoader.CbLoad cbLoad = delegate(AssetData[] assetData, ExceptionBase assetException, object[] loadArgs)
			{
				UnityEngine.Object resObj = null;
				ExceptionBase resException = null;
				if (assetException != null)
				{
					resException = assetException;
				}
				else
				{
					try
					{
						resObj = BuildFromAssets(op, uris, assetData);
					}
					catch (Exception ex)
					{
						resException = new ResException(1, ex.ToString());
					}
				}
				AcquireDone(op, resObj, assetData, resException);
			};
			bool flag = false;
			if (TryGetCachedAssetData(uris, op.IsFromWWW, out var assetData2))
			{
				cbLoad(assetData2, null, null);
			}
			else
			{
				_loader.Load(uris, cbLoad);
			}
		}

		private UnityEngine.Object BuildFromAssets(ResOpBase op, IList<AssetUri> uris, AssetData[] assetData)
		{
			RBuildInfo[] array = new RBuildInfo[assetData.Length];
			for (int i = 0; i < assetData.Length; i++)
			{
				AssetData assetData2 = assetData[i];
				ref RBuildInfo reference = ref array[i];
				reference = new RBuildInfo(assetData2.Asset, assetData2.IsFromWWW);
			}
			ResBuilderBase builder = op.ResSpec.GetBuilder();
			builder.SetSpec(op.ResSpec);
			for (int j = 0; j < array.Length; j++)
			{
				builder.SetAssetPrototype(uris[j], array[j]);
			}
			UnityEngine.Object result = builder.Build();
			op.IsFromWWW = builder.GetIsFromWWW(op.ResSpec.GetUid());
			return result;
		}

		private void PostBuild(ResOpBase op, UnityEngine.Object resObj)
		{
			ResBuilderBase builder = op.ResSpec.GetBuilder();
			builder.SetSpec(op.ResSpec);
			builder.PostBuild(resObj);
			bool flag = BitwiseFlagHelper.HasFlag((int)op.ResAcquireOptions, 1);
			ResUtil.TrySetActive(resObj, flag);
		}

		private void AcquireDone(ResOpBase op, UnityEngine.Object resObj, AssetData[] assetData, ExceptionBase resException)
		{
			if (resObj != null)
			{
				if (op.ResInstanceType.IsAssignableFrom(resObj.GetType()))
				{
					try
					{
						PostBuild(op, resObj);
					}
					catch (Exception ex)
					{
						resException = new ResException(2, ex.ToString());
					}
				}
				else
				{
					resException = new ResException(3, resObj.GetType(), op.ResInstanceType);
				}
			}
			if (resException != null && resObj != null)
			{
				ResUtil.Destroy(resObj);
				resObj = null;
			}
			Track(op.ResSpec, resObj, assetData, op.IsFromWWW);
			ResolveRequest(op, resObj, resException);
		}

		private AssetUri[] FilterDuplicateUris(IEnumerable<AssetUri> uris)
		{
			HashSet<AssetUri> hashSet = new HashSet<AssetUri>(uris, AssetUriEqualityComparer.CommInst);
			AssetUri[] array = new AssetUri[hashSet.Count];
			hashSet.CopyTo(array);
			return array;
		}

		private bool TryGetCachedAssetData(AssetUri[] uris, bool bIsFromWWW, out AssetData[] assetData)
		{
			assetData = new AssetData[uris.Length];
			for (int i = 0; i < uris.Length; i++)
			{
				string uri = uris[i].ToString();
				object assetFromCache = BR.GAssetMgr.GetAssetFromCache(uri);
				if (assetFromCache == null)
				{
					return false;
				}
				ref AssetData reference = ref assetData[i];
				reference = new AssetData(assetFromCache, uri, bIsFromWWW);
			}
			return true;
		}

		private void Track(IResSpec spec, UnityEngine.Object resObj, AssetData[] assetData, bool bIsFromWWW)
		{
			if (!(resObj == null))
			{
				ResTrackerSet trackerSet = GetTrackerSet(spec);
				trackerSet.Track(spec, resObj, assetData, bIsFromWWW);
			}
		}

		private ResTrackerSet GetTrackerSet(IResSpec spec)
		{
			int type = spec.Type;
			if (!_trackerRepo.TryGetValue(type, out var value))
			{
				value = GameObjectUtil.CreateAndAddComponent<ResTrackerSet>();
				value.transform.SetParent(base.transform);
				value.Init(type);
				_trackerRepo[type] = value;
			}
			return value;
		}

		private void PurgeTrackers(bool purgeAll = false)
		{
			List<int> list = new List<int>();
			foreach (int key2 in _trackerRepo.Keys)
			{
				list.Add(key2);
			}
			for (int i = 0; i < list.Count; i++)
			{
				int key = list[i];
				ResTrackerSet value = null;
				if (_trackerRepo.TryGetValue(key, out value))
				{
					value.Purge(purgeAll);
					if (value.NumTrackedTargets == 0)
					{
						_trackerRepo.Remove(key);
						UnityEngine.Object.Destroy(value.gameObject);
					}
				}
			}
		}

		private void StartUnloadCoroutine(ResUnloadSetting setting)
		{
			if (!IsLoading && !IsUnloading)
			{
				_unloadCoroutine = UnloadCoroutine(setting);
				Timing.RunCoroutine(_unloadCoroutine, GetInstanceID(), "UnloadCor");
			}
		}

		private void StopUnloadCoroutine()
		{
			if (_unloadCoroutine != null)
			{
				Timing.KillCoroutines(GetInstanceID(), "UnloadCor");
				_unloadCoroutine = null;
			}
		}

		private IEnumerator<float> UnloadCoroutine(ResUnloadSetting setting)
		{
			PurgeTrackers();
			yield return Timing.WaitForOneFrame;
			AsyncOperation op = BR.GAssetMgr.UnloadUnusedAssets();
			while (!op.isDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (setting.gcEnabled)
			{
				GC.Collect(setting.gcGeneration);
			}
			if (BR.GDeveLog)
			{
				Debug.Log("ResManager::UnloadCoroutine: Unused resources unloaded");
			}
			StopUnloadCoroutine();
		}
	}
}
