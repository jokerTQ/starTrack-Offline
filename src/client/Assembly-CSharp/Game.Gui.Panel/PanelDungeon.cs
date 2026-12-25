using System;
using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.FloatingText;
using Game.Gui.Component.Dungeon.Backpack;
using Game.Gui.Component.Dungeon.MessageLog;
using Game.Gui.Component.Dungeon.ObjectiveBoard;
using Game.Gui.Component.Dungeon.Skill;
using Game.Gui.Component.Dungeon.Team;
using Game.Gui.Component.Dungeon.ToolMenu;
using Game.Gui.Panel.Dungeon;
using Game.Player.Backpack;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDungeon : PanelBase
	{
		[SerializeField]
		private DungeonTeamInfo _panelTeamInfoCtrl;

		[SerializeField]
		private GameObject _map;

		[SerializeField]
		private GameObject _bigMap;

		[SerializeField]
		private ToolMenu _menu;

		[SerializeField]
		private BackpackMenu _backMenu;

		[SerializeField]
		private DungeonTeamTargetSelectMenu _teamSelectMenu;

		[SerializeField]
		private DungeonSkillMenu _skillMenu;

		[SerializeField]
		private UIFloatingTextConf _floatingTextConf;

		[SerializeField]
		private UIClick _uiMap;

		[SerializeField]
		private UILabel _dungeonName;

		[SerializeField]
		private UIObjectiveBoard _uiObjectiveBoard;

		[SerializeField]
		private UIInstantLog _instantLog;

		private PanelChat _panelChat;

		private Dictionary<int, BreakBoxRequest> _floatingTexts = new Dictionary<int, BreakBoxRequest>();

		public UIPanel uiPanel { get; private set; }

		public PanelChat panelChat
		{
			get
			{
				if (_panelChat == null)
				{
					_panelChat = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
				}
				return _panelChat;
			}
		}

		public void SetData(params object[] args)
		{
			_floatingTextConf.MainCamera = SingletonBase<DungeonManager>.Instance.CameraCtrl.camera;
			_backMenu.SetDatas();
			SetButtonsLink();
			UpdateDungeonShowDatas(null);
			Show();
			if (_map != null)
			{
				_map.GetComponent<MapPainter>().SetData();
			}
			if (_bigMap != null)
			{
				_bigMap.SetActive(value: false);
				_bigMap.GetComponent<MapPainter>().SetData();
			}
		}

		public void UpdateDungeonShowDatas(PlayerDungeonEvent _event)
		{
			UpdateDungeonName(_event);
			UpdateDungeonMobCount(_event);
		}

		public void UpdateDungeonName(PlayerDungeonEvent _event)
		{
			int sectionId = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.SectionId;
			int nowFloorIndex = SingletonBase<PlayerDungeon>.Instance.NowFloorIndex;
			R_DesignDgnSectionRow row = RTDesignUtil.DungeonSectionForm.GetRow(sectionId);
			string text = string.Format(row.SecFmt, row.SecName, (nowFloorIndex + 1).ToString());
			_dungeonName.text = text;
		}

		public void UpdateDungeonMobCount(PlayerDungeonEvent _event)
		{
			int enemyKilledCount = SingletonBase<DungeonManager>.Instance.GetEnemyKilledCount();
			int enemyTotalCount = SingletonBase<DungeonManager>.Instance.GetEnemyTotalCount();
			_uiObjectiveBoard.SetMobCount(enemyKilledCount, enemyTotalCount);
			enemyKilledCount = SingletonBase<PlayerDungeon>.Instance.SalvageHolder.OpenSalvageCount;
			enemyTotalCount = SingletonBase<PlayerDungeon>.Instance.SalvageHolder.TotalSalvageCount;
			_uiObjectiveBoard.SetTreasureCount(enemyKilledCount, enemyTotalCount);
		}

		private void SetButtonsLink()
		{
			_menu.AddButtonEvent(ToolMenuButtonType.Surrender, OnSurrenderClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Backpack, OnBackpackClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Journal, OnJournalClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Menu, OnClickOpenMenu);
			_menu.AddButtonEvent(ToolMenuButtonType.Back, OnClickCloseMenu);
			_menu.AddButtonEvent(ToolMenuButtonType.Formation, OnFormationClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Magic, OnMagicClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Map, OnMapClick);
			_menu.AddButtonEvent(ToolMenuButtonType.Status, OnStatusClick);
		}

		public void Hide()
		{
			PanelDungeonColleciton panel = BR.GCorePanelMgr.GetPanel<PanelDungeonColleciton>("panel_dungeon_collection");
			if (panelChat != null)
			{
				panelChat.OnCloseChatRoomClick();
			}
			if (panel != null)
			{
				panel.ActiveAllCollection(active: false);
			}
			uiPanel.alpha = 0f;
		}

		public void Show()
		{
			PanelDungeonColleciton panel = BR.GCorePanelMgr.GetPanel<PanelDungeonColleciton>("panel_dungeon_collection");
			if (panelChat != null)
			{
				panelChat.ChatRoomType = PanelChat.ShowType.MiniDungeon;
				panelChat.OnCloseChatRoomClick();
				panelChat.SetActive(active: true);
			}
			if (panelChat != null && panelChat.isDungeonChatNeedOpen)
			{
				panelChat.ChatRoomType = PanelChat.ShowType.MiniDungeon;
			}
			if (panel != null)
			{
				panel.ActiveAllCollection(active: true);
			}
			uiPanel.alpha = 1f;
			UpdateTeamInfoPanel();
			ShowSettingPanel(show: true);
		}

		public void ShowSettingPanel(bool show)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.PnlSettingBtn, show, this);
		}

		public void Release()
		{
		}

		protected override void OnPanelAwake()
		{
			uiPanel = GetComponent<UIPanel>();
			_backMenu.gameObject.SetActive(value: true);
			_backMenu.gameObject.SetActive(value: false);
			_skillMenu.gameObject.SetActive(value: true);
			_skillMenu.gameObject.SetActive(value: false);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void AddAllListener()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddListener(3, OnPlayerLvUp);
			PlayerDungeon.AddListener(9, OnRoleStatusUpdate);
			PlayerDungeon.AddListener(18, UpdateDungeonMobCount);
			PlayerDungeon.AddListener(20, UpdateDungeonMobCount);
			PlayerDungeon.AddListener(20, OnRoleStatusUpdateDelay);
			PlayerDungeon.AddListener(39, OnFormationTeamUpdated);
			PlayerDungeon.AddListener(48, OnBreakBoxShowFX);
			PlayerDungeon.AddListener(50, OnBreakBoxShowFloatingText);
			PlayerDungeon.AddListener(49, UpdateDungeonShowDatas);
			PlayerDungeon.AddListener(5, OnExitGame);
			SingletonBase<PlayerBackpack>.Instance.Event.AddListener(6, OnItemDrop);
			SingletonBase<PlayerBackpack>.Instance.Event.AddListener(7, OnItemModify);
			_backMenu.AddAllListener();
			if (!SingletonBase<PlayerBackpack>.Instance.Event.HasListener(2, _menu.OnUpdateQuantity))
			{
				SingletonBase<PlayerBackpack>.Instance.Event.AddListener(2, _menu.OnUpdateQuantity);
			}
		}

		public void RemoveAllListener()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveListener(3, OnPlayerLvUp);
			PlayerDungeon.RemoveListener(9, OnRoleStatusUpdate);
			PlayerDungeon.RemoveListener(18, UpdateDungeonMobCount);
			PlayerDungeon.RemoveListener(20, UpdateDungeonMobCount);
			PlayerDungeon.RemoveListener(20, OnRoleStatusUpdateDelay);
			PlayerDungeon.RemoveListener(39, OnFormationTeamUpdated);
			PlayerDungeon.RemoveListener(48, OnBreakBoxShowFX);
			PlayerDungeon.RemoveListener(50, OnBreakBoxShowFloatingText);
			PlayerDungeon.RemoveListener(49, UpdateDungeonShowDatas);
			PlayerDungeon.RemoveListener(5, OnExitGame);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(6, OnItemDrop);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(7, OnItemModify);
			_instantLog.ClearQueue();
			if (_backMenu != null)
			{
				_backMenu.RemoveAllListener();
			}
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(2, _menu.OnUpdateQuantity);
			_floatingTexts.Clear();
		}

		public void OnGameStart()
		{
			_backMenu.UpdateBackpackQuantity();
			_menu.OnUpdateQuantity(null);
			UpdateTeamInfoPanel();
		}

		private void OnPlayerLvUp(RoleEvent evt)
		{
			SingletonBase<PlayerRole>.Instance.TeamLevelUpdate(SingletonBase<PlayerBattle>.Instance.TeamRoles);
			UpdateTeamInfoPanel();
		}

		private void OnRoleStatusUpdate(PlayerDungeonEvent evt)
		{
			UpdateTeamInfoPanel();
		}

		private void OnRoleStatusUpdateDelay(PlayerDungeonEvent evt)
		{
			Invoke("UpdateTeamInfoPanel", 0.1f);
		}

		private void OnFormationTeamUpdated(PlayerDungeonEvent obj)
		{
			UpdateTeamInfoPanel();
		}

		public void UpdateTeamInfoPanel()
		{
			IList<RoleData>[] teamRoles = SingletonBase<PlayerBattle>.Instance.TeamRoles;
			_panelTeamInfoCtrl.TeamData = teamRoles[0];
			_panelTeamInfoCtrl.SubTeamData = teamRoles[1];
			_panelTeamInfoCtrl.UpdateData();
			_teamSelectMenu.ForwardTeam = teamRoles[0];
			_teamSelectMenu.WaitingTeam = teamRoles[1];
			_teamSelectMenu.UpdateData();
		}

		public void ShowFTMessage(FTData ft)
		{
			_floatingTextConf.CloneAndPlay(ft);
		}

		private void OnBreakBoxShowFX(PlayerDungeonEvent evt)
		{
			ReplyBreakBoxContent content = evt.GetContent<ReplyBreakBoxContent>();
			BreakBoxRequest request = content.Request;
			if (RTDesignUtil.GiftboxForm.HasRow(request.sid))
			{
				DungeonInteract anyInteract = SingletonBase<DungeonManager>.Instance.GetAnyInteract(content.Argument.Uid);
				if (!(anyInteract == null))
				{
					SingletonBase<DungeonManager>.Instance.OnInteractStartFx(anyInteract, request);
					_floatingTexts.Add(anyInteract.GetIId(), request);
				}
			}
		}

		private void OnBreakBoxShowFloatingText(PlayerDungeonEvent evt)
		{
			int content = evt.GetContent<int>();
			if (_floatingTexts.ContainsKey(content))
			{
				SingletonBase<DungeonManager>.Instance.OnInteractAnimeFinish(_floatingTexts[content]);
				_floatingTexts.Remove(content);
			}
		}

		private void OnExitGame(PlayerDungeonEvent obj)
		{
		}

		private void OnClickOpenMenu(GameObject go)
		{
			_menu.ShowSubMenu(show: true);
		}

		private void OnClickCloseMenu(GameObject go)
		{
			_menu.ShowSubMenu(show: false);
		}

		private void OnMagicClick(GameObject go)
		{
			_skillMenu.Show();
		}

		private void OnMapClick(GameObject go)
		{
			_bigMap.SetActive(!_bigMap.activeSelf);
			if (_bigMap.activeSelf)
			{
				_bigMap.GetComponent<MapPainter>().UpdatePaint();
			}
		}

		private void OnFormationClick(GameObject go)
		{
			ShowSettingPanel(show: false);
			object[] args = new object[2]
			{
				UIRolePageType.EditDeployment,
				UIRoleShowType.Dungeon
			};
			BR.GCorePanelMgr.LaunchPanel("panel_role", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
		}

		private void OnSurrenderClick(GameObject go)
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				_backMenu.Show();
			};
			if (!SingletonBase<PlayerBackpack>.Instance.CheckDungeonBackpackFull(confirmCb))
			{
				ShowSettingPanel(show: false);
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(655002, OnRetreatClick, OnRetreatCancel);
			}
		}

		private void OnRetreatClick(UnitSettingOption[] _event)
		{
			SingletonBase<PlayerDungeon>.Instance.Retreat();
		}

		private void OnRetreatCancel(UnitSettingOption[] _event)
		{
			ShowSettingPanel(show: true);
		}

		private void OnBackpackClick(GameObject go)
		{
			_backMenu.Show();
		}

		private void OnStatusClick(GameObject go)
		{
			SingletonBase<PlayerDungeon>.Instance.GetNowChooseSkillId();
		}

		private void OnJournalClick(GameObject go)
		{
			ShowSettingPanel(show: false);
			object[] args = new object[3] { 0, 0, false };
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnClickQuestLaunchedPanelJournalDo, PanelControlOption.ActivePanel, -1, args);
		}

		private void OnClickQuestLaunchedPanelJournalDo()
		{
			PanelJournal panel = BR.GCorePanelMgr.GetPanel<PanelJournal>("panel_bracer_journal");
			panel.ShowQuestContent(0);
		}

		public void AddInstantLog(DungeonMessageLog log)
		{
			_instantLog.AddLog(log);
		}

		private void OnItemDrop(BackpackEvent e)
		{
			if (!(e.EventArgs is Dictionary<int, int> dictionary))
			{
				return;
			}
			using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DungeonMessageLog msg = new DungeonMessageLog(2, 680012, enumerator.Current);
					_instantLog.AddLog(msg);
				}
			}
		}

		private void OnItemModify(BackpackEvent e)
		{
			if (!(e.EventArgs is Dictionary<int, int> dictionary))
			{
				return;
			}
			using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int num = dictionary[enumerator.Current];
					DungeonMessageLog msg;
					if (num > 0)
					{
						msg = new DungeonMessageLog(3, 680009, enumerator.Current, num);
						_instantLog.AddLog(msg);
					}
					else if (num < 0)
					{
						msg = new DungeonMessageLog(3, 680010, enumerator.Current, Mathf.Abs(num));
						_instantLog.AddLog(msg);
					}
				}
			}
		}
	}
}
