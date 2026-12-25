using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Raid;
using Game.Raid;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIRaidRoomItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _roomDiff;

		[SerializeField]
		private UILabel _roomName;

		[SerializeField]
		private UILabel _roomDesc;

		[SerializeField]
		private UILabel _roomMemberNum;

		private int _idx;

		public void SetRoom(int idx)
		{
			_idx = idx;
			int textId;
			switch ((DifficultyType)GetRoomData().level)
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
				Debug.LogError($"no level define = {GetRoomData().level}");
				break;
			}
			_roomDiff.text = CommonUtil.GetText(textId);
			_roomDesc.text = GetRoomData().roomDesc;
			_roomMemberNum.text = $"{GetRoomData().memberCount}/{4}";
			R_DesignRaidForm binForm = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>();
			_roomName.text = binForm.GetRow(GetRoomData().stage).GetStageName();
			Debug.Log($"<color=#00ec00>MarkTest, roomDesc = {GetRoomData().roomDesc}, level = {GetRoomData().level} </color> ");
		}

		private RaidRoomData GetRoomData()
		{
			int num = _idx + 1;
			if (SingletonBase<PlayerRaid>.Instance.searchRoomResult.searchResultDic.ContainsKey(num))
			{
				return SingletonBase<PlayerRaid>.Instance.searchRoomResult.searchResultDic[num];
			}
			Debug.LogError("no room data , roomKey = " + num);
			return new RaidRoomData();
		}
	}
}
