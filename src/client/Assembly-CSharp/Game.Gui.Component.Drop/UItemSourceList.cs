using System.Collections.Generic;
using Game.Common;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component.Drop
{
	public class UItemSourceList : UIAutoCreateListBase
	{
		private const int BOOK_STR_START = 19001;

		[SerializeField]
		private UILabel _tital;

		[SerializeField]
		private GameObject _bgSizeAnchor;

		private UIDropInfoList _uiDropInfoList;

		private UIDropInfoSlot _uiDropInfoSlot;

		public List<int> trainingIDs;

		private int _book;

		public void ShowItemSourceData(UIDropInfoList uiDropInfoList, UIDropInfoSlot uiDropInfoSlot, int book)
		{
			_uiDropInfoList = uiDropInfoList;
			_uiDropInfoSlot = uiDropInfoSlot;
			_book = book;
			if (!_uiDropInfoList.trainingIDList.ContainsKey(_book))
			{
				_uiDropInfoSlot.gameObject.SetGoActive(bActive: false);
				return;
			}
			_uiDropInfoSlot.gameObject.SetGoActive(bActive: true);
			_tital.text = CommonUtil.GetText(_book + 19001);
			trainingIDs = _uiDropInfoList.trainingIDList[_book];
			ShowData(trainingIDs.Count);
			_bgSizeAnchor.transform.position = slotList[trainingIDs.Count - 1].transform.position;
		}
	}
}
