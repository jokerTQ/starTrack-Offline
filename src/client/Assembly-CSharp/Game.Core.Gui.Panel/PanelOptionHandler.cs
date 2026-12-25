namespace Game.Core.Gui.Panel
{
	internal abstract class PanelOptionHandler
	{
		private PanelPackage _package;

		public PanelPackage Pacakage => _package;

		protected PanelOptionHandler(PanelPackage package)
		{
			_package = package;
		}

		public abstract void Handle(PanelRes panel);
	}
}
