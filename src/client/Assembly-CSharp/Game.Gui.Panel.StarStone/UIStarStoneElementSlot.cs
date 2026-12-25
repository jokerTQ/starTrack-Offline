using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneElementSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UILabel _elementSumValue;

		[SerializeField]
		private UISprite _elementType;

		[SerializeField]
		private GameObject _endEffect;

		private UIStarStoneElementList _uiStarStoneElementList;

		protected override void ShowData(bool isUpdate)
		{
			_uiStarStoneElementList = uIStableListBase.GetComponent<UIStarStoneElementList>();
			_elementSumValue.text = $"x{GetOwnElementSumValue()}";
			_elementType.spriteName = PlayerStarPlateDefine.GetElementTypeSpriteName(GetOwnElementType());
			bool flag = _uiStarStoneElementList.IsFinalValuableElement(slotIndex);
			_endEffect.SetActive(flag);
		}

		private int GetOwnElementType()
		{
			return _uiStarStoneElementList.GetElementTypeByIndex(slotIndex);
		}

		private int GetOwnElementSumValue()
		{
			return _uiStarStoneElementList.GetValuableElementValue(GetOwnElementType());
		}
	}
}
