using Game.Core.Res;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelResCmd : ResAgentCmd<PanelRes>
	{
		private string _panelName;

		public PanelResCmd(string panelName)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(panelName);
			_panelName = panelName;
		}

		public PanelResCmd(string panelName, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(panelName);
			_panelName = panelName;
		}

		public PanelResSpec GetSpec(string panelName)
		{
			PanelResSpec panelResSpec = new PanelResSpec();
			panelResSpec.SetPanelToLoad(panelName);
			return panelResSpec;
		}

		protected override void OnSuccess()
		{
			if (!BR.GCorePanelMgr.HasPanel(_panelName) && !BR.GCorePanelMgr.PanelIsLoading(_panelName))
			{
				PanelRes panelRes = (PanelRes)Object.Instantiate(base.Res);
				panelRes.name = _panelName;
				BR.GCorePanelMgr.OnResCmdSuccessAdd(_panelName, panelRes);
			}
		}
	}
}
