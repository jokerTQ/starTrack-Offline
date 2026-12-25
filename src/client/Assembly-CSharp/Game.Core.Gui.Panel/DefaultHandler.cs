namespace Game.Core.Gui.Panel
{
	internal class DefaultHandler : PanelOptionHandler
	{
		public DefaultHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
			if (panel != null)
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage(panel.Group);
				if (storage.CheckPanelExistInLayer(panel.name))
				{
					storage.ClosePanel(panel.name);
				}
				panel.basePanel.SetActive(active: false);
			}
		}
	}
}
