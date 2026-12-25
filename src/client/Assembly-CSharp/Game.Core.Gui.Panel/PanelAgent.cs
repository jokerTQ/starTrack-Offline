using System;
using System.Collections.Generic;
using System.Linq;
using Defines;
using Game.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Res;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelAgent : MonoBehaviour
	{
		private const float c_max_full_loading_rate_resOp = 0.5f;

		private const float c_max_full_loading_rate_complete = 1f;

		private const float c_original_loading_rate = 0.01f;

		private const float c_faster_loading_rate = 0.15f;

		private const float TEMP_LOAD_PROGRESS_MAX = 0.99f;

		private const float TEMP_LOAD_END_STOP_TIME = 0.3f;

		private float _expectedTime;

		private float _waitMaxTime;

		private float _tempLoadStartTime;

		private Dictionary<string, ResCbAcquire<PanelRes>> _callBackList = new Dictionary<string, ResCbAcquire<PanelRes>>();

		private PanelLoader _loder = new PanelLoader();

		private PanelPool _pool = new PanelPool();

		private Dictionary<string, Action> _beForeEnableMap = new Dictionary<string, Action>();

		private List<string> _mtShowLoadingPnls;

		private IProgresser _currProgress;

		private Dictionary<string, List<PanelLaunchSetting>> _settingMap = new Dictionary<string, List<PanelLaunchSetting>>();

		private Dictionary<string, object[]> _paramsMap = new Dictionary<string, object[]>();

		private EventDispatcher<PanelEvent> _evnetDispatcher = new EventDispatcher<PanelEvent>();

		private object[] _emptyParameters = new object[0];

		private int _waitTooLongErrorID;

		public EventDispatcher<PanelEvent> EventDispatcher => _evnetDispatcher;

		internal void AddSetting(string panelName, GameObject parent, PanelControlOption option, int layer, PanelGroup group)
		{
			List<PanelLaunchSetting> value = null;
			PanelLaunchSetting panelLaunchSetting = null;
			if (!_settingMap.TryGetValue(panelName, out value) || value == null)
			{
				if (value == null)
				{
					value = new List<PanelLaunchSetting>();
				}
				_settingMap[panelName] = value;
			}
			if (value.Count > 0)
			{
				int num = -1;
				for (int num2 = value.Count - 1; num2 >= 0; num2--)
				{
					if (!value[num2])
					{
						value.RemoveAt(num2);
					}
					else if (value[num2].IsSameContentSetting(panelName, parent, option, layer, group))
					{
						if (num2 == value.Count - 1)
						{
							return;
						}
						num = num2;
						break;
					}
				}
				if (num > 0)
				{
					panelLaunchSetting = value[num];
					value.RemoveAt(num);
				}
			}
			if (!panelLaunchSetting)
			{
				panelLaunchSetting = PanelLaunchSetting.Create(panelName, parent, option, layer, group);
			}
			value.Add(panelLaunchSetting);
		}

		internal bool RemoveSetting(string strPanelName)
		{
			if (string.IsNullOrEmpty(strPanelName))
			{
				return true;
			}
			List<PanelLaunchSetting> value = null;
			if (!_settingMap.TryGetValue(strPanelName, out value))
			{
				return true;
			}
			if (value != null && value.Count > 0)
			{
				for (int num = value.Count - 1; num >= 0; num--)
				{
					if ((bool)value[num])
					{
						UnityEngine.Object.DestroyImmediate(value[num]);
					}
				}
				value.Clear();
			}
			_settingMap.Remove(strPanelName);
			return true;
		}

		internal List<PanelLaunchSetting> GetSettings(string strPanelName)
		{
			List<PanelLaunchSetting> value = null;
			if (!_settingMap.TryGetValue(strPanelName, out value))
			{
				return null;
			}
			return value;
		}

		internal void RemoveAllSetting()
		{
			if (_settingMap.Count <= 0)
			{
				return;
			}
			List<PanelLaunchSetting>[] array = _settingMap.Values.ToArray();
			if (array == null || array.Length <= 0)
			{
				_settingMap.Clear();
				return;
			}
			foreach (List<PanelLaunchSetting> list in array)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if ((bool)list[j])
					{
						UnityEngine.Object.DestroyImmediate(list[j]);
					}
					list.Clear();
				}
			}
			_settingMap.Clear();
		}

		internal object[] GetCustomParms(string strPanelName)
		{
			object[] value = null;
			if (!_paramsMap.TryGetValue(strPanelName, out value))
			{
				return _emptyParameters;
			}
			return value;
		}

		internal void OnLoadPanelComplete(PanelRes res)
		{
			string strPanelName = res.name;
			AddPanelRes(res.name, res);
			InvokeAndClearCallBack(strPanelName, null);
		}

		internal ResOp<PanelRes> Launch(string panelName, GameObject parent, ResCbAcquire<PanelRes> cb, PanelControlOption option, int layer, PanelGroup group, params object[] args)
		{
			AddSetting(panelName, parent, option, layer, group);
			if (cb != null)
			{
				AddCallBack(panelName, cb);
			}
			_paramsMap[panelName] = args;
			ResOp<PanelRes> resOp = null;
			if (_loder.IsLoading(panelName))
			{
				resOp = _loder.GetLoadingPanel(panelName);
				Timing.RunCoroutine(HandleWaitLoadingPanel(panelName, resOp, args), GetInstanceID(), "PanelAgent.HandleWaitLoadingPanel:" + panelName);
			}
			else
			{
				resOp = CreateResOp(panelName);
				GlobalTutorialCtrl.FDenyAllClick = true;
				if (resOp != null)
				{
					CheckOpenFullLoadingCover(panelName);
					Timing.RunCoroutine(HandleLoadPanel(panelName, resOp, args), GetInstanceID(), "PanelAgent.HandleLoadPanel:" + panelName);
				}
				else
				{
					OnLoadedPanelDone(panelName, args);
				}
			}
			return resOp;
		}

		public void Release(string panelName)
		{
			RemoveSetting(panelName);
			if (_paramsMap.ContainsKey(panelName))
			{
				_paramsMap.Remove(panelName);
			}
			_pool.RemovePanel(panelName);
			if (_beForeEnableMap.ContainsKey(panelName))
			{
				_beForeEnableMap.Remove(panelName);
			}
			ClearCallBack(panelName);
		}

		public void ReleaseAll()
		{
			RemoveAllSetting();
			_paramsMap.Clear();
			_beForeEnableMap.Clear();
			_pool.RemoveAllPanel();
			_callBackList.Clear();
		}

		public PanelBase GetPanel(Type type)
		{
			return _pool.GetPanel(type);
		}

		public PanelBase GetPanel(string panelName)
		{
			return _pool.GetPanel(panelName);
		}

		public PanelRes GetPanelRes(string panelName)
		{
			return _pool.GetPanelRes(panelName);
		}

		public bool HasPanel(string name)
		{
			return _pool.HasPanel(name);
		}

		public bool IsPanelLoading(string name)
		{
			return _loder.IsLoading(name);
		}

		internal void AddCallBack_BeforeEnable(string strPanelName, Action actCb)
		{
			if (!string.IsNullOrEmpty(strPanelName) && actCb != null)
			{
				if (!_beForeEnableMap.ContainsKey(strPanelName))
				{
					_beForeEnableMap.Add(strPanelName, null);
				}
				if (!_beForeEnableMap[strPanelName].Exists(actCb))
				{
					Dictionary<string, Action> beForeEnableMap;
					Dictionary<string, Action> dictionary = (beForeEnableMap = _beForeEnableMap);
					string key;
					string key2 = (key = strPanelName);
					Action a = beForeEnableMap[key];
					dictionary[key2] = (Action)Delegate.Combine(a, actCb);
				}
			}
		}

		internal void DoBeforePanelEnable(string strPanelName)
		{
			if (!string.IsNullOrEmpty(strPanelName))
			{
				Action value = null;
				if (_beForeEnableMap.TryGetValue(strPanelName, out value))
				{
					value?.Invoke();
					value = null;
					_beForeEnableMap.Remove(strPanelName);
				}
			}
		}

		public void AddCallBack_AfterEnable(string panelName, ResCbAcquire<PanelRes> cb)
		{
			AddCallBack(panelName, cb);
		}

		private ResOp<PanelRes> CreateResOp(string panelName)
		{
			if (HasPanel(panelName))
			{
				return null;
			}
			return _loder.Load(panelName);
		}

		private IEnumerator<float> HandleLoadPanel(string strPanelName, ResOp<PanelRes> op, params object[] args)
		{
			BR.gMemStart("PanelAgent.HandleLoadPanel " + strPanelName);
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.AddToPnlOnLoadingList(strPanelName);
			}
			while (!op.IsDone)
			{
				try
				{
					if (_currProgress != null && _currProgress.ForceProgress < 0.5f)
					{
						_currProgress.ForceProgress = Mathf.Min(_currProgress.ForceProgress + 0.01f, 0.5f);
					}
				}
				catch (Exception E)
				{
					Debug.LogError(E.Message + E.StackTrace);
				}
				yield return Timing.WaitForOneFrame;
			}
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RemoveFromPnlLoadingList(strPanelName);
				BR.GPanelMgr.UnRegPureNeedShow("Open" + strPanelName);
			}
			if (op.Error != null)
			{
				Log.Exception(op.Error, "Panel Agent HandleLoadPanel Exception");
				_loder.Cancel(strPanelName);
				_evnetDispatcher.Dispatch(2, new PanelEvent(strPanelName));
			}
			else
			{
				AddPanelRes(strPanelName, op.ResObj);
			}
			InvokeAndClearCallBack(strPanelName, op, args);
			while (_currProgress != null && _currProgress.ForceProgress < 1f)
			{
				_currProgress.ForceProgress = Mathf.Min(_currProgress.ForceProgress + 0.15f, 1f);
				yield return Timing.WaitForOneFrame;
			}
			CheckCloseFullLoadingCover(strPanelName);
			BR.gMemStop("PanelAgent.HandleLoadPanel " + strPanelName);
		}

		private IEnumerator<float> HandleWaitLoadingPanel(string strPanelName, ResOp<PanelRes> op, params object[] args)
		{
			while (!op.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			OnLoadedPanelDone(strPanelName, args);
		}

		private void OnLoadedPanelDone(string strPanelName, params object[] args)
		{
			_evnetDispatcher.Dispatch(1, new PanelEvent(strPanelName));
			InvokeAndClearCallBack(strPanelName, null, args);
		}

		private void CheckOpenFullLoadingCover(string strPanelName)
		{
			if (!PanelTool.IsLoadingPanelOpen() && !HasPanel(strPanelName) && PubConsts.C_SLOW_LOADING_PANELS.Contains(strPanelName))
			{
				if (_mtShowLoadingPnls == null)
				{
					_mtShowLoadingPnls = new List<string>();
				}
				if (!_mtShowLoadingPnls.Contains(strPanelName))
				{
					_mtShowLoadingPnls.Add(strPanelName);
				}
				OpenLoadingPanel();
			}
		}

		public void OpenTempLoadingPanel(float expectedTime, TempLoadingErrorCode waitTooLongErrorID, float waitMaxTime)
		{
			if (_currProgress != null)
			{
				Log.Error("錯誤! 目前已正在載入中");
				return;
			}
			_expectedTime = expectedTime;
			_tempLoadStartTime = Time.realtimeSinceStartup;
			_waitTooLongErrorID = (int)waitTooLongErrorID;
			_waitMaxTime = waitMaxTime;
			OpenLoadingPanel();
			Timing.RunCoroutine(TempLoadingEffect(), GetInstanceID(), "TempLoadingEffect");
		}

		private IEnumerator<float> TempLoadingEffect()
		{
			while (_currProgress != null)
			{
				_currProgress.ForceProgress = Mathf.Min(_currProgress.ForceProgress + 0.99f / _expectedTime * Time.deltaTime, 0.99f);
				if (Time.realtimeSinceStartup - _tempLoadStartTime > _waitMaxTime)
				{
					CloseTempLoadingPanel();
					BR.GSceneMgr.ShowConfirmMsg(5504, null, UnitSettingOption.TextFormatParam(_waitTooLongErrorID.ToString()));
				}
				yield return Timing.WaitForOneFrame;
			}
		}

		public void CloseTempLoadingPanel()
		{
			if (_currProgress != null)
			{
				_currProgress.ForceProgress = 1f;
				_currProgress = null;
				Timing.RunCoroutine(CloseTempLoadingEffect(), GetInstanceID(), "CloseTempLoadingEffect");
			}
		}

		private IEnumerator<float> CloseTempLoadingEffect()
		{
			Timing.KillCoroutines(GetInstanceID(), "TempLoadingEffect");
			yield return Timing.WaitForSeconds(0.3f);
			PanelTool.CloseLoadingPanel("panel_loading");
		}

		private void OpenLoadingPanel()
		{
			if (_currProgress == null)
			{
				PanelTool.OpenLoadingPanel();
				PanelBase panel = GetPanel("panel_loading");
				if ((bool)panel && panel is IProgresser)
				{
					_currProgress = panel as IProgresser;
				}
			}
		}

		private void CheckCloseFullLoadingCover(string strPanelName)
		{
			if (PubConsts.C_SLOW_LOADING_PANELS.Contains(strPanelName) && PanelTool.IsLoadingPanelOpen() && _mtShowLoadingPnls != null && _mtShowLoadingPnls.Contains(strPanelName))
			{
				_mtShowLoadingPnls.Remove(strPanelName);
				if (_mtShowLoadingPnls.Count <= 0)
				{
					PanelTool.CloseLoadingPanel("panel_loading");
					_currProgress = null;
				}
			}
		}

		private void MyInfoLog(string strMsg)
		{
			if (BR.GDeveLogDownload)
			{
				Debug.Log(strMsg);
			}
		}

		private void AddPanelRes(string panelName, PanelRes res)
		{
			_loder.LoadComplete(panelName);
			if (!_pool.HasPanel(panelName))
			{
				_pool.Push(panelName, res);
			}
			_evnetDispatcher.Dispatch(1, new PanelEvent(panelName));
		}

		private void AddCallBack(string panelName, ResCbAcquire<PanelRes> cb)
		{
			if (!string.IsNullOrEmpty(panelName) && cb != null)
			{
				if (!_callBackList.ContainsKey(panelName))
				{
					_callBackList.Add(panelName, null);
				}
				if (!_callBackList[panelName].Exists(cb))
				{
					Dictionary<string, ResCbAcquire<PanelRes>> callBackList;
					Dictionary<string, ResCbAcquire<PanelRes>> dictionary = (callBackList = _callBackList);
					string key;
					string key2 = (key = panelName);
					ResCbAcquire<PanelRes> a = callBackList[key];
					dictionary[key2] = (ResCbAcquire<PanelRes>)Delegate.Combine(a, cb);
				}
			}
		}

		private void InvokeAndClearCallBack(string strPanelName, ResOp<PanelRes> op, params object[] args)
		{
			if (!_loder.IsAnyPanelLoading())
			{
				GlobalTutorialCtrl.FDenyAllClick = false;
			}
			InvokeCallBack(strPanelName, op, args);
			ClearCallBack(strPanelName);
			RemoveSetting(strPanelName);
		}

		private void InvokeCallBack(string panelName, ResOp<PanelRes> op, params object[] args)
		{
			if (!string.IsNullOrEmpty(panelName))
			{
				ResCbAcquire<PanelRes> value = null;
				if (_callBackList.TryGetValue(panelName, out value) && value != null)
				{
					PanelRes panelRes = GetPanelRes(panelName);
					value((!(panelRes == null)) ? panelRes : null, op?.Error, args);
				}
			}
		}

		private void ClearCallBack(string panelName)
		{
			if (!string.IsNullOrEmpty(panelName) && _callBackList.ContainsKey(panelName))
			{
				_callBackList[panelName] = null;
			}
		}
	}
}
