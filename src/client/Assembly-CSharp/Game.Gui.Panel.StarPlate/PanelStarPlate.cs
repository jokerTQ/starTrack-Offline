using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel.StarStone;
using Game.Player.Role;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class PanelStarPlate : PanelBase
	{
		[SerializeField]
		private SubPanelStarPlateSocket _subPanelStarPlateSocket;

		[SerializeField]
		private UIStarPlateSumElementList _sumElementList;

		[SerializeField]
		private UIRoleInfo _roleInfo;

		[SerializeField]
		private UIRoleTeamMenu _teamMenu;

		[SerializeField]
		private UIStarPlateSocketMsgList _starPlateSocketMsgList;

		[SerializeField]
		private UIStarStoneList _starStoneList;

		[SerializeField]
		private GameObject _changeSlotSkillGroupButton;

		[SerializeField]
		private UISlotSkillGroupPanel _slotSkillGroupPanel;

		[SerializeField]
		private UISlotSkillGroupMsg _uISlotSkillGroupMsg;

		[SerializeField]
		private UIStarPlateExtraSkillList uIStarPlateExtraSkillList;

		[SerializeField]
		private UIStarStoneStrengthen _uIStarStoneStrengthen;

		[SerializeField]
		private GameObject _showAttrsBtn;

		[SerializeField]
		private UIStarPlateSumAttrs _uIStarPlateSumAttrs;

		[SerializeField]
		private UIStarStoneDetail _uIStarStoneDetail;

		[SerializeField]
		private GameObject _tutorialBtn;

		[SerializeField]
		private GameObject _tutorialPanel;

		private TeamMenuRule _teamMenuRule = new StarPlateTeamMenuRule();

		private RoleData _nowSelectRole;

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_changeSlotSkillGroupButton).onClick = OnChangeSlotSkillGroupClick;
			UIEventListener.Get(_showAttrsBtn).onClick = ShowSumAttrs;
			UIEventListener.Get(_tutorialBtn).onClick = OpenTutorialPanel;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			_teamMenu.IsUpdateRole = true;
			_teamMenu.SetRule(_teamMenuRule);
			_teamMenu.Event.AddListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.AddListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.AddListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.AddListener(5, OnRoleHoveredOutEvent);
			PlayerStarPlate instance = SingletonBase<PlayerStarPlate>.Instance;
			instance.updatePanel = (Action)Delegate.Combine(instance.updatePanel, new Action(ShowStarPlatePanel));
			PlayerStarStone instance2 = SingletonBase<PlayerStarStone>.Instance;
			instance2.updatePanel = (Action)Delegate.Combine(instance2.updatePanel, new Action(ShowStarPlatePanel));
			OnRoleSelected(_teamMenu.CurrentRole);
			_slotSkillGroupPanel.ClosePanel();
			_uIStarStoneStrengthen.ClosePanel();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: false, this);
		}

		protected override void OnPanelDisable()
		{
			_teamMenu.Event.RemoveListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.RemoveListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.RemoveListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.RemoveListener(5, OnRoleHoveredOutEvent);
			PlayerStarPlate instance = SingletonBase<PlayerStarPlate>.Instance;
			instance.updatePanel = (Action)Delegate.Remove(instance.updatePanel, new Action(ShowStarPlatePanel));
			PlayerStarStone instance2 = SingletonBase<PlayerStarStone>.Instance;
			instance2.updatePanel = (Action)Delegate.Remove(instance2.updatePanel, new Action(ShowStarPlatePanel));
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void ShowStarPlatePanel()
		{
			_nowSelectRole.OnConstructRole();
			_roleInfo.SetRole(_nowSelectRole);
			_subPanelStarPlateSocket.ShowData(GetNowStarPlateData());
			_subPanelStarPlateSocket.ShowConnect(GetNowStarPlateData().chooseSlotSkillGroupID);
			_sumElementList.ShowElement(GetNowStarPlateData());
			_starPlateSocketMsgList.ShowData(13, 13, autoReset: false);
			_starStoneList.ClosePanel();
			uIStarPlateExtraSkillList.ShowData(GetNowRoleHasMaxLvLevelSkillDataList().Count, 8);
			_uISlotSkillGroupMsg.ShowData(GetNowSlotSkillGroupData());
			ShowStoneChangeRoleAttrPreview(string.Empty, -1, hoverState: false);
		}

		private void ClosePanel()
		{
			BR.GPanelMgr.RemoveReturnEvent(ClosePanel);
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_star_plate");
		}

		private void ShowSumAttrs(GameObject go)
		{
			_uIStarPlateSumAttrs.ShowData(GetNowStarPlateData().attrSumList);
		}

		private void OpenTutorialPanel(GameObject go)
		{
			_tutorialPanel.SetGoActive(bActive: true);
			BR.GPanelMgr.PushReturnEvent(CloseTutorialPanel, _tutorialPanel);
		}

		private void CloseTutorialPanel()
		{
			_tutorialPanel.SetGoActive(bActive: false);
			BR.GPanelMgr.RemoveReturnEvent(CloseTutorialPanel);
		}

		private void ShowSocketSelectEffect(int selectSocketNum)
		{
			_subPanelStarPlateSocket.ShowSocketSelectEffect(selectSocketNum);
			UICustomScrollViewItem itemByIndex = _starPlateSocketMsgList.GetItemByIndex(selectSocketNum - 1);
			itemByIndex.GetComponent<UIStarPlateSocketMsgSlot>().ShowSelectEffect();
		}

		private void OnChangeSlotSkillGroupClick(GameObject go)
		{
			_slotSkillGroupPanel.OpenPanel(GetCurrentRole());
		}

		public void ShowStoneDetail(StarStoneData starStoneData, bool state)
		{
			_uIStarStoneDetail.ShowStoneDetail(starStoneData, state);
		}

		public void ShowSkillNote(string skillNote, bool state)
		{
			_uIStarStoneDetail.ShowSkillNote(skillNote, state);
		}

		public void OpenStarStoneStrengthenPanel(string strengthenStoneUID)
		{
			_uIStarStoneStrengthen.OpenPanel(strengthenStoneUID);
		}

		public StarPlateData GetNowStarPlateData()
		{
			return SingletonBase<PlayerStarPlate>.Instance.GetStarPlateData(_nowSelectRole.uid);
		}

		public RoleGroupStarPlateData GetNowRoleGroupStarPlateData()
		{
			return RTDesignUtil.StarPlateForm.GetRoleGroupStarPlateData(GetNowStarPlateData().roleGroupID);
		}

		public SlotSkillGroupData GetNowSlotSkillGroupData()
		{
			return RTDesignUtil.StarPlateForm.GetSlotSkillGroupData(GetNowStarPlateData().roleGroupID, GetNowStarPlateData().chooseSlotSkillGroupID);
		}

		public Dictionary<int, SkillGroupData> GetNowRoleHasSkillGroupList()
		{
			return GetNowSlotSkillGroupData().GetRoleHasSkillGroupList(GetCurrentRole().crafts);
		}

		public List<LevelSkillData> GetNowRoleHasMaxLvLevelSkillDataList()
		{
			Dictionary<int, int> nowSumElement = GetNowStarPlateData().GetNowSumElement();
			return GetNowSlotSkillGroupData().GetRoleHasMaxLvLevelSkillDataList(GetCurrentRole().crafts, nowSumElement);
		}

		public void OpenStarStoneListPanel(int selectSocketNum)
		{
			ShowSocketSelectEffect(selectSocketNum);
			_starStoneList.OpenPanel(selectSocketNum);
		}

		public RoleData GetCurrentRole()
		{
			return _teamMenu.CurrentRole;
		}

		public void ShowStoneChangeRoleAttrPreview(string previewStarStoneUID, int previewChangeSocketNum, bool hoverState)
		{
			RoleData roleData = _nowSelectRole.CloneRole();
			if (hoverState)
			{
				roleData.previewStarStoneUID = previewStarStoneUID;
				roleData.previewChangeSocketNum = previewChangeSocketNum;
				roleData.OnConstructRole();
				_roleInfo.RoleToDiff = roleData;
			}
			else
			{
				roleData.previewStarStoneUID = string.Empty;
				roleData.previewChangeSocketNum = -1;
				_roleInfo.SetRole(_nowSelectRole);
			}
		}

		public static PanelStarPlate GetPanel()
		{
			PanelStarPlate panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelStarPlate>();
			if (panel == null)
			{
				Log.Error("can not get PanelStarPlate");
			}
			return panel;
		}

		private void OnRoleUpdatedEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(GetCurrentRole());
		}

		private void OnRoleSelectedEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(GetCurrentRole());
		}

		private void OnRoleHoveredInEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(e.HoverRole);
		}

		private void OnRoleHoveredOutEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(GetCurrentRole());
		}

		private void OnRoleSelected(RoleData role)
		{
			_nowSelectRole = SingletonBase<PlayerRole>.Instance.GetRole(role.uid);
			ShowStarPlatePanel();
		}
	}
}
