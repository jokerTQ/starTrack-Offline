using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component.Drop
{
	public class UIDropInfoList : UIAutoCreateListBase
	{
		[SerializeField]
		private UILabel _dropItemName;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UITable _uiTable;

		public Dictionary<int, List<int>> trainingIDList = new Dictionary<int, List<int>>();

		public void ShowDropInfo(int dropType, int itemID)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemID);
			_dropItemName.text = CommonUtil.GetText(row.itemNameID);
			DropInformationData dropInformationData = GetDropInfoDatas()[dropType];
			TrainingIDData trainingIDData = dropInformationData.GetItemInfoList()[itemID];
			trainingIDList = trainingIDData.GetTrainingIDList();
			ShowData(4);
			_uiTable.onReposition = ResetScrollViewPosition;
			_uiTable.repositionNow = true;
		}

		private void ResetScrollViewPosition()
		{
			_scrollView.ResetPosition();
		}

		private Dictionary<int, DropInformationData> GetDropInfoDatas()
		{
			return RTDesignUtil.TrainingEventForm.GetDropInfoDatas();
		}
	}
}
