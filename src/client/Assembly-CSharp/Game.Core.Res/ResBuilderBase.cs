using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Utility;
using UnityEngine;

namespace Game.Core.Res
{
	public abstract class ResBuilderBase
	{
		private Dictionary<string, RBuildInfo> _assetsMap;

		public IResSpec Spec { get; private set; }

		public ResBuilderBase()
		{
			Spec = null;
		}

		~ResBuilderBase()
		{
			if (_assetsMap != null)
			{
				_assetsMap.Clear();
			}
			_assetsMap = null;
			Spec = null;
		}

		public abstract Object Build();

		public virtual void PostBuild(Object resObj)
		{
		}

		internal void SetSpec(IResSpec spec)
		{
			Spec = spec;
		}

		private RBuildInfo GetAssetInfo(AssetUri uri)
		{
			return GetAssetInfo(uri.ToString());
		}

		private RBuildInfo GetAssetInfo(string strUri)
		{
			RBuildInfo value = default(RBuildInfo);
			if (_assetsMap != null)
			{
				_assetsMap.TryGetValue(strUri, out value);
			}
			return value;
		}

		internal virtual void SetAssetPrototype(AssetUri uri, RBuildInfo proto)
		{
			if (proto.FFromWWW)
			{
				CGameUtil.MobileRemoveUIRemoteAbout(proto.FObj);
			}
			if (_assetsMap == null)
			{
				_assetsMap = new Dictionary<string, RBuildInfo>();
			}
			_assetsMap[uri.ToString()] = proto;
			if (BR.PanelBundleEnable && (bool)SingletonBase<AtlasRefHandler>.FInstanced)
			{
				SingletonBase<AtlasRefHandler>.FInstanced.LinkPrefabReferenceAtlas(ResUtil.TryGetGameObject(proto.FObj));
			}
		}

		public T GetAssetPrototype<T>(AssetUri uri) where T : Object
		{
			RBuildInfo assetInfo = GetAssetInfo(uri);
			if (assetInfo.IsAvailable)
			{
				ResUtil.TrySetActive(assetInfo.FObj, active: false);
				return assetInfo.FObj as T;
			}
			return (T)null;
		}

		public bool GetIsFromWWW(AssetUri uri)
		{
			RBuildInfo assetInfo = GetAssetInfo(uri);
			if (assetInfo.IsAvailable)
			{
				return assetInfo.FFromWWW;
			}
			return false;
		}

		public bool GetIsFromWWW(string strUri)
		{
			RBuildInfo assetInfo = GetAssetInfo(strUri);
			if (assetInfo.IsAvailable)
			{
				return assetInfo.FFromWWW;
			}
			return false;
		}

		public T CloneAsset<T>(AssetUri uri) where T : Object
		{
			return CloneAsset(uri) as T;
		}

		public Object CloneAsset(AssetUri uri)
		{
			RBuildInfo assetInfo = GetAssetInfo(uri);
			if (!assetInfo.IsAvailable)
			{
				return null;
			}
			Object @object = Object.Instantiate(assetInfo.FObj);
			GameObject gameObject = ResUtil.TryGetGameObject(@object);
			if ((bool)gameObject)
			{
				if (BR.PanelBundleEnable && (bool)SingletonBase<AtlasRefHandler>.FInstanced)
				{
					SingletonBase<AtlasRefHandler>.FInstanced.LinkClonedReferencesAtlas(gameObject);
				}
				AssetIntUtil.ResetUIReferences(gameObject);
			}
			if (@object != null)
			{
				ResUtil.TrySetActive(@object, active: false);
			}
			return @object;
		}
	}
}
