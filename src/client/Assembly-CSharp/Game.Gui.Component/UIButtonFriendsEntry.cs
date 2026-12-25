using Game.Core.Gui.Panel;
using Game.Gui.Panel;

namespace Game.Gui.Component
{
	public class UIButtonFriendsEntry : UIButton
	{
		protected override void OnClick()
		{
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnGetPanelJournalDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnGetPanelJournalDo()
		{
			PanelJournal panel = BR.GCorePanelMgr.GetPanel<PanelJournal>("panel_bracer_journal");
			panel.ShowCommunityContent(4);
		}
	}
}
