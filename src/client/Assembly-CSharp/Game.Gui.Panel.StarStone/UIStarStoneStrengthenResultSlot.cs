using Game.Common;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthenResultSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UILabel _valueTypeMsg;

		[SerializeField]
		private UILabel _resultMsg;

		[SerializeField]
		private UISprite _elementType;

		[SerializeField]
		private UILabel _elementValue;

		private UIStarStoneStrengthenResultList _uIStarStoneStrengthenResultList;

		protected override void ShowData(bool isUpdate)
		{
			_uIStarStoneStrengthenResultList = uIStableListBase.GetComponent<UIStarStoneStrengthenResultList>();
			ShowGapData attrGapData = _uIStarStoneStrengthenResultList.GetAttrGapData(slotIndex);
			AttrData newAttrData = attrGapData.newAttrData;
			if (attrGapData.elementGap != 0)
			{
				_elementType.spriteName = PlayerStarPlateDefine.GetElementTypeSpriteName(attrGapData.elementType);
				_elementValue.text = $"x{attrGapData.elementNewValue} {GetColorValueGap(attrGapData.elementGap)}";
				SwitchUI(isElement: true);
			}
			else
			{
				_valueTypeMsg.text = newAttrData.GetAttrText();
				_resultMsg.text = $"{CommonUtil.GetAttrDescription(newAttrData.roleAttribute, newAttrData.value)} {GetColorValueGap(attrGapData.attrValueGap)}";
				SwitchUI(isElement: false);
			}
		}

		private void SwitchUI(bool isElement)
		{
			_elementType.gameObject.SetActive(isElement);
			_elementValue.gameObject.SetActive(isElement);
			_valueTypeMsg.gameObject.SetActive(!isElement);
			_resultMsg.gameObject.SetActive(!isElement);
		}

		private string GetColorValueGap(int gap)
		{
			if (gap == 0)
			{
				return string.Empty;
			}
			string empty = string.Empty;
			empty = ((gap <= 0) ? $"{gap}" : $"+{gap}");
			return $"[28FF28]({empty})[-]";
		}
	}
}
