using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Chatroom;
using Game.Gui.Component.Common;
using Game.Player.ChatRoom;
using Game.Player.Guild;
using Game.Player.Raid;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelChat : PanelBase
	{
		public enum ShowType
		{
			Main,
			Medium,
			Mini,
			MainRaid,
			MediumRaid,
			MiniDungeon,
			MainDungeon,
			Hide,
			Show
		}

		public const int CHANNEL_MODIFY = 1;

		public const int CHANNEL_UPDATE = 2;

		public const string RID_INDEX_WORLD = "global";

		public const string RID_INDEX_WISHPER = "private";

		public const string RID_INDEX_GUILD = "guild";

		public const string RID_INDEX_RAID = "raid";

		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UIPlayTween _FadeOut;

		[SerializeField]
		private GameObject mPublicCall;

		[SerializeField]
		private GameObject mWhisperCall;

		[SerializeField]
		private GameObject _blackListBg;

		public UIChatroom uiChatroom;

		[SerializeField]
		private UIChatChannel uiChatChannel;

		[SerializeField]
		private UIBlockListManager uiBlockMgr;

		[SerializeField]
		private GameObject _mainChatRoom;

		[SerializeField]
		private UIButton _btnExit;

		[SerializeField]
		private UIButton _btnScale;

		[SerializeField]
		private UISlider _sliderBar;

		[SerializeField]
		private UIEmojiList _uiEmojiList;

		[SerializeField]
		private GameObject _publicOpenEmojiButton;

		[SerializeField]
		private GameObject _whisperOpenEmojiButton;

		[SerializeField]
		private GameObject _btnExitGameObject;

		[SerializeField]
		private GameObject _btnScaleGameObject;

		[SerializeField]
		private UISprite _btnScaleSprite;

		[SerializeField]
		private GameObject _chatArea;

		[SerializeField]
		private UIPanel _chatAreaPanel;

		[SerializeField]
		private GameObject _chatScrollBar;

		[SerializeField]
		private UISprite _chatScrollBarSprite;

		[SerializeField]
		private UISprite _chatScrollBarRange;

		[SerializeField]
		private GameObject _chatBg;

		[SerializeField]
		private UISprite _chatBgSprite;

		[SerializeField]
		private GameObject _chatSmallBg;

		[SerializeField]
		private UISprite _chatSmallBgSprite;

		[SerializeField]
		private BoxCollider _chatSmallBgSpriteCollider;

		[SerializeField]
		private GameObject _chatTable;

		[SerializeField]
		private GameObject _chatUnderLineBar;

		[SerializeField]
		private GameObject _inputBar;

		[SerializeField]
		private GameObject _inputBarBg;

		[SerializeField]
		private GameObject _animatingSprite;

		[SerializeField]
		private TweenRotation _animatingSpriteTween;

		[SerializeField]
		private GameObject _firstTab;

		[SerializeField]
		private UISprite _firstTabBg;

		[SerializeField]
		private UISprite _firstTabCheck;

		[SerializeField]
		private GameObject _secondTab;

		[SerializeField]
		private UISprite _secondTabBg;

		[SerializeField]
		private UISprite _secondTabCheck;

		[SerializeField]
		private GameObject _thirdTab;

		[SerializeField]
		private UISprite _thirdTabBg;

		[SerializeField]
		private UISprite _thirdTabCheck;

		[SerializeField]
		private GameObject _fourthTab;

		[SerializeField]
		private UISprite _fourthTabBg;

		[SerializeField]
		private UISprite _fourthTabCheck;

		[SerializeField]
		private BRTableManager _tableManager;

		[SerializeField]
		private UIScrollView _chatAreaScrollView;

		[SerializeField]
		private BoxCollider _DragCollider;

		[SerializeField]
		private GameObject panelMainChatObj;

		private ChatMode _nowChatMode;

		private Vector3 _hidePosition = Vector3.up * 10000f;

		[SerializeField]
		private ShowType _showType = ShowType.Mini;

		public ShowType hideLastType = ShowType.Mini;

		public ShowType openRaidLastType = ShowType.Mini;

		public bool isBattleChatNeedOpen;

		public bool isDungeonChatNeedOpen;

		private Vector3 panelMainChatDefault = new Vector3(0f, 25f, 0f);

		private Vector3 panelMainChatRaid = new Vector3(-629f, -194f, 0f);

		private Vector3 panelMainChatDungeon = new Vector3(40f, 90f, 0f);

		private Vector3 InputBarShow = new Vector3(-104f, 32f, 0f);

		private Vector3 InputBarBgShow = new Vector3(17f, -319f, 0f);

		private Vector3 AnimatingSpriteShow = new Vector3(-12f, -316f, 0f);

		private Vector3 ChatMainDragPosition = new Vector3(190f, 10f, 0f);

		private Vector3 ChatMainDragArea = new Vector3(600f, 450f, 1f);

		private Vector3 ChatMediumDragPosition = new Vector3(485f, 40f, 0f);

		private Vector3 ChatMediumDragArea = new Vector3(420f, 325f, 1f);

		private Vector3 ChatSmallDragPosition = new Vector3(480f, -250f, 0f);

		private Vector3 ChatSmallDragArea = new Vector3(410f, 125f, 1f);

		private Vector3 ChatMain = new Vector3(200f, 42f, 0f);

		private int ChatMainWidth = 645;

		private int ChatMainHeight = 430;

		private Vector3 TableMain = new Vector3(-327f, -243f, 0f);

		private Vector3 ChatMedium = new Vector3(500f, 79f, 0f);

		private int ChatMediumWidth = 430;

		private int ChatMediumHeight = 300;

		private Vector3 TableMedium = new Vector3(-210f, -175f, 0f);

		private Vector3 ChatMini = new Vector3(493f, -245f, 0f);

		private int ChatMiniWidth = 418;

		private int ChatMiniHeight = 102;

		private Vector2 ChatOffset = new Vector2(-5f, -26f);

		private Vector3 TableMini = new Vector3(-210f, -71f, 0f);

		private Vector3 ChatScrollBarMain = new Vector3(525f, 20f, 0f);

		private int ChatScrollBarWidth = 2;

		private int ChatScrollBarMainHeight = 420;

		private Vector3 ChatScrollBarMedium = new Vector3(730f, 53f, 0f);

		private int ChatScrollBarMediumHeight = 290;

		private Vector3 ChatScrollBarMini = new Vector3(703f, -271f, 0f);

		private int ChatScrollBarMiniHeight = 100;

		private Vector3 ChatBgMain = new Vector3(300f, -22f, 0f);

		private int ChatBgMainWidth = 694;

		private int ChatBgMainHeight = 534;

		private Vector3 ChatBgMedium = new Vector3(612f, 3f, 0f);

		private int ChatBgMediumWidth = 486;

		private int ChatBgMediumHeight = 400;

		private Vector3 ChatBgMini = new Vector3(617f, -345f, 0f);

		private int ChatBgMiniWidth = 494;

		private int ChatBgMiniHeight = 126;

		private Vector3 ChatSmallBgMain = new Vector3(-134f, 44f, 0f);

		private int ChatSmallBgMainWidth = 609;

		private int ChatSmallBgMainHeight = 507;

		private Vector3 ChatSmallBgMedium = new Vector3(283f, 55f, 0f);

		private int ChatSmallBgMediumWidth = 445;

		private int ChatSmallBgMediumHeight = 320;

		private Vector3 ChatSmallBgMini = new Vector3(275f, -272f, 0f);

		private int ChatSmallBgMiniWidth = 484;

		private int ChatSmallBgMiniHeight = 120;

		private Vector3 ChatUnderLineBarMiniShow = new Vector3(362f, -407f, 0f);

		private Vector3 ExitBtnMain = new Vector3(308f, 244f, 0f);

		private Vector3 ScaleBtnMain = new Vector3(254f, 244f, 0f);

		private Vector3 ExitBtnMedium = new Vector3(530f, 204f, 0f);

		private Vector3 ScaleBtnMedium = new Vector3(483f, 204f, 0f);

		private Vector3 ExitBtnMini = new Vector3(539.3f, -284f, 0f);

		private Vector3 ScaleBtnMini = new Vector3(539.3f, -332.5f, 0f);

		private Vector3 FirstTabMain = new Vector3(0f, 0f, 0f);

		private Vector3 SecondTabMain = new Vector3(130f, 0f, 0f);

		private Vector3 ThirdTabMain = new Vector3(260f, 0f, 0f);

		private Vector3 FourthTabMain = new Vector3(390f, 0f, 0f);

		private int MainTabWidth = 130;

		private int MainTabHeight = 54;

		private Vector3 FirstTabMedium = new Vector3(387f, -25f, 0f);

		private Vector3 SecondTabMedium = new Vector3(477f, -25f, 0f);

		private Vector3 ThirdTabMedium = new Vector3(567f, -25f, 0f);

		private Vector3 FourthTabMedium = new Vector3(657f, -25f, 0f);

		private int MediumTabWidth = 90;

		private int MediumTabHeight = 44;

		private Vector3 Hide = new Vector3(0f, -20000f, 0f);

		private string currentRID = "global";

		private int currentIndex;

		private List<string> channelList = new List<string>();

		private AvgPlayerCtrl avgController;

		private Dictionary<int, List<UIPlayTween>> _uiTweens;

		public ShowType ChatRoomType
		{
			get
			{
				return _showType;
			}
			set
			{
				_showType = value;
				ShowPanel();
			}
		}

		public string CurrentRID => currentRID;

		public int CurrentIndex => currentIndex;

		public List<string> ChannelList => channelList;

		public AvgPlayerCtrl AvgCtrl
		{
			get
			{
				return avgController;
			}
			set
			{
				avgController = value;
			}
		}

		[ContextMenu("TestShowPanel")]
		public void ShowPanel()
		{
			switch (ChatRoomType)
			{
			case ShowType.Main:
			case ShowType.MainRaid:
			case ShowType.MainDungeon:
				panelMainChatObj.transform.localPosition = panelMainChatDefault;
				base.transform.position = Vector3.zero;
				_DragCollider.center = ChatMainDragPosition;
				_DragCollider.size = ChatMainDragArea;
				_btnExitGameObject.transform.localPosition = ExitBtnMain;
				_btnScaleGameObject.transform.localPosition = ScaleBtnMain;
				_btnScaleSprite.spriteName = "ui_zoom_btn";
				_firstTab.transform.localPosition = FirstTabMain;
				_firstTabBg.width = MainTabWidth;
				_firstTabBg.height = MainTabHeight;
				_firstTabCheck.width = MainTabWidth;
				_firstTabCheck.height = MainTabHeight;
				_secondTab.transform.localPosition = SecondTabMain;
				_secondTabBg.width = MainTabWidth;
				_secondTabBg.height = MainTabHeight;
				_secondTabCheck.width = MainTabWidth;
				_secondTabCheck.height = MainTabHeight;
				_thirdTab.transform.localPosition = ThirdTabMain;
				_thirdTabBg.width = MainTabWidth;
				_thirdTabBg.height = MainTabHeight;
				_thirdTabCheck.width = MainTabWidth;
				_thirdTabCheck.height = MainTabHeight;
				_fourthTab.transform.localPosition = FourthTabMain;
				_fourthTabBg.width = MainTabWidth;
				_fourthTabBg.height = MainTabHeight;
				_fourthTabCheck.width = MainTabWidth;
				_fourthTabCheck.height = MainTabHeight;
				_chatUnderLineBar.transform.localPosition = Hide;
				_inputBar.transform.localPosition = InputBarShow;
				_inputBarBg.transform.localPosition = InputBarBgShow;
				_animatingSprite.transform.localPosition = AnimatingSpriteShow;
				_animatingSpriteTween.enabled = true;
				_chatBg.transform.localPosition = ChatBgMain;
				_chatBgSprite.width = ChatBgMainWidth;
				_chatBgSprite.height = ChatBgMainHeight;
				_chatAreaPanel.clipRange = new Vector4(0f, 0f, ChatMainWidth, ChatMainHeight);
				_chatAreaPanel.clipOffset = ChatOffset;
				_chatArea.transform.localPosition = ChatMain;
				_chatTable.transform.localPosition = TableMain;
				_chatScrollBar.transform.localPosition = ChatScrollBarMain;
				_chatScrollBarRange.width = ChatScrollBarWidth;
				_chatScrollBarRange.height = ChatScrollBarMainHeight;
				_chatScrollBarSprite.width = ChatScrollBarWidth;
				_chatScrollBarSprite.height = ChatScrollBarMainHeight;
				_chatSmallBg.transform.localPosition = ChatSmallBgMain;
				_chatSmallBgSprite.width = ChatSmallBgMainWidth;
				_chatSmallBgSprite.height = ChatSmallBgMainHeight;
				_chatSmallBgSpriteCollider.size = _chatSmallBgSprite.localSize;
				_uiEmojiList.Close(null);
				_tableManager.Reposition();
				_tableManager.RefreshScroll();
				_chatAreaScrollView.UpdatePosition();
				break;
			case ShowType.Medium:
			case ShowType.MediumRaid:
				base.transform.position = Vector3.zero;
				_DragCollider.center = ChatMediumDragPosition;
				_DragCollider.size = ChatMediumDragArea;
				_btnExitGameObject.transform.localPosition = ExitBtnMedium;
				_btnScaleGameObject.transform.localPosition = ScaleBtnMedium;
				_btnScaleSprite.spriteName = "ui_enlarge02_btn";
				_firstTab.transform.localPosition = FirstTabMedium;
				_firstTabBg.width = MediumTabWidth;
				_firstTabBg.height = MediumTabHeight;
				_firstTabCheck.width = MediumTabWidth;
				_firstTabCheck.height = MediumTabHeight;
				_secondTab.transform.localPosition = SecondTabMedium;
				_secondTabBg.width = MediumTabWidth;
				_secondTabBg.height = MediumTabHeight;
				_secondTabCheck.width = MediumTabWidth;
				_secondTabCheck.height = MediumTabHeight;
				_thirdTab.transform.localPosition = ThirdTabMedium;
				_thirdTabBg.width = MediumTabWidth;
				_thirdTabBg.height = MediumTabHeight;
				_thirdTabCheck.width = MediumTabWidth;
				_thirdTabCheck.height = MediumTabHeight;
				_fourthTab.transform.localPosition = FourthTabMedium;
				_fourthTabBg.width = MediumTabWidth;
				_fourthTabBg.height = MediumTabHeight;
				_fourthTabCheck.width = MediumTabWidth;
				_fourthTabCheck.height = MediumTabHeight;
				_chatUnderLineBar.transform.localPosition = Hide;
				_inputBar.transform.localPosition = Hide;
				_inputBarBg.transform.localPosition = Hide;
				_animatingSprite.transform.localPosition = Hide;
				_animatingSpriteTween.enabled = false;
				_chatBg.transform.localPosition = ChatBgMedium;
				_chatBgSprite.width = ChatBgMediumWidth;
				_chatBgSprite.height = ChatBgMediumHeight;
				_chatAreaPanel.clipRange = new Vector4(0f, 0f, ChatMediumWidth, ChatMediumHeight);
				_chatAreaPanel.clipOffset = ChatOffset;
				_chatArea.transform.localPosition = ChatMedium;
				_chatTable.transform.localPosition = TableMedium;
				_chatScrollBar.transform.localPosition = ChatScrollBarMedium;
				_chatScrollBarRange.width = ChatScrollBarWidth;
				_chatScrollBarRange.height = ChatScrollBarMediumHeight;
				_chatScrollBarSprite.width = ChatScrollBarWidth;
				_chatScrollBarSprite.height = ChatScrollBarMediumHeight;
				_chatSmallBg.transform.localPosition = ChatSmallBgMedium;
				_chatSmallBgSprite.width = ChatSmallBgMediumWidth;
				_chatSmallBgSprite.height = ChatSmallBgMediumHeight;
				_chatSmallBgSpriteCollider.size = _chatSmallBgSprite.localSize;
				_uiEmojiList.Close(null);
				_tableManager.Reposition();
				_tableManager.RefreshScroll();
				_chatAreaScrollView.UpdatePosition();
				break;
			case ShowType.Mini:
			case ShowType.MiniDungeon:
				if (ChatRoomType == ShowType.MiniDungeon)
				{
					panelMainChatObj.transform.localPosition = panelMainChatDungeon;
				}
				else
				{
					panelMainChatObj.transform.localPosition = panelMainChatDefault;
				}
				base.transform.position = Vector3.zero;
				_DragCollider.center = ChatSmallDragPosition;
				_DragCollider.size = ChatSmallDragArea;
				_btnExitGameObject.transform.localPosition = ExitBtnMini;
				_btnScaleGameObject.transform.localPosition = ScaleBtnMini;
				_btnScaleSprite.spriteName = "ui_enlarge02_btn";
				_chatUnderLineBar.transform.localPosition = ChatUnderLineBarMiniShow;
				_inputBar.transform.localPosition = Hide;
				_inputBarBg.transform.localPosition = Hide;
				_animatingSprite.transform.localPosition = Hide;
				_animatingSpriteTween.enabled = false;
				_chatBg.transform.localPosition = ChatBgMini;
				_chatBgSprite.width = ChatBgMiniWidth;
				_chatBgSprite.height = ChatBgMiniHeight;
				_chatAreaPanel.clipRange = new Vector4(0f, 0f, ChatMiniWidth, ChatMiniHeight);
				_chatAreaPanel.clipOffset = ChatOffset;
				_chatArea.transform.localPosition = ChatMini;
				_chatTable.transform.localPosition = TableMini;
				_chatScrollBar.transform.localPosition = ChatScrollBarMini;
				_chatScrollBarRange.width = ChatScrollBarWidth;
				_chatScrollBarRange.height = ChatScrollBarMiniHeight;
				_chatScrollBarSprite.width = ChatScrollBarWidth;
				_chatScrollBarSprite.height = ChatScrollBarMiniHeight;
				_chatSmallBg.transform.localPosition = ChatSmallBgMini;
				_chatSmallBgSprite.width = ChatSmallBgMiniWidth;
				_chatSmallBgSprite.height = ChatSmallBgMiniHeight;
				_chatSmallBgSpriteCollider.size = _chatSmallBgSprite.localSize;
				_firstTab.transform.localPosition = Hide;
				_secondTab.transform.localPosition = Hide;
				_thirdTab.transform.localPosition = Hide;
				_fourthTab.transform.localPosition = Hide;
				_uiEmojiList.Close(null);
				_tableManager.Reposition();
				_tableManager.RefreshScroll();
				_chatAreaScrollView.UpdatePosition();
				break;
			case ShowType.Hide:
				base.transform.position = _hidePosition;
				_blackListBg.SetGoActive(bActive: false);
				break;
			case ShowType.Show:
				_blackListBg.SetGoActive(bActive: true);
				ChatRoomType = hideLastType;
				ShowPanel();
				break;
			}
		}

		public void SetbattleScaleClick()
		{
			EventDelegate.Remove(_btnScale.onClick, OnBtnScaleClick);
			EventDelegate.Add(_btnScale.onClick, OnBattleBtnScaleClick);
		}

		public void RevertScaleClick()
		{
			EventDelegate.Remove(_btnScale.onClick, OnBattleBtnScaleClick);
			EventDelegate.Add(_btnScale.onClick, OnBtnScaleClick);
		}

		protected override void OnPanelAwake()
		{
			EventDelegate.Add(_btnExit.onClick, OnCloseChatRoomClick);
			EventDelegate.Add(_btnScale.onClick, OnBtnScaleClick);
			UIEventListener.Get(_publicOpenEmojiButton).onClick = OnOpenEmojiClick;
			UIEventListener.Get(_whisperOpenEmojiButton).onClick = OnOpenEmojiClick;
			InitUiTweens();
			Init();
		}

		protected override void OnPanelStart()
		{
			AddLoginSystemMsg();
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (!channelList.Exists((string x) => x == currentRID))
			{
				OnSwitch_Channel(0);
				uiChatChannel.Init();
			}
			CB_UpdateChatroom();
			HandleEnableParameters(customParameters);
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitUiTweens()
		{
			_uiTweens = new Dictionary<int, List<UIPlayTween>>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup].Add(uIPlayTween);
					continue;
				}
				_uiTweens.Add(uIPlayTween.tweenGroup, new List<UIPlayTween> { uIPlayTween });
			}
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			for (int i = 0; i < _uiTweens[id].Count; i++)
			{
				EventDelegate.Add(_uiTweens[id][i].onFinished, callback);
			}
		}

		private void OnBtnScaleClick()
		{
			switch (ChatRoomType)
			{
			case ShowType.MiniDungeon:
				ChatRoomType = ShowType.MainDungeon;
				break;
			case ShowType.MainDungeon:
				ChatRoomType = ShowType.MiniDungeon;
				break;
			case ShowType.MediumRaid:
				ChatRoomType = ShowType.MainRaid;
				break;
			case ShowType.Main:
				ChatRoomType = ShowType.Mini;
				break;
			default:
				ChatRoomType = ShowType.Main;
				break;
			}
			OnSwitch_Channel(currentIndex);
			uiChatChannel.Init();
			uiChatroom.UpdateChatroomData(currentRID, isChange: true);
			_chatAreaScrollView.UpdatePosition();
			_sliderBar.value = 1f;
			_sliderBar.ForceUpdate();
		}

		private void OnBattleBtnScaleClick()
		{
			if (ChatRoomType != 0)
			{
				ChatRoomType = ShowType.Main;
			}
			else
			{
				ChatRoomType = ShowType.Medium;
			}
			OnSwitch_Channel(currentIndex);
			uiChatChannel.Init();
			uiChatroom.UpdateChatroomData(currentRID, isChange: true);
			_tableManager.Reposition();
			_chatAreaScrollView.UpdatePosition();
			_sliderBar.value = 1f;
			_sliderBar.ForceUpdate();
		}

		public void OnCloseChatRoomClick()
		{
			if (_showType != ShowType.Hide)
			{
				hideLastType = _showType;
			}
			ChatRoomType = ShowType.Hide;
		}

		private void OnOpenEmojiClick(GameObject go)
		{
			_uiEmojiList.OpenPanel();
		}

		public void OnSubmit_SendMessage(string msg, string whisper = "")
		{
			if (_nowChatMode == ChatMode.WhisperMode)
			{
				OnSubmit_SendWhisper(msg, whisper);
				return;
			}
			switch (currentRID)
			{
			case "global":
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSendPublicMsg(msg);
				break;
			case "guild":
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSendGuildChat(msg);
				break;
			case "raid":
				SingletonBase<PlayerChatRoom>.Instance.RequestServerSendRaidChat(msg);
				break;
			default:
				SingletonBase<PlayerChatRoom>.Instance.RequestServerChat(currentRID, msg);
				break;
			case "private":
				break;
			}
			_sliderBar.value = 1f;
			_sliderBar.ForceUpdate();
		}

		public void SendTalkRemotePath(string remotePath, string talkTime)
		{
			SendSpecialMessage(ChatMsgType.talk, remotePath, talkTime);
		}

		public void OnSubmit_SendWhisper(string msg, string whisper)
		{
			if (whisper != string.Empty)
			{
				SingletonBase<PlayerChatRoom>.Instance.RequestServerPrivateMsg(msg, whisper);
			}
		}

		public void SwitchCurrentChannel()
		{
			OnSwitch_Channel(currentIndex);
		}

		public void OnSwitch_Channel(int index)
		{
			currentIndex = index;
			currentRID = channelList[index];
			uiChatroom.ChangeChannel(currentRID);
			_tableManager.Reposition();
			_chatAreaScrollView.UpdatePosition();
		}

		public void OnSwitch_InputMode()
		{
			if (!mWhisperCall.activeSelf)
			{
				mWhisperCall.SetGoActive(bActive: true);
			}
			mPublicCall.SetGoActive(bActive: false);
		}

		public void CB_ModifyChannel(string rid)
		{
			refreshChannelList();
			uiChatChannel.Init();
			if (base.gameObject.activeSelf && rid == currentRID)
			{
				OnSwitch_Channel(0);
				uiChatChannel.Init();
			}
		}

		public void CB_UpdateChatroom()
		{
			uiChatroom.UpdateChatroomData(currentRID);
		}

		public void CB_RefreshChatSys()
		{
			uiBlockMgr.RespondBlockData();
		}

		public void Show()
		{
			PlayFadeIn();
		}

		public void SendSpecialMessage(ChatMsgType chatMsgType, string param1, string param2)
		{
			uiChatroom.SendSpecialMessage(chatMsgType, param1, param2);
		}

		public void SetChatMode(ChatMode chatMode)
		{
			_nowChatMode = chatMode;
		}

		public void Init()
		{
			refreshChannelList();
			uiChatroom.Init();
			uiChatChannel.Init();
			_uiEmojiList.Close(null);
			ShowPanel();
		}

		private void PlayFadeIn()
		{
			_FadeIn.Play(forward: true);
		}

		private void refreshChannelList()
		{
			if (channelList == null)
			{
				channelList = new List<string>();
			}
			channelList.Clear();
			channelList.Add("global");
			channelList.Add("private");
			if (SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				channelList.Add("guild");
			}
			if (SingletonBase<PlayerRaid>.Instance.HaveRaid())
			{
				channelList.Add("raid");
			}
			List<ChatRoom> myChatRooms = PlayerChatRoom.MyChatRooms;
			if (myChatRooms != null)
			{
				for (int i = 0; i < myChatRooms.Count; i++)
				{
					channelList.Add(myChatRooms[i].RID);
				}
			}
		}

		public void HandleEnableParameters(object[] customParameters)
		{
			if (customParameters != null && customParameters.Length > 0 && Enum.IsDefined(typeof(ShowType), customParameters[0]))
			{
				ChatRoomType = (ShowType)(int)customParameters[0];
			}
		}

		private void AddLoginSystemMsg()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("LoginChatMessage"))
			{
				int loginChatMessageTextID = RTDesignUtil.SystemSwitcherForm.GetLoginChatMessageTextID();
				R_DesignTextForm textForm = RTDesignUtil.TextForm;
				SingletonBase<PlayerChatRoom>.Instance.AnnounceSystem(textForm.GetText(loginChatMessageTextID));
			}
		}
	}
}
