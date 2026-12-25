using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Res;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelManager : SingletonBase<PanelManager>
	{
		[SerializeField]
		[NonEditableField]
		private List<Transform> _anchors;

		[SerializeField]
		private Camera _mainCamera;

		private PanelAgent _agent;

		private List<int> _cullingMasks;

		private PanelLaunchSetting _mTmpBuildSetting;

		private Delegate _deleOnActivePanelDo;

		private PanelAnchor _meLastGetAnchor;

		private GameObject _moLastGetAnchorObj;

		private PanelLayerCtrl _layerCtrl;

		public List<Transform> PanelAnchors
		{
			get
			{
				return _anchors;
			}
			set
			{
				_anchors = value;
			}
		}

		public static void Dispatch(int panelEvtType, PanelEvent evt)
		{
			SingletonBase<PanelManager>.Instance._agent.EventDispatcher.Dispatch(panelEvtType, evt);
		}

		public static void AddNotExistListener(int panelEvtType, Action<PanelEvent> cb)
		{
			SingletonBase<PanelManager>.Instance._agent.EventDispatcher.AddNotExistListener(panelEvtType, cb);
		}

		public static void RemoveExistListener(int panelEvtType, Action<PanelEvent> cb)
		{
			SingletonBase<PanelManager>.Instance._agent.EventDispatcher.RemoveExistListener(panelEvtType, cb);
		}

		private void Awake()
		{
			_layerCtrl = new PanelLayerCtrl();
			AssignCullingMasks();
			CheckUIRoot();
			CheckAnchorListInit();
			_agent = base.gameObject.GetOrAddComponent<PanelAgent>();
			_agent.EventDispatcher.AddNotExistListener(1, CbPanel_OnComplete);
			_agent.EventDispatcher.AddNotExistListener(2, CbPanel_OnError);
			SingletonBase<ForceTouch>.Touch();
		}

		private void AssignCullingMasks()
		{
			Camera[] componentsInChildren = base.gameObject.GetComponentsInChildren<Camera>();
			List<int> list = new List<int>();
			if (componentsInChildren != null)
			{
				foreach (Camera camera in componentsInChildren)
				{
					list.Add(camera.cullingMask);
				}
			}
			_cullingMasks = list;
		}

		private void CheckUIRoot()
		{
			UIRoot componentInChildren = GetComponentInChildren<UIRoot>();
			if (!(componentInChildren != null))
			{
				Debug.LogWarning("**Important!!! PanelManager Should be placed in hierarchy before runtime!!!!", this);
			}
		}

		private void CheckAnchorListInit()
		{
			if (_anchors != null && _anchors.Count > 0)
			{
				return;
			}
			_anchors = new List<Transform>();
			Array values = Enum.GetValues(typeof(PanelAnchor));
			for (int i = 0; i < values.Length; i++)
			{
				PanelAnchor panelAnchor = (PanelAnchor)(int)values.GetValue(i);
				GameObject gameObject = GameObject.Find($"Anchor_{panelAnchor.ToString()}");
				if (gameObject != null)
				{
					_anchors.Add(gameObject.transform);
				}
			}
		}

		private void OnDestroy()
		{
			RemoveAllPanel();
			_agent.EventDispatcher.RemoveExistListener(1, CbPanel_OnComplete);
			_agent.EventDispatcher.RemoveExistListener(2, CbPanel_OnError);
			_layerCtrl = null;
			_deleOnActivePanelDo = null;
		}

		public ResOp<PanelRes> LoadPanel(string panelName)
		{
			GameObject anchorTransform = GetAnchorTransform(PanelAnchor.Center);
			return DoLaunchPanel(panelName, anchorTransform, null, PanelControlOption.DontDo, -1, PanelGroup.GameUI);
		}

		public PanelRes OpenPanel(string strPanelName, PanelAnchor anchor = PanelAnchor.Center, PanelControlOption option = PanelControlOption.ActivePanel, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			try
			{
				if (_mTmpBuildSetting == null)
				{
					_mTmpBuildSetting = PanelLaunchSetting.Create(strPanelName, anchor, option, layer, group);
				}
				else
				{
					_mTmpBuildSetting.Reset();
					_mTmpBuildSetting.Name = strPanelName;
					_mTmpBuildSetting.PanelAnchor = anchor;
					_mTmpBuildSetting.CtrlOption = option;
					_mTmpBuildSetting.Layer = layer;
					_mTmpBuildSetting.Group = group;
				}
				PanelRes result = BuildPanel(strPanelName, _mTmpBuildSetting);
				if ((object)_deleOnActivePanelDo != null)
				{
					_deleOnActivePanelDo.DynamicInvoke(strPanelName);
				}
				return result;
			}
			catch (Exception e)
			{
				HandleException(e);
				return null;
			}
		}

		public void OpenTempLoadingPanel(float expectedTime, TempLoadingErrorCode waitTooLongErrorID, float waitMaxTime = 30f)
		{
			_agent.OpenTempLoadingPanel(expectedTime, waitTooLongErrorID, waitMaxTime);
		}

		public void CloseTempLoadingPanel()
		{
			_agent.CloseTempLoadingPanel();
		}

		public void OnResCmdSuccessAdd(string panelName, PanelRes res)
		{
			try
			{
				_agent.OnLoadPanelComplete(res);
			}
			catch (PanelException ex)
			{
				Debug.LogWarning($"Add PanelRes fail name:{panelName}, msg:{ex.Message}");
			}
		}

		public void LaunchPanel(string panelName, PanelControlOption option)
		{
			LaunchPanel(panelName, PanelAnchor.Center, option);
		}

		public void LaunchPanel(string panelName, PanelAnchor anchor, PanelControlOption option, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			GameObject anchorTransform = GetAnchorTransform(anchor);
			LaunchPanel(panelName, anchorTransform, null, option, layer, group);
		}

		public ResOp<PanelRes> LaunchPanelOp(string panelName, PanelAnchor anchor, PanelControlOption option, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			GameObject anchorTransform = GetAnchorTransform(anchor);
			return DoLaunchPanel(panelName, anchorTransform, null, option, layer, group);
		}

		public void LaunchPanel(string panelName, PanelAnchor anchor, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			GameObject anchorTransform = GetAnchorTransform(anchor);
			LaunchPanel(panelName, anchorTransform, cb, option, layer, group);
		}

		public void LaunchPanel(string panelName, PanelAnchor anchor, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer, PanelGroup group, params object[] args)
		{
			GameObject anchorTransform = GetAnchorTransform(anchor);
			DoLaunchPanel(panelName, anchorTransform, cb, option, layer, group, args);
		}

		public void LaunchPanel(string panelName, GameObject parent, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			DoLaunchPanel(panelName, parent, cb, option, layer, group);
		}

		public void AddBeforeEnableDo(string strPanelName, Action actCB)
		{
			_agent.AddCallBack_BeforeEnable(strPanelName, actCB);
		}

		public void AddAfterEnableDo(string strPanelName, ResCbAcquire<PanelRes> cb)
		{
			_agent.AddCallBack_AfterEnable(strPanelName, cb);
		}

		public void AddAfterEnableDo(string strPanelName, Action act)
		{
			if (!string.IsNullOrEmpty(strPanelName) && act != null)
			{
				_agent.AddCallBack_AfterEnable(strPanelName, delegate
				{
					act();
				});
			}
		}

		public void DoOnBeforeEnable(string strPanelName)
		{
			if ((bool)_agent)
			{
				_agent.DoBeforePanelEnable(strPanelName);
			}
		}

		public void AddOnActivePanelDo(Action<string> act)
		{
			_deleOnActivePanelDo = Delegate.Combine(_deleOnActivePanelDo, act);
		}

		private ResOp<PanelRes> DoLaunchPanel(string panelName, GameObject parent, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer, PanelGroup group, params object[] args)
		{
			try
			{
				ResOp<PanelRes> result = _agent.Launch(panelName, parent, cb, option, layer, group, args);
				if ((object)_deleOnActivePanelDo != null)
				{
					_deleOnActivePanelDo.DynamicInvoke(panelName);
				}
				return result;
			}
			catch (Exception e)
			{
				HandleException(e);
				_agent.RemoveSetting(panelName);
				return null;
			}
		}

		private PanelRes CheckDoLaunchPanel(string panelName, GameObject parent, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer, PanelGroup group)
		{
			ResOp<PanelRes> resOp = DoLaunchPanel(panelName, parent, cb, option, layer, group);
			if (resOp != null && !resOp.IsDone)
			{
				return null;
			}
			return _agent.GetPanelRes(panelName);
		}

		private void CbPanel_OnComplete(PanelEvent evt)
		{
			BuildPanel(evt.PanelName);
		}

		private void CbPanel_OnError(PanelEvent evt)
		{
			_agent.RemoveSetting(evt.PanelName);
		}

		public GameObject GetAnchorTransform(PanelAnchor anchor)
		{
			if (anchor != _meLastGetAnchor || !_moLastGetAnchorObj)
			{
				_meLastGetAnchor = anchor;
				_moLastGetAnchorObj = PanelAnchors[(int)anchor].gameObject;
			}
			return _moLastGetAnchorObj;
		}

		public List<int> GetMainCameraCullingMask()
		{
			return _cullingMasks;
		}

		public Camera GetMainCamera()
		{
			return _mainCamera;
		}

		public T GetPanel<T>() where T : PanelBase
		{
			return (T)_agent.GetPanel(typeof(T));
		}

		public T GetPanel<T>(string panelName) where T : PanelBase
		{
			return (T)GetPanel(panelName);
		}

		public PanelBase GetPanel(string panelName)
		{
			return _agent.GetPanel(panelName);
		}

		private void OnBuildPanelSetting(PanelRes res, PanelLaunchSetting setting)
		{
			if ((bool)res && (bool)setting)
			{
				SetPanelToParent(res, GetPanelResParent(setting));
				_layerCtrl.HandlePanel(res, setting.CtrlOption, setting.Group, setting.Layer);
			}
		}

		private PanelRes BuildPanel(string strPanelName, PanelLaunchSetting setting = null)
		{
			PanelBase panel = _agent.GetPanel(strPanelName);
			if (panel == null)
			{
				throw new PanelException(6, strPanelName);
			}
			PanelRes component = panel.GetComponent<PanelRes>();
			List<PanelLaunchSetting> settings = _agent.GetSettings(strPanelName);
			if (settings != null && settings.Count > 0)
			{
				for (int i = 0; i < settings.Count; i++)
				{
					OnBuildPanelSetting(component, settings[i]);
				}
			}
			OnBuildPanelSetting(component, setting);
			return component;
		}

		private GameObject GetPanelResParent(PanelLaunchSetting setting)
		{
			if (setting.Equals(null))
			{
				return GetAnchorTransform(PanelAnchor.Center);
			}
			GameObject gameObject = setting.Parent;
			if (gameObject == null)
			{
				gameObject = GetAnchorTransform(setting.PanelAnchor);
			}
			return gameObject;
		}

		private void SetPanelToParent(PanelRes panel, GameObject parent)
		{
			if (panel == null)
			{
				throw new PanelException(1, $"panel manager line. 226");
			}
			PanelTool.SetPanelToTheParent(panel.gameObject, parent);
		}

		public bool HasPanel(string name)
		{
			return _agent.HasPanel(name);
		}

		public bool PanelIsLoading(string name)
		{
			return _agent.IsPanelLoading(name);
		}

		public void ClosePanel(string panelName)
		{
			try
			{
				_layerCtrl.HandlePanel(panelName, PanelControlOption.ClosePanel);
			}
			catch (Exception e)
			{
				HandleException(e);
			}
		}

		public void RemovePanel(string panelName)
		{
			try
			{
				PanelRes panelRes = _agent.GetPanelRes(panelName);
				if (panelRes != null)
				{
					_layerCtrl.HandlePanel(panelRes, PanelControlOption.DestroyPanel);
				}
				else
				{
					_layerCtrl.HandlePanel(panelName, PanelControlOption.DestroyPanel);
				}
			}
			catch
			{
			}
			finally
			{
				_agent.Release(panelName);
			}
		}

		public void RemoveAllPanel()
		{
			_layerCtrl.HandlePanel(PanelControlOption.DestroyAllPanel);
			_agent.ReleaseAll();
		}

		private void HandleException(Exception e)
		{
			Debug.LogError($"**! panel manager exception {e.Message} {e.StackTrace}");
		}

		public int GetGroupMaxDepth(int iGroup)
		{
			return _layerCtrl.package.GetStorage(iGroup)?.GetGroupMaxDepth() ?? 0;
		}

		public object[] GetCustomParameters(string panelName)
		{
			return _agent.GetCustomParms(panelName);
		}

		public string GetTopPanelName(PanelGroup group)
		{
			PanelPackage package = _layerCtrl.package;
			int num = 0;
			switch (group)
			{
			case PanelGroup.GameUI:
				num = 0;
				break;
			case PanelGroup.GameTopUI:
				num = 1;
				break;
			case PanelGroup.SysUI:
				num = 2;
				break;
			default:
				num = 0;
				break;
			}
			return package.GetTopPanelName(num);
		}

		public PanelBase GetNowTopPanel(PanelGroup group)
		{
			string topPanelName = GetTopPanelName(group);
			if (string.IsNullOrEmpty(topPanelName))
			{
				return null;
			}
			return GetPanel(topPanelName);
		}

		public PanelBase GetDefaultGpTopPanel()
		{
			string topPanelName = GetTopPanelName(PanelGroup.GameUI);
			return GetPanel(topPanelName);
		}

		public List<string> GetAllActivePanelNames(PanelGroup group = PanelGroup.GameUI)
		{
			return _layerCtrl.package.GetStorage((int)group)?.GetActivePanelNames();
		}
	}
}
