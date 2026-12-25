using Game.Gui.UIBasse;

namespace Game.Gui.Panel.Raid
{
	public class UIRaidRoomList : UICustomListBase
	{
		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			base.gameObject.SetGoActive(bActive: true);
			UIRaidRoomItem component = scrollViewItem.GetComponent<UIRaidRoomItem>();
			component.SetRoom(idx);
		}

		public void ClosePanel()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
