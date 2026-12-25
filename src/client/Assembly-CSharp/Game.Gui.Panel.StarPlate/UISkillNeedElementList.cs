using System.Collections.Generic;
using Game.Design;
using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarPlate
{
	public class UISkillNeedElementList : UIAutoCreateListBase
	{
		public bool isSumElementEnough;

		private UILevelSkillSlot _uILevelSkillSlot;

		private List<ElementNeedData> _elementNeedDataList = new List<ElementNeedData>();

		public void Init(UILevelSkillSlot uILevelSkillSlot, bool isSumElementEnough)
		{
			_uILevelSkillSlot = uILevelSkillSlot;
			this.isSumElementEnough = isSumElementEnough;
			_elementNeedDataList.Clear();
			List<int> ownElementNeed = GetOwnElementNeed();
			for (int i = 0; i < ownElementNeed.Count; i++)
			{
				int num = ownElementNeed[i];
				if (num != 0)
				{
					ElementNeedData elementNeedData = new ElementNeedData();
					elementNeedData.needValue = num;
					elementNeedData.elementType = i + 1;
					_elementNeedDataList.Add(elementNeedData);
				}
			}
		}

		public List<ElementNeedData> GetOwnElementNeedDataList()
		{
			return _elementNeedDataList;
		}

		public UISlotSkillGroupPanel GetUISlotSkillGroupPanel()
		{
			return _uILevelSkillSlot.GetUISlotSkillGroupPanel();
		}

		private List<int> GetOwnElementNeed()
		{
			return _uILevelSkillSlot.GetOwnElementNeed();
		}

		private LevelSkillData GetOwnLevelSkillData()
		{
			return _uILevelSkillSlot.GetOwnLevelSkillData();
		}
	}
}
