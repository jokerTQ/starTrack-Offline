namespace Game.Core.Gui.Panel
{
	internal class PanelActiveHandler : BaseLaunchPanelHandler
	{
		public PanelActiveHandler(PanelPackage package)
			: base(package)
		{
		}

		protected override void OnHandle(PanelRes panel, PanelGroup eGroup, int iLayer)
		{
			if (!(panel == null))
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage((int)eGroup);
				base.Pacakage.UpdateGroupDepth((int)eGroup);
				storage.ActivePanel(panel, iLayer);
			}
		}
	}
}
