using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.UIBasse;
using Game.Player.Raid;
using Game.Raid;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIWaitingRoomList : UIAutoCreateListBase
	{
		[SerializeField]
		private UILabel _roomDiff;

		[SerializeField]
		private UILabel _roomName;

		[SerializeField]
		private UILabel _roomDesc;

		private PanelRaid _panelRaid;

		private RaidRoomData _raidRoomData;

		private void OnEnable()
		{
		}

		public void ClosePanel()
		{
			base.gameObject.SetGoActive(bActive: false);
			if (_panelRaid != null)
			{
				_panelRaid.TabActive(active: true);
			}
		}

		public void ShowRoomData(PanelRaid panelRaid, int slotCount)
		{
			_panelRaid = panelRaid;
			base.gameObject.SetGoActive(bActive: true);
			ShowData(slotCount);
			Debug.Log($"<color=#00ec00>MarkTest, ShowRoomData, slotCount = {slotCount}</color> ");
			_raidRoomData = SingletonBase<PlayerRaid>.Instance.waitingRoomData;
			int textId;
			switch ((DifficultyType)_raidRoomData.level)
			{
			case DifficultyType.EASY:
				textId = 200010902;
				break;
			case DifficultyType.HARD:
				textId = 200010903;
				break;
			case DifficultyType.HELL:
				textId = 200010904;
				break;
			default:
				textId = 200010902;
				Debug.LogError($"no level define = {_raidRoomData.level}");
				break;
			}
			string diffText = CommonUtil.GetText(textId);
			_roomDiff.text = diffText;
			if (_panelRaid != null)
			{
				UILabel[] labels = _panelRaid.GetComponentsInChildren<UILabel>(true);
				for (int i = 0; i < labels.Length; i++)
				{
					if (labels[i] != null && labels[i].gameObject.name == "Label_Difficulty")
					{
						labels[i].text = diffText;
					}
				}
			}
			_roomDesc.text = _raidRoomData.roomDesc;
			R_DesignRaidForm binForm = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>();
			_roomName.text = binForm.GetRow(_raidRoomData.stage).GetStageName();
		}
	}
}
