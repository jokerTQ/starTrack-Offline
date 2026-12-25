using Game.Gui.Panel.Cabin;

namespace Game.AirshipSimulation
{
	public static class CabinDefine
	{
		public const int MIN_ADDITION = 1;

		public const int MAX_ADDITION = 5;

		public const int MAX_CREW = 3;

		public const int MAX_TECH = 3;

		public const int MAC_RECIPE = 4;

		public static void DoGetCabinToLeave()
		{
			PanelCabin panel = BR.GCorePanelMgr.GetPanel<PanelCabin>();
			if ((bool)panel)
			{
				panel.UseBackButton();
			}
		}
	}
}
