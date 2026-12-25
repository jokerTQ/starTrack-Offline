using System.Collections.Generic;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSumElementSlot : UIAutoCreateItemBase
	{
		public int ownElementType;

		[SerializeField]
		private UISprite _elementTypeSprite;

		[SerializeField]
		private UILabel _sumElementLabel;

		private UIStarPlateSumElementList _uIStarPlateSumElementList;

		protected override void ShowData(bool isUpdate)
		{
			_uIStarPlateSumElementList = uIStableListBase.GetComponent<UIStarPlateSumElementList>();
			ownElementType = slotIndex + 1;
			_elementTypeSprite.spriteName = PlayerStarPlateDefine.GetElementTypeSpriteName(ownElementType);
			_sumElementLabel.text = GetOwnSumElement().ToString();
			_sumElementLabel.color = Color.white;
		}

		public void ShowElementEnough(int needValue, int previewSlotSkillGroupID)
		{
			int ownPreviewSumElement = GetOwnPreviewSumElement(previewSlotSkillGroupID);
			if (ownPreviewSumElement >= needValue)
			{
				_sumElementLabel.color = Color.white;
			}
			else
			{
				_sumElementLabel.color = Color.red;
			}
			_sumElementLabel.text = $"x{ownPreviewSumElement}";
		}

		private StarPlateData GetNowStarPlateData()
		{
			return _uIStarPlateSumElementList.GetNowStarPlateData();
		}

		private int GetOwnSumElement()
		{
			Dictionary<int, int> nowSumElement = GetNowStarPlateData().GetNowSumElement();
			return nowSumElement[ownElementType];
		}

		private int GetOwnPreviewSumElement(int previewSlotSkillGroupID)
		{
			Dictionary<int, int> sumElement = GetNowStarPlateData().GetSumElement(previewSlotSkillGroupID);
			return sumElement[ownElementType];
		}
	}
}
