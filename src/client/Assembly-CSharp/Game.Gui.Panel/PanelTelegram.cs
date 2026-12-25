using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Telegram;
using Game.Player.ChatRoom;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelTelegram : PanelBase
	{
		public const int ROOM_SEARCH = 1;

		public const int ROOM_CREATE = 2;

		public const int ROOM_DISBAND = 3;

		public const int ROOM_SETTING = 4;

		public const int ROOM_JOIN = 5;

		private const int GET_MEMBER_CDTIME = 10;

		[SerializeField]
		private UIButton btnExit;

		[SerializeField]
		private UIButton[] btnTogs;

		[SerializeField]
		private UITelegramInfoAdmin uiInfoAdmin;

		[SerializeField]
		private UITelegramInfoGuest uiInfoGuest;

		[SerializeField]
		private UITelegramApply uiApply;

		[SerializeField]
		private UITelegramCreate uiCreate;

		[SerializeField]
		private UITelegramSetting uiSetting;

		[SerializeField]
		private UITelegramMember uiMembers;

		private float getMemberTime;

		private float getApplyTime;

		private List<ChatRoom> _mtRoomList;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayExit = 99;

		private readonly int tweenDetailExit = 119;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private EventDispatcher<PanelTelegramEvent> _event;

		private bool _awaked;

		public List<ChatRoom> SearchResults
		{
			get
			{
				return _mtRoomList;
			}
			set
			{
				_mtRoomList = value;
			}
		}

		public EventDispatcher<PanelTelegramEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelTelegramEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			if (!_awaked)
			{
				_awaked = true;
				uiInfoAdmin.gameObject.SetGoActive(bActive: false);
				InitUiTweens();
			}
		}

		protected override void OnPanelStart()
		{
			EventDelegate.Add(btnExit.onClick, OnClick_ExitTelegram);
			EventDelegate.Add(btnTogs[0].onClick, OnClick_SelectApply);
			EventDelegate.Add(btnTogs[1].onClick, OnClick_SelectCreate);
			EventDelegate.Add(btnTogs[2].onClick, OnClick_SelectSetting);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (_mtRoomList == null)
			{
				_mtRoomList = new List<ChatRoom>();
			}
			CheckMineRoom();
			onEnable_SearchRoom();
			onEnable_CreatRoom();
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			if (_uiTweens != null && _uiTweens.Count > 0)
			{
				_uiTweens.Clear();
			}
			_uiTweens = null;
			if (_mtRoomList != null && _mtRoomList.Count > 0)
			{
				_mtRoomList.Clear();
			}
			_mtRoomList = null;
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[tweenPlayEnter].onFinished, EnterOnFinished, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenPlayExit].onFinished, ExitOnFinished, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenDetailExit].onFinished, ExitOnDetail, oneShot: false);
		}

		private void EnterOnFinished()
		{
		}

		private void ExitOnFinished()
		{
			BR.GCorePanelMgr.ClosePanel("panel_telegram");
			PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
			if (panel != null)
			{
				panel.OnReturn();
			}
			else
			{
				PanelUtil.CheckToLaunchPanel("panel_bridge", PanelAnchor.Center, ExitOnFinishedCallBack, PanelControlOption.ActivePanel, -1);
			}
		}

		private void ExitOnFinishedCallBack()
		{
			PanelBridge panel = BR.GCorePanelMgr.GetPanel<PanelBridge>("panel_bridge");
			panel.OnReturn();
		}

		private void ExitOnDetail()
		{
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
		}

		private void CloseAdminInfo()
		{
			if (!btnTogs[1].GetComponent<UIToggle>().value)
			{
				uiInfoAdmin.gameObject.SetGoActive(bActive: false);
			}
		}

		private ChatRoom getChatRoomData(string rid)
		{
			ChatRoom result = null;
			for (int i = 0; i < _mtRoomList.Count; i++)
			{
				if (!(_mtRoomList[i].RID != rid))
				{
					result = _mtRoomList[i];
					break;
				}
			}
			return result;
		}

		public void RequestRoomApply(string rid, string uid)
		{
			uiMembers.RID = rid;
			uiMembers.RoomType = 2;
			uiMembers.DefaultRoom();
			ChatRoom chatRoomData = getChatRoomData(rid);
			if (chatRoomData.Applys.Count == 0)
			{
				getApplyTime = Time.time;
				SingletonBase<PlayerChatRoom>.Instance.RequestServerApplys(uid);
				return;
			}
			float num = Time.time - getApplyTime;
			if (num > 10f)
			{
				getApplyTime = Time.time;
				SingletonBase<PlayerChatRoom>.Instance.RequestServerApplys(uid);
			}
			else
			{
				CB_RefreshMembers(rid);
			}
		}

		public void RequestRoomMember(string rid, string uid)
		{
			uiMembers.RID = rid;
			uiMembers.RoomType = 1;
			uiMembers.DefaultRoom();
			ChatRoom chatRoomData = getChatRoomData(rid);
			if (chatRoomData.Members.Count == 0)
			{
				getMemberTime = Time.time;
				SingletonBase<PlayerChatRoom>.Instance.RequestServerMembers(uid);
				return;
			}
			float num = Time.time - getMemberTime;
			if (num > 10f)
			{
				getMemberTime = Time.time;
				SingletonBase<PlayerChatRoom>.Instance.RequestServerMembers(uid);
			}
			else
			{
				CB_RefreshMembers(rid);
			}
		}

		public void OpenAdminInfo()
		{
			btnTogs[1].GetComponent<UIToggle>().value = true;
			RefreshCreateRoom();
		}

		public void SettingGuestInfo(ChatRoom room)
		{
			if (room != null)
			{
				int followType = chkRoomFollowType(room);
				uiInfoGuest.SetInfo(followType, room);
			}
		}

		public void RefreshSearchRooms()
		{
			uiApply.SetSearchRoom(_mtRoomList);
			uiApply.Init();
		}

		public void RefreshCreateRoom()
		{
			if (!uiSetting.gameObject.activeSelf)
			{
				if (PlayerChatRoom.HaveRoom)
				{
					_mtRoomList = PlayerChatRoom.MyChatRooms;
					ChatRoom room = _mtRoomList[0];
					uiInfoAdmin.SetInfo(0, room);
					uiInfoAdmin.gameObject.SetGoActive(bActive: true);
					uiCreate.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					uiInfoAdmin.gameObject.SetGoActive(bActive: false);
					uiCreate.gameObject.SetGoActive(bActive: true);
					uiCreate.Init();
				}
			}
		}

		public void CB_UpdateSearchRooms()
		{
			if (uiApply.gameObject.activeSelf)
			{
				uiApply.UpdateSearchRoom();
			}
		}

		public void CB_RefreshSetting()
		{
			if (uiSetting.gameObject.activeSelf)
			{
				uiSetting.Init();
			}
		}

		public void CB_RefreshMembers(string rid)
		{
			if (!uiMembers.gameObject.activeSelf || uiMembers.RID != rid)
			{
				return;
			}
			ChatRoom chatRoomData = getChatRoomData(rid);
			if (chatRoomData == null)
			{
				uiMembers.DefaultRoom();
				return;
			}
			bool isMine = false;
			List<RoomMember> list = null;
			list = ((uiMembers.RoomType != 1) ? new List<RoomMember>(chatRoomData.Applys.Values) : new List<RoomMember>(chatRoomData.Members.Values));
			if (chkRoomFollowType(chatRoomData) == 1)
			{
				isMine = true;
			}
			uiMembers.SetRoomMemeber(list, isMine);
		}

		public void CheckMineRoom()
		{
			SingletonBase<PlayerChatRoom>.Instance.CheckHaveRoom();
		}

		private int chkRoomFollowType(ChatRoom room)
		{
			uint result = 0u;
			for (int i = 0; i < PlayerChatRoom.MyChatRooms.Count; i++)
			{
				if (PlayerChatRoom.MyChatRooms[i].RID == room.RID)
				{
					result = PlayerChatRoom.MyChatRooms[i].FollowType;
					break;
				}
			}
			return (int)result;
		}

		private void onEnable_SearchRoom()
		{
			if (base.IsActive)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSearchTagRoom(0u, 0u);
			}
		}

		private void onEnable_CreatRoom()
		{
			if (uiCreate.gameObject.activeSelf)
			{
				RefreshCreateRoom();
			}
		}

		private void OnClick_SelectApply()
		{
			uiApply.UpdateSearchRoom();
			uiApply.Init();
		}

		private void OnClick_SelectCreate()
		{
			CheckMineRoom();
			RefreshCreateRoom();
		}

		private void OnClick_SelectSetting()
		{
			uiSetting.Init();
			_mtRoomList = PlayerChatRoom.MyChatRooms;
		}

		private void OnClick_ExitTelegram()
		{
			if (_uiTweens.ContainsKey(tweenPlayExit))
			{
				_uiTweens[tweenPlayExit].Play(forward: true);
			}
		}
	}
}
