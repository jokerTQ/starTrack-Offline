using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Util;
using Game.Res;
using UnityEngine;

namespace Game.Core.Res.Tracker
{
	public sealed class ResTrackerSet : MonoBehaviour
	{
		private Dictionary<string, ResTrackerBase> _trackers = new Dictionary<string, ResTrackerBase>();

		public int Type { get; private set; }

		public int NumTrackedTargets
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<string, ResTrackerBase> tracker in _trackers)
				{
					num += tracker.Value.NumTrackedTargets;
				}
				return num;
			}
		}

		public void Init(int type)
		{
			Type = type;
			UpdateName();
		}

		public void Track(IResSpec spec, Object resObj, AssetData[] assetData, bool bIsFromWWW)
		{
			ResTrackerBase tracker = GetTracker(spec);
			bool bCheckTrackable = !(spec is ResSpecBase) || (spec as ResSpecBase).NeedCheckTrackable;
			tracker.Track(resObj, assetData, bIsFromWWW, bCheckTrackable);
			UpdateName();
		}

		public void Purge(bool purgeAll = false)
		{
			List<string> list = new List<string>();
			using (Dictionary<string, ResTrackerBase>.Enumerator enumerator = _trackers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ResTrackerBase value = enumerator.Current.Value;
					if (value.Purge(purgeAll) && value.NumTrackedTargets <= 0)
					{
						value.KillMyGameObj(bUseImmediate: true);
						list.Add(enumerator.Current.Key);
					}
				}
			}
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					_trackers.Remove(list[i]);
				}
			}
			UpdateName();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				Purge(purgeAll: true);
			}
		}

		private static ResTrackerBase CreateTracker(IResSpec spec)
		{
			ResTrackerBase resTrackerBase = null;
			switch (spec.GetTrackerType())
			{
			case ResTrackerType.TrackUntilGameObjectDestroyed:
				resTrackerBase = GameObjectUtil.CreateAndAddComponent<TrackUntilGameObjectDestroyed>();
				break;
			case ResTrackerType.TrackAtlasReferences:
				resTrackerBase = GameObjectUtil.CreateAndAddComponent<TrackAtlasReferences>();
				break;
			case ResTrackerType.TrackUntilSceneChanged:
				resTrackerBase = GameObjectUtil.CreateAndAddComponent<TrackUntilSceneChanged>();
				break;
			case ResTrackerType.TrackForever:
				resTrackerBase = GameObjectUtil.CreateAndAddComponent<TrackForever>();
				break;
			default:
				resTrackerBase = GameObjectUtil.CreateAndAddComponent<None>();
				break;
			}
			if (resTrackerBase != null)
			{
				resTrackerBase.Init(spec.GetUid());
			}
			return resTrackerBase;
		}

		private ResTrackerBase GetTracker(IResSpec spec)
		{
			string uid = spec.GetUid();
			if (!_trackers.TryGetValue(uid, out var value))
			{
				value = CreateTracker(spec);
				value.transform.SetParent(base.transform);
				_trackers[uid] = value;
			}
			return value;
		}

		private void UpdateName()
		{
			int num = 3;
			string text = Type.ToString();
			base.name = string.Format(arg1: (Type < num) ? ((ResType)Type).ToString() : ((Game.Res.ResType)Type).ToString(), format: "{0}*追蹤使用物件(類={1})", arg0: NumTrackedTargets);
		}
	}
}
