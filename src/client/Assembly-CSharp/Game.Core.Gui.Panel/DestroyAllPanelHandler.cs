namespace Game.Core.Gui.Panel
{
	internal class DestroyAllPanelHandler : PanelOptionHandler
	{
		public DestroyAllPanelHandler(PanelPackage package)
			: base(package)
		{
		}

		public override void Handle(PanelRes panel)
		{
			int totalSetion = base.Pacakage.GetTotalSetion();
			for (int i = 0; i < totalSetion; i++)
			{
				base.Pacakage.GetStorage(i).DestroyAllPanel();
			}
		}
	}
}
