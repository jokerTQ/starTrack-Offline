using Game.Design;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIStageList : UICustomListBase
	{
		private const int SHOW_COUNT = 4;

		public int nowSelectStageID;

		[SerializeField]
		private GameObject _downMenu;

		[SerializeField]
		private GameObject _openDownMenuBtn;

		[SerializeField]
		private GameObject _closeDownMenuBtn;

		[SerializeField]
		private UILabel _nowSelectStageName;

		private R_DesignRaidForm _raidForm;

		private void Awake()
		{
			UIEventListener.Get(_closeDownMenuBtn).onClick = CloseDownMenu;
			UIEventListener.Get(_openDownMenuBtn).onClick = OnOpenDownMenuClick;
			_raidForm = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>();
			SelectStage(_raidForm.raidIDList[0]);
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			base.gameObject.SetGoActive(bActive: true);
			UIStageItem component = scrollViewItem.GetComponent<UIStageItem>();
			component.SetItem(this, idx);
		}

		private void CloseDownMenu(GameObject go)
		{
			_downMenu.SetGoActive(bActive: false);
		}

		private void OnOpenDownMenuClick(GameObject go)
		{
			_downMenu.SetGoActive(bActive: true);
			ShowData(_raidForm.raidIDList.Count, 4);
		}

		private void OnCancelClick(GameObject go)
		{
			CloseDownMenu(null);
		}

		public void SelectStage(int designID)
		{
			nowSelectStageID = designID;
			_nowSelectStageName.text = _raidForm.GetRow(designID).GetStageName();
			CloseDownMenu(null);
		}
	}
}
