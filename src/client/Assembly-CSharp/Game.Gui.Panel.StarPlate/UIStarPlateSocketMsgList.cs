using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSocketMsgList : UICustomListBase
	{
		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIStarPlateSocketMsgSlot component = scrollViewItem.transform.GetComponent<UIStarPlateSocketMsgSlot>();
			component.ShowData(idx);
		}
	}
}
