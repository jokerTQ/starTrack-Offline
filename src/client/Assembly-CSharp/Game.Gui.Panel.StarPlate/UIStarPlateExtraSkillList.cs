using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateExtraSkillList : UICustomListBase
	{
		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIStarPlateExtraSkillSlot component = scrollViewItem.GetComponent<UIStarPlateExtraSkillSlot>();
			component.ShowData(idx);
		}
	}
}
