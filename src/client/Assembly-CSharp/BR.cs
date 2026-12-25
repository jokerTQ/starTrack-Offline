using System;
using Defines;
using Game.Battle.Common;
using Game.Battle.Mouse;
using Game.Battle.Res;
using Game.Battle.Skill;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Event;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Design;
using Game.Download;
using Game.Gui.Component;
using Game.Gui.Component.Battle.FloatingText;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Player.Acc;
using Game.Player.Quest;
using Game.Player.Trigger;
using Game.PushNotification;
using Game.Res.Atlas;
using Game.Res.Audio;
using Game.Scene;
using Game.Scene.Init.Initiator;
using Game.Tool.Battle;
using Game.Utility;
using MovementEffects;
using UnityEngine;

public static class BR
{
	private static bool mbIsBeginSamp;

	private static CRunTimeCounter RuntimeWatch => inst ? inst.CpuTimeCounter : null;

	private static CUH_MemoryWatch MemoryWatch => inst ? inst.UHMemWatch : null;

	public static EventDispatcher<SystemEvent> Event => (!inst) ? null : inst.Event;

	public static RuntimePlatform ClientPlatForm => RuntimePlatform.Android;

	public static E_RTState GameRuntimeState => inst ? inst.RuntimeState : E_RTState.Void;

	public static bool IsPlaying => GameRuntimeState == E_RTState.Running;

	public static bool IsInGame => GameRuntimeState == E_RTState.InGame;

	public static bool IsShuttingdown => Application.isPlaying && (GameRuntimeState == E_RTState.Shutting || GameRuntime.IsShuttingDown);

	public static UIFont GDefaultFont
	{
		get
		{
			return inst ? inst.defaultBMFont : null;
		}
		set
		{
			if ((bool)inst)
			{
				inst.defaultBMFont = value;
			}
		}
	}

	public static UIAtlas GAtlasMainText
	{
		get
		{
			return inst ? inst.defaultBMAtlasMainText : null;
		}
		set
		{
			if ((bool)inst)
			{
				if ((bool)value && (bool)SingletonBase<AtlasLoader>.FInstanced)
				{
					SingletonBase<AtlasLoader>.FInstanced.RecAtlasSprite(value, inst, bMakeKey: true);
				}
				inst.defaultBMAtlasMainText = value;
			}
		}
	}

	public static bool GProfiler => (bool)inst && inst.GProfiler;

	public static bool GDeveTimerCount => (bool)inst && inst.GDeveTimerCount;

	public static bool GDeveMemoryWatch => (bool)inst && inst.GDeveMemoryWatch;

	public static bool GTitanLogCallBack => (bool)inst && inst.GTitanLogCallBack;

	public static bool GDeveLog => (bool)inst && inst.GDeveLog;

	public static bool GDeveLogBattle => (bool)inst && inst.GDeveLogBattle;

	public static bool GDeveLogQuest => (bool)inst && inst.GDeveLogQuest;

	public static bool GDeveLogTrigger => (bool)inst && inst.GDeveLogTrigger;

	public static bool GClearOnQuit => (bool)inst && inst.GClearOnQuit;

	public static bool GHighModelCloudTest => (bool)inst && inst.GHighModelCloudTest;

	public static bool GDeveLogDownload => (bool)inst && inst.GDeveLogDownload;

	public static E_LvHighLow EfficacyPolicy => ClientPrefs.DEVICE_POLICY.CurrentUse;

	public static bool PanelBundleEnable => (bool)inst && inst.GPanelBundleEnable;

	public static bool GEveProfiler => (bool)inst && inst.GEveProfiler;

	public static bool GDeveOpenMemView => (bool)inst && inst.GDeveOpenMemView;

	public static bool GIsInternetNotReachable => (bool)inst && inst.GInternetNotReachable;

	public static bool GTestDesignOverWrite => (bool)inst && inst.GTestDesignOverWrite;

	public static bool GHideOpening => (bool)inst && inst.GHideOpening;

	public static bool GBattleStartTurnDelay5Sec => (bool)inst && inst.GBattleStartTurnDelay5Sec;

	public static bool GShortenBsc => (bool)inst && inst.GShortenBsc;

	public static int GShortenBscDeath => inst ? inst.GShortenBscDeath : 0;

	public static int GShortenBscAttack => inst ? inst.GShortenBscAttack : 0;

	public static int GShortenBscNoAct => inst ? inst.GShortenBscNoAct : 0;

	public static int GShortenBscElse => inst ? inst.GShortenBscElse : 0;

	public static int GShortenBscSpellReady => inst ? inst.GShortenBscSpellReady : 0;

	public static E_Edition Edition
	{
		get
		{
			if (!inst || !inst.Version)
			{
				return E_Edition.CNAN;
			}
			return inst.Version.Edition;
		}
	}

	public static E_Lang Lang => ClientPrefs.LANG_SETTING.Curr;

	public static int TimeZone => LanguageData.GetTimeZone(Lang);

	public static string SystemCode => LanguageData.GetCode(Lang);

	public static bool GLangShowMissAtlasError => (bool)inst && inst.GLangShowMissAtlasError;

	public static GameObject SysMsgPnlObj => (!inst) ? null : inst.SysMsgPnlObj;

	private static _BR inst => _BR.Instance;

	public static int FPS => inst ? inst.FPS : 0;

	public static int LagFPS => inst ? inst.LagFPS : 0;

	public static GameRuntime GGameRuntime => SingletonBase<GameRuntime>.FInstanced;

	public static ClientNotification GNoti => SingletonBase<ClientNotification>.Instance;

	public static CDownloadMgr DownloadMgr => inst ? inst.DownloadManager : null;

	public static CStreamManager StreamMgr => inst ? inst.WWWKeeper : null;

	public static AssetManager GAssetMgr
	{
		get
		{
			if (!SingletonBase<AssetManager>.FInstanced && Application.isPlaying && !IsShuttingdown)
			{
				SingletonBase<AssetManager>.Touch();
			}
			return SingletonBase<AssetManager>.FInstanced;
		}
	}

	public static ResManager GResMgr
	{
		get
		{
			if (!SingletonBase<ResManager>.FInstanced && Application.isPlaying && !IsShuttingdown)
			{
				SingletonBase<ResManager>.Touch();
			}
			return SingletonBase<ResManager>.FInstanced;
		}
	}

	public static AsyncOpManager GAsyncOpMgr
	{
		get
		{
			if (!SingletonBase<AsyncOpManager>.FInstanced && Application.isPlaying && !IsShuttingdown)
			{
				SingletonBase<AsyncOpManager>.Touch();
			}
			return SingletonBase<AsyncOpManager>.FInstanced;
		}
	}

	public static SceneManager GSceneMgr => SingletonBase<SceneManager>.FInstanced;

	public static ConfigManager GCfgMgr => SingletonBase<ConfigManager>.FInstanced;

	public static AudioManager GAudioMgr => SingletonBase<AudioManager>.FInstanced;

	public static RTDesignManager GRTDesignMgr => SingletonBase<RTDesignManager>.FInstanced;

	public static PlayerAcc GPlayerAcc => SingletonBase<PlayerAcc>.Instance;

	public static PanelManager GCorePanelMgr
	{
		get
		{
			if (!SingletonBase<PanelManager>.FInstanced && Application.isPlaying && !IsShuttingdown)
			{
				SingletonBase<PanelManager>.Touch();
			}
			return SingletonBase<PanelManager>.FInstanced;
		}
	}

	public static CGamePanelManager GPanelMgr => SingletonBase<CGamePanelManager>.FInstanced;

	public static SwipeGuestureManger GSwipeMgr => SingletonBase<SwipeGuestureManger>.FInstanced;

	public static ConfigPatch GPatchConfig => inst ? inst.CurrPatchConfig : null;

	public static CTutorialTriggerQuestHnd GTutorialHnd => CTutorialTriggerQuestHnd.FInstanced;

	public static bool IsDownloadAllPatchInited => DownloadPatchInitiator.IsCompletePatchAll;

	public static bool IsInstallFirstPatched => DownloadPatchInitiator.IsInstallFirstPatched;

	public static GameObject gameObject => (!inst) ? null : inst.gameObject;

	public static bool CallDownload(string strAssetWithPathName, FDnlCallBack fCbSucc, FStrProcOfVoid fCbFailed = null, E_DownloadOption eOpt = E_DownloadOption.IsUnity3dPack, UnityEngine.Object objAliveRef = null)
	{
		string text = beforeCallDownload(strAssetWithPathName);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (objAliveRef != null)
		{
			StreamMgr.AddUrlKeeper(text, objAliveRef);
			eOpt |= E_DownloadOption.UseKeeper;
		}
		return inst.DownloadManager.RegisterDownload(text, fCbSucc, fCbFailed, eOpt);
	}

	public static bool CallDownload(string strAssetWithPathName, UnityEngine.Object oAliveReference, E_DownloadOption eOpt = E_DownloadOption.IsUnity3dPack)
	{
		if (!StreamMgr)
		{
			Debug.LogWarning("Bundle Keeper 尚未建立!?");
			return false;
		}
		if (!oAliveReference)
		{
			if (GDeveLogDownload)
			{
				Debug.LogWarning(strAssetWithPathName + "調用生存參照下載但生存參照不存在?");
			}
			return false;
		}
		string text = beforeCallDownload(strAssetWithPathName);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if ((eOpt & E_DownloadOption.UseKeeper) != E_DownloadOption.UseKeeper)
		{
			eOpt |= E_DownloadOption.UseKeeper;
		}
		StreamMgr.AddUrlKeeper(text, oAliveReference);
		return inst.DownloadManager.RegisterDownload(text, null, null, eOpt);
	}

	public static T GetKeepedBundleAsset<T>(string strAssetWithPathName, string strAssetName) where T : UnityEngine.Object
	{
		return (T)GetKeepedBundleAsset(strAssetWithPathName, strAssetName, typeof(T));
	}

	public static UnityEngine.Object GetKeepedBundleAsset(string strAssetWithPathName, string strAssetName, Type tarType)
	{
		if (!StreamMgr)
		{
			return null;
		}
		return StreamMgr.LoadObjInStream(strAssetWithPathName, strAssetName, tarType);
	}

	public static void RemoveBundleAliveRef(UnityEngine.Object objRef)
	{
		if ((bool)StreamMgr)
		{
			StreamMgr.RemoveUrlKeeper(objRef, bDoRefresh: true);
		}
	}

	public static bool CancelDownload(string strAssetWithPathName, FDnlCallBack fCbSucc, FStrProcOfVoid fCbFailed)
	{
		if (!inst || !inst.DownloadManager)
		{
			return true;
		}
		if (!GAssetMgr || !GAssetMgr.BundleHolder)
		{
			return true;
		}
		string text = AssetManager.toFullBundleUri(strAssetWithPathName);
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		return inst.DownloadManager.CancelOneDownload(text, fCbSucc, fCbFailed);
	}

	public static void BeginProfilerSample(string strName)
	{
		if (GProfiler)
		{
			if (mbIsBeginSamp)
			{
				EndProfilerSample();
			}
			else
			{
				mbIsBeginSamp = true;
			}
		}
	}

	public static void EndProfilerSample()
	{
		if (mbIsBeginSamp)
		{
			mbIsBeginSamp = false;
		}
	}

	public static void SetLogined(bool bValue)
	{
		if ((bool)inst)
		{
			inst.SetLogined(bValue);
		}
	}

	public static void KillObject(object oTar, bool bUseImmediate = false)
	{
		if (!inst)
		{
			GlobalFunc.DestroyAndGC(oTar, bUseImmediate);
			oTar = null;
		}
		else if (!IsShuttingdown)
		{
			GlobalFunc.DestroyAndGC(oTar, bUseImmediate);
			oTar = null;
		}
	}

	public static void KillMyGameObj(this Component cComp, bool bUseImmediate = false)
	{
		if ((bool)cComp && (bool)cComp.gameObject)
		{
			KillObject(cComp.gameObject);
		}
	}

	public static void DoHeavyReleaseOnce(bool bForceDo = false)
	{
		if ((bool)inst)
		{
			inst.CallHeavyReleaseOnce(bForceDo);
		}
	}

	public static void KillAllCoroutineComps()
	{
		string value = "Movement Effects";
		Timing[] array = UnityEngine.Object.FindObjectsOfType<Timing>();
		if (array == null || array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].name.Equals("SceneFinal"))
			{
				if (array[i].gameObject != null && array[i].gameObject.name.Equals(value))
				{
					UnityEngine.Object.DestroyImmediate(array[i].gameObject, allowDestroyingAssets: false);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(array[i], allowDestroyingAssets: false);
				}
			}
		}
	}

	public static void OnChangeTargetFPS(int itargetFPS)
	{
		if ((bool)inst)
		{
			inst.ChangeTargetFPS(itargetFPS);
		}
	}

	public static void OnPolicyWarn()
	{
		if ((bool)inst)
		{
			inst.OnChangePolicyWarn();
		}
	}

	public static UnityEngine.Object LoadEditorAsset(string strLoadPath, Type tp)
	{
		return null;
	}

	public static void OnCompleteAssetBundleHolder()
	{
		if (IsPlaying && (bool)inst && (bool)inst.DownloadManager && (bool)GAssetMgr)
		{
			inst.DownloadManager.OnSetHolder(GAssetMgr.BundleHolder);
		}
	}

	public static void ClearAllStaticRef()
	{
		UIMesh.OnQuit();
		RTDesignUtil.ClearStaticRef();
		UILabelString.ClearStaticRef();
		PanelUtilityTutorial.tutRow = default(R_DesignTutorialRow);
		PanelGacha.ClearStaticRef();
		StateTimer.Quit();
		InputTool.ClearStaticRef();
		SkillAreaSpec.ClearStaticRef();
		UIFTColorConf.ClearStaticRef();
		BattleCharResAgent.ClearStaticRef();
		SkillInfo.ClearStaticRef();
		GScreenCamAdjustor.Reset();
		AssetManager.ClearStaticRef();
		TriggerUtil.ClearStaticRef();
		SubSceneWorld.ClearStaticRef();
		EditorEventer.ClearStaticRef();
		PanelUtilityTutorial.ClearStaticRef();
		DownloadPatchInitiator.ClearStaticFlag();
		NetworkInitiator.ResetModifyCount();
		Timing.KillCoroutines();
		if (GClearOnQuit)
		{
			Resources.UnloadUnusedAssets();
		}
	}

	public static void AddLogCallBack(Application.LogCallback callback, bool bThreaded = false)
	{
		if ((bool)inst)
		{
			inst.AddLogCallBack(callback, bThreaded);
		}
	}

	public static void DelLogCallBack(Application.LogCallback callback)
	{
		if ((bool)inst)
		{
			inst.DelLogCallBack(callback);
		}
	}

	public static void gLogRuntime(string strRecName)
	{
		if ((bool)inst && GDeveTimerCount)
		{
			RuntimeWatch.TimeStart(strRecName);
		}
	}

	public static void gLogRuntimeEnd(string strRecName)
	{
		if ((bool)inst && GDeveTimerCount)
		{
			RuntimeWatch.TimeEnd(strRecName);
		}
	}

	public static void gMemStart(string strRecName)
	{
		if ((bool)inst && GDeveMemoryWatch)
		{
			MemoryWatch.DoRecMem(strRecName);
		}
	}

	public static bool gMemStop(string strRecName)
	{
		if (!inst || !GDeveMemoryWatch)
		{
			return false;
		}
		return MemoryWatch.DoEndRecMem(strRecName);
	}

	private static string beforeCallDownload(string strAssetWithPathName)
	{
		if (!inst || !inst.DownloadManager)
		{
			Debug.LogWarning("警告: " + strAssetWithPathName + "無法下載，因為下載管理尚未建立");
			return null;
		}
		if (!GAssetMgr || !GAssetMgr.BundleHolder)
		{
			Debug.LogWarning("警告: " + strAssetWithPathName + "無法下載，因為資產管理尚未建立");
			return null;
		}
		string text = AssetManager.toFullBundleUri(strAssetWithPathName);
		AssetLoader.WriteResourceBook(strAssetWithPathName);
		if (string.IsNullOrEmpty(text) && GDeveLogDownload)
		{
			Debug.LogWarning("警告: " + strAssetWithPathName + "無法下載，因為不存在下載對應記錄檔內");
		}
		return text;
	}

	public static void RegProxyUpdate(Action act)
	{
		if ((bool)inst)
		{
			inst.RegUpdateDo(act);
		}
	}

	public static void UnRegProxyUpdate(Action act)
	{
		if ((bool)inst)
		{
			inst.UnRegUpdateDo(act);
		}
	}
}
