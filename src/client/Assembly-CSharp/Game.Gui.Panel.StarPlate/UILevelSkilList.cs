using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarPlate
{
	public class UILevelSkilList : UICustomListBase
	{
		public UISlotSkillGroupList _uISlotSkillGroupList;

		public void Init(UISlotSkillGroupList uISlotSkillGroupList)
		{
			_uISlotSkillGroupList = uISlotSkillGroupList;
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UILevelSkillSlot component = scrollViewItem.GetComponent<UILevelSkillSlot>();
			component.ShowData(idx, this);
		}

		public UISlotSkillGroupPanel GetUISlotSkillGroupPanel()
		{
			return _uISlotSkillGroupList.GetUISlotSkillGroupPanel();
		}
	}
}
