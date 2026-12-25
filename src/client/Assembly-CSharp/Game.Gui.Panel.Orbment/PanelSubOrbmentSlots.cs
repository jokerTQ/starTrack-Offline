using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Currency;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Component.Orbment.Dashboard;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel.Orbment.State;
using Game.Player.Orbment;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public class PanelSubOrbmentSlots : PanelBase
	{
		[SerializeField]
		private UIButton _teamMenuBtn;

		[SerializeField]
		private UIRoleTeamMenu _teamMenu;

		[SerializeField]
		private UIRoleInfo _roleInfo;

		[SerializeField]
		private UIDashboard _dashboard;

		[SerializeField]
		private UICurrencyCost _currencyCostInfo;

		[SerializeField]
		private UIPanel _teamMenuPanel;

		private SubPanelOrbmentSlotsState _state;

		private RoleData _role;

		private TeamMenuRule _teamMenuRule = new OrbmentTeamMenuRole();

		private RoleData Role
		{
			get
			{
				return _role;
			}
			set
			{
				bool flag = PanelOrbmentUtil.IsRoleActualChanged(Role, value);
				_role = value;
				_roleInfo.Role = Role;
				if (Orbment != null)
				{
					_dashboard.Orbment = Orbment;
					if (flag)
					{
						_dashboard.ResetSlots();
					}
				}
			}
		}

		private Game.Player.Orbment.Orbment Orbment
		{
			get
			{
				Game.Player.Orbment.Orbment result = null;
				if (Role != null && SingletonBase<PlayerOrbment>.Instance.HasOrbment(Role.uid))
				{
					result = SingletonBase<PlayerOrbment>.Instance.GetOrbment(Role.uid);
				}
				return result;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitSubOrbmentSlotEvent);
			_state = new SubPanelOrbmentSlotsState();
			_teamMenu.IsUpdateRole = true;
			_teamMenu.SetRule(_teamMenuRule);
			_teamMenu.Event.AddNotExistListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.AddNotExistListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.AddNotExistListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.AddNotExistListener(5, OnRoleHoveredOutEvent);
			EventDelegate.Add(_teamMenuBtn.onClick, OnChangeRoleClicked);
			UIDashboard dashboard = _dashboard;
			dashboard.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(dashboard.OnSlotClicked, new Action<UISlotBase>(OnSlotClicked));
			UpdateRole();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_teamMenu.Event.RemoveExistListener(6, OnRoleUpdatedEvent);
				_teamMenu.Event.RemoveExistListener(3, OnRoleSelectedEvent);
				_teamMenu.Event.RemoveExistListener(4, OnRoleHoveredInEvent);
				_teamMenu.Event.RemoveExistListener(5, OnRoleHoveredOutEvent);
				EventDelegate.Remove(_teamMenuBtn.onClick, OnChangeRoleClicked);
				UIDashboard dashboard = _dashboard;
				dashboard.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(dashboard.OnSlotClicked, new Action<UISlotBase>(OnSlotClicked));
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void Update()
		{
			if (!_state.IsUpdatePaused && !_state.IsWaitingForReply && Role != null && Orbment != null)
			{
				UpdateCurrencyCostInfo();
				UpdateRoleInfo();
				UpdateOrbmentSlots();
				UpdateEpInfo();
			}
		}

		private void ExitSubOrbmentSlotEvent()
		{
			BR.GCorePanelMgr.GetPanel<PanelOrbment>().CloseSubPanels();
			BR.GCorePanelMgr.GetPanel<PanelOrbment>()._enterOrbmentTween.Play(forward: true);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel(base.name);
		}

		private void Init()
		{
			_state.SelectingSlot = null;
			if (!_state.IsUpdatePaused && !_state.IsWaitingForReply && Role != null && Orbment != null)
			{
				UpdateRole();
				UpdateRoleInfo();
				UpdateOrbmentSlots();
				UpdateEpInfo();
				UpdateCurrencyCostInfo();
			}
		}

		private void OnRoleUpdatedEvent(UIRoleTeamMenuEvent e)
		{
			UpdateRole();
		}

		private void OnRoleSelectedEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void OnRoleHoveredInEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(e.HoverRole);
		}

		private void OnRoleHoveredOutEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void OnChangeRoleClicked()
		{
		}

		private void OnRoleSelected(RoleData role)
		{
			Role = SingletonBase<PlayerRole>.Instance.GetRole(role.uid);
			UpdateRoleInfo();
		}

		private void OnSlotClicked(UISlotBase slot)
		{
			_state.SelectingSlot = slot;
			UpdateCurrencyCostInfo();
			if (slot == _state.SelectingSlot)
			{
				if (Orbment.IsLockedSlot(slot.Slot) && Orbment.IsUnlockableSlot(slot.Slot, checkCost: true))
				{
					ShowUnlockSlotPrompt(slot.Slot);
				}
				else if (!Orbment.IsLockedSlot(slot.Slot) && Orbment.IsUpgradableSlot(slot.Slot, checkCost: true))
				{
					ShowUpgradeSlotPrompt(slot.Slot);
				}
			}
			else
			{
				_state.SelectingSlot = slot;
				UpdateCurrencyCostInfo();
			}
		}

		private void UpdateRole()
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void UpdateRoleInfo()
		{
			_roleInfo.Role = Role;
		}

		private void UpdateOrbmentSlots()
		{
			UISlot[] slots = _dashboard.GetSlots();
			for (int i = 0; i < slots.Length; i++)
			{
				slots[i].Dimmed = ShouldSlotDimmed(slots[i].Slot);
			}
			for (int j = 0; j < slots.Length; j++)
			{
				UIDashboardSlot uIDashboardSlot = slots[j] as UIDashboardSlot;
				if (!(uIDashboardSlot == null))
				{
					bool flag = Orbment.IsUnlockableSlot(uIDashboardSlot.Slot, checkCost: false);
					bool flag2 = Orbment.IsUpgradableSlot(uIDashboardSlot.Slot, checkCost: false);
					if (flag)
					{
						uIDashboardSlot.Desc = RTDesignUtil.TextForm.GetText(9041);
					}
					else if (flag2)
					{
						uIDashboardSlot.Desc = RTDesignUtil.TextForm.FormatText(9042, uIDashboardSlot.Rank + 1);
					}
					else
					{
						uIDashboardSlot.Desc = RTDesignUtil.TextForm.GetText(9043);
					}
					uIDashboardSlot.SetUpgradeIndicatorActive(flag2);
				}
			}
			slots = _dashboard.Enigma.GetSlots();
			for (int k = 0; k < slots.Length; k++)
			{
				slots[k].Dimmed = ShouldSlotDimmed(slots[k].Slot);
			}
		}

		private void UpdateEpInfo()
		{
			if (!_state.IsSlotSelecting)
			{
				_dashboard.ResetEpInfo();
				return;
			}
			int slot = _state.SelectingSlot.Slot;
			if (slot != 0)
			{
				int num = 0;
				if (Orbment.IsUnlockableSlot(slot, checkCost: false))
				{
					num = Orbment.GetSlotEpOnUnlock(slot);
				}
				else if (Orbment.IsUpgradableSlot(slot, checkCost: false))
				{
					num = Orbment.GetSlotEpOnUpgrade(slot);
				}
				_dashboard.EpInfo.Value = _dashboard.EpInfo.OriginalValue + num;
			}
		}

		private void UpdateCurrencyCostInfo()
		{
			if (!_state.IsSlotSelecting)
			{
				_currencyCostInfo.Reset();
				return;
			}
			int slot = _state.SelectingSlot.Slot;
			if (slot != 0)
			{
				if (Orbment.IsLockedSlot(slot) && Orbment.HasSlotCostOnUnlock(slot))
				{
					_currencyCostInfo.InitCostInfo(Orbment.GetSlotCostOnUnlock(slot));
				}
				else if (!Orbment.IsLockedSlot(slot) && Orbment.HasSlotCostOnUpgrade(slot))
				{
					_currencyCostInfo.InitCostInfo(Orbment.GetSlotCostOnUpgrade(slot));
				}
			}
		}

		private bool ShouldSlotDimmed(int slot)
		{
			return !Orbment.IsUnlockableSlot(slot, checkCost: true) && !Orbment.IsUpgradableSlot(slot, checkCost: true);
		}

		private IEnumerator<float> SendUnlockSlotCmd(int slot)
		{
			if (!_state.IsWaitingForReply)
			{
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendUnlockSlotCmd(Role.uid, slot, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				HandleUnlockSlotCmdReply(op);
			}
		}

		private IEnumerator<float> SendUpgradeSlotCmd(int slot)
		{
			if (!_state.IsWaitingForReply)
			{
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendUpgradeSlotCmd(Role.uid, slot, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				HandleUpgradeSlotCmdReply(op, slot);
			}
		}

		private void HandleUnlockSlotCmdReply(EventWaiter<OrbmentEvent> op)
		{
			if (op.Error == null)
			{
				BR.GSceneMgr.ShowConfirmMsg(9061, null);
			}
		}

		private void HandleUpgradeSlotCmdReply(EventWaiter<OrbmentEvent> op, int slot)
		{
			if (op.Error == null)
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(Orbment.GetSlotRank(slot).ToString());
				BR.GSceneMgr.ShowConfirmMsg(9062, null, unitSettingOption);
			}
		}

		private void OnCancelSlotDo(UnitSettingOption[] option)
		{
			_state.IsUpdatePaused = false;
		}

		private void ShowUnlockSlotPrompt(int slot)
		{
			_state.IsUpdatePaused = true;
			BR.GSceneMgr.ShowConfirmCacelMsg(9051, true, delegate
			{
				Timing.RunCoroutine(SendUnlockSlotCmd(slot));
				_state.IsUpdatePaused = false;
			}, OnCancelSlotDo);
		}

		private void ShowUpgradeSlotPrompt(int slot)
		{
			_state.IsUpdatePaused = true;
			BR.GSceneMgr.ShowConfirmCacelMsg(9052, true, delegate
			{
				Timing.RunCoroutine(SendUpgradeSlotCmd(slot));
				_state.IsUpdatePaused = false;
			}, OnCancelSlotDo);
		}
	}
}
