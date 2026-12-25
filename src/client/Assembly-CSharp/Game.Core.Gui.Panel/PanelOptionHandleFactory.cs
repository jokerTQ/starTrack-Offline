using System.Collections.Generic;

namespace Game.Core.Gui.Panel
{
	internal class PanelOptionHandleFactory
	{
		private PanelPackage _package;

		private Dictionary<PanelControlOption, PanelOptionHandler> _handlers;

		private PanelOptionHandler _default;

		public PanelOptionHandleFactory(PanelPackage package)
		{
			_handlers = new Dictionary<PanelControlOption, PanelOptionHandler>(PanelControlOptionComparer.CommInst);
			_package = package;
			_default = new DefaultHandler(_package);
		}

		public PanelOptionHandler GetDefault()
		{
			return _default;
		}

		public PanelOptionHandler GetHandler(PanelControlOption option)
		{
			PanelOptionHandler panelOptionHandler = CreateHandler(option);
			if (panelOptionHandler == null)
			{
				panelOptionHandler = _default;
			}
			return panelOptionHandler;
		}

		private PanelOptionHandler CreateHandler(PanelControlOption option)
		{
			PanelOptionHandler result = null;
			if (!_handlers.ContainsKey(option))
			{
				switch (option)
				{
				case PanelControlOption.ActivePanel:
					result = new PanelActiveHandler(_package);
					break;
				case PanelControlOption.SwitchPanel:
					result = new PanelSwitchHandler(_package);
					break;
				case PanelControlOption.CloseOther:
					result = new PanelCloseOtherHandler(_package);
					break;
				case PanelControlOption.ClosePanel:
					result = new ClosePanelHandler(_package);
					break;
				case PanelControlOption.DestroyPanel:
					result = new DestroyPanelHandler(_package);
					break;
				case PanelControlOption.DestroyAllPanel:
					result = new DestroyAllPanelHandler(_package);
					break;
				case PanelControlOption.DontDo:
					result = _default;
					break;
				case PanelControlOption.ClosePanelExcludeKeepList:
					result = new ClosePanelExcludeKeepListHandler(_package);
					break;
				}
			}
			return result;
		}
	}
}
