using System;
using System.Collections.Generic;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Gui.Panel;
using Game.Scene.Init.Initiator;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SceneInit : MainSceneBase
	{
		private class CInitSpec : ResSpecBase
		{
			private string _uid;

			public override string SpecName => _uid;

			public override int Type => 2;

			public CInitSpec(string strUid)
			{
				_uid = strUid;
			}

			public override ResBuilderBase GetBuilder()
			{
				return null;
			}

			public override ResTrackerType GetTrackerType()
			{
				return ResTrackerType.TrackUntilGameObjectDestroyed;
			}

			public override IList<AssetUri> GetUris()
			{
				return null;
			}

			public override string GetUid()
			{
				return _uid;
			}

			public void Dispose()
			{
				_uid = null;
			}
		}

		private const string _WEB_CB_UNITY_READY = "OnUnityReady";

		private const string c_init_show_loading_key = "SceneInit procedures";

		private const float c_show_loading_check_interval = 0.7f;

		private const int c_gui_loading_show_state_no_cover = 0;

		private const int c_gui_loading_show_state_need_cover = 1;

		private const int c_gui_loading_show_state_not_in_sys_msg = 2;

		private const int c_gui_loading_show_state_show = 3;

		internal const string C_DefaultAnchorPathName = "PanelManager/UIRoot/Camera/AnchorCenter";

		internal const string C_InitLoadingMinerObjName = "init_loading";

		internal const string C_PatchLoadingObjName = "panel_download";

		[SerializeField]
		private InitiatorBase[] _initiators = new InitiatorBase[0];

		public static bool MovieFinish;

		private int firstRun;

		private Rect _rcDrawBG;

		private Texture2D _texBG;

		private int _miCoverState;

		private PanelSysMsg _PnlSys;

		private float _fPassTime;

		private int _miInitCurr;

		private int _miMax;

		private bool SplashLoadingON => _miCoverState == 3;

		protected override void OnSceneAwake()
		{
			CGamePanelManager component = BR.GCorePanelMgr.gameObject.GetComponent<CGamePanelManager>();
			if (!component)
			{
				component = BR.GCorePanelMgr.gameObject.AddComponent<CGamePanelManager>();
				SingletonBase<CGamePanelManager>.Touch();
			}
		}

		protected override void OnSceneStart()
		{
			MovieFinish = false;
			_miMax = _initiators.Length;
			Init();
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneSwitched()
		{
		}

		private void Init()
		{
			Debug.Log("SceneInit Init()");
			BiliApis.GameEvent(GameEvent.Init);
			InitFromMobile();
		}

		private void InitFromMobile()
		{
			GameStartInfo.InitFromMobile();
			Timing.RunCoroutine(InitProcedure());
		}

		private IEnumerator<float> OnMovieEnd()
		{
			while (!MovieFinish)
			{
				yield return Timing.WaitForSeconds(0.1f);
			}
			GameObject _initLoadingObj = GameObject.Find("PanelManager/UIRoot/Camera/AnchorCenter/init_loading");
			if ((bool)_initLoadingObj)
			{
				GlobalFunc.SetGOActive(_initLoadingObj, _bActive: true);
			}
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RegPureNeedShow("SceneInit procedures");
			}
		}

		public static void CloseInitLoading()
		{
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.UnRegPureNeedShow("SceneInit procedures");
			}
		}

		public static void OpenInitLoading()
		{
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RegPureNeedShow("SceneInit procedures");
			}
		}

		private IEnumerator<float> InitProcedure()
		{
			GameStartInfo.Show();
			Debug.Log("SceneInit:InitProcedure: Game initializing...");
			string strNowTypeName = string.Empty;
			while (_miInitCurr < _miMax)
			{
				InitiatorBase initiator = _initiators[_miInitCurr];
				if (!initiator)
				{
					if (BR.GDeveLog)
					{
						Debug.LogWarning("第 " + _miInitCurr + " 項初始化腳本不存在 (是否連結遺失?)");
					}
					_miInitCurr++;
					continue;
				}
				strNowTypeName = initiator.GetType().Name;
				_fPassTime = Time.realtimeSinceStartup;
				IEnumerator<float> enumerator = initiator.Execute();
				Debug.Log("******************* start " + strNowTypeName + " init..");
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				if (initiator.Error != null)
				{
					switch (initiator.ErrorLevel)
					{
					case InitiatorBase.E_InitErrLv.HALT:
						Debug.LogError(strNowTypeName + " ERROR: " + initiator.Error.ToString() + " (HALT!)");
						yield break;
					default:
						Debug.LogError(strNowTypeName + " ERROR: " + initiator.Error.ToString() + " (will retry procedure at this one)");
						yield return Timing.WaitForOneFrame;
						continue;
					case InitiatorBase.E_InitErrLv.PASS:
						break;
					}
				}
				Type tpCurr = initiator.GetType();
				if (tpCurr == typeof(ConfigInitiator))
				{
					SwitchDrawBeforeNguiBackground(bDraw: true);
				}
				if (tpCurr == typeof(CommUIIntitator))
				{
					ResOp<PanelRes> op1 = BR.GCorePanelMgr.LaunchPanelOp("init_loading", PanelAnchor.Center, PanelControlOption.ActivePanel);
					while (!op1.IsDone)
					{
						yield return Timing.WaitForOneFrame;
					}
					SwitchDrawBeforeNguiBackground(bDraw: false);
					BR.GCorePanelMgr.LaunchPanel("panel_opening", PanelAnchor.Center, PanelControlOption.ActivePanel);
					BR.GCorePanelMgr.LaunchPanel("panel_opening_movie", PanelAnchor.Center, PanelControlOption.ActivePanel);
					IEnumerator<float> enu2 = OnMovieEnd();
					while (enu2.MoveNext())
					{
						yield return Timing.WaitForOneFrame;
					}
				}
				_miInitCurr++;
				string strLog = "*******************" + strNowTypeName + " pass time = " + (Time.realtimeSinceStartup - _fPassTime);
				if (tpCurr == typeof(NetworkInitiator))
				{
					strLog = strLog + " (State=" + (initiator as NetworkInitiator).FRunState + ")";
				}
				Debug.Log(strLog);
				yield return Timing.WaitForOneFrame;
			}
			ConfigVersion config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
			Debug.Log($"SceneInit:InitProcedure: Game initialized (version: '{config.Version}')");
			OnInitProcedureFinished();
		}

		private void OnInitProcedureFinished()
		{
			Debug.Log("SceneInit Init FINISHED");
			string sceneName = "login";
			BR.GCorePanelMgr.RemovePanel("panel_opening");
			BR.GCorePanelMgr.RemovePanel("panel_opening_movie");
			BR.GCorePanelMgr.RemovePanel("init_loading");
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.UnRegPureNeedShow("SceneInit procedures");
			}
			if (CommonUtil.MarsSDKEnabled())
			{
			}
			BiliApis.GameEvent(GameEvent.SwitchLoginScene);
			BR.GPanelMgr.DoGameCommInit();
			BR.GSceneMgr.SwitchScene(sceneName, showLoading: false);
			if (BR.Edition == E_Edition.ZHTW)
			{
				GoogleAdsLogEvent.instance.Init();
			}
			if (BR.Edition == E_Edition.JAPAN)
			{
				AppsFlyerLogEvent.Init();
			}
			if (!PlayerPrefs.HasKey("FirstRun"))
			{
				firstRun = PlayerPrefs.GetInt("FirstRun");
			}
			else
			{
				firstRun = 0;
			}
			if (firstRun == 0)
			{
				if (BR.Edition == E_Edition.ZHTW)
				{
					GoogleAdsLogEvent.instance.FirstTimeOpen();
				}
				PlayerPrefs.SetInt("FirstRun", 1);
			}
			if (BR.Edition == E_Edition.ZHTW)
			{
				GoogleAdsLogEvent.instance.AppStart();
			}
		}

		private void SetCoverState(int iStateVal, bool bIsActive)
		{
			int miCoverState = _miCoverState;
			if (iStateVal <= 0)
			{
				_miCoverState = 0;
			}
			else if (bIsActive)
			{
				if ((_miCoverState & iStateVal) != iStateVal)
				{
					_miCoverState += iStateVal;
				}
			}
			else if ((_miCoverState & iStateVal) == iStateVal)
			{
				_miCoverState -= iStateVal;
			}
			if (miCoverState != _miCoverState)
			{
				SwitchOSLoading(SplashLoadingON);
			}
		}

		private void SwitchOSLoading(bool bEnable)
		{
			try
			{
				if (bEnable)
				{
					Handheld.SetActivityIndicatorStyle(AndroidActivityIndicatorStyle.InversedLarge);
					Handheld.StartActivityIndicator();
				}
				else
				{
					Handheld.StopActivityIndicator();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace, this);
			}
		}

		private void SwitchDrawBeforeNguiBackground(bool bDraw)
		{
			if (bDraw)
			{
				if (!_texBG)
				{
					string text = "png/splash_waiting";
					if (BR.Lang != E_Lang.Zh)
					{
						text = text + "_" + BR.Lang.ToString().ToLower();
					}
					_texBG = Resources.Load<Texture2D>(text);
				}
				_rcDrawBG = new Rect(0f, 0f, Screen.width, Screen.height);
				SetCoverState(1, bIsActive: true);
				InvokeRepeating("CheckShowLoading", 0f, 0.7f);
			}
			else
			{
				SetCoverState(0, bIsActive: true);
				CancelInvoke("CheckShowLoading");
				if ((bool)_texBG)
				{
					Resources.UnloadAsset(_texBG);
					_texBG = null;
				}
			}
		}

		private void CheckShowLoading()
		{
			if (!_PnlSys)
			{
				_PnlSys = BR.GCorePanelMgr.GetPanel<PanelSysMsg>("panel_sysmsg");
			}
			bool flag = (bool)_PnlSys && _PnlSys.isActiveAndEnabled;
			SetCoverState(2, !flag);
		}

		private void OnGUI()
		{
			if (Event.current != null && Event.current.type == EventType.Repaint && SplashLoadingON && (bool)_texBG)
			{
				GUI.DrawTexture(_rcDrawBG, Texture2D.blackTexture, ScaleMode.StretchToFill);
				GUI.DrawTexture(_rcDrawBG, _texBG, ScaleMode.ScaleToFit);
			}
		}
	}
}
