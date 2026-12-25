using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Core.Scene
{
	public class ScenePanelCtrl : CBaseSmallObj
	{
		private class PanelInfo
		{
			public bool activeWhenEnable;

			public PanelAnchor anchor;

			public bool reservePrototype;

			public int layer;

			public PanelGroup group;

			public bool needPreload;

			public List<Action> OnFirstGet;

			public PanelInfo(PanelAnchor panelAnchor, bool panelActiveWhenStart, bool panelReservePrototype, int panelLayer, PanelGroup panelGroup, bool needPreload = true, Action onJustGet = null)
			{
				anchor = panelAnchor;
				activeWhenEnable = panelActiveWhenStart;
				reservePrototype = panelReservePrototype;
				layer = panelLayer;
				group = panelGroup;
				this.needPreload = needPreload;
				AddGetDo(onJustGet);
			}

			public PanelInfo(bool panelActiveWhenStart, bool panelReservePrototype)
			{
				anchor = PanelAnchor.Center;
				activeWhenEnable = panelActiveWhenStart;
				reservePrototype = panelReservePrototype;
				layer = 0;
				group = PanelGroup.GameUI;
				needPreload = false;
				OnFirstGet = null;
			}

			public void AddGetDo(Action actOnGetDo)
			{
				if (actOnGetDo != null)
				{
					if (OnFirstGet == null)
					{
						OnFirstGet = new List<Action>();
					}
					if (!OnFirstGet.Contains(actOnGetDo))
					{
						OnFirstGet.Add(actOnGetDo);
					}
				}
			}

			public void ClearOnGetDo()
			{
				if (OnFirstGet != null && OnFirstGet.Count > 0)
				{
					OnFirstGet.Clear();
					OnFirstGet = null;
				}
			}
		}

		private int _loadingCount;

		private SceneBase _parentScene;

		private Dictionary<string, PanelInfo> _panelInfoList;

		public static ScenePanelCtrl Create(SceneBase scene)
		{
			ScenePanelCtrl scenePanelCtrl = ScriptableObject.CreateInstance<ScenePanelCtrl>();
			scenePanelCtrl._parentScene = scene;
			return scenePanelCtrl;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			_panelInfoList = new Dictionary<string, PanelInfo>();
		}

		protected override void OnDestroy()
		{
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.DelPanelAliveRef(_parentScene);
			}
			_parentScene = null;
			_panelInfoList.Clear();
			_panelInfoList = null;
			base.OnDestroy();
		}

		private void CbFinishPanelLoad(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			_loadingCount--;
		}

		public void AddPanel(string panelName, bool bactiveWhenStart, bool reservePrototype)
		{
			if (!_panelInfoList.ContainsKey(panelName))
			{
				_panelInfoList.Add(panelName, new PanelInfo(bactiveWhenStart, reservePrototype));
				BR.GPanelMgr.AddPanelAliveRef(panelName, _parentScene);
			}
		}

		public void AddPanel(string panelName, PanelAnchor anchor, bool activeWhenStart, bool reservePrototype, int layer, PanelGroup group)
		{
			_panelInfoList.Add(panelName, new PanelInfo(anchor, activeWhenStart, reservePrototype, layer, group));
			BR.GPanelMgr.AddPanelAliveRef(panelName, _parentScene);
		}

		public void AddOnDynCreatePanelDo(string strPanelName, Action actOnGetDo)
		{
			if (_panelInfoList != null && _panelInfoList.Count > 0)
			{
				PanelInfo value = null;
				if (_panelInfoList.TryGetValue(strPanelName, out value))
				{
					value?.AddGetDo(actOnGetDo);
				}
			}
		}

		public void RemOnPanelDynCreateDo(string strPanelName, Action actOnGetDo)
		{
			if (_panelInfoList == null || _panelInfoList.Count <= 0)
			{
				return;
			}
			PanelInfo value = null;
			if (!_panelInfoList.TryGetValue(strPanelName, out value))
			{
				return;
			}
			if (value != null)
			{
				if (actOnGetDo != null)
				{
					if (value.OnFirstGet.Contains(actOnGetDo))
					{
						value.OnFirstGet.Remove(actOnGetDo);
					}
				}
				else
				{
					value.ClearOnGetDo();
				}
				value = null;
			}
			_panelInfoList.Remove(strPanelName);
		}

		public void DoOnGetPanelActs(string strPanelName)
		{
			if (_panelInfoList == null || _panelInfoList.Count <= 0)
			{
				return;
			}
			PanelInfo value = null;
			if (!_panelInfoList.TryGetValue(strPanelName, out value))
			{
				return;
			}
			List<Action> onFirstGet = value.OnFirstGet;
			if (onFirstGet != null && onFirstGet.Count > 0)
			{
				for (int i = 0; i < onFirstGet.Count; i++)
				{
					onFirstGet[i].SafeInvoke();
				}
				onFirstGet.Clear();
			}
		}

		public void CreateScenePanels()
		{
			using (Dictionary<string, PanelInfo>.Enumerator enumerator = _panelInfoList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PanelInfo value = enumerator.Current.Value;
					if (value.needPreload)
					{
						SingletonBase<PanelManager>.Instance.LaunchPanel(enumerator.Current.Key, value.anchor, CbFinishPanelLoad, PanelControlOption.DontDo, value.layer, value.group);
						_loadingCount++;
					}
				}
			}
		}

		public void CleanScenePanel()
		{
			using (Dictionary<string, PanelInfo>.Enumerator enumerator = _panelInfoList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Value.reservePrototype && SingletonBase<PanelManager>.Instance.HasPanel(enumerator.Current.Key))
					{
						SingletonBase<PanelManager>.Instance.RemovePanel(enumerator.Current.Key);
					}
				}
			}
		}

		public void OpenScenePanels()
		{
			using (Dictionary<string, PanelInfo>.Enumerator enumerator = _panelInfoList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.activeWhenEnable)
					{
						SingletonBase<PanelManager>.Instance.LaunchPanel(enumerator.Current.Key, enumerator.Current.Value.anchor, PanelControlOption.ActivePanel, enumerator.Current.Value.layer, enumerator.Current.Value.group);
					}
				}
			}
		}

		public void CloseScenePanels()
		{
			using (Dictionary<string, PanelInfo>.KeyCollection.Enumerator enumerator = _panelInfoList.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SingletonBase<PanelManager>.Instance.HasPanel(enumerator.Current))
					{
						SingletonBase<PanelManager>.Instance.ClosePanel(enumerator.Current);
					}
				}
			}
		}

		public int GetPanelCount()
		{
			return _panelInfoList.Count;
		}

		public int GetLoadingPanelCount()
		{
			return _loadingCount;
		}

		public bool GetStartOrReserve(string strPanelName)
		{
			if (_panelInfoList == null || _panelInfoList.Count <= 0)
			{
				return false;
			}
			PanelInfo value = null;
			if (!_panelInfoList.TryGetValue(strPanelName, out value))
			{
				return false;
			}
			return value.needPreload || value.activeWhenEnable || value.reservePrototype;
		}
	}
}
