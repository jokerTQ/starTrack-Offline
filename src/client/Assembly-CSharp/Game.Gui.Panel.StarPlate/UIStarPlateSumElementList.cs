using System.Collections.Generic;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSumElementList : UIAutoCreateListBase
	{
		private StarPlateData _nowStarPlateData;

		public void ShowElement(StarPlateData nowStarPlateData)
		{
			_nowStarPlateData = nowStarPlateData;
			ShowData(7);
		}

		public void ShowElementEnough(List<int> elementNeedList, int previewSlotSkillGroupID, StarPlateData nowStarPlateData)
		{
			_nowStarPlateData = nowStarPlateData;
			ShowData(7);
			for (int i = 0; i < 7; i++)
			{
				int needValue = elementNeedList?[i] ?? 0;
				GameObject slotObj = GetSlotObj(i);
				UIStarPlateSumElementSlot component = slotObj.GetComponent<UIStarPlateSumElementSlot>();
				component.ShowElementEnough(needValue, previewSlotSkillGroupID);
			}
		}

		public StarPlateData GetNowStarPlateData()
		{
			return _nowStarPlateData;
		}
	}
}
