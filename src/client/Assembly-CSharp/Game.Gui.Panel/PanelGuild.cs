using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Guild;
using Game.Player.Challenge;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelGuild : PanelBase
	{
		[SerializeField]
		private UIGuildSearch m_UISearch;

		[SerializeField]
		private UIGuildBulletin m_UIBulletin;

		[SerializeField]
		private UIGuildInformation m_UIInformation;

		[SerializeField]
		private UIGuildMemberInfo m_UIManagement;

		[SerializeField]
		private UIGuildFactoryMgr m_SkillFactory;

		private int nowPage;

		[SerializeField]
		[Header("Button")]
		private UIButton m_BtnExit;

		[SerializeField]
		private UIButton _informationBtn;

		[SerializeField]
		private UIButton _skillFactoryBtn;

		[SerializeField]
		private UIButton _membersBtn;

		[SerializeField]
		private UIButton _challengeEntryBtn;

		[SerializeField]
		private UIButton _workshopBtn;

		[SerializeField]
		private UIButton _shopBtn;

		[SerializeField]
		private UIButton _weaponFactoryBtn;

		[SerializeField]
		private UIButton _armorFactoryBtn;

		[SerializeField]
		private UIButton _quartzFactoryBtn;

		[Header("Tween")]
		[SerializeField]
		private UIPlayTween _menuTw;

		[SerializeField]
		private UIPlayTween _workshopMenuTw;

		[SerializeField]
		private UIPlayTween _informationTw;

		[SerializeField]
		private UIPlayTween _skillFactoryTw;

		[SerializeField]
		private UIPlayTween _membersTw;

		[SerializeField]
		private UIPlayTween _workshopTw;

		[SerializeField]
		private UIPlayTween _shopBtnTw;

		[SerializeField]
		private UIPlayTween _weaponFactoryTw;

		[SerializeField]
		private UIPlayTween _armorFactoryTw;

		[SerializeField]
		private UIPlayTween _quartzFactoryTw;

		[SerializeField]
		[Header("Notification")]
		private GameObject _applyNotification;

		private readonly int TWEEN_ENTER_HAVEGUILD = 1;

		private readonly int TWEEN_ENTER_NOGUILD = 9;

		private Dictionary<int, UIPlayTween> uiTweens;

		private void InitUiTweens()
		{
			uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
				else
				{
					uiTweens.Add(uIPlayTween.tweenGroup, uIPlayTween);
				}
			}
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			EventDelegate.Add(uiTweens[id].onFinished, callback, oneShot: false);
		}

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitPanelGuild);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			Init();
			SingletonBase<PlayerGuild>.Instance.Event.AddNotExistListener(3, RefreshMemberCB);
			SingletonBase<PlayerGuild>.Instance.Event.AddNotExistListener(4, RefreshApplyNotification);
			EventDelegate.Add(_informationBtn.onClick, OnInformationClick);
			EventDelegate.Add(_skillFactoryBtn.onClick, OnSkillFactoryClick);
			EventDelegate.Add(_membersBtn.onClick, OnManagementClick);
			EventDelegate.Add(_challengeEntryBtn.onClick, OnChallengeClick);
			EventDelegate.Add(_workshopBtn.onClick, OnWorkshopClick);
			EventDelegate.Add(_shopBtn.onClick, OnShopClick);
			EventDelegate.Add(_weaponFactoryBtn.onClick, OnWeaponFactoryClick);
			EventDelegate.Add(_armorFactoryBtn.onClick, OnArmorFactoryClick);
			EventDelegate.Add(_quartzFactoryBtn.onClick, OnQuartzFactoryClick);
			RefreshApplyNotification(null);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(3, RefreshMemberCB);
				SingletonBase<PlayerGuild>.Instance.Event.RemoveExistListener(4, RefreshApplyNotification);
			}
			EventDelegate.Remove(_informationBtn.onClick, OnInformationClick);
			EventDelegate.Remove(_skillFactoryBtn.onClick, OnSkillFactoryClick);
			EventDelegate.Remove(_membersBtn.onClick, OnManagementClick);
			EventDelegate.Remove(_challengeEntryBtn.onClick, OnChallengeClick);
			EventDelegate.Remove(_workshopBtn.onClick, OnWorkshopClick);
			EventDelegate.Remove(_shopBtn.onClick, OnShopClick);
			EventDelegate.Remove(_weaponFactoryBtn.onClick, OnWeaponFactoryClick);
			EventDelegate.Remove(_armorFactoryBtn.onClick, OnArmorFactoryClick);
			EventDelegate.Remove(_quartzFactoryBtn.onClick, OnQuartzFactoryClick);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void Init()
		{
			if (!SingletonBase<PlayerGuild>.Instance.HaveGuild())
			{
				m_UISearch.Init();
				uiTweens[TWEEN_ENTER_NOGUILD].Play(forward: true);
			}
			else
			{
				m_UIBulletin.RefreshOfficialInfo();
				uiTweens[TWEEN_ENTER_HAVEGUILD].Play(forward: true);
				m_UIBulletin.Init();
			}
		}

		private void InitBulletin()
		{
			nowPage = 0;
			m_UIBulletin.RefreshOfficialInfo();
		}

		public void RefreshSearch()
		{
			m_UISearch.CB_Search();
		}

		public void RefreshJoin()
		{
			m_UISearch.Refresh();
			m_UIInformation.RefreshGuest();
		}

		public void RefreshEdit()
		{
			m_UIInformation.Refresh();
			m_UIBulletin.RefreshOfficialInfo();
		}

		public void RefreshFactory()
		{
			m_SkillFactory.Refresh();
		}

		public void RefreshUpgrade()
		{
			if (nowPage == 1)
			{
				m_UIInformation.RefreshLevelInfo();
			}
			else if (nowPage == 2)
			{
				m_SkillFactory.Refresh();
			}
			else
			{
				Debug.LogWarning("Not inforation or skillfactory");
			}
		}

		public void RefreshMemberCB(GuildEvent ent)
		{
			m_UIManagement.Refresh();
		}

		public void RefreshApplyNotification(GuildEvent evt)
		{
			if (SingletonBase<PlayerGuild>.Instance.ApplyChecked)
			{
				_applyNotification.SetGoActive(bActive: false);
				return;
			}
			GuildInfo myGuild = SingletonBase<PlayerGuild>.Instance.MyGuild;
			if (myGuild == null || myGuild.Applys == null)
			{
				_applyNotification.SetGoActive(bActive: false);
			}
			else
			{
				_applyNotification.SetGoActive(myGuild.Applys.Count > 0);
			}
		}

		private void OnInformationClick()
		{
			nowPage = 1;
			m_UIInformation.Init(SingletonBase<PlayerGuild>.Instance.MyGuild);
			m_UIBulletin.Init();
			BR.GPanelMgr.PushReturnEvent(ReturnMenu);
		}

		private void OnSkillFactoryClick()
		{
			nowPage = 2;
			m_SkillFactory.Init(InvestType.Sepith);
			m_UIBulletin.Init();
			BR.GPanelMgr.PushReturnEvent(ReturnMenu);
		}

		private void OnManagementClick()
		{
			nowPage = 0;
			m_UIManagement.Init();
			BR.GPanelMgr.PushReturnEvent(ReturnMenu);
		}

		private void OnChallengeClick()
		{
			SingletonBase<PlayerChallenge>.Instance.OpenChallengePanel();
			BR.GPanelMgr.RemoveReturnEvent(ReturnMenu);
			BR.GCorePanelMgr.ClosePanel("panel_guild");
		}

		private void OnWorkshopClick()
		{
			BR.GPanelMgr.PushReturnEvent(ReturnMenu);
		}

		private void OnShopClick()
		{
		}

		private void OnWeaponFactoryClick()
		{
			nowPage = 2;
			m_SkillFactory.Init(InvestType.Mineral, BuildType.Weapon);
		}

		private void OnArmorFactoryClick()
		{
			nowPage = 2;
			m_SkillFactory.Init(InvestType.Mineral, BuildType.Armor);
		}

		private void OnQuartzFactoryClick()
		{
			nowPage = 2;
			m_SkillFactory.Init(InvestType.Mineral, BuildType.Quartz);
		}

		private void ExitPanelGuild()
		{
			BR.GCorePanelMgr.ClosePanel("panel_guild");
		}

		private void ReturnMenu()
		{
			m_UIBulletin.Init();
			_menuTw.Play(forward: true);
		}

		private void ReturnWorkshop()
		{
		}
	}
}
