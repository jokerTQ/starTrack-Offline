using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.General;
using Game.Player.Raid;
using Game.Player.Role;
using Game.Raid;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class PanelRaid : PanelBase
	{
		private const int SHOW_ROOM_COUNT = 4;

		[SerializeField]
		private GameObject _createRoomTab;

		[SerializeField]
		private GameObject _searchRoomTab;

		[SerializeField]
		[Header("PanelRaid UI")]
		private UIRaidRoomCreate roomCreate;

		[SerializeField]
		private UIRaidRoomSearch roomSearch;

		[SerializeField]
		private UIRaidRoomList _roomList;

		[SerializeField]
		private UIWaitingRoomList _waitingRoomList;

		[SerializeField]
		[Header("Main")]
		private UISprite[] mRoleIcons;

		[SerializeField]
		private UILabel[] mRoleAttrBonuses;

		[SerializeField]
		private UIButton _formationBtn;

		[SerializeField]
		private GameObject _teamBattleTab;

		[SerializeField]
		[Header("Room")]
		private GameObject _roomPage;

		[SerializeField]
		private GameObject _costAp;

		[SerializeField]
		private UILabel _roomDiff;

		[SerializeField]
		private UILabel _roomName;

		[SerializeField]
		private UILabel _roomDesc;

		[SerializeField]
		private UIButton _roomModifyBtn;

		[SerializeField]
		private UILabel _roomApValue;

		[SerializeField]
		private UIRaidPlayer[] _PlayersBtn;

		[SerializeField]
		private UILabel _readyStartBtnText;

		[SerializeField]
		private UIButton _readyStartBtn;

		private bool _isRoomowner;

		private bool _isReady;

		private bool InRoomPage => _roomPage != null && _roomPage.activeSelf;

		private bool Modifying { get; set; }

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			UIEventListener.Get(_createRoomTab).onClick = OnCreateRoomTabClcik;
			UIEventListener.Get(_searchRoomTab).onClick = OnSearchRoomTabClcik;
			SingletonBase<PlayerRaid>.Instance.Event.AddNotExistListener(1, OnRaidSync);
			SingletonBase<PlayerRaid>.Instance.Event.AddNotExistListener(4, OnRaidLeft);
			EventDelegate.Add(_formationBtn.onClick, OnTeamModifyClick);
			EventDelegate.Add(_roomModifyBtn.onClick, OnRoomModifyClick);
			EventDelegate.Add(_readyStartBtn.onClick, OnReadyStartClick);
			SingletonBase<PlayerRaid>.Instance.showSearchRoomList = ShowRoomList;
			SingletonBase<PlayerRaid>.Instance.showWaitingRoom = ShowWaitingRoom;
			SingletonBase<PlayerRaid>.Instance.roomModified = OnRoomModified;
			roomCreate.ClosePanel();
			roomSearch.OpenPanel();
			_roomList.ClosePanel();
			_waitingRoomList.ClosePanel();
			_roomPage.SetGoActive(bActive: false);
			_teamBattleTab.SetGoActive(bActive: true);
			TabActive(active: true);
			RefreshTeamPreview();
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			raid.RequestServerRoomSync();
			if (raid.HaveRaid() && raid.waitingRoomData != null && !string.IsNullOrEmpty(raid.waitingRoomData.roomUid))
			{
				EnterRoomPage();
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRaid>.Instance.Event.RemoveExistListener(1, OnRaidSync);
				SingletonBase<PlayerRaid>.Instance.Event.RemoveExistListener(4, OnRaidLeft);
			}
			EventDelegate.Remove(_formationBtn.onClick, OnTeamModifyClick);
			EventDelegate.Remove(_roomModifyBtn.onClick, OnRoomModifyClick);
			EventDelegate.Remove(_readyStartBtn.onClick, OnReadyStartClick);
			SingletonBase<PlayerRaid>.Instance.showSearchRoomList = null;
			SingletonBase<PlayerRaid>.Instance.showWaitingRoom = null;
			SingletonBase<PlayerRaid>.Instance.roomModified = null;
		}

		protected override void OnPanelDestroy()
		{
		}

		public void OpenPanel()
		{
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_raid");
		}

		public void TabActive(bool active)
		{
			_createRoomTab.SetGoActive(active);
			_searchRoomTab.SetGoActive(active);
		}

		private void ResetIcon()
		{
			for (int i = 0; i < mRoleIcons.Length; i++)
			{
				mRoleIcons[i].gameObject.SetGoActive(bActive: false);
				mRoleAttrBonuses[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void OnCreateRoomTabClcik(GameObject go)
		{
			roomCreate.OpenPanel();
			roomSearch.ClosePanel();
			_roomList.ClosePanel();
		}

		private void OnSearchRoomTabClcik(GameObject go)
		{
			roomSearch.OpenPanel();
			roomCreate.ClosePanel();
			_roomList.ClosePanel();
		}

		private void EnterRoomPage(RaidEvent evt)
		{
			EnterRoomPage();
		}

		private void EnterRoomPage()
		{
			Modifying = false;
			_teamBattleTab.SetGoActive(bActive: false);
			roomCreate.ClosePanel();
			roomSearch.ClosePanel();
			_roomList.ClosePanel();
			_roomPage.SetGoActive(bActive: true);
			BR.GPanelMgr.PushReturnEvent(ExitRoomPage, this);
			RefreshWaitingRoom();
		}

		private void ExitRoomPage()
		{
			if (InRoomPage)
			{
				SingletonBase<PlayerRaid>.Instance.RequestServerLeaveRoom();
			}
			ExitRoomPageLocal();
		}

		private void ExitRoomPageLocal()
		{
			Modifying = false;
			_waitingRoomList.ClosePanel();
			_roomPage.SetGoActive(bActive: false);
			roomCreate.ClosePanel();
			_roomList.ClosePanel();
			_teamBattleTab.SetGoActive(bActive: true);
			TabActive(active: true);
			roomSearch.OpenPanel();
		}

		private void OnRaidSync(RaidEvent evt)
		{
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			if (!raid.HaveRaid())
			{
				return;
			}
			if (!InRoomPage || Modifying)
			{
				if (!Modifying)
				{
					EnterRoomPage();
				}
			}
			else
			{
				RefreshWaitingRoom();
			}
			RefreshTeamPreview();
		}

		private void OnRaidLeft(RaidEvent evt)
		{
			ExitRoomPageLocal();
		}

		private void OnRoomModified()
		{
			EnterRoomPage();
		}

		private void RefreshWaitingRoom()
		{
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			RaidRoomData data = raid.waitingRoomData;
			if (data == null || string.IsNullOrEmpty(data.roomUid))
			{
				return;
			}
			_waitingRoomList.ShowRoomData(this, raid.roomMemberDic.memberDataDic.Count);
			R_DesignRaidFormRow row = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>().GetRow(data.stage);
			if (row.IsAvailable())
			{
				int apIndex = data.level == (int)DifficultyType.HARD ? 1 : (data.level == (int)DifficultyType.HELL ? 2 : 0);
				if (_roomApValue != null && row.Ap != null && apIndex < row.Ap.Length)
				{
					_roomApValue.text = row.Ap[apIndex].ToString();
				}
			}
			string myName = SingletonBase<PlayerGeneral>.Instance.Name;
			MemberData self = null;
			foreach (System.Collections.Generic.KeyValuePair<string, MemberData> item in raid.roomMemberDic.memberDataDic)
			{
				if (item.Value != null && item.Value.name == myName)
				{
					self = item.Value;
					break;
				}
			}
			_isRoomowner = self != null && self.index == 0;
			_isReady = self != null && self.ready;
			if (_roomModifyBtn != null)
			{
				_roomModifyBtn.isEnabled = _isRoomowner;
			}
			if (_readyStartBtnText != null)
			{
				int textId = _isRoomowner ? RaidDefine.GO_TEXT : (_isReady ? RaidDefine.READY_CANCEL_TEXT : RaidDefine.READY_TEXT);
				_readyStartBtnText.text = CommonUtil.GetText(textId);
			}
		}

		private void ShowRoomList()
		{
			roomSearch.ClosePanel();
			_roomList.gameObject.SetGoActive(bActive: true);
			_roomList.ShowData(SingletonBase<PlayerRaid>.Instance.searchRoomResult.searchResultDic.Count, 4);
		}

		private void ShowWaitingRoom()
		{
			EnterRoomPage();
		}

		private void OnRaidTeamSaved()
		{
			BR.GCorePanelMgr.RemovePanel("panel_raid_team");
			RefreshTeamPreview();
		}

		private void RefreshTeamPreview()
		{
			Transform grid = transform.Find("panel_MainMenu/MainInfo/TeamMember/Grid_Team");
			if (grid == null)
			{
				return;
			}
			RefreshPreviewSlot(grid.Find("MainRole"), PlayerPrefs.GetString("RaidTeamMainUid", ""));
			RefreshPreviewSlot(grid.Find("SubRole"), PlayerPrefs.GetString("RaidTeamSupportUid", ""));
		}

		private void RefreshPreviewSlot(Transform slot, string uid)
		{
			if (slot == null)
			{
				return;
			}
			Transform charObj = slot.Find("CharObj");
			if (charObj == null)
			{
				return;
			}
			RoleData role = null;
			int id;
			if (int.TryParse(uid, out id) && id > 0)
			{
				SingletonBase<PlayerRole>.Instance.RolePool.TryGetValue(id, out role);
			}
			Transform addT = charObj.Find("Sprite_Add");
			if (addT != null)
			{
				addT.gameObject.SetGoActive(role == null);
			}
			Transform charT = charObj.Find("Sprite_Char");
			bool portrait = role != null && role.Portrait256 > 0;
			if (charT != null)
			{
				UISprite sp = charT.GetComponent<UISprite>();
				if (portrait && sp != null)
				{
					charT.gameObject.SetGoActive(true);
					AtlasUtil.LoadAtlas(role.Portrait256, sp);
				}
				else
				{
					charT.gameObject.SetGoActive(false);
				}
			}
			Transform lvT = charObj.Find("Sprite_bgLevel/Label");
			if (lvT != null)
			{
				UILabel lv = lvT.GetComponent<UILabel>();
				if (lv != null)
				{
					lv.text = role != null ? role.level.ToString() : string.Empty;
				}
			}
			Transform lockT = slot.Find("Sprite_Lock");
			if (lockT != null)
			{
				lockT.gameObject.SetGoActive(false);
			}
		}

		private void OnTeamModifyClick()
		{
			SingletonBase<PlayerRaid>.Instance.teamSaved = OnRaidTeamSaved;
			BR.GCorePanelMgr.LaunchPanel("panel_raid_team", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void OnRoomModifyClick()
		{
			if (!_isRoomowner)
			{
				return;
			}
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			RaidRoomData data = raid.waitingRoomData;
			if (data == null || string.IsNullOrEmpty(data.roomUid))
			{
				return;
			}
			Modifying = true;
			_waitingRoomList.ClosePanel();
			_roomPage.SetGoActive(bActive: false);
			_teamBattleTab.SetGoActive(bActive: true);
			roomSearch.ClosePanel();
			_roomList.ClosePanel();
			roomCreate.OpenModify(data.stage, data.level, data.condition, data.roomDesc);
			BR.GPanelMgr.PushReturnEvent(OnModifyBack, this);
		}

		private void OnModifyBack()
		{
			if (Modifying)
			{
				roomCreate.ClosePanel();
				EnterRoomPage();
			}
		}

		private void OnReadyStartClick()
		{
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			if (raid.HaveRaid() && raid.waitingRoomData != null && !string.IsNullOrEmpty(raid.waitingRoomData.roomUid))
			{
				raid.RequestServerReadyStart();
			}
		}
	}
}
