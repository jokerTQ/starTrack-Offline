using System;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	internal class PanelLaunchSetting : ScriptableObject
	{
		internal PanelControlOption CtrlOption;

		internal GameObject Parent;

		internal PanelAnchor PanelAnchor;

		internal int Layer = -1;

		internal PanelGroup Group;

		internal string Name
		{
			get
			{
				return base.name;
			}
			set
			{
				base.name = value;
			}
		}

		public bool CompareTo(PanelLaunchSetting tar)
		{
			return Name.Equals(tar.Name, StringComparison.Ordinal) && PanelControlOptionComparer.CommInst.Equals(CtrlOption, tar.CtrlOption) && (Parent == tar.Parent || PanelAnchorComparer.CommInst.Equals(PanelAnchor, tar.PanelAnchor)) && Layer.Equals(tar.Layer) && PanelGroupComparer.CommInst.Equals(Group, tar.Group);
		}

		public bool IsSameContentSetting(string panelName, GameObject parent, PanelControlOption option, int layer, PanelGroup group)
		{
			return Name.Equals(panelName, StringComparison.Ordinal) && PanelControlOptionComparer.CommInst.Equals(CtrlOption, option) && Parent == parent && Layer.Equals(layer) && PanelGroupComparer.CommInst.Equals(Group, group);
		}

		internal void Reset()
		{
			Name = null;
			CtrlOption = PanelControlOption.DontDo;
			Parent = null;
			PanelAnchor = PanelAnchor.Center;
			Layer = -1;
			Group = PanelGroup.GameUI;
		}

		private void OnDestroy()
		{
			Reset();
		}

		internal static PanelLaunchSetting Create(PanelControlOption option)
		{
			PanelLaunchSetting panelLaunchSetting = ScriptableObject.CreateInstance<PanelLaunchSetting>();
			panelLaunchSetting.CtrlOption = option;
			return panelLaunchSetting;
		}

		internal static PanelLaunchSetting Create(string panelName, PanelControlOption option)
		{
			PanelLaunchSetting panelLaunchSetting = ScriptableObject.CreateInstance<PanelLaunchSetting>();
			panelLaunchSetting.Name = panelName;
			panelLaunchSetting.CtrlOption = option;
			return panelLaunchSetting;
		}

		internal static PanelLaunchSetting Create(string panelName, GameObject parent, PanelControlOption option, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			PanelLaunchSetting panelLaunchSetting = ScriptableObject.CreateInstance<PanelLaunchSetting>();
			panelLaunchSetting.Name = panelName;
			panelLaunchSetting.Parent = parent;
			panelLaunchSetting.CtrlOption = option;
			panelLaunchSetting.Group = group;
			panelLaunchSetting.Layer = layer;
			return panelLaunchSetting;
		}

		internal static PanelLaunchSetting Create(string panelName, PanelAnchor anchor, PanelControlOption option = PanelControlOption.DontDo, int layer = -1, PanelGroup group = PanelGroup.GameUI)
		{
			PanelLaunchSetting panelLaunchSetting = ScriptableObject.CreateInstance<PanelLaunchSetting>();
			panelLaunchSetting.Name = panelName;
			panelLaunchSetting.Parent = BR.GCorePanelMgr.GetAnchorTransform(anchor);
			panelLaunchSetting.CtrlOption = option;
			panelLaunchSetting.Group = PanelGroup.GameUI;
			panelLaunchSetting.Layer = -1;
			return panelLaunchSetting;
		}
	}
}
