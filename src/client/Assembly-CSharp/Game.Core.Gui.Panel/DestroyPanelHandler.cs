namespace Game.Core.Gui.Panel
{
	internal class DestroyPanelHandler : PanelOptionHandler
	{
		public DestroyPanelHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
			if (!(panel == null))
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage(panel.Group);
				storage.DestroyPanel(panel);
			}
		}
	}
}
