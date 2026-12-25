using Game.Core.Gui.Panel;

namespace Game.Gui.Component
{
	public class UIGameSetting : UIButton
	{
		protected override void OnClick()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_game_setting", PanelAnchor.Center, PanelControlOption.ActivePanel, 910, PanelGroup.GameTopUI);
		}
	}
}
