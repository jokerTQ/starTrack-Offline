namespace Game.Core.Gui.Panel
{
	internal class PanelCloseOtherHandler : BaseLaunchPanelHandler
	{
		public PanelCloseOtherHandler(PanelPackage package)
			: base(package)
		{
		}

		protected override void OnHandle(PanelRes panel, PanelGroup eGroup, int iLayer)
		{
			if (!(panel == null))
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage(panel.Group);
				storage.CloseAllPanel();
				storage.ActivePanel(panel, storage.MaxLayer);
			}
		}
	}
}
