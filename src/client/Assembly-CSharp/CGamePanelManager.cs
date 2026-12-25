using System;
using System.Collections.Generic;
using System.Text;
using Defines;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Tutorial;
using Game.Gui.Panel;
using Game.Utility;
using UnityEngine;

public class CGamePanelManager : SingletonBase<CGamePanelManager>
{
	private enum E_MaskAnchors
	{
		Top = 5,
		Right = 7,
		Bottom = 8,
		Left = 2
	}

	private struct RPanelAliveInfo
	{
		private bool _mbIsAvailable;

		private string _mstrPnlName;

		private List<UnityEngine.Object> _mLstAliveRef;

		internal bool IsAvailable => _mbIsAvailable;

		internal string panelName => _mstrPnlName;

		internal RPanelAliveInfo(string strPanelName, UnityEngine.Object oAliveRef)
		{
			_mbIsAvailable = true;
			_mstrPnlName = strPanelName;
			_mLstAliveRef = new List<UnityEngine.Object>();
			AddAlive(oAliveRef);
		}

		public void Dispose()
		{
			if (_mLstAliveRef != null)
			{
				_mLstAliveRef.Clear();
			}
			_mLstAliveRef = null;
		}

		internal void AddAlive(UnityEngine.Object oAliveRef)
		{
			if (!_mLstAliveRef.Contains(oAliveRef))
			{
				_mLstAliveRef.Add(oAliveRef);
			}
		}

		internal void RemAlive(UnityEngine.Object oAliveRef)
		{
			if (_mLstAliveRef != null && _mLstAliveRef.Contains(oAliveRef))
			{
				_mLstAliveRef.Remove(oAliveRef);
			}
		}

		internal bool HasAliveRef()
		{
			if (_mLstAliveRef == null || _mLstAliveRef.Count <= 0)
			{
				return false;
			}
			int num = _mLstAliveRef.Count - 1;
			while (num >= 0)
			{
				if (!_mLstAliveRef[num])
				{
					_mLstAliveRef.RemoveAt(num);
					num--;
					continue;
				}
				if (_mLstAliveRef[num] is SceneBase)
				{
					SceneBase sceneBase = _mLstAliveRef[num] as SceneBase;
					return sceneBase.CheckPanelCtrlStartOrReserve(_mstrPnlName);
				}
				if (_mLstAliveRef[num] is PanelBase)
				{
					return (_mLstAliveRef[num] as PanelBase).IsActive;
				}
				return true;
			}
			return false;
		}
	}

	private class CommLoadingManager
	{
		internal Dictionary<string, FStrFunc> PanelOnLoadingList = new Dictionary<string, FStrFunc>();

		internal List<string> ObjShowLoadingList = new List<string>();

		internal float StartTime;

		internal float WaitTime;

		internal float OverTime = 0.4f;

		internal bool isPnlLaunchStart;

		internal bool NeedShow
		{
			get
			{
				if (ObjShowLoadingList.Count > 0)
				{
					return true;
				}
				return PanelOnLoadingList.Count > 0 && WaitTime >= OverTime;
			}
		}
	}

	private class ReturnManager
	{
		private const int c_max_rec_num = 12;

		private List<FProcOfVoid> _returnEventStack = new List<FProcOfVoid>(12);

		private Dictionary<FProcOfVoid, int> _funcDepthMap = new Dictionary<FProcOfVoid, int>(12);

		private Dictionary<int, List<FProcOfVoid>> _pnlResInstIdMap = new Dictionary<int, List<FProcOfVoid>>(12);

		internal bool HasEvent => _returnEventStack != null && _returnEventStack.Count > 0;

		internal int CurrDepth => HasEvent ? _funcDepthMap[_returnEventStack[0]] : (-1);

		private bool recToDelMap(UIPanel cDepthPnl, FProcOfVoid returnEvent)
		{
			if (!cDepthPnl)
			{
				Debug.LogError("無法記載沒有UIPanel的返回方法!");
				return false;
			}
			if (returnEvent == null)
			{
				return false;
			}
			PanelRes firstParentComponent = GlobalFunc.GetFirstParentComponent<PanelRes>(cDepthPnl);
			if (firstParentComponent == null)
			{
				if (BR.GDeveLog)
				{
					Debug.LogWarning("找不到" + cDepthPnl.name + "的最上層PanelRes");
				}
				return false;
			}
			int instanceID = firstParentComponent.GetInstanceID();
			List<FProcOfVoid> list = null;
			if (_pnlResInstIdMap.ContainsKey(instanceID))
			{
				list = _pnlResInstIdMap[instanceID];
				if (list == null)
				{
					list = new List<FProcOfVoid>();
					_pnlResInstIdMap[instanceID] = list;
				}
			}
			else
			{
				list = new List<FProcOfVoid>();
				_pnlResInstIdMap.Add(instanceID, list);
			}
			if (!list.Contains(returnEvent))
			{
				list.Add(returnEvent);
			}
			return true;
		}

		private void eraseOneEvent(FProcOfVoid returnEvent, bool bInstMapLater = false)
		{
			if (returnEvent == null && _returnEventStack.Count > 0)
			{
				returnEvent = _returnEventStack[0];
			}
			if (returnEvent == null)
			{
				return;
			}
			if (_returnEventStack.Contains(returnEvent))
			{
				_returnEventStack.Remove(returnEvent);
			}
			if (_funcDepthMap.ContainsKey(returnEvent))
			{
				_funcDepthMap.Remove(returnEvent);
			}
			if (bInstMapLater || _pnlResInstIdMap.Count <= 0)
			{
				return;
			}
			List<int> list = new List<int>(_pnlResInstIdMap.Count);
			using (Dictionary<int, List<FProcOfVoid>>.Enumerator enumerator = _pnlResInstIdMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					List<FProcOfVoid> value = enumerator.Current.Value;
					if (value != null && value.Count > 0)
					{
						if (value.Contains(returnEvent))
						{
							value.Remove(returnEvent);
						}
						if (value.Count <= 0)
						{
							list.Add(enumerator.Current.Key);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					_pnlResInstIdMap.Remove(list[i]);
				}
			}
		}

		internal void DoRemoveAllEvent()
		{
			_returnEventStack.Clear();
			_funcDepthMap.Clear();
			_pnlResInstIdMap.Clear();
		}

		internal bool DoAddEvent(UIPanel cDepthPnl, FProcOfVoid returnEvent)
		{
			if (!recToDelMap(cDepthPnl, returnEvent))
			{
				return HasEvent;
			}
			if (_returnEventStack.Contains(returnEvent))
			{
				_returnEventStack.Remove(returnEvent);
			}
			int num = PanelToReturnBtnDepth(cDepthPnl);
			if (!_funcDepthMap.ContainsKey(returnEvent))
			{
				_funcDepthMap.Add(returnEvent, num);
			}
			else
			{
				_funcDepthMap[returnEvent] = num;
			}
			int index = 0;
			if (_returnEventStack.Count > 0)
			{
				for (int i = 0; i < _returnEventStack.Count; i++)
				{
					if (num >= _funcDepthMap[_returnEventStack[i]])
					{
						index = i;
						break;
					}
					if (i == _returnEventStack.Count - 1)
					{
						index = i;
					}
				}
			}
			_returnEventStack.Insert(index, returnEvent);
			return HasEvent;
		}

		internal bool DoRemoveEvent(FProcOfVoid returnEvent)
		{
			eraseOneEvent(returnEvent);
			return HasEvent;
		}

		internal bool DoClearPanelResEve(PanelRes cRes)
		{
			int instanceID = cRes.GetInstanceID();
			if (!_pnlResInstIdMap.ContainsKey(instanceID))
			{
				return HasEvent;
			}
			List<FProcOfVoid> list = _pnlResInstIdMap[instanceID];
			if (list == null || list.Count <= 0)
			{
				return HasEvent;
			}
			for (int i = 0; i < list.Count; i++)
			{
				eraseOneEvent(list[i], bInstMapLater: true);
			}
			list.Clear();
			_pnlResInstIdMap[instanceID] = null;
			_pnlResInstIdMap.Remove(instanceID);
			return HasEvent;
		}

		internal bool TryPop(out FProcOfVoid fRetFun)
		{
			fRetFun = null;
			if (_returnEventStack.Count > 0)
			{
				fRetFun = _returnEventStack[0];
				if (fRetFun != null)
				{
					eraseOneEvent(fRetFun);
				}
			}
			return fRetFun != null;
		}

		internal bool DoChangeEventDepth(FProcOfVoid returnEvent, int iDepth)
		{
			if (!_returnEventStack.Contains(returnEvent))
			{
				return false;
			}
			if (!_funcDepthMap.ContainsKey(returnEvent))
			{
				return false;
			}
			if (_funcDepthMap[returnEvent] != iDepth)
			{
				_funcDepthMap[returnEvent] = iDepth;
				return true;
			}
			return false;
		}

		internal bool OnPanelDepthChange(PanelBase target)
		{
			if (_returnEventStack.Count <= 0)
			{
				return false;
			}
			int instanceID = target.GetInstanceID();
			List<FProcOfVoid> value = null;
			if (!_pnlResInstIdMap.TryGetValue(instanceID, out value))
			{
				return false;
			}
			if (value == null || value.Count <= 0)
			{
				return false;
			}
			FProcOfVoid fProcOfVoid = _returnEventStack[0];
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i] == fProcOfVoid)
				{
					if (_funcDepthMap[fProcOfVoid] != target.MaxDepth)
					{
						_funcDepthMap[fProcOfVoid] = target.MaxDepth;
					}
					return true;
				}
			}
			return false;
		}
	}

	private const string C_MaskPanelPathNameFmt = "Panel_Mask_{0}";

	private const string C_MaskSpriteObjPathNameFmt = "Panel_Mask_{0}/Sprite";

	private const int c_unused_exit_btn_depth = -1;

	private const int c_unused_instanceId = 0;

	private float bulletinClaerTime = 60f;

	private List<GameObject> mtMaskObjList;

	private float bulletinClearTimer;

	private List<string> mtStayPanelNameList;

	private Dictionary<string, RPanelAliveInfo> _mtPanelAliveRefMap;

	private List<string> mtClosedPanelNameList;

	private byte mbyReleaseCnt;

	private UIPanel _commBackgroundPanel;

	private UIPanel _commWheelGearPanel;

	private UIPanel _commButtonExitPanel;

	private UIPanel _commDectorPanel;

	private UIPanel _commPnlSettingBtnPanel;

	private PanelLoadingMinor _commMinerLoadingPanel;

	private PanelBase _dectorParent;

	private int _dectorPreviousDepth;

	private int _optinPreviousDepth;

	private CommPanelOption commPanelOption;

	private CommLoadingManager _loadingManager;

	private List<string> _mtWaitingCommPnls;

	private List<PanelBase> _bgParentLst = new List<PanelBase>();

	private ReturnManager _retuenBtnManager;

	private void Awake()
	{
		OnAutoPanelRemoveAwake();
		OnLoadingAwake();
		SingletonBase<SwipeGuestureManger>.Touch();
	}

	private void OnDestroy()
	{
		OnMaskObjDestroy();
		OnAutoPanelRemoveDestroy();
		OnCommObjDestroy();
	}

	private void Start()
	{
		OnAutoPanelRemoveStart();
		InvokeRepeating("UpdateClearUIBulletin", 0.7f, bulletinClaerTime);
	}

	private void UpdateClearUIBulletin()
	{
		if (bulletinClearTimer > 0f && bulletinClearTimer <= Time.realtimeSinceStartup)
		{
			PanelBulletin panel = BR.GCorePanelMgr.GetPanel<PanelBulletin>();
			if (panel != null)
			{
				panel.Uibulletin.CleanCache();
			}
			bulletinClearTimer = 0f;
		}
	}

	public void SetBulletinNeedClear(bool bNeed)
	{
		if (bNeed)
		{
			bulletinClearTimer = Time.realtimeSinceStartup + bulletinClaerTime;
		}
		else
		{
			bulletinClearTimer = 0f;
		}
	}

	public void OnMaskObjReady()
	{
		mtMaskObjList = new List<GameObject>();
		PanelManager gCorePanelMgr = BR.GCorePanelMgr;
		if (!gCorePanelMgr)
		{
			return;
		}
		mtMaskObjList.Clear();
		Array values = Enum.GetValues(typeof(E_MaskAnchors));
		if (values == null || values.Length <= 0)
		{
			return;
		}
		Type typeFromHandle = typeof(PanelAnchor);
		for (int i = 0; i < values.Length; i++)
		{
			E_MaskAnchors e_MaskAnchors = (E_MaskAnchors)(int)values.GetValue(i);
			int num = (int)e_MaskAnchors;
			if (Enum.IsDefined(typeFromHandle, num))
			{
				GameObject gameObject = s_subGetMaskObj(gCorePanelMgr, (PanelAnchor)num, "Panel_Mask_{0}");
				if ((bool)gameObject)
				{
					mtMaskObjList.Add(gameObject);
				}
			}
			mtMaskObjList[i].SetGoActive(!NGUITools.IsFullScreen);
		}
	}

	private void OnMaskObjDestroy()
	{
		if (mtMaskObjList != null && mtMaskObjList.Count > 0)
		{
			mtMaskObjList.Clear();
		}
		mtMaskObjList = null;
		CancelInvoke("DoUpdateScreenDetect");
	}

	private static GameObject s_subGetMaskObj(PanelManager currMgr, PanelAnchor eVal, string strChildNameFmt)
	{
		if (!currMgr)
		{
			return null;
		}
		GameObject anchorTransform = currMgr.GetAnchorTransform(eVal);
		if ((bool)anchorTransform)
		{
			string text = string.Format(strChildNameFmt, eVal.ToString()[0]);
			Transform transform = anchorTransform.transform.FindChild(text);
			if ((bool)transform)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	private void DoUpdateScreenDetect()
	{
		if (GScreenCamAdjustor.DoOnceAdjust())
		{
			AdjustRoundMask(GScreenCamAdjustor.Screen2DCamSize);
		}
	}

	private float AdjustUICam()
	{
		GameObject gameObject = GameObject.Find("PanelManager/UIRoot");
		if (!gameObject)
		{
			return 1f;
		}
		if (!GScreenCamAdjustor.Init(gameObject))
		{
			if (BR.GDeveLog)
			{
				Debug.LogWarning("畫面vs鏡頭 校準初始化失敗了");
			}
			return 1f;
		}
		InvokeRepeating("DoUpdateScreenDetect", 0f, 0.7f);
		return GScreenCamAdjustor.Screen2DCamSize;
	}

	private void AdjustAnchors(float fRatio)
	{
		if (!BR.GCorePanelMgr)
		{
			return;
		}
		List<Transform> panelAnchors = BR.GCorePanelMgr.PanelAnchors;
		if (panelAnchors == null || panelAnchors.Count <= 0)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>(6);
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Top));
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Top_Left));
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Top_Right));
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Bottom));
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Bottom_Left));
		list.Add(BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Bottom_Right));
		for (int i = 0; i < list.Count; i++)
		{
			if ((bool)list[i])
			{
				Transform transform = list[i].transform;
				transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y * fRatio);
			}
		}
	}

	private void AdjustRoundMask(float fRatio, bool bStatic = false)
	{
		PanelManager panelManager = BR.GCorePanelMgr;
		if (!panelManager)
		{
			if (!bStatic)
			{
				return;
			}
			panelManager = UnityEngine.Object.FindObjectOfType<PanelManager>();
			if (!panelManager)
			{
				return;
			}
		}
		UIRoot componentInChildren = panelManager.gameObject.GetComponentInChildren<UIRoot>();
		if ((bool)componentInChildren && componentInChildren.fitWidth)
		{
			float num = (float)componentInChildren.manualWidth * (float)Screen.height / (float)Screen.width;
			int num2 = 0;
			if (fRatio > 1f)
			{
				num2 = Mathf.RoundToInt((num - (float)componentInChildren.manualHeight) / 2f);
			}
			GameObject gameObject = s_subGetMaskObj(panelManager, PanelAnchor.Bottom, "Panel_Mask_{0}/Sprite");
			if ((bool)gameObject)
			{
				gameObject.transform.localPosition = new Vector3(0f, num2);
			}
			GameObject gameObject2 = s_subGetMaskObj(panelManager, PanelAnchor.Top, "Panel_Mask_{0}/Sprite");
			if ((bool)gameObject2)
			{
				gameObject2.transform.localPosition = new Vector3(0f, -num2);
			}
		}
	}

	private void MobileMakeAnchorFreeze()
	{
		PanelManager panelManager = BR.GCorePanelMgr;
		if (!panelManager)
		{
			panelManager = UnityEngine.Object.FindObjectOfType<PanelManager>();
			if (!panelManager)
			{
				return;
			}
		}
		List<Transform> panelAnchors = panelManager.PanelAnchors;
		if (panelAnchors == null || panelAnchors.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < panelAnchors.Count; i++)
		{
			UIAnchor component = panelAnchors[i].GetComponent<UIAnchor>();
			if ((bool)component && component.runOnlyOnce)
			{
				component.runOnlyOnce = false;
			}
		}
	}

	public void DoAdjScreen()
	{
		float fRatio = AdjustUICam();
		AdjustAnchors(fRatio);
		AdjustRoundMask(fRatio);
		MobileMakeAnchorFreeze();
	}

	public void SwitchUIMask(bool bActive)
	{
		if (NGUITools.IsFullScreen || mtMaskObjList == null || mtMaskObjList.Count <= 0)
		{
			return;
		}
		if (bActive)
		{
			NGUITools.IsForceFullScreen = false;
			for (int i = 0; i < mtMaskObjList.Count; i++)
			{
				GlobalFunc.SetGOActive(mtMaskObjList[i], bActive);
			}
		}
		else
		{
			for (int j = 0; j < mtMaskObjList.Count; j++)
			{
				GlobalFunc.SetGOActive(mtMaskObjList[j], bActive);
			}
			NGUITools.IsForceFullScreen = true;
		}
	}

	private void OnAutoPanelRemoveAwake()
	{
		mtStayPanelNameList = new List<string>();
		_mtPanelAliveRefMap = new Dictionary<string, RPanelAliveInfo>();
	}

	private void OnAutoPanelRemoveStart()
	{
		BR.GCorePanelMgr.AddOnActivePanelDo(OnCallPanelDo);
		InvokeRepeating("UpdateRemoveClosedPanel", 0.7f, 1f);
	}

	private void OnAutoPanelRemoveDestroy()
	{
		if (mtStayPanelNameList != null && mtStayPanelNameList.Count > 0)
		{
			mtStayPanelNameList.Clear();
		}
		mtStayPanelNameList = null;
		if (_mtPanelAliveRefMap != null && _mtPanelAliveRefMap.Count > 0)
		{
			foreach (RPanelAliveInfo value in _mtPanelAliveRefMap.Values)
			{
				value.Dispose();
			}
			_mtPanelAliveRefMap.Clear();
		}
		_mtPanelAliveRefMap = null;
		if (mtClosedPanelNameList != null && mtClosedPanelNameList.Count > 0)
		{
			mtClosedPanelNameList.Clear();
		}
		mtClosedPanelNameList = null;
	}

	private void UpdateRemoveClosedPanel()
	{
		if (DoPolicyRemove(BR.EfficacyPolicy) && mbyReleaseCnt >= 10)
		{
			BR.DoHeavyReleaseOnce();
			mbyReleaseCnt = 0;
		}
	}

	private bool DoPolicyRemove(E_LvHighLow eLv)
	{
		if (mtClosedPanelNameList == null)
		{
			return false;
		}
		if (eLv == E_LvHighLow.High)
		{
			return false;
		}
		int num = 1;
		if (eLv == E_LvHighLow.Medium)
		{
			num = 3;
		}
		if (mtClosedPanelNameList.Count <= num)
		{
			return false;
		}
		int num2 = 0;
		for (int num3 = mtClosedPanelNameList.Count - 1; num3 >= 0; num3--)
		{
			RPanelAliveInfo rPanelAliveInfo = default(RPanelAliveInfo);
			string text = mtClosedPanelNameList[num3];
			if (_mtPanelAliveRefMap != null && _mtPanelAliveRefMap.Count > 0 && _mtPanelAliveRefMap.ContainsKey(text))
			{
				rPanelAliveInfo = _mtPanelAliveRefMap[text];
			}
			if (!rPanelAliveInfo.IsAvailable || !rPanelAliveInfo.HasAliveRef())
			{
				mtClosedPanelNameList.RemoveAt(num3);
				BR.GCorePanelMgr.RemovePanel(text);
				num2++;
			}
		}
		return num2 > 0;
	}

	internal void OnCallPanelDo(string strPanelName)
	{
		if (mtClosedPanelNameList != null && mtClosedPanelNameList.Count > 0 && mtClosedPanelNameList.Contains(strPanelName))
		{
			mtClosedPanelNameList.Remove(strPanelName);
		}
	}

	internal void DoRecToClosed(PanelBase cPanel)
	{
		string item = cPanel.name;
		if (!mtStayPanelNameList.Contains(item))
		{
			if (mtClosedPanelNameList == null)
			{
				mtClosedPanelNameList = new List<string>();
			}
			if (!mtClosedPanelNameList.Contains(cPanel.name))
			{
				mtClosedPanelNameList.Insert(0, cPanel.name);
			}
		}
	}

	public void AddPanelAliveRef(string strPanelName, UnityEngine.Object objRef)
	{
		if ((bool)objRef)
		{
			if (_mtPanelAliveRefMap == null)
			{
				_mtPanelAliveRefMap = new Dictionary<string, RPanelAliveInfo>();
			}
			if (!_mtPanelAliveRefMap.ContainsKey(strPanelName))
			{
				_mtPanelAliveRefMap.Add(strPanelName, new RPanelAliveInfo(strPanelName, objRef));
			}
			else
			{
				_mtPanelAliveRefMap[strPanelName].AddAlive(objRef);
			}
		}
	}

	public void DelPanelAliveRef(UnityEngine.Object objRef)
	{
		if (BR.IsShuttingdown || !objRef || _mtPanelAliveRefMap == null)
		{
			return;
		}
		foreach (RPanelAliveInfo value in _mtPanelAliveRefMap.Values)
		{
			if (value.IsAvailable)
			{
				value.RemAlive(objRef);
			}
		}
	}

	public void AddNoPolicyRemove(string strPanelName)
	{
		if (!mtStayPanelNameList.Contains(strPanelName))
		{
			mtStayPanelNameList.Add(strPanelName);
		}
	}

	private void OnCommPnlLaunchDone(PanelRes resObj, ExceptionBase resException, params object[] args)
	{
		string item = resObj.name;
		if (_mtWaitingCommPnls != null && _mtWaitingCommPnls.Contains(item))
		{
			_mtWaitingCommPnls.Remove(item);
		}
		if (_mtWaitingCommPnls.Count <= 0)
		{
			OnCommReturnBtnReady();
			OnCommObjsReady();
			doSwitchReturnBtn(bIsShow: true);
			OnCommObjStart();
		}
	}

	private void LaunchOneCommPanel(string strPanelName, PanelAnchor anchorTo)
	{
		if (_mtWaitingCommPnls == null)
		{
			_mtWaitingCommPnls = new List<string>();
		}
		if (!_mtWaitingCommPnls.Contains(strPanelName))
		{
			_mtWaitingCommPnls.Add(strPanelName);
		}
		BR.GCorePanelMgr.LaunchPanel(strPanelName, anchorTo, OnCommPnlLaunchDone, PanelControlOption.DontDo);
	}

	private void OnCommObjsReady()
	{
		_commBackgroundPanel = BR.GCorePanelMgr.GetPanel("CommPanel_BgCover").NGUIPanel;
		_commWheelGearPanel = BR.GCorePanelMgr.GetPanel("CommPanel_WheelGear").NGUIPanel;
		_commDectorPanel = BR.GCorePanelMgr.GetPanel("CommPanel_Decor").NGUIPanel;
		_commPnlSettingBtnPanel = BR.GCorePanelMgr.GetPanel("CommPanel_main_option").NGUIPanel;
		commPanelOption = _commPnlSettingBtnPanel.GetComponent<CommPanelOption>();
	}

	public void DoGameCommInit()
	{
		LaunchOneCommPanel("CommPanel_BgCover", PanelAnchor.Center);
		LaunchOneCommPanel("CommPanel_WheelGear", PanelAnchor.Center);
		LaunchOneCommPanel("CommPanel_Decor", PanelAnchor.Top_Left);
		LaunchOneCommPanel("CommPanel_main_option", PanelAnchor.Top_Right);
		LaunchOneCommPanel("CommPanel_ReturnButton", PanelAnchor.Top_Right);
	}

	private void OnCommObjStart()
	{
		InitCommObjAnchor();
		HideAllCommObjs();
	}

	private void OnCommObjDestroy()
	{
		RemoveAllReturnEvent();
	}

	private void InitCommObjAnchor()
	{
		_commBackgroundPanel.gameObject.SetGoActive(bActive: true);
		_commWheelGearPanel.gameObject.SetGoActive(bActive: true);
		_commDectorPanel.gameObject.SetGoActive(bActive: true);
		_commPnlSettingBtnPanel.gameObject.SetGoActive(bActive: true);
		_commMinerLoadingPanel.gameObject.SetGoActive(bActive: true);
	}

	private void HideAllCommObjs()
	{
		DoSwitchCommBackground(bActive: false, null);
		doSwitchReturnBtn(bIsShow: false);
		SetCommObjView(PanelCommObj.Dector, isShow: false);
		SetCommObjView(PanelCommObj.PnlSettingBtn, isShow: false);
		SetCommObjView(PanelCommObj.WheelGear, isShow: false);
		SetCommObjView(PanelCommObj.Loading, isShow: false);
	}

	private void refreshCommBGShow()
	{
		bool flag = _bgParentLst.Count > 0;
		GlobalFunc.SetGOActive(_commBackgroundPanel, flag);
		if (flag)
		{
			_commBackgroundPanel.depth = _bgParentLst[0].NGUIPanel.depth - 1;
		}
	}

	internal void DoSwitchCommBackground(bool bActive, PanelBase pnlParent, bool bIsBgClipping = false)
	{
		if (!_commBackgroundPanel && BR.GDeveLog)
		{
			Debug.LogWarning("共用背景原件不存在");
			return;
		}
		if (bActive)
		{
			if (pnlParent == null && BR.GDeveLog)
			{
				Debug.LogWarning("想啟用共用背景但不存在父親層級Panel");
				return;
			}
			if (_bgParentLst.Contains(pnlParent))
			{
				_bgParentLst.Remove(pnlParent);
			}
			_bgParentLst.Insert(0, pnlParent);
			if (bIsBgClipping)
			{
				_commBackgroundPanel.clipping = UIDrawCall.Clipping.SoftClip;
			}
			else
			{
				_commBackgroundPanel.clipping = UIDrawCall.Clipping.None;
			}
		}
		else if (pnlParent != null && _bgParentLst.Contains(pnlParent))
		{
			_bgParentLst.Remove(pnlParent);
		}
		refreshCommBGShow();
	}

	private void OnLoadingAwake()
	{
		_loadingManager = new CommLoadingManager();
	}

	private void StartLoadTimeCount()
	{
		if (!_loadingManager.isPnlLaunchStart)
		{
			_loadingManager.isPnlLaunchStart = true;
			_loadingManager.StartTime = Time.time;
			InvokeRepeating("UpdateLoadWaitTime", _loadingManager.OverTime, _loadingManager.OverTime);
		}
	}

	private void CheckLoadingShow()
	{
		if (_loadingManager.NeedShow)
		{
			if (BR.GDeveLog)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Loading wait time: ");
				stringBuilder.Append(_loadingManager.WaitTime.ToString("F2"));
				stringBuilder.Append(" with : ");
				using (Dictionary<string, FStrFunc>.Enumerator enumerator = _loadingManager.PanelOnLoadingList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						stringBuilder.Append(enumerator.Current.Key);
						if (enumerator.Current.Value != null)
						{
							string value = enumerator.Current.Value();
							if (!string.IsNullOrEmpty(value))
							{
								stringBuilder.Append(value);
							}
						}
						stringBuilder.Append(" ");
					}
				}
				Debug.Log(stringBuilder);
			}
			SetCommObjView(PanelCommObj.Loading, isShow: true);
		}
		else
		{
			SetCommObjView(PanelCommObj.Loading, isShow: false);
			if (_loadingManager.PanelOnLoadingList.Count <= 0)
			{
				ResetLoadTime(bResetLaunchStart: true);
				CancelInvoke("UpdateLoadWaitTime");
			}
		}
	}

	private void UpdateLoadWaitTime()
	{
		_loadingManager.WaitTime = Time.time - _loadingManager.StartTime;
		CheckLoadingShow();
	}

	public void OnGetLoadingMinor()
	{
		_commMinerLoadingPanel = BR.GCorePanelMgr.GetPanel("panel_loading_minor") as PanelLoadingMinor;
		if ((bool)_commMinerLoadingPanel)
		{
			BR.GPanelMgr.AddNoPolicyRemove("panel_loading_minor");
			GlobalFunc.SetGOActive(_commMinerLoadingPanel, bActive: false);
		}
	}

	public void AddToPnlOnLoadingList(string name, FStrFunc showOnWaitTooLong = null)
	{
		if (_loadingManager != null && !_loadingManager.PanelOnLoadingList.ContainsKey(name))
		{
			_loadingManager.PanelOnLoadingList.Add(name, showOnWaitTooLong);
			if (_loadingManager.PanelOnLoadingList.Count <= 0)
			{
				StartLoadTimeCount();
			}
		}
	}

	public void RemoveFromPnlLoadingList(string name)
	{
		if (_loadingManager != null && _loadingManager.PanelOnLoadingList.ContainsKey(name))
		{
			_loadingManager.PanelOnLoadingList.Remove(name);
			CheckLoadingShow();
		}
	}

	public void RegPureNeedShow(string strReqKey)
	{
		if (_loadingManager != null && !_loadingManager.ObjShowLoadingList.Contains(strReqKey))
		{
			_loadingManager.ObjShowLoadingList.Add(strReqKey);
			CheckLoadingShow();
		}
	}

	public void UnRegPureNeedShow(string strReqKey)
	{
		if (_loadingManager != null && _loadingManager.ObjShowLoadingList.Contains(strReqKey))
		{
			_loadingManager.ObjShowLoadingList.Remove(strReqKey);
			CheckLoadingShow();
		}
	}

	public void RemoveAllLoadingList()
	{
		if (_loadingManager != null)
		{
			_loadingManager.ObjShowLoadingList.Clear();
			_loadingManager.PanelOnLoadingList.Clear();
			CheckLoadingShow();
		}
	}

	public void ResetLoadTime(bool bResetLaunchStart = false)
	{
		if (_loadingManager != null)
		{
			if (bResetLaunchStart)
			{
				_loadingManager.isPnlLaunchStart = false;
			}
			_loadingManager.StartTime = Time.time;
			_loadingManager.WaitTime = 0f;
		}
	}

	public void LoadingList()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Loading Minor List: ");
		stringBuilder.Append("\nPanelOnLoadingList: ");
		foreach (KeyValuePair<string, FStrFunc> panelOnLoading in _loadingManager.PanelOnLoadingList)
		{
			stringBuilder.Append(panelOnLoading.Key);
			stringBuilder.Append(" ");
		}
		stringBuilder.Append("\nObjShowLoadingList: ");
		for (int i = 0; i < _loadingManager.ObjShowLoadingList.Count; i++)
		{
			stringBuilder.Append(_loadingManager.ObjShowLoadingList[i]);
			stringBuilder.Append(" ");
		}
		Debug.Log(stringBuilder);
	}

	public void SetCommObjView(PanelCommObj commObjType, bool isShow)
	{
		switch (commObjType)
		{
		case PanelCommObj.Dector:
			if (_commDectorPanel != null)
			{
				_commDectorPanel.gameObject.SetGoActive(isShow);
			}
			break;
		case PanelCommObj.PnlSettingBtn:
			if (_commPnlSettingBtnPanel != null)
			{
				_commPnlSettingBtnPanel.gameObject.SetGoActive(isShow);
			}
			break;
		case PanelCommObj.WheelGear:
			if (_commWheelGearPanel != null)
			{
				_commWheelGearPanel.gameObject.SetGoActive(isShow);
			}
			break;
		case PanelCommObj.Loading:
			if (_commMinerLoadingPanel != null)
			{
				if (isShow)
				{
					_commMinerLoadingPanel.Open();
				}
				else
				{
					_commMinerLoadingPanel.Close();
				}
			}
			break;
		}
	}

	public int GetCommObjDepth(PanelCommObj commObjType)
	{
		switch (commObjType)
		{
		case PanelCommObj.Dector:
			return _commDectorPanel.depth;
		case PanelCommObj.PnlSettingBtn:
			return _commPnlSettingBtnPanel.depth;
		case PanelCommObj.WheelGear:
			return _commWheelGearPanel.depth;
		case PanelCommObj.Loading:
			return _commMinerLoadingPanel.UIPanel.depth;
		default:
			return 0;
		}
	}

	public void SetCommObjDepth(PanelCommObj commObjType, int depth)
	{
		switch (commObjType)
		{
		case PanelCommObj.Dector:
			_commDectorPanel.depth = depth;
			break;
		case PanelCommObj.PnlSettingBtn:
			_commPnlSettingBtnPanel.depth = depth;
			break;
		case PanelCommObj.WheelGear:
			_commWheelGearPanel.depth = depth;
			break;
		case PanelCommObj.Loading:
			_commMinerLoadingPanel.UIPanel.depth = depth;
			break;
		}
	}

	public void SetCommObj(PanelCommObj commObjType, bool isShow, PanelBase parentBase = null)
	{
		UIPanel uIPanel = null;
		UIPanel uIPanel2 = null;
		if (parentBase != null)
		{
			uIPanel2 = parentBase.GetComponent<UIPanel>();
		}
		switch (commObjType)
		{
		case PanelCommObj.Loading:
			uIPanel = _commMinerLoadingPanel.UIPanel;
			if ((bool)uIPanel2)
			{
				uIPanel.depth = PanelToReturnBtnDepth(uIPanel2);
			}
			break;
		case PanelCommObj.Dector:
		{
			uIPanel = _commDectorPanel;
			PanelBase panel = BR.GCorePanelMgr.GetPanel("panel_main_titlelist");
			UIPanel uIPanel3 = ((!(panel == null)) ? panel.GetComponent<UIPanel>() : null);
			if ((bool)uIPanel2)
			{
				_dectorParent = parentBase;
				_dectorPreviousDepth = uIPanel.depth;
				uIPanel.depth = ((!(uIPanel3 != null) || !uIPanel3.gameObject.activeSelf || uIPanel3.depth <= uIPanel2.depth) ? uIPanel2.depth : uIPanel3.depth);
			}
			else
			{
				uIPanel.depth = ((!(uIPanel3 != null) || !uIPanel3.gameObject.activeSelf || uIPanel3.depth <= _dectorPreviousDepth) ? _dectorPreviousDepth : uIPanel3.depth);
			}
			break;
		}
		case PanelCommObj.PnlSettingBtn:
			uIPanel = _commPnlSettingBtnPanel;
			commPanelOption.ShowAllBtnController(isShow: true);
			if ((bool)uIPanel2)
			{
				_optinPreviousDepth = uIPanel.depth;
				if (uIPanel2.name == "panel_battle")
				{
					commPanelOption.ShowBtnController(PanelOptionBtn.Mail, isShow: false);
					commPanelOption.ShowBtnController(PanelOptionBtn.Friend, isShow: false);
				}
				else if (uIPanel2.name == "panel_dungeon")
				{
					commPanelOption.ShowBtnController(PanelOptionBtn.Mail, isShow: false);
					commPanelOption.ShowBtnController(PanelOptionBtn.Friend, isShow: false);
					commPanelOption.ShowBtnController(PanelOptionBtn.Live, isShow: false);
				}
			}
			else
			{
				uIPanel.depth = _optinPreviousDepth;
			}
			break;
		case PanelCommObj.WheelGear:
			uIPanel = _commWheelGearPanel;
			if ((bool)uIPanel2)
			{
				uIPanel.depth = uIPanel2.depth - 1;
			}
			break;
		}
		uIPanel.gameObject.SetGoActive(isShow);
	}

	public void UpdateCommObjDepth(PanelBase parent)
	{
		if (_bgParentLst != null && _bgParentLst.Count > 0 && parent != null && _bgParentLst[0] == parent)
		{
			refreshCommBGShow();
		}
		else if (_dectorParent != null && _dectorParent == parent)
		{
			UIPanel component = parent.GetComponent<UIPanel>();
			if (component != null)
			{
				SetCommObjDepth(PanelCommObj.Dector, PanelToReturnBtnDepth(component));
			}
			else
			{
				_commDectorPanel.gameObject.SetGoActive(bActive: false);
			}
		}
		if (_retuenBtnManager != null && _retuenBtnManager.OnPanelDepthChange(parent))
		{
			fixReturnBtnDepth();
		}
	}

	private static int PanelToReturnBtnDepth(UIPanel cPnl, bool bIsBackground = false)
	{
		if (!cPnl)
		{
			return -1;
		}
		if (bIsBackground)
		{
			return cPnl.depth + 2;
		}
		return cPnl.depth + 1;
	}

	private void OnCommReturnBtnReady()
	{
		_retuenBtnManager = new ReturnManager();
		_commButtonExitPanel = BR.GCorePanelMgr.GetPanel("CommPanel_ReturnButton").NGUIPanel;
		UIButton component = _commButtonExitPanel.transform.GetChild(0).GetComponent<UIButton>();
		UIEventListener.Get(component.gameObject).onClick = DoReturnFunc;
	}

	private void fixReturnBtnDepth(bool bIsShowExit = true)
	{
		if (!bIsShowExit || !(_commButtonExitPanel != null))
		{
			return;
		}
		int num = _retuenBtnManager.CurrDepth;
		if (num == -1 && _commBackgroundPanel != null && _commBackgroundPanel.depth > _commButtonExitPanel.depth)
		{
			num = PanelToReturnBtnDepth(_commBackgroundPanel, bIsBackground: true);
			if (BR.GDeveLog)
			{
				Debug.Log("強制補修正了 通用返回按鈕的高度");
			}
		}
		int mainTitleDepth = GetMainTitleDepth();
		if (num <= mainTitleDepth)
		{
			num = mainTitleDepth + 2;
		}
		// 地区地图的默认返回事件（panel_district_map.Back）只比地图面板高 1。摘掉
		// panel_delegation 残留的 HideSubPanel 后，返回按钮会落到引导遮罩之下、第一次点击被吞；
		// 地图面板存在时把它抬到所有面板之上。AVG 激活期间 doSwitchReturnBtn 会隐藏按钮，
		// 不会压住 AVG 的「略过」。
		if (BR.GCorePanelMgr != null && BR.GCorePanelMgr.HasPanel("panel_district_map"))
		{
			num += 100;
		}
		_commButtonExitPanel.depth = num;
	}

	/// <summary>
	/// AVG panels draw their own 略过 / 自动播放 buttons at the top-right, so the common return
	/// button must never be shown while one of them is active (a return event pushed by the world
	/// map or a panel underneath otherwise lifts it above the skip button).
	/// </summary>
	private bool IsAvgPanelShowing()
	{
		PanelManager panelManager = SingletonBase<PanelManager>.FInstanced;
		if (panelManager == null)
		{
			return false;
		}
		PanelBase panel = panelManager.GetPanel(PanelNameDefine.PANEL_AVG);
		if (panel != null && panel.IsActive)
		{
			return true;
		}
		panel = panelManager.GetPanel(PanelNameDefine.PANEL_AVG_WINDOW);
		return panel != null && panel.IsActive;
	}

	/// <summary>Re-evaluate the common return button against the current return-event stack.</summary>
	public void RefreshReturnBtn()
	{
		if (_retuenBtnManager != null)
		{
			doSwitchReturnBtn(_retuenBtnManager.HasEvent);
		}
	}

	private void doSwitchReturnBtn(bool bIsShow)
	{
		if (_commButtonExitPanel != null)
		{
			if (bIsShow && IsAvgPanelShowing())
			{
				bIsShow = false;
			}
			_commButtonExitPanel.gameObject.SetGoActive(bIsShow);
			fixReturnBtnDepth(bIsShow);
		}
	}

	private int GetMainTitleDepth()
	{
		if (!BR.GCorePanelMgr)
		{
			return -1;
		}
		PanelBase panel = BR.GCorePanelMgr.GetPanel("panel_main_titlelist");
		if (!panel || !panel.NGUIPanel || !panel.gameObject.activeSelf)
		{
			return -1;
		}
		return panel.NGUIPanel.depth;
	}

	public void RemoveAllReturnEvent()
	{
		if (_retuenBtnManager != null)
		{
			_retuenBtnManager.DoRemoveAllEvent();
		}
		doSwitchReturnBtn(bIsShow: false);
	}

	public void PushReturnEvent(FProcOfVoid returnEvent, UnityEngine.Object oTar = null)
	{
		if (returnEvent == null)
		{
			return;
		}
		UIPanel uIPanel = null;
		if (oTar == null && returnEvent.Target != null && returnEvent.Target is UnityEngine.Object)
		{
			oTar = returnEvent.Target as UnityEngine.Object;
		}
		if (oTar != null)
		{
			if (oTar is GameObject)
			{
				uIPanel = GlobalFunc.GetFirstParentComponent<UIPanel>(oTar as GameObject);
			}
			else if (oTar is UIPanel)
			{
				uIPanel = returnEvent.Target as UIPanel;
			}
			else if (oTar is PanelBase)
			{
				uIPanel = (oTar as PanelBase).NGUIPanel;
			}
			else if (oTar is Component)
			{
				uIPanel = GlobalFunc.GetFirstParentComponent<UIPanel>(oTar as Component);
			}
		}
		if (uIPanel == null)
		{
			Debug.LogError(returnEvent.ToString() + "指定返回的方法 找不到目標介面UIPanel物件");
			return;
		}
		bool bIsShow = _retuenBtnManager.DoAddEvent(uIPanel, returnEvent);
		doSwitchReturnBtn(bIsShow);
	}

	public void RemoveReturnEvent(FProcOfVoid returnEvent)
	{
		bool bIsShow = _retuenBtnManager.DoRemoveEvent(returnEvent);
		doSwitchReturnBtn(bIsShow);
	}

	public void SubPanelChangeReturnBtnDepth(FProcOfVoid returnEvent, PanelBase subPanel)
	{
		if ((bool)subPanel)
		{
			int iDepth = PanelToReturnBtnDepth(subPanel.NGUIPanel);
			if (_retuenBtnManager.DoChangeEventDepth(returnEvent, iDepth))
			{
				fixReturnBtnDepth();
			}
		}
	}

	public void TutorForceNowReturnBtnDepth(UITutorialExitBtnDepthCtrl cComp)
	{
		PanelBase firstParentComponent = GlobalFunc.GetFirstParentComponent<PanelBase>(cComp);
		if (!firstParentComponent)
		{
			Debug.LogError("無法取得新手教學物件" + cComp.name + "的UIPanel!");
			return;
		}
		int num = PanelToReturnBtnDepth(firstParentComponent.NGUIPanel);
		PanelBase nowTopPanel = BR.GCorePanelMgr.GetNowTopPanel(PanelGroup.GameUI);
		if ((bool)nowTopPanel && nowTopPanel != firstParentComponent && num < nowTopPanel.MaxDepth)
		{
			fixReturnBtnDepth();
		}
		else
		{
			_commButtonExitPanel.depth = num;
		}
	}

	public void OnPanelDisableRemoveReturnEvent(PanelRes cRes)
	{
		if (_retuenBtnManager != null && !_retuenBtnManager.DoClearPanelResEve(cRes))
		{
			doSwitchReturnBtn(bIsShow: false);
		}
	}

	public void DoReturnFunc(GameObject obj = null)
	{
		FProcOfVoid fRetFun = null;
		if (_retuenBtnManager != null)
		{
			if (_retuenBtnManager.TryPop(out fRetFun))
			{
				fRetFun?.Invoke();
			}
			doSwitchReturnBtn(_retuenBtnManager.HasEvent);
		}
	}

	public void DoAllReturnFunc(int loopMax = 10)
	{
		FProcOfVoid fRetFun = null;
		if (_retuenBtnManager == null)
		{
			return;
		}
		int num = loopMax;
		while (_retuenBtnManager.HasEvent && num > 0)
		{
			if (_retuenBtnManager.TryPop(out fRetFun))
			{
				fRetFun?.Invoke();
			}
			num--;
		}
		doSwitchReturnBtn(_retuenBtnManager.HasEvent);
	}

	public bool HasReturnEvent()
	{
		if (_retuenBtnManager == null)
		{
			return false;
		}
		return _retuenBtnManager.HasEvent;
	}

	public void ForceCloseReturnBtn(bool excuteEvt = true)
	{
		if (excuteEvt)
		{
			DoAllReturnFunc();
		}
		else
		{
			GlobalFunc.SetGOActive(_commButtonExitPanel, bActive: false);
		}
	}
}
