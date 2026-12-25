using Game.Core.Asset;
using Game.Core.Res;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 2;

		public string ResName { get; protected set; }

		public Transform Parent { get; protected set; }

		public PanelControlOption State { get; protected set; }

		public void SetPanelToLoad(string panelName)
		{
			ResName = panelName;
			base.ResUri = ResUtil.ToAssetUri("ngui/prefabs/panels", panelName, AssetType.PREFAB, string.Empty);
		}

		public void SetPanelToLoad(string panelName, Transform parent, PanelControlOption state)
		{
			SetPanelToLoad(panelName);
			Parent = parent;
			State = state;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new PanelResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
