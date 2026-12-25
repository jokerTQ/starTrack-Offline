using Game.Core.Gui.Panel;

namespace Game.Gui.Component
{
	public class UIButtonMailBoxEntry : UIButton
	{
		protected override void OnClick()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_mailbox", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}
	}
}
