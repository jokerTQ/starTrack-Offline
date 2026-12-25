using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSocketList : UIAutoCreateListBase
	{
		private SubPanelStarPlateSocket _subPanelStarPlateSocket;

		public void ShowSlotData(SubPanelStarPlateSocket subPanelStarPlateSocket)
		{
			_subPanelStarPlateSocket = subPanelStarPlateSocket;
			ShowData(13);
		}

		public SubPanelStarPlateSocket GetSubPanelStarPlateSocket()
		{
			return _subPanelStarPlateSocket;
		}
	}
}
