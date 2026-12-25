#define LOG_DEBUG
using TitanUtil;

namespace Game.Core.Gui.Panel
{
	internal class PanelSwitchHandler : BaseLaunchPanelHandler
	{
		public PanelSwitchHandler(PanelPackage package)
			: base(package)
		{
		}

		protected override void OnHandle(PanelRes panel, PanelGroup eGroup, int iLayer)
		{
			if (!(panel == null))
			{
				PanelStorageGroup storage = base.Pacakage.GetStorage((int)eGroup);
				int num = iLayer;
				if (num < 0 || num > storage.MaxLayer)
				{
					num = storage.MaxLayer;
				}
				Log.Debug($"PanelSwitchHandler Handle layer is {num}");
				if (!CheckPanelLayerIsEqual(panel.name, storage, num))
				{
					int priority = storage.GetRes(num).Priority;
					storage.ClosePanel(num);
					storage.ActivePanel(panel, priority);
				}
			}
		}

		private bool CheckPanelLayerIsEqual(string name, PanelStorageGroup group, int layer)
		{
			if (layer < 0 || layer > group.MaxLayer)
			{
				return false;
			}
			return group.GetPanelName(layer) == name;
		}
	}
}
