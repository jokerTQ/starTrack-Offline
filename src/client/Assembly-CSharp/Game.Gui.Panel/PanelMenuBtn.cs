using System;
using System.Collections.Generic;
using System.Globalization;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel.Orbment;
using Game.Mall;
using Game.Player.Achievement;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Friend;
using Game.Player.Gacha;
using Game.Player.Guild;
using Game.Player.Mall;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.RoleShop;
using Game.Player.TrainingEvent;
using Game.Res.Atlas;
using Game.Scene;
using MovementEffects;
using TitanStack;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMenuBtn : PanelBase
	{
		private const int _minutesToSeconds = 60;

		private const int _aHundredMinutesToSeconds = 6000;

		[Header("Menu Btn UI")]
		public UIButton[] btnSubQuest;

		public UIButton[] btnSubMove;

		public UIButton[] btnSubParty;

		public UIButton btnMove;

		public UIButton btnParty;

		public UIButton btnQuest;

		public UIButton btnDraft;

		public UIButton btnGuild;

		public UIPlayTween dungeonTween;

		public UIPlayTween questTween;

		public UIPlayTween partyTween;

		public UIPlayTween moveTween;

		public List<GameObject> mainNotifier;

		public List<GameObject> subNotifier;

		public UISprite sptFestival;

		[Header("Mall Tip UI")]
		public GameObject countdownObj;

		public UIButton btnGiftPack;

		public UILabel timeLabel;

		private bool _showCharBook;

		private EventDispatcher<PanelMenuBtnEvent> _event;

		private int _menuType;

		private int _dungeonID;

		private Dictionary<int, int> _subBtnNotiferRecord;

		private int _chatLayer = -1;

		private MallPageType _speicialGiftPage = MallPageType.LIMIT;

		private int _toLocalSeconds
		{
			get
			{
				if (BR.Lang == E_Lang.Cn || BR.Lang == E_Lang.Zh)
				{
					return 28800;
				}
				if (BR.Lang == E_Lang.Jp)
				{
					return 32400;
				}
				return 28800;
			}
		}

		private int _nowTimeTotalSeconds => (int)SingletonBase<PlayerTrainingEvent>.Instance.RealTime.Subtract(EpochTime.CreateOriginTime()).TotalSeconds;

		public EventDispatcher<PanelMenuBtnEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelMenuBtnEvent>();
				}
				return _event;
			}
		}

		public int MenuType
		{
			get
			{
				return _menuType;
			}
			set
			{
				_menuType = value;
			}
		}

		public void UpdateMenuBtnStatus()
		{
			foreach (int key in _subBtnNotiferRecord.Keys)
			{
				if (_subBtnNotiferRecord[key] > 0)
				{
					if ((BR.Lang == E_Lang.Cn || BR.Lang == E_Lang.Jp) && key == 1)
					{
						break;
					}
					mainNotifier[key].SetGoActive(bActive: true);
				}
				else
				{
					mainNotifier[key].SetGoActive(bActive: false);
				}
			}
		}

		public void UpdateExploreBtnNotification()
		{
			bool flag = TrainingEventUtil.HasAnyStartableTrainingEvent();
			bool flag2 = QuestUtil.HasAnyStartableQuest();
			mainNotifier[4].SetGoActive(flag || flag2);
		}

		protected override void OnPanelAwake()
		{
			EventDelegate.Add(btnGuild.onClick, onClick_Guild);
			EventDelegate.Add(btnDraft.onClick, onClick_Exchange);
			_subBtnNotiferRecord = new Dictionary<int, int>();
			_subBtnNotiferRecord[0] = 0;
			_subBtnNotiferRecord[1] = 0;
			_subBtnNotiferRecord[2] = 0;
			SingletonBase<PlayerRoleShop>.Touch();
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel != null)
			{
				panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
				panel.ChatRoomType = PanelChat.ShowType.Mini;
			}
			_showCharBook = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("CharBook");
			btnSubParty[8].gameObject.SetGoActive(_showCharBook);
		}

		protected override void OnPanelStart()
		{
			for (int i = 0; i < btnSubQuest.Length; i++)
			{
				UIEventListener.Get(btnSubQuest[i].gameObject).onClick = OnClickbtnQuest;
			}
			for (int j = 0; j < btnSubMove.Length; j++)
			{
				UIEventListener.Get(btnSubMove[j].gameObject).onClick = OnClickbtnMove;
			}
			for (int k = 0; k < btnSubParty.Length; k++)
			{
				UIEventListener.Get(btnSubParty[k].gameObject).onClick = OnClickbtnParty;
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerGacha"))
			{
				btnSubParty[4].isEnabled = false;
			}
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerRoleShop"))
			{
				btnDraft.isEnabled = false;
			}
			EventDelegate.Add(btnGiftPack.onClick, OnGiftPackClick);
			btnMove.GetComponent<UIClickDelegate>().DoLeftClick = Move;
			btnQuest.GetComponent<UIClickDelegate>().DoLeftClick = Quest;
			btnParty.GetComponent<UIClickDelegate>().DoLeftClick = Party;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, BR.GCorePanelMgr.GetPanel("panel_main_titlelist"));
			SingletonBase<PlayerMall>.Instance.RequestSync();
			if ((bool)BR.GCorePanelMgr.GetPanel("panel_main_option"))
			{
				BR.GCorePanelMgr.OpenPanel("panel_main_option", PanelAnchor.Top_Right);
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel("panel_main_option", PanelAnchor.Top_Right, PanelControlOption.ActivePanel);
			}
			BR.GPanelMgr.SetCommObjView(PanelCommObj.PnlSettingBtn, isShow: false);
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel != null)
			{
				panel.ChatRoomType = PanelChat.ShowType.Mini;
			}
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnCurrencyChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnItemChange);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, OnAchvConditionChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(4, OnAchvConditionChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(6, OnAchvConditionChanged);
			SingletonBase<PlayerFriend>.Instance.Event.AddNotExistListener(1, OnFriendSynced);
			SingletonBase<PlayerGuild>.Instance.Event.AddNotExistListener(4, OnGuildApplySynced);
			SingletonBase<PlayerMall>.Instance.Event.AddNotExistListener(1, OnMallSynced);
			Event.AddNotExistListener(3, OpenSubNotifi);
			Event.AddNotExistListener(4, CloseSubNotifi);
			CheckRoleShopNotify();
			UpdateMenuBtnStatus();
			CheckAdvancingNotify();
			CheckTeamNotify();
			CheckJournalNotify();
			CheckEqUpgradeNotify();
			CheckGachaNotify();
			CheckGuildApplyNotify();
			UpdateExploreBtnNotification();
			UpdateFestivalUI();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			if (panel != null)
			{
				panel.OnCloseChatRoomClick();
				panel.hideLastType = PanelChat.ShowType.Mini;
			}
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnCurrencyChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnItemChange);
				SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, OnAchvConditionChanged);
				SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(4, OnAchvConditionChanged);
				SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(6, OnAchvConditionChanged);
				SingletonBase<PlayerFriend>.Instance.Event.RemoveExistListener(1, OnFriendSynced);
				SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(4, OnGuildApplySynced);
				SingletonBase<PlayerMall>.Instance.Event.RemoveExistListener(1, OnMallSynced);
				Event.RemoveExistListener(3, OpenSubNotifi);
				Event.RemoveExistListener(4, CloseSubNotifi);
			}
		}

		protected override void OnPanelDestroy()
		{
			_subBtnNotiferRecord = null;
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void OnClickQuestLaunchedPanelJournalDo()
		{
			PanelJournal panel = BR.GCorePanelMgr.GetPanel<PanelJournal>("panel_bracer_journal");
			panel.ShowQuestContent(0);
		}

		private void OnClickbtnQuest(GameObject go)
		{
			if (go.name == btnSubQuest[0].gameObject.name)
			{
				PanelUtil.CheckToLaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnClickQuestLaunchedPanelJournalDo, PanelControlOption.ActivePanel, -1);
			}
			else if (go.name == btnSubQuest[1].gameObject.name)
			{
				SingletonBase<PanelManager>.Instance.LaunchPanel("panel_delegation", PanelAnchor.Center, PanelControlOption.ActivePanel);
			}
		}

		private void OnClickbtnMove(GameObject go)
		{
			if (go.name == btnSubMove[0].gameObject.name)
			{
				if (!SceneExploration.Instance.explorationResPool.ResAgent.IsAgentExecuting)
				{
					if (SingletonBase<ForceTouch>.Instance.IsCurrentHeavyTouch())
					{
						Event.Dispatch(2, new PanelMenuBtnEvent(2));
					}
					else
					{
						Event.Dispatch(2, new PanelMenuBtnEvent(1));
					}
					SingletonBase<PanelManager>.Instance.ClosePanel("panel_main_menubtn");
					ServerRpc.PlayerAirshipServerCmd(32u, null, null);
				}
			}
			else if (go.name == btnSubMove[1].gameObject.name)
			{
				SingletonBase<PanelManager>.Instance.ClosePanel("panel_main_chardemo");
				SingletonBase<PanelManager>.Instance.ClosePanel("panel_main_menubtn");
				SingletonBase<PanelManager>.Instance.LaunchPanel("panel_district_map", PanelAnchor.Center, PanelControlOption.ActivePanel, 15);
			}
		}

		private void OnClickPartyLaunchedPanelGachaDo()
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			if (!panel.GetLockButton)
			{
				panel.StartPanel();
			}
		}

		private void OnClickbtnParty(GameObject go)
		{
			if (go.name == btnSubParty[0].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_formation", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
			else if (go.name == btnSubParty[1].gameObject.name)
			{
				PanelOrbmentUtil.OpenOrbmentPanel(OrbmentHomeMenuType.Compact);
			}
			else if (go.name == btnSubParty[2].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_advancing", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
			else if (go.name == btnSubParty[3].gameObject.name)
			{
				CommonUtil.LaunchRole();
			}
			else if (go.name == btnSubParty[4].gameObject.name)
			{
				PanelUtil.CheckToLaunchPanel("panel_gacha", PanelAnchor.Center, OnClickPartyLaunchedPanelGachaDo, PanelControlOption.ActivePanel, -1);
			}
			else if (go.name == btnSubParty[5].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_eqptupgrade", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
			else if (go.name == btnSubParty[6].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_inventory", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
			else if (go.name == btnSubParty[7].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_kizuna", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
			else if (go.name == btnSubParty[8].gameObject.name)
			{
				if (!_showCharBook)
				{
					BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else
				{
					PanelUtil.LaunchPanel("panel_charbook", PanelAnchor.Center, null, PanelControlOption.ActivePanel, 24, PanelGroup.GameUI);
				}
			}
			else if (go.name == btnSubParty[9].gameObject.name)
			{
				PanelUtil.LaunchPanel("panel_star_plate", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			}
		}

		private void OnGiftPackClick()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_special_offer", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void CheckMallTip(int rowid)
		{
			GoodsData goodsData = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(rowid);
			if (goodsData != null && goodsData.TimesLimited - goodsData.BuyTimes != 0)
			{
				countdownObj.SetGoActive(bActive: true);
				Timing.RunCoroutine(Countdown(rowid));
			}
			else
			{
				countdownObj.SetGoActive(bActive: false);
			}
		}

		private IEnumerator<float> Countdown(int rowid)
		{
			GoodsData goods = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(rowid);
			while (goods != null)
			{
				int countdown = goods.TimeLimitStartingTime + _toLocalSeconds + goods.HoldTime * 60 - _nowTimeTotalSeconds;
				if (!string.IsNullOrEmpty(goods.EndTime))
				{
					int endtime = (int)DateTime.ParseExact(goods.EndTime, "yyyyMMddHHmm", CultureInfo.InvariantCulture).Subtract(new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds - _nowTimeTotalSeconds;
					if (endtime < countdown)
					{
						countdown = endtime;
					}
				}
				timeLabel.text = $"{countdown / 60:D2}:{countdown % 60:D2}";
				if (countdown <= 0 || (goods.HoldTime == 0 && string.IsNullOrEmpty(goods.EndTime)))
				{
					countdownObj.SetGoActive(bActive: false);
					break;
				}
				if (countdown > 0)
				{
					yield return Timing.WaitForSeconds(1f);
				}
			}
		}

		private void enterDungeon()
		{
			SingletonBase<PlayerAirship>.Instance.CheckPassengerCountStatus(overflow: true, showMsg: true);
		}

		private void Move()
		{
			moveTween.Play(forward: true);
		}

		private void Quest()
		{
			questTween.Play(forward: true);
		}

		private void Party()
		{
			CommonUtil.LaunchRole();
		}

		private void CheckRoleShopNotify()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerRoleShop") && PlayerRoleShop.CanExchange)
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(2));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(2));
			}
		}

		private void CheckAdvancingNotify()
		{
			if (SingletonBase<PlayerRole>.Instance.HasAnyRoleAdvancable())
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(5));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(5));
			}
		}

		private void CheckTeamNotify()
		{
			string[][] team = SingletonBase<PlayerRole>.Instance.GetTeam();
			int num = 0;
			for (int i = 0; i < team.Length; i++)
			{
				for (int j = 0; j < team[i].Length; j++)
				{
					if (!string.IsNullOrEmpty(team[i][j]))
					{
						num++;
					}
				}
			}
			if (num < SingletonBase<PlayerRole>.Instance.GetTeamSlotCount())
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(7));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(7));
			}
		}

		private void OnAchvConditionChanged(AchievementEvent evt)
		{
			CheckJournalNotify();
		}

		private void OnFriendSynced(FriendEvent evt)
		{
			CheckJournalNotify();
		}

		private void CheckJournalNotify()
		{
			bool flag = SingletonBase<PlayerAchievement>.Instance.HasNormalUnrewarded();
			bool flag2 = PlayerFriend.applys.Count > 0;
			if (flag || flag2)
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(1));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(1));
			}
		}

		private void OnCurrencyChange(CurrencyEvent evt)
		{
			CheckEqUpgradeNotify();
			CheckGachaNotify();
		}

		private void OnItemChange(BackpackEvent evt)
		{
			CheckEqUpgradeNotify();
			CheckGachaNotify();
		}

		private void CheckEqUpgradeNotify()
		{
			if (SingletonBase<PlayerBackpack>.Instance.CheckCanUpgrade())
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(8));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(8));
			}
		}

		private void CheckGachaNotify()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerGacha") && SingletonBase<PlayerGacha>.Instance.CanGacha())
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(3));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(3));
			}
		}

		private void OnGuildApplySynced(GuildEvent evt)
		{
			if (SingletonBase<PlayerGuild>.Instance.ApplyChecked)
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(4));
				return;
			}
			GuildInfo myGuild = SingletonBase<PlayerGuild>.Instance.MyGuild;
			if (myGuild == null || myGuild.Applys == null)
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(4));
			}
			else if (myGuild.Applys.Count > 0)
			{
				Event.Dispatch(3, new PanelMenuBtnEvent(4));
			}
			else
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(4));
			}
		}

		private void CheckGuildApplyNotify()
		{
			if (SingletonBase<PlayerGuild>.Instance.ApplyChecked)
			{
				Event.Dispatch(4, new PanelMenuBtnEvent(4));
			}
			else
			{
				SingletonBase<PlayerGuild>.Instance.RequestApplyList();
			}
		}

		private void OnMallSynced(MallEvent evt)
		{
			List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(5);
			List<GoodsData> pageData2 = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(6);
			int num = 0;
			int num2 = 0;
			if (pageData == null && pageData2 == null)
			{
				return;
			}
			if (pageData2 != null)
			{
				for (int i = 0; i < pageData2.Count; i++)
				{
					if (num2 == 0 || pageData2[i].TimeLimitStartingTime + pageData2[i].HoldTime * 60 < num2)
					{
						num2 = pageData2[i].TimeLimitStartingTime + pageData2[i].HoldTime * 60;
					}
				}
				num2 = num2 + _toLocalSeconds - _nowTimeTotalSeconds;
				if (!string.IsNullOrEmpty(pageData2[0].EndTime))
				{
					int num3 = (int)DateTime.ParseExact(pageData2[0].EndTime, "yyyyMMddHHmm", CultureInfo.InvariantCulture).Subtract(EpochTime.CreateOriginTime()).TotalSeconds - _nowTimeTotalSeconds;
					if (num3 < num2)
					{
						num2 = num3;
					}
				}
			}
			if (pageData != null)
			{
				for (int j = 0; j < pageData.Count; j++)
				{
					if (num == 0 || pageData[j].TimeLimitStartingTime + pageData[j].HoldTime * 60 < num)
					{
						num = pageData[j].TimeLimitStartingTime + pageData[j].HoldTime * 60;
					}
				}
				num = num + _toLocalSeconds - _nowTimeTotalSeconds;
				if (!string.IsNullOrEmpty(pageData[0].EndTime))
				{
					int num4 = (int)DateTime.ParseExact(pageData[0].EndTime, "yyyyMMddHHmm", CultureInfo.InvariantCulture).Subtract(EpochTime.CreateOriginTime()).TotalSeconds - _nowTimeTotalSeconds;
					if (num4 < num)
					{
						num = num4;
					}
				}
			}
			if ((num2 == 0 && num != 0) || (num <= num2 && num != 0))
			{
				if (num < 6000)
				{
					CheckMallTip(pageData[0].Id);
					_speicialGiftPage = MallPageType.LIMIT;
				}
			}
			else if (((num == 0 && num2 != 0) || (num2 <= num && num2 != 0)) && num2 < 6000)
			{
				CheckMallTip(pageData2[0].Id);
				_speicialGiftPage = MallPageType.PERIOD;
			}
		}

		public void UpdateFestivalUI()
		{
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("Festival"))
			{
				sptFestival.gameObject.SetGoActive(bActive: false);
				return;
			}
			string text = RTDesignUtil.SystemSwitcherForm.GetRow(49).Params[0].ToString();
			string text2 = "festival/";
			switch (text)
			{
			case "0":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "1":
				AtlasUtil.LoadAtlas(text2 + "festival_christmas", "festival_christmas", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "2":
				AtlasUtil.LoadAtlas(text2 + "festival_newyear", "festival_newyear", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "3":
				AtlasUtil.LoadAtlas(text2 + "festival_sakura", "festival_sakura", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "4":
				AtlasUtil.LoadAtlas(text2 + "festival_rainy", "festival_rainy", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "5":
				AtlasUtil.LoadAtlas(text2 + "festival_dragonboat", "festival_dragonboat", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "6":
				AtlasUtil.LoadAtlas(text2 + "festival_moon", "festival_moon", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "7":
				AtlasUtil.LoadAtlas(text2 + "festival_halloween", "festival_halloween", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "8":
				AtlasUtil.LoadAtlas(text2 + "festival_anniversary", "festival_anniversary", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "9":
				AtlasUtil.LoadAtlas(text2 + "festival_valentine", "festival_valentine", sptFestival, LoadAtlasOptions.MakePixelPerfect);
				sptFestival.gameObject.SetGoActive(bActive: true);
				break;
			case "51":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "52":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "53":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "54":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "55":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "56":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			case "57":
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			default:
				sptFestival.gameObject.SetGoActive(bActive: false);
				break;
			}
		}

		private void onClick_Guild()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_guild", PanelAnchor.Center, PanelControlOption.ActivePanel);
		}

		private void onClick_Exchange()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_charexchange", PanelAnchor.Center, SingletonBase<PlayerRoleShop>.Instance.cb_OpenCharExchangePanel, PanelControlOption.ActivePanel);
		}

		private void CloseSubNotifi(PanelMenuBtnEvent evt)
		{
			int num = (int)evt.Arg - 1;
			if (subNotifier.Count > num && subNotifier[num].activeSelf)
			{
				subNotifier[num].SetGoActive(bActive: false);
				if (num <= 3 && _subBtnNotiferRecord[0] != 0)
				{
					Dictionary<int, int> subBtnNotiferRecord;
					Dictionary<int, int> dictionary = (subBtnNotiferRecord = _subBtnNotiferRecord);
					int key;
					int key2 = (key = 0);
					key = subBtnNotiferRecord[key];
					dictionary[key2] = key - 1;
				}
				else if (num <= 6 && _subBtnNotiferRecord[1] != 0)
				{
					Dictionary<int, int> subBtnNotiferRecord2;
					Dictionary<int, int> dictionary2 = (subBtnNotiferRecord2 = _subBtnNotiferRecord);
					int key;
					int key3 = (key = 1);
					key = subBtnNotiferRecord2[key];
					dictionary2[key3] = key - 1;
				}
				else if (_subBtnNotiferRecord[2] != 0)
				{
					Dictionary<int, int> subBtnNotiferRecord3;
					Dictionary<int, int> dictionary3 = (subBtnNotiferRecord3 = _subBtnNotiferRecord);
					int key;
					int key4 = (key = 2);
					key = subBtnNotiferRecord3[key];
					dictionary3[key4] = key - 1;
				}
				UpdateMenuBtnStatus();
			}
		}

		private void OpenSubNotifi(PanelMenuBtnEvent evt)
		{
			int num = (int)evt.Arg - 1;
			if (subNotifier.Count > num && !subNotifier[num].activeSelf && ((BR.Lang != E_Lang.Cn && BR.Lang != E_Lang.Jp) || (num != 2 && num != 7)))
			{
				subNotifier[num].SetGoActive(bActive: true);
				if (num <= 3)
				{
					Dictionary<int, int> subBtnNotiferRecord;
					Dictionary<int, int> dictionary = (subBtnNotiferRecord = _subBtnNotiferRecord);
					int key;
					int key2 = (key = 0);
					key = subBtnNotiferRecord[key];
					dictionary[key2] = key + 1;
				}
				else if (num <= 6)
				{
					Dictionary<int, int> subBtnNotiferRecord2;
					Dictionary<int, int> dictionary2 = (subBtnNotiferRecord2 = _subBtnNotiferRecord);
					int key;
					int key3 = (key = 1);
					key = subBtnNotiferRecord2[key];
					dictionary2[key3] = key + 1;
				}
				else
				{
					Dictionary<int, int> subBtnNotiferRecord3;
					Dictionary<int, int> dictionary3 = (subBtnNotiferRecord3 = _subBtnNotiferRecord);
					int key;
					int key4 = (key = 2);
					key = subBtnNotiferRecord3[key];
					dictionary3[key4] = key + 1;
				}
				UpdateMenuBtnStatus();
			}
		}
	}
}
