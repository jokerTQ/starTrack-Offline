using System;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Res.Data;
using UnityEngine;

namespace Game.Common.StatusFx
{
	public static class StatusFxUtil
	{
		private const string _path = "status_fx/status_conf";

		private static SkillStatusFxConf _fxConfig;

		private static bool _isLoading;

		private static string _LoadedUri;

		private static Action _mActLoadedCB;

		private static DataPrefabResSpec Spec
		{
			get
			{
				DataPrefabResSpec dataPrefabResSpec = new DataPrefabResSpec();
				dataPrefabResSpec.SetPrefabToLoad("status_fx/status_conf");
				return dataPrefabResSpec;
			}
		}

		public static SkillStatusFxConf StatusFxConf
		{
			get
			{
				return _fxConfig;
			}
			private set
			{
				_fxConfig = value;
			}
		}

		public static bool HasConf => StatusFxConf;

		public static void Load(UnityEngine.Object oResAlive, Action callback = null)
		{
			OnLoad(oResAlive, callback);
		}

		public static void Unload(UnityEngine.Object oResAlive, bool bDestroy = true)
		{
			OnUnload(oResAlive, bDestroy);
		}

		private static void OnLoad(UnityEngine.Object oResAlive, Action callback)
		{
			if (!oResAlive)
			{
				throw new AssetException(5, "調用SatatusFx但缺乏生存依據物件");
			}
			if ((bool)StatusFxConf)
			{
				Invoke(callback);
			}
			else if (!_isLoading)
			{
				_isLoading = true;
				if ((bool)BR.StreamMgr && AssetManager.HasBundleUrl(Spec.ResUri.Uri))
				{
					string strUrl = AssetManager.toFullBundleUri(Spec.ResUri.Uri);
					BR.StreamMgr.AddUrlKeeper(strUrl, oResAlive);
					_LoadedUri = Spec.PrefabUri.Uri;
				}
				_mActLoadedCB = callback;
				BR.GResMgr.Acquire<GameObject>(Spec, OnSFxLoad, new object[0]);
			}
		}

		private static void OnSFxLoad(GameObject resObj, ExceptionBase resException, object[] acquireArgs)
		{
			StatusFxConf = resObj.GetComponent<SkillStatusFxConf>();
			Invoke(_mActLoadedCB);
			_isLoading = false;
			_mActLoadedCB = null;
		}

		private static void Invoke(Action action)
		{
			action?.Invoke();
		}

		private static void OnUnload(UnityEngine.Object oResAlive, bool bDestroy)
		{
			if ((bool)BR.GAssetMgr)
			{
				BR.GAssetMgr.UnloadCache(_LoadedUri);
			}
			if ((bool)BR.StreamMgr)
			{
				BR.StreamMgr.RemoveUrlKeeper(oResAlive, bDoRefresh: true);
			}
			if ((bool)StatusFxConf)
			{
				StatusFxConf = null;
			}
			_LoadedUri = null;
		}
	}
}
