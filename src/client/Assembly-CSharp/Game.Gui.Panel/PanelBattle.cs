using Game.Battle.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Battle.ATBonus;
using Game.Gui.Component.Battle.Change;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Battle.ContinueMenu;
using Game.Gui.Component.Battle.Disc;
using Game.Gui.Component.Battle.DynamicBar;
using Game.Gui.Component.Battle.FleeMenu;
using Game.Gui.Component.Battle.Info;
using Game.Gui.Component.Battle.Result;
using Game.Gui.Component.Battle.Round;
using Game.Gui.Component.Battle.Sbreak;
using Game.Gui.Component.Battle.Score;
using Game.Gui.Component.Battle.SelectMenu.Item;
using Game.Gui.Component.Battle.SelectMenu.Skill;
using Game.Gui.Component.Battle.Skill;
using Game.Gui.Component.Battle.Timeline;
using Game.Gui.Component.Battle.UIStatus;
using Game.Gui.Component.Battle.Vantage;
using Game.Gui.Component.Battle.Watch;
using Game.Gui.Component.Common.FloatingText;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBattle : PanelBase
	{
		public static BattleBackPanelType BackPanelType;

		[SerializeField]
		private UIBattleDisc _battleDisc;

		[SerializeField]
		private UIVantage _vantage;

		[SerializeField]
		private UITimeLine _timeLine;

		[SerializeField]
		private UIATBonus _aTBonus;

		[SerializeField]
		private UIBattleInfo _battleInfo;

		[SerializeField]
		private UISkillMenu _craftMenu;

		[SerializeField]
		private UISkillMenu _artMenu;

		[SerializeField]
		private UIItemMenu _itemMenu;

		[SerializeField]
		private UIFleeMenu _fleeMenu;

		[SerializeField]
		private UIFleeMsg _fleeMsg;

		[SerializeField]
		private UIContinueMenu _continueMenu;

		[SerializeField]
		private UIBattleResult _result;

		[SerializeField]
		private UISBreak _sbreak;

		[SerializeField]
		private UISkillName _skillName;

		[SerializeField]
		private UISkillSkip _skillSkip;

		[SerializeField]
		private UIRoleName _roleName;

		[SerializeField]
		private UIBattleHpBarCtrl _battleHpBarCtrl;

		[SerializeField]
		private UIAIMode _entrustAI;

		[SerializeField]
		private UISpeedMod _speedMod;

		[SerializeField]
		private UIFloatingTextConf _floatingText;

		[SerializeField]
		private UIBattleStatusIconCtrl _statusIconCtrl;

		[SerializeField]
		private UIChangeRole _changeRole;

		[SerializeField]
		private UIWatch _watch;

		[SerializeField]
		private UIChallengeScore _challengeScore;

		[SerializeField]
		private UIRound _round;

		[SerializeField]
		private UiBatCancelBtnCtrl _cancelBtnCtrl;

		[SerializeField]
		private UITargetCheck _targetCheck;

		private PanelChat _panelChat;

		public UIPanel uiPanel { get; private set; }

		public UIBattleDisc BattleDisc => _battleDisc;

		public UIVantage Vantage => _vantage;

		public UITimeLine UITimeLine => _timeLine;

		public UIATBonus ATBonus => _aTBonus;

		public UIBattleInfo UIBattleInfo => _battleInfo;

		public UISkillMenu CraftMenu => _craftMenu;

		public UISkillMenu ArtMenu => _artMenu;

		public UIItemMenu ItemMenu => _itemMenu;

		public UIFleeMenu FleeMenu => _fleeMenu;

		public UIFleeMsg FleeMsg => _fleeMsg;

		public UIContinueMenu ContinueMenu => _continueMenu;

		public UIBattleHpBarCtrl BattleHpBarCtrl => _battleHpBarCtrl;

		public UIFloatingTextConf FloatingText => _floatingText;

		public UIBattleStatusIconCtrl IconCtrl => _statusIconCtrl;

		public UIBattleResult Result => _result;

		public UISBreak SBreak => _sbreak;

		public UIAIMode EntrustAI => _entrustAI;

		public UISpeedMod SpeedMod => _speedMod;

		public UISkillName SkillName => _skillName;

		public UISkillSkip SkillSkip => _skillSkip;

		public UIRoleName RoleName => _roleName;

		public UIChangeRole ChangeRole => _changeRole;

		public UIWatch Watch => _watch;

		public UIChallengeScore ChallengeScore => _challengeScore;

		public UIRound Round => _round;

		public UiBatCancelBtnCtrl CancelBtnCtrl => _cancelBtnCtrl;

		public UITargetCheck TargetCheck => _targetCheck;

		public PanelChat PanelChat => _panelChat;

		public void Show()
		{
			uiPanel.alpha = 1f;
		}

		public void Hide()
		{
			uiPanel.alpha = 0f;
		}

		public void GameWinHide()
		{
			UIBattleInfo.Hide();
			UITimeLine.Hide();
			SBreak.Hide();
			ATBonus.Hide();
			IconCtrl.Hide();
			EntrustAI.Hide();
			SpeedMod.Hide();
			Round.Hide();
		}

		public void SpaceHideUI()
		{
			UIBattleInfo.Hide();
			UITimeLine.Hide();
			ATBonus.Hide();
			IconCtrl.Hide();
			EntrustAI.Hide();
			ChallengeScore.Hide();
			Round.Hide();
		}

		public void SpaceRevertUI()
		{
			UIBattleInfo.Show();
			UITimeLine.Show();
			ATBonus.Show();
			IconCtrl.Show();
			EntrustAI.Show();
			ChallengeScore.Show();
			Round.Show();
		}

		protected override void OnPanelAwake()
		{
			uiPanel = GetComponent<UIPanel>();
			LaunchChatPanel();
			_entrustAI.PanelChat = PanelChat;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.ForceCloseReturnBtn();
			BR.GPanelMgr.SetCommObj(PanelCommObj.PnlSettingBtn, isShow: true, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false);
			CheckPanelChatOpen();
		}

		protected override void OnPanelDisable()
		{
			SpeedMod.ResetSpeed();
			BR.GPanelMgr.RemoveAllReturnEvent();
			BR.GPanelMgr.SetCommObj(PanelCommObj.PnlSettingBtn, isShow: false);
			_panelChat.RevertScaleClick();
			SetPanelChatOpenFlag();
			_panelChat.OnCloseChatRoomClick();
			_panelChat = null;
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitPanelChat()
		{
			if (!_panelChat)
			{
				_panelChat = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			}
		}

		private void CheckPanelChatOpen()
		{
			if (!_panelChat.isBattleChatNeedOpen)
			{
				_panelChat.OnCloseChatRoomClick();
			}
		}

		private void SetPanelChatOpenFlag()
		{
			_panelChat.isBattleChatNeedOpen = _panelChat.ChatRoomType == PanelChat.ShowType.Medium;
		}

		private void LaunchChatPanel()
		{
			PanelUtil.CheckToLaunchPanel("panel_main_chat", PanelAnchor.Center, OnLaunchedPanelChatDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnLaunchedPanelChatDo()
		{
			InitPanelChat();
			_panelChat.ChatRoomType = PanelChat.ShowType.Medium;
			_panelChat.SetbattleScaleClick();
		}
	}
}
