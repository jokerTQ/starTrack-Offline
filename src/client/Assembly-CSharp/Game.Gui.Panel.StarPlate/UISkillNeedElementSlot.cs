using System.Collections.Generic;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UISkillNeedElementSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UILabel _elementValue;

		[SerializeField]
		private UISprite _elementType;

		protected override void ShowData(bool isUpdate)
		{
			ElementNeedData ownElementNeedData = GetOwnElementNeedData();
			if (ownElementNeedData == null)
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			_elementValue.text = $"x{ownElementNeedData.needValue}";
			_elementType.spriteName = PlayerStarPlateDefine.GetElementTypeSpriteName(ownElementNeedData.elementType);
			base.gameObject.SetActive(value: true);
			if (GetUISkillNeedElementList().isSumElementEnough)
			{
				_elementValue.color = Color.white;
			}
			else
			{
				_elementValue.color = Color.gray;
			}
		}

		private ElementNeedData GetOwnElementNeedData()
		{
			List<ElementNeedData> ownElementNeedDataList = GetUISkillNeedElementList().GetOwnElementNeedDataList();
			if (slotIndex >= ownElementNeedDataList.Count)
			{
				return null;
			}
			return ownElementNeedDataList[slotIndex];
		}

		private UISkillNeedElementList GetUISkillNeedElementList()
		{
			return uIStableListBase.GetComponent<UISkillNeedElementList>();
		}
	}
}
