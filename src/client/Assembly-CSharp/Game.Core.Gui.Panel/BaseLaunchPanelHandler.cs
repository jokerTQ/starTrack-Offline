namespace Game.Core.Gui.Panel
{
	internal abstract class BaseLaunchPanelHandler : PanelOptionHandler
	{
		protected BaseLaunchPanelHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
		}

		public void LaunchHandle(PanelRes panel, PanelGroup eGroup, int iLayer)
		{
			if (!(panel == null))
			{
				CloseOtherGroupPanel(panel.name, (int)eGroup);
				OnHandle(panel, eGroup, iLayer);
			}
		}

		protected abstract void OnHandle(PanelRes panel, PanelGroup eGroup, int iLayer);

		private void CloseOtherGroupPanel(string panelName, int newGroup)
		{
			int num = base.Pacakage.FindPanelGroup(panelName);
			if (num != -1 && newGroup != num)
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage(num);
				storage.ClosePanel(panelName);
				base.Pacakage.UpdateGroupDepth();
			}
		}
	}
}
