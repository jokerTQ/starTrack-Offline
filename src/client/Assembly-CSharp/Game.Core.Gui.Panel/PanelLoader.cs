using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;

namespace Game.Core.Gui.Panel
{
	public class PanelLoader
	{
		private Dictionary<string, ResOp<PanelRes>> _loadingRes = new Dictionary<string, ResOp<PanelRes>>();

		public void LoadComplete(string panelName)
		{
			RemoveLoadingPanel(panelName);
		}

		public void Cancel(string panelName)
		{
			RemoveLoadingPanel(panelName);
		}

		public ResOp<PanelRes> Load(string panelName)
		{
			if (IsLoading(panelName))
			{
				return GetLoadingPanel(panelName);
			}
			return BuildPanelResOp(panelName);
		}

		public bool IsLoading(string panelName)
		{
			return _loadingRes.ContainsKey(panelName);
		}

		public bool IsAnyPanelLoading()
		{
			return _loadingRes.Count > 0;
		}

		internal ResOp<PanelRes> GetLoadingPanel(string panelName)
		{
			return _loadingRes[panelName];
		}

		private ResOp<PanelRes> BuildPanelResOp(string panelName)
		{
			PanelResSpec spec = GetSpec(panelName);
			ResAcquireOptions options = ResAcquireOptions.None;
			ResOp<PanelRes> resOp = SingletonBase<ResManager>.Instance.Acquire<PanelRes>(spec, options);
			AddLoadingPanels(panelName, resOp);
			return resOp;
		}

		private PanelResSpec GetSpec(string panelName)
		{
			PanelResSpec panelResSpec = new PanelResSpec();
			panelResSpec.SetPanelToLoad(panelName);
			return panelResSpec;
		}

		private void AddLoadingPanels(string panelName, ResOp<PanelRes> op)
		{
			if (!_loadingRes.ContainsKey(panelName))
			{
				_loadingRes.Add(panelName, op);
			}
		}

		private void RemoveLoadingPanel(string panelName)
		{
			if (_loadingRes.ContainsKey(panelName))
			{
				_loadingRes.Remove(panelName);
			}
		}
	}
}
