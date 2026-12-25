namespace Game.Core.Gui.Panel
{
	internal class ClosePanelHandler : PanelOptionHandler
	{
		public ClosePanelHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
			if (!(panel == null))
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage(panel.Group);
				storage.ClosePanel(panel.name);
			}
		}
	}
}
