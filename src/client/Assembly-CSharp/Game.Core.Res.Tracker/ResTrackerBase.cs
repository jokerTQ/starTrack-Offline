using System.Collections.Generic;
using System.Linq;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Res.Tracker
{
	public abstract class ResTrackerBase : MonoBehaviour
	{
		public struct TrackedTarget
		{
			public Object resObj;

			public string[] assetUris;

			public bool isFromWWW;

			public TrackedTarget(Object res, string[] uris, bool bIsFromWWW)
			{
				resObj = res;
				assetUris = uris;
				isFromWWW = bIsFromWWW;
			}

			public void Dispose()
			{
				if (!BR.IsShuttingdown && isFromWWW)
				{
					Object.DestroyImmediate(resObj, allowDestroyingAssets: true);
				}
				resObj = null;
				assetUris = null;
			}
		}

		public static InstanceCounter instanceCounter = new InstanceCounter(typeof(ResTrackerBase).Name);

		private List<TrackedTarget> _trackedTargets = new List<TrackedTarget>();

		public string Uid { get; private set; }

		public int NumTrackedTargets => _trackedTargets.Count;

		private void IncreaseAssetRefCount(TrackedTarget target)
		{
			if ((bool)SingletonBase<AssetManager>.FInstanced)
			{
				for (int i = 0; i < target.assetUris.Length; i++)
				{
					BR.GAssetMgr.IncreaseAssetRefCount(target.assetUris[i]);
				}
			}
		}

		private void DecreaseAssetRefCount(TrackedTarget target)
		{
			if ((bool)SingletonBase<AssetManager>.FInstanced)
			{
				for (int i = 0; i < target.assetUris.Length; i++)
				{
					BR.GAssetMgr.DecreaseAssetRefCount(target.assetUris[i]);
				}
			}
		}

		private void UpdateName()
		{
			base.name = $"{NumTrackedTargets}*{GetType().Name}({Uid})";
		}

		private void Awake()
		{
			instanceCounter.Increase();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				Purge(purgeAll: true);
				_trackedTargets.Clear();
				instanceCounter.Decrease();
			}
		}

		public void Init(string uid)
		{
			Uid = uid;
			UpdateName();
		}

		internal bool Track(Object resObj, AssetData[] assetData, bool bIsFromWWW, bool bCheckTrackable = true)
		{
			HashSet<string> hashSet = null;
			if (_trackedTargets != null && _trackedTargets.Count > 0)
			{
				for (int i = 0; i < _trackedTargets.Count; i++)
				{
					TrackedTarget trackedTarget = _trackedTargets[i];
					if (resObj != trackedTarget.resObj)
					{
						continue;
					}
					hashSet = new HashSet<string>(trackedTarget.assetUris);
					for (int j = 0; j < assetData.Length; j++)
					{
						if (!hashSet.Contains(assetData[j].Uri))
						{
							hashSet.Add(assetData[j].Uri);
						}
					}
					_trackedTargets[i] = new TrackedTarget(resObj, hashSet.ToArray(), bIsFromWWW);
					return true;
				}
			}
			hashSet = new HashSet<string>();
			if (assetData != null && assetData.Length > 0)
			{
				for (int k = 0; k < assetData.Length; k++)
				{
					hashSet.Add(assetData[k].Uri);
				}
			}
			TrackedTarget trackedTarget2 = new TrackedTarget(resObj, hashSet.ToArray(), bIsFromWWW);
			if (bCheckTrackable && !IsTargetTrackable(trackedTarget2))
			{
				if (GetType() != typeof(None))
				{
					Log.Warn("Resource '{0}' is not trackable by tracker '{1}'", resObj.ToString(), GetType().Name);
				}
				return false;
			}
			_trackedTargets.Add(trackedTarget2);
			IncreaseAssetRefCount(trackedTarget2);
			OnTrack(trackedTarget2);
			UpdateName();
			if (this is TrackAtlasReferences && (bool)SingletonBase<AtlasLoader>.FInstanced)
			{
				SingletonBase<AtlasLoader>.FInstanced.OpenAtlasRefRec(resObj);
			}
			return true;
		}

		internal bool Purge(bool purgeAll = false)
		{
			int num = 0;
			for (int num2 = _trackedTargets.Count - 1; num2 >= 0; num2--)
			{
				TrackedTarget target = _trackedTargets[num2];
				if (purgeAll || !IsTargetAlive(target))
				{
					if (this is TrackAtlasReferences && (bool)SingletonBase<AtlasLoader>.FInstanced)
					{
						SingletonBase<AtlasLoader>.FInstanced.CloseAtlasRefRec(target.resObj);
					}
					_trackedTargets[num2].Dispose();
					_trackedTargets.RemoveAt(num2);
					num++;
					DecreaseAssetRefCount(target);
					OnPurge(target);
				}
			}
			UpdateName();
			return num > 0;
		}

		public IEnumerable<TrackedTarget> IterateTrackedTargets()
		{
			return _trackedTargets.AsEnumerable();
		}

		public abstract bool IsTargetTrackable(TrackedTarget target);

		public abstract bool IsTargetAlive(TrackedTarget target);

		protected virtual void OnTrack(TrackedTarget target)
		{
		}

		protected virtual void OnPurge(TrackedTarget target)
		{
		}
	}
}
