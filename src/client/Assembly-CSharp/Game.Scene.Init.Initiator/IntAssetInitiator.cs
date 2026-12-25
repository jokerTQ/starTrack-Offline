using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;
using Game.Res.Atlas;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public class IntAssetInitiator : InitiatorBase
	{
		private const string _ATLAS = "ui_text/main_text";

		private int _atlasLoadedCount;

		public static IntAssetInitiator Instance { get; private set; }

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		private void Awake()
		{
			Instance = this;
		}

		private void OnDestroy()
		{
			AssetIntUtil.EventListen(listener: false);
			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void CBLoadAtlases(Object resObj, ExceptionBase resEx, object[] args)
		{
			if (args == null)
			{
				return;
			}
			string text = ((args.Length <= 0) ? null : args[0].ToString());
			if (text == null)
			{
				return;
			}
			_atlasLoadedCount++;
			if (resEx != null)
			{
				Debug.LogError($"[IntAssetInitiator::CBLoadAtlases] {text}: get error '{resEx.Message}'");
				return;
			}
			if (resObj == null)
			{
				Debug.LogError($"[IntAssetInitiator::CBLoadAtlases] {text}: resObj == null");
				return;
			}
			if (!(resObj is GameObject))
			{
				Debug.LogError($"[IntAssetInitiator::CBLoadAtlases] {text}: resObj not GameObject");
				return;
			}
			GameObject gameObject = resObj as GameObject;
			UIAtlas component = gameObject.GetComponent<UIAtlas>();
			if (component == null)
			{
				Debug.LogError($"[IntAssetInitiator::CBLoadAtlases] {text}: not found UIAtlas");
			}
			else
			{
				BR.GAtlasMainText = component;
			}
		}

		private bool OnJustInstalledLoadFromResources()
		{
			if (BR.IsInstallFirstPatched)
			{
				return false;
			}
			string text = "PreAtlas/main_text";
			GameObject gameObject = Resources.Load<GameObject>(text);
			if (!gameObject)
			{
				Debug.LogError("[IntAssetInitiator::LoadAtlases] " + text + " GameObject not exists!");
			}
			else
			{
				BR.GAtlasMainText = gameObject.GetComponent<UIAtlas>();
			}
			return BR.GAtlasMainText;
		}

		public IEnumerator<float> LoadMainBaseAtlas()
		{
			SingletonBase<AtlasLoader>.Touch();
			while (!AtlasLoader.IsBaseAtlasReady)
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		public IEnumerator<float> LoadMainTextAtlas()
		{
			BR.GAtlasMainText = null;
			_atlasLoadedCount = 0;
			AtlasResSpecV2 spec = new AtlasResSpecV2();
			spec.SetPathToLoad("ui_text/main_text");
			spec.SetDontCheckTrackable();
			BR.GResMgr.Acquire<Object>(spec, ResAcquireOptions.None, CBLoadAtlases, new object[1] { "ui_text/main_text" });
			while (_atlasLoadedCount <= 0)
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			IEnumerator<float> enu2 = LoadMainBaseAtlas();
			while (enu2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!OnJustInstalledLoadFromResources())
			{
				IEnumerator<float> enu3 = LoadMainTextAtlas();
				while (enu3.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}
	}
}
