using Game.Common;
using Game.Core.Extension;
using Game.Core.Res;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelResBuilder : ResBuilderBase
	{
		private GameObject _panelAssetObj;

		private string _refTxtFileName = string.Empty;

		private string _refTxtPath = string.Empty;

		private bool _isAllDone;

		public override Object Build()
		{
			PanelResSpec panelResSpec = (PanelResSpec)base.Spec;
			GameObject gameObject = CloneAsset<GameObject>(panelResSpec.ResUri);
			if ((bool)gameObject)
			{
				gameObject.name = panelResSpec.ResName;
				gameObject.transform.position = Vector3.zero;
				return gameObject.GetOrAddComponent<PanelRes>();
			}
			return null;
		}

		public override void PostBuild(Object resObj)
		{
			PanelResSpec panelResSpec = (PanelResSpec)base.Spec;
			PanelRes panelRes = (PanelRes)resObj;
			PanelBase orAddComponent = panelRes.gameObject.GetOrAddComponent<PanelBase>();
			ValidationUtil.ArgumentNotNull(orAddComponent, "panel", $"PostBuild get no PanelBase component: {panelResSpec.ResName}");
			orAddComponent.gameObject.name = panelResSpec.ResName;
		}
	}
}
