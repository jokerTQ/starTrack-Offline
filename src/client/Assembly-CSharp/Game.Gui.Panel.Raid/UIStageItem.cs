using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIStageItem : MonoBehaviour
	{
		private int _designID;

		[SerializeField]
		private UILabel _stageName;

		private R_DesignRaidForm _raidForm;

		private UIStageList _stageList;

		private void Awake()
		{
			_raidForm = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>();
			UIEventListener.Get(base.gameObject).onClick = OnOwnBtnClick;
		}

		public void SetItem(UIStageList stageList, int idx)
		{
			_stageList = stageList;
			_designID = _raidForm.raidIDList[idx];
			_stageName.text = _raidForm.GetRow(_designID).GetStageName();
		}

		private void OnOwnBtnClick(GameObject go)
		{
			_stageList.SelectStage(_designID);
		}
	}
}
