using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component.Drop
{
	public class UIDropInfoSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UItemSourceList _uiItemSourceList;

		private UIDropInfoList _uiDropInfoList;

		protected override void ShowData(bool isUpdate)
		{
			_uiDropInfoList = uIStableListBase.GetComponent<UIDropInfoList>();
			_uiItemSourceList.ShowItemSourceData(_uiDropInfoList, this, slotIndex);
		}
	}
}
