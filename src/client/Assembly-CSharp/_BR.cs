using System;
using System.Collections.Generic;
using Defines;
using Dungeon2;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Event;
using Game.Download;
using Game.Utility;
using UnityEngine;

[Serializable]
public class _BR : MonoBehaviour
{
	public const string C_DefaultContainerName = "BR_ENTRY";

	private const int sC_MaxReDo = 10;

	private const float c_gc_invoke_time = 1.2f;

	private const float c_gc_invoke_time_low = 0.3f;

	[SerializeField]
	[HideInInspector]
	private UIFont mDefaultFnt;

	[SerializeField]
	[HideInInspector]
	public bool GProfiler;

	[HideInInspector]
	[SerializeField]
	public byte _GTitanLogCallBack;

	[HideInInspector]
	[SerializeField]
	public bool GDeveLog;

	[SerializeField]
	[HideInInspector]
	public bool GDeveLogBattle;

	[HideInInspector]
	[SerializeField]
	public bool GDeveTimerCount;

	[HideInInspector]
	[SerializeField]
	public bool GDeveMemoryWatch;

	[HideInInspector]
	[SerializeField]
	public bool GEveProfiler;

	[SerializeField]
	[HideInInspector]
	public bool GDeveOpenMemView;

	[SerializeField]
	[HideInInspector]
	public bool GClearOnQuit;

	[HideInInspector]
	[SerializeField]
	public bool GHighModelCloudTest;

	[HideInInspector]
	[SerializeField]
	public bool GUpdateCallGC;

	[SerializeField]
	[HideInInspector]
	public bool GDevePauseOnHeapGrow;

	[HideInInspector]
	[SerializeField]
	public bool GNoLogFontMem;

	[SerializeField]
	[HideInInspector]
	public bool GNoDependencyLvChk;

	[HideInInspector]
	[SerializeField]
	public bool GDependencyMore;

	[SerializeField]
	[HideInInspector]
	public bool GDeveLogDownload;

	[SerializeField]
	[HideInInspector]
	public bool GPanelBundleEnable = true;

	[HideInInspector]
	[SerializeField]
	private bool mbDontDestroy;

	[HideInInspector]
	[SerializeField]
	public bool GInternetNotReachable;

	[HideInInspector]
	[SerializeField]
	public bool GDeveCheckDesign = true;

	[HideInInspector]
	[SerializeField]
	public bool GUpdateRSPFileToDefine;

	[HideInInspector]
	[SerializeField]
	public bool GDeveLogQuest;

	[HideInInspector]
	[SerializeField]
	public bool GDeveLogTrigger;

	[HideInInspector]
	[SerializeField]
	public bool GTestDesignOverWrite;

	[SerializeField]
	[HideInInspector]
	public bool GSimulateIphoneX;

	[SerializeField]
	[HideInInspector]
	public bool GHideOpening;

	[HideInInspector]
	[SerializeField]
	public bool GBattleStartTurnDelay5Sec;

	[SerializeField]
	[HideInInspector]
	public bool GShortenBsc = true;

	[SerializeField]
	[HideInInspector]
	public int GShortenBscDeath = 85;

	[SerializeField]
	[HideInInspector]
	public int GShortenBscAttack = 10;

	[HideInInspector]
	[SerializeField]
	public int GShortenBscNoAct = 30;

	[SerializeField]
	[HideInInspector]
	public int GShortenBscElse = 10;

	[HideInInspector]
	[SerializeField]
	public int GShortenBscSpellReady = 50;

	[HideInInspector]
	[SerializeField]
	public bool GLangShowMissAtlasError;

	[SerializeField]
	[HideInInspector]
	public bool GNGUIHoverDisabled;

	[SerializeField]
	[HideInInspector]
	public GameObject SysMsgPnlObj;

	private static _BR _inst;

	private E_RTState m_eRTStste;

	private EventDispatcher<SystemEvent> _event;

	private ConfigVersion _version;

	private CLitFpsCounter _fpsCounter;

	private int _miSlowFPS = 30;

	private int _miLagCount;

	private CLitAutoGC _autoGC;

	private List<Application.LogCallback> _mtLogCalls;

	private CRunTimeCounter _mcCPURuntimeCounter;

	private CUH_MemoryWatch _mcMemWatch;

	private CStreamManager _streamManager;

	private CDownloadMgr _downloadManager;

	private bool _mbShowPolicyWarned;

	private ConfigPatch _patchConf;

	private string _localFilePath;

	private List<Action> _mtProxyUpdateActions;

	public int GDeveLogDungeon
	{
		get
		{
			return DebugTool.LOG_LEVEL;
		}
		set
		{
			DebugTool.LOG_LEVEL = value;
		}
	}

	internal static _BR Instance
	{
		get
		{
			if (_inst == null)
			{
				GameObject gameObject = GameObject.Find("BR_ENTRY");
				if ((bool)gameObject)
				{
					_inst = gameObject.GetComponent<_BR>();
				}
			}
			return _inst;
		}
	}

	internal E_RTState RuntimeState => m_eRTStste;

	internal UIFont defaultBMFont
	{
		get
		{
			return mDefaultFnt;
		}
		set
		{
			mDefaultFnt = value;
		}
	}

	internal UIAtlas defaultBMAtlasMainText { get; set; }

	internal EventDispatcher<SystemEvent> Event
	{
		get
		{
			if (_event == null)
			{
				_event = new EventDispatcher<SystemEvent>();
			}
			return _event;
		}
	}

	internal ConfigVersion Version
	{
		get
		{
			if (_version == null)
			{
				_version = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			}
			return _version;
		}
	}

	public int FPS => (_fpsCounter != null) ? _fpsCounter.Last : 0;

	internal int LagFPS => _miSlowFPS;

	public bool GTitanLogCallBack
	{
		get
		{
			if (_GTitanLogCallBack == 0)
			{
				SetLogCBFlag(MgrConsole.EnableExtLogCallback);
			}
			return GetLogCBFlag();
		}
		set
		{
			bool logCBFlag = GetLogCBFlag();
			if (logCBFlag != value)
			{
				SetLogCBFlag(value);
				MgrConsole.EnableExtLogCallback = value;
			}
		}
	}

	public CRunTimeCounter CpuTimeCounter
	{
		get
		{
			if (!_mcCPURuntimeCounter && GDeveTimerCount)
			{
				_mcCPURuntimeCounter = CRunTimeCounter.DoCreate("CpuTimeWatchTool");
				if ((bool)_mcCPURuntimeCounter && (bool)_mcCPURuntimeCounter.transform)
				{
					_mcCPURuntimeCounter.transform.parent = base.transform;
				}
			}
			return _mcCPURuntimeCounter;
		}
	}

	public CUH_MemoryWatch UHMemWatch
	{
		get
		{
			if (!_mcMemWatch && GDeveMemoryWatch)
			{
				_mcMemWatch = CUH_MemoryWatch.DoCreate("MemoryWatchTool");
				if ((bool)_mcMemWatch && (bool)_mcMemWatch.transform)
				{
					_mcMemWatch.transform.parent = base.transform;
				}
			}
			return _mcMemWatch;
		}
	}

	internal CStreamManager WWWKeeper => _streamManager;

	internal CDownloadMgr DownloadManager => _downloadManager;

	public bool DontDestroy => mbDontDestroy;

	internal ConfigPatch CurrPatchConfig
	{
		get
		{
			if (!_patchConf)
			{
				if (!BR.GCfgMgr)
				{
					return null;
				}
				_patchConf = BR.GCfgMgr.GetConfig<ConfigPatch>();
			}
			return _patchConf;
		}
	}

	internal void ChangeTargetFPS(int iFps)
	{
		if (_fpsCounter != null)
		{
			_fpsCounter.TargetFPS = iFps;
		}
		_miSlowFPS = iFps / 2;
	}

	private void SetLogCBFlag(bool bFlag)
	{
		if (bFlag)
		{
			_GTitanLogCallBack = 1;
		}
		else
		{
			_GTitanLogCallBack = 2;
		}
	}

	private bool GetLogCBFlag()
	{
		return _GTitanLogCallBack == 1;
	}

	private void BRLogCallBack(string logString, string backtrace, LogType logType)
	{
		if (_mtLogCalls == null || _mtLogCalls.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _mtLogCalls.Count; i++)
		{
			try
			{
				_mtLogCalls[i](logString, backtrace, logType);
			}
			catch
			{
			}
		}
	}

	internal void AddLogCallBack(Application.LogCallback callback, bool bThreaded)
	{
		if (callback == null)
		{
			return;
		}
		if (_mtLogCalls == null)
		{
			_mtLogCalls = new List<Application.LogCallback>();
		}
		if (!_mtLogCalls.Contains(callback))
		{
			if (bThreaded)
			{
				Application.RegisterLogCallback(BRLogCallBack);
			}
			else
			{
				Application.RegisterLogCallbackThreaded(BRLogCallBack);
			}
			_mtLogCalls.Add(callback);
		}
	}

	internal void DelLogCallBack(Application.LogCallback callback)
	{
		if (callback != null && _mtLogCalls != null && _mtLogCalls.Contains(callback))
		{
			_mtLogCalls.Remove(callback);
		}
	}

	public void SetDontDestroy()
	{
		if (!mbDontDestroy)
		{
			mbDontDestroy = true;
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}
	}

	private void Awake()
	{
		m_eRTStste = E_RTState.Running;
		if ((bool)_inst && _inst != this)
		{
			UnityEngine.Object.DestroyImmediate(_inst);
		}
		_inst = this;
		if (DontDestroy)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		MgrConsole.EnableExtLogCallback = GetLogCBFlag();
		_fpsCounter = new CLitFpsCounter();
		RegUpdateDo(_fpsCounter.DoUpdate);
		InvokeRepeating("CheckInternetReachability", 0f, 1.5f);
	}

	private void Start()
	{
		if (GDeveLog)
		{
			Debug.Log(string.Format("TitanLog狀態:{0}", (!GTitanLogCallBack) ? "關閉" : "啟動"));
		}
		_streamManager = base.gameObject.AddMissingComponent<CStreamManager>();
		_downloadManager = CDownloadMgr.Create(base.gameObject, GetBundleHostRoot, 6, _streamManager);
	}

	private void Update()
	{
		CallProxyUpdate();
	}

	private void LateUpdate()
	{
		if (GUpdateCallGC && Time.frameCount % 7 == 0)
		{
			GC.Collect();
		}
	}

	private void OnDestroy()
	{
		PlayerPrefs.Save();
		UnRegUpdateDo(_fpsCounter.DoUpdate);
		_fpsCounter = null;
		BR.ClearAllStaticRef();
		BR.KillAllCoroutineComps();
		CancelInvoke();
		if (_event != null)
		{
			_event.Dispose();
		}
		_event = null;
	}

	private void OnApplicationQuit()
	{
		m_eRTStste = E_RTState.Shutting;
		ClientPrefs.DOWNLOAD_VERSION_SETTING.SavePatchBundleVerPref();
		BiliApis.Stop();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			Event.Dispatch(1);
		}
		else
		{
			Event.Dispatch(2);
		}
	}

	private void CheckInternetReachability()
	{
		GInternetNotReachable = Application.internetReachability == NetworkReachability.NotReachable;
	}

	internal void SetLogined(bool bValue)
	{
		if (bValue)
		{
			m_eRTStste = E_RTState.InGame;
		}
		else
		{
			m_eRTStste = E_RTState.Running;
		}
	}

	internal void CallHeavyReleaseOnce(bool bForce)
	{
		if (IsInvoking("CallHeavyReleaseOnce"))
		{
			CancelInvoke("CallHeavyReleaseOnce");
		}
		if (!bForce && FPS <= LagFPS && ++_miLagCount < 10)
		{
			if (IsInvoking("CallHeavyReleaseOnce"))
			{
				CancelInvoke("CallHeavyReleaseOnce");
			}
			if (BR.EfficacyPolicy == E_LvHighLow.Low)
			{
				Invoke("CallHeavyReleaseOnce", 0.3f);
			}
			else
			{
				Invoke("CallHeavyReleaseOnce", 1.2f);
			}
		}
		else
		{
			if ((bool)BR.GResMgr)
			{
				BR.GResMgr.UnloadUnusedResources();
			}
			else if ((bool)BR.GAssetMgr)
			{
				BR.GAssetMgr.UnloadUnusedAssets();
			}
			else
			{
				Resources.UnloadUnusedAssets();
			}
			_miLagCount = 0;
		}
	}

	internal void OnChangePolicyWarn()
	{
		try
		{
			if (!_mbShowPolicyWarned)
			{
				BR.GSceneMgr.ShowConfirmMsg("偵測到硬體并不支援高等配置，已自動調整為中等配置", null);
				_mbShowPolicyWarned = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + ex.StackTrace, this);
		}
	}

	private string GetBundleHostRoot()
	{
		if (!CurrPatchConfig)
		{
			return null;
		}
		if (CurrPatchConfig.DownloadAllPatch)
		{
			if (_localFilePath == null)
			{
				_localFilePath = GlobalFunc.CombineStr("file:///", Application.persistentDataPath, "/");
			}
			return _localFilePath;
		}
		if (!BR.GAssetMgr)
		{
			return null;
		}
		return BR.GAssetMgr.BundleHost;
	}

	internal void RegUpdateDo(Action act)
	{
		if (_mtProxyUpdateActions == null)
		{
			_mtProxyUpdateActions = new List<Action>();
		}
		if (!_mtProxyUpdateActions.Contains(act))
		{
			_mtProxyUpdateActions.Add(act);
		}
	}

	internal void UnRegUpdateDo(Action act)
	{
		if (_mtProxyUpdateActions != null && _mtProxyUpdateActions.Contains(act))
		{
			_mtProxyUpdateActions.Remove(act);
		}
	}

	private void CallProxyUpdate()
	{
		if (_mtProxyUpdateActions == null || _mtProxyUpdateActions.Count <= 0)
		{
			return;
		}
		for (int num = _mtProxyUpdateActions.Count - 1; num >= 0; num--)
		{
			if (_mtProxyUpdateActions[num] != null)
			{
				_mtProxyUpdateActions[num]();
			}
			else
			{
				_mtProxyUpdateActions.RemoveAt(num);
			}
		}
	}
}
