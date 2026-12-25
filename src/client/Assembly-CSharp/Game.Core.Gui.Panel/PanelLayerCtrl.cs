using Game.Core.Gui.Panel.Tool;

namespace Game.Core.Gui.Panel
{
	internal class PanelLayerCtrl : IPanelInfoPrinter
	{
		private PanelOptionHandleFactory _factory;

		private PanelOptionHandler _handler;

		public PanelPackage package;

		private IPanelInfoPrinter _printer = new LayerControlPrinter();

		public PanelLayerCtrl()
		{
			package = new PanelPackage();
			package.AddStorage(new PanelStorageGroup(0));
			package.AddStorage(new PanelStorageGroup(1));
			package.AddStorage(new PanelStorageGroup(2));
			package.AddEventListener(1, CbPanelActived);
			_factory = new PanelOptionHandleFactory(package);
			_handler = _factory.GetDefault();
		}

		~PanelLayerCtrl()
		{
			if (package != null)
			{
				package.RemoveEventListener(1, CbPanelActived);
			}
		}

		public void HandlePanel(PanelControlOption eOpt)
		{
			Execute(null, eOpt, PanelGroup.GameUI, -1);
		}

		public void HandlePanel(string strPanelName, PanelControlOption eOpt)
		{
			PanelStorageGroup storageByPanel = package.GetStorageByPanel(strPanelName);
			if (storageByPanel != null)
			{
				PanelRes res = storageByPanel.GetRes(strPanelName);
				HandlePanel(res, eOpt);
			}
			else
			{
				Execute(null, eOpt, PanelGroup.GameUI, -1);
			}
		}

		public void HandlePanel(PanelRes panel, PanelControlOption eOpt, PanelGroup eGroup = PanelGroup.GameUI, int iLayer = -1)
		{
			Execute(panel, eOpt, eGroup, iLayer);
		}

		private void Execute(PanelRes panel, PanelControlOption eOpt, PanelGroup eGroup, int iLayer)
		{
			_handler = _factory.GetHandler(eOpt);
			if (_handler is BaseLaunchPanelHandler)
			{
				if (panel == null)
				{
					throw new PanelException(1, $"panel layer ctrl line. 40");
				}
				(_handler as BaseLaunchPanelHandler).LaunchHandle(panel, eGroup, iLayer);
			}
			else
			{
				_handler.Handle(panel);
			}
		}

		private void CbPanelActived(PanelGroupEvent evt)
		{
			int totalSetion = package.GetTotalSetion();
			if (evt.Group < totalSetion - 1)
			{
				package.UpdateGroupDepth();
			}
		}

		public void Print(string title, params object[] args)
		{
			_printer.Print($"{title} User Action Setting:", args);
			package.Print("Update Panel List", args);
		}
	}
}
