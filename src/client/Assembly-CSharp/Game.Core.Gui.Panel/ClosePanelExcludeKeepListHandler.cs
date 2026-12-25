using System.Collections.Generic;

namespace Game.Core.Gui.Panel
{
	internal class ClosePanelExcludeKeepListHandler : PanelOptionHandler
	{
		public ClosePanelExcludeKeepListHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
			PanelStorageGroup storage = base.Pacakage.GetStorage(0);
			List<string> activePanelNames = storage.GetActivePanelNames();
			for (int i = 0; i < activePanelNames.Count; i++)
			{
				string panelName = activePanelNames[i];
				storage.ClosePanel(panelName);
			}
		}
	}
}
