using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Component.Orbment.Dashboard;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel.Orbment.State;
using Game.Player.Backpack;
using Game.Player.Orbment;
using Game.Player.Role;
using Game.Player.Trigger;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public class PanelSubOrbment : PanelBase
	{
		private sealed class QuartzChangePreview
		{
			public int[] quartzs;

			public int[] quartzsLv;

			public Dictionary<int, Dictionary<int, int>> elements;

			public List<int> arts;

			~QuartzChangePreview()
			{
				quartzs = null;
				quartzsLv = null;
				elements = null;
				arts = null;
			}
		}

		[SerializeField]
		private UIRoleTeamMenu _teamMenu;

		[SerializeField]
		private UIRoleInfo _roleInfo;

		[SerializeField]
		private UIDashboard _dashboard;

		[SerializeField]
		private UIQuartzInventory _masterQuartzInventory;

		[SerializeField]
		private UIMenu _masterQuartzMenu;

		[SerializeField]
		private UIQuartzUpgrade _masterQuartzUpgrade;

		[SerializeField]
		private UIQuartzInfo _masterQuartzInfo;

		[SerializeField]
		private UIQuartzInfo _equipmentQuartzInfo;

		[SerializeField]
		private UIQuartzInfo _controlQuartzInfo;

		[SerializeField]
		private UIQuartzInventory _quartzInventory;

		[SerializeField]
		private UIMenu _quartzMenu;

		[SerializeField]
		private UIQuartzUpgrade _quartzUpgrade;

		[SerializeField]
		private UIOrbmentArts _arts;

		[SerializeField]
		private UIArtsInfo _artsInfo;

		[SerializeField]
		private UIPanel _teamMenuPanel;

		[Header("Button")]
		[SerializeField]
		private UIButton _charBtn;

		[SerializeField]
		private UIButton _artsBtn1;

		[SerializeField]
		private UIButton _artsBtn2;

		[SerializeField]
		private UIButton _manualBtn;

		[SerializeField]
		private UIButton _equipmentQuartzBtn;

		[SerializeField]
		private UIButton _equipmentQuartzButton;

		[SerializeField]
		private UIButton _equipmentMasterQuartzBtn;

		[SerializeField]
		private UIButton _equipmentMasterQuartzButton;

		[SerializeField]
		private UIButton _upgradeQuartzBtn;

		[SerializeField]
		private UIButton _upgradeMasterQuartzBtn;

		[Header("Tween")]
		[SerializeField]
		private UIPlayTween _quartzInventoryTween;

		[SerializeField]
		private UIPlayTween _quartzSlotsTween;

		[SerializeField]
		private UIPlayTween _artListTween;

		[SerializeField]
		private UIPlayTween _manualTween;

		[SerializeField]
		private UIPlayTween _replaceReturnTween;

		[SerializeField]
		private UIPlayTween _masterReturnTween;

		[SerializeField]
		private UIPlayTween _updateQuartzTween;

		[SerializeField]
		private UIPlayTween _updateMasterQuartzTween;

		[SerializeField]
		private UIPlayTween _controlTween;

		[SerializeField]
		private UIPlayTween _equipmentTween;

		[SerializeField]
		private UIPlayTween _tutorialUpdate1Tween;

		[SerializeField]
		private UIPlayTween _tutorialUpdate2Tween;

		[SerializeField]
		private UIPlayTween _tutorialSubMenuTween;

		private SubPanelOrbmentQuartzsState _state;

		private RoleData _mcViewRole;

		private QuartzChangePreview _preview;

		private TeamMenuRule _teamMenuRule = new OrbmentTeamMenuRole();

		private bool _mbRoleQuartz;

		private RoleData ViewRole
		{
			get
			{
				return _mcViewRole;
			}
			set
			{
				bool flag = PanelOrbmentUtil.IsRoleActualChanged(_mcViewRole, value);
				_mcViewRole = value;
				if (Orbment != null)
				{
					_dashboard.Orbment = Orbment;
					if (flag)
					{
						_dashboard.ResetSlots();
					}
				}
				if ((bool)_arts)
				{
					_arts.Orbment = Orbment;
				}
				SetPreviewWithNowRole();
				_roleInfo.Role = _mcViewRole;
				RefreshPreviewRole(bCloneRole: true);
			}
		}

		private Game.Player.Orbment.Orbment Orbment => (ViewRole == null || !SingletonBase<PlayerOrbment>.Instance.HasOrbment(ViewRole.uid)) ? null : SingletonBase<PlayerOrbment>.Instance.GetOrbment(ViewRole.uid);

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitSubOrbment, this);
			_state = new SubPanelOrbmentQuartzsState();
			if (!_state.OnSwitchSlotChanged.Exists(new Action(OnSwitchSlotChanged)))
			{
				SubPanelOrbmentQuartzsState state = _state;
				state.OnSwitchSlotChanged = (Action)Delegate.Combine(state.OnSwitchSlotChanged, new Action(OnSwitchSlotChanged));
			}
			if (!_state.OnSelectingSlotChanged.Exists(new Action(OnSelectingSlotChanged)))
			{
				SubPanelOrbmentQuartzsState state2 = _state;
				state2.OnSelectingSlotChanged = (Action)Delegate.Combine(state2.OnSelectingSlotChanged, new Action(OnSelectingSlotChanged));
			}
			_teamMenu.IsUpdateRole = true;
			_teamMenu.SetRule(_teamMenuRule);
			_teamMenu.Event.AddNotExistListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.AddNotExistListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.AddNotExistListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.AddNotExistListener(5, OnRoleHoveredOutEvent);
			UIDashboard dashboard = _dashboard;
			dashboard.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(dashboard.OnSlotClicked, new Action<UISlotBase>(OnSlotClicked));
			UIQuartzInventory masterQuartzInventory = _masterQuartzInventory;
			masterQuartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(masterQuartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			_masterQuartzInventory.ResetToggleState();
			UIMenu masterQuartzMenu = _masterQuartzMenu;
			masterQuartzMenu.OnItemClicked = (Action<UIMenuItem>)Delegate.Combine(masterQuartzMenu.OnItemClicked, new Action<UIMenuItem>(OnQuartzMenuItemClicked));
			UIQuartzUpgrade masterQuartzUpgrade = _masterQuartzUpgrade;
			masterQuartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Combine(masterQuartzUpgrade.OnUpgradeButtonClicked, new Action(OnMasterQuartzUpgradeButtonClicked));
			_masterQuartzUpgrade.SetUpgradeQuartz(null);
			UIQuartzInventory quartzInventory = _quartzInventory;
			quartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(quartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			_quartzInventory.ResetToggleState();
			UIMenu quartzMenu = _quartzMenu;
			quartzMenu.OnItemClicked = (Action<UIMenuItem>)Delegate.Combine(quartzMenu.OnItemClicked, new Action<UIMenuItem>(OnQuartzMenuItemClicked));
			UIQuartzUpgrade quartzUpgrade = _quartzUpgrade;
			quartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Combine(quartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
			_quartzUpgrade.SetUpgradeQuartz(null);
			EventDelegate.Add(_charBtn.onClick, OnChangeRoleClicked);
			EventDelegate.Add(_artsBtn1.onClick, OnArtsButtonClicked);
			EventDelegate.Add(_artsBtn2.onClick, OnArtsButtonClicked);
			EventDelegate.Add(_manualBtn.onClick, OnManualClicked);
			EventDelegate.Add(_equipmentQuartzBtn.onClick, OnEquipQuartzClicked);
			EventDelegate.Add(_upgradeQuartzBtn.onClick, OnUpgradeQuartzClicked);
			EventDelegate.Add(_equipmentMasterQuartzBtn.onClick, OnEquipMasterQuartzClicked);
			EventDelegate.Add(_upgradeMasterQuartzBtn.onClick, OnUpgradeMasterQuartzClicked);
			EventDelegate.Add(_equipmentQuartzButton.onClick, OnEquipmentQuartzsButtonClicked);
			EventDelegate.Add(_equipmentMasterQuartzButton.onClick, OnEquipmentMasterQuartzsButtonClicked);
			SelectToCurrentTeamRole();
			_arts.Show();
			UpdateQuartzInventoryDatas();
			RefreshMasterQuartzInfo((!Orbment.HasMasterQuartz()) ? null : Orbment.GetMasterQuartz());
			SingletonBase<PlayerOrbment>.Instance.Event.AddNotExistListener(1, OnOrbmentSynced);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(1, OnRoleSync);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(13, OnBackPackSync);
		}

		protected override void OnPanelDisable()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return;
			}
			SubPanelOrbmentQuartzsState state = _state;
			state.OnSwitchSlotChanged = (Action)Delegate.Remove(state.OnSwitchSlotChanged, new Action(OnSwitchSlotChanged));
			SubPanelOrbmentQuartzsState state2 = _state;
			state2.OnSelectingSlotChanged = (Action)Delegate.Remove(state2.OnSelectingSlotChanged, new Action(OnSelectingSlotChanged));
			_teamMenu.Event.RemoveExistListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.RemoveExistListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.RemoveExistListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.RemoveExistListener(5, OnRoleHoveredOutEvent);
			UIDashboard dashboard = _dashboard;
			dashboard.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(dashboard.OnSlotClicked, new Action<UISlotBase>(OnSlotClicked));
			UIQuartzInventory masterQuartzInventory = _masterQuartzInventory;
			masterQuartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(masterQuartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			UIMenu masterQuartzMenu = _masterQuartzMenu;
			masterQuartzMenu.OnItemClicked = (Action<UIMenuItem>)Delegate.Remove(masterQuartzMenu.OnItemClicked, new Action<UIMenuItem>(OnQuartzMenuItemClicked));
			UIQuartzUpgrade masterQuartzUpgrade = _masterQuartzUpgrade;
			masterQuartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Remove(masterQuartzUpgrade.OnUpgradeButtonClicked, new Action(OnMasterQuartzUpgradeButtonClicked));
			UIQuartzInventory quartzInventory = _quartzInventory;
			quartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(quartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			UIMenu quartzMenu = _quartzMenu;
			quartzMenu.OnItemClicked = (Action<UIMenuItem>)Delegate.Remove(quartzMenu.OnItemClicked, new Action<UIMenuItem>(OnQuartzMenuItemClicked));
			UIQuartzUpgrade quartzUpgrade = _quartzUpgrade;
			quartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Remove(quartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
			EventDelegate.Remove(_charBtn.onClick, OnChangeRoleClicked);
			EventDelegate.Remove(_artsBtn1.onClick, OnArtsButtonClicked);
			EventDelegate.Remove(_artsBtn2.onClick, OnArtsButtonClicked);
			EventDelegate.Remove(_manualBtn.onClick, OnManualClicked);
			EventDelegate.Remove(_equipmentQuartzBtn.onClick, OnEquipQuartzClicked);
			EventDelegate.Remove(_upgradeQuartzBtn.onClick, OnUpgradeQuartzClicked);
			EventDelegate.Remove(_equipmentMasterQuartzBtn.onClick, OnEquipMasterQuartzClicked);
			EventDelegate.Remove(_upgradeMasterQuartzBtn.onClick, OnUpgradeMasterQuartzClicked);
			EventDelegate.Remove(_equipmentQuartzButton.onClick, OnEquipmentQuartzsButtonClicked);
			EventDelegate.Remove(_equipmentMasterQuartzButton.onClick, OnEquipmentMasterQuartzsButtonClicked);
			_arts.Hide();
			_preview = null;
			if (_roleInfo != null)
			{
				if (_roleInfo.RoleToDiff != null)
				{
					_roleInfo.RoleToDiff.Dispose();
				}
				_roleInfo.RoleToDiff = null;
			}
			SingletonBase<PlayerOrbment>.Instance.Event.RemoveExistListener(1, OnOrbmentSynced);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(1, OnRoleSync);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(13, OnBackPackSync);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void Update()
		{
			if (!_state.IsWaitingForReply && ViewRole != null && Orbment != null)
			{
				UpdateQuartzInventorySlots();
				UpdateQuartzMenuItems();
				UpdateOrbmentSlots();
				UpdateOrbmentLinks();
				UpdateArtsInfo();
				UpdateArtsUsableArts();
			}
		}

		public void SetRole(RoleData roleData)
		{
			_teamMenu.CurrentRole = roleData;
			OnRoleSelected(_teamMenu.CurrentRole);
			RefreshMasterQuartzInfo((Orbment == null) ? null : Orbment.GetMasterQuartz(), bAllowNull: true);
			UpdateQuartzInventoryDatas();
		}

		public void ExitSubOrbment()
		{
			_state.SelectingSlot = null;
			_state.SwitchingSlot = null;
			BR.GCorePanelMgr.GetPanel<PanelOrbment>().CloseSubPanels();
			BR.GCorePanelMgr.GetPanel<PanelOrbment>()._enterOrbmentTween.Play(forward: true);
			_controlTween.Play(forward: false);
			_equipmentTween.Play(forward: false);
		}

		public void ArtListExit()
		{
			if (TriggerUtil.IsTriggerable(95199))
			{
				Log.Info("========== TriggerAction onClick_Response ===========");
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(95199, bCheckTriggerable: false);
			}
			_artListTween.Play(forward: true);
		}

		public void ExitManual()
		{
			_manualTween.Play(forward: true);
		}

		public void ExitQuartz()
		{
			_state.SelectingSlot = null;
			_state.SwitchingSlot = null;
			_quartzInventory.InitDataList();
			_quartzInventoryTween.Play(forward: true);
			_quartzSlotsTween.Play(forward: true);
			_tutorialSubMenuTween.Play(forward: true);
			_controlTween.Play(forward: false);
			_equipmentTween.Play(forward: false);
		}

		public void ExitUpdateQuartz()
		{
			_tutorialUpdate1Tween.Play(forward: true);
			_tutorialUpdate2Tween.Play(forward: false);
			_updateQuartzTween.Play(forward: false);
		}

		public void ExitMasterQuartz()
		{
			_state.SelectingSlot = null;
			_state.SwitchingSlot = null;
			_masterQuartzInventory.InitDataList();
			_masterReturnTween.Play(forward: true);
			_controlTween.Play(forward: false);
			_equipmentTween.Play(forward: false);
			RefreshMasterQuartzInfo((Orbment == null) ? null : Orbment.GetMasterQuartz(), bAllowNull: true);
		}

		public void ExitMasterQuartzUpdates()
		{
			_updateMasterQuartzTween.Play(forward: false);
		}

		private void OnSelectingSlotChanged()
		{
			DoPreviewQuartzChange();
		}

		private void OnSwitchSlotChanged()
		{
			DoPreviewQuartzChange();
		}

		private void OnRoleUpdatedEvent(UIRoleTeamMenuEvent e)
		{
			SelectToCurrentTeamRole();
		}

		private void OnRoleSelectedEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
			RefreshMasterQuartzInfo((Orbment == null) ? null : Orbment.GetMasterQuartz(), bAllowNull: true);
			UpdateQuartzInventoryDatas();
		}

		private void OnRoleHoveredInEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(e.HoverRole);
		}

		private void OnRoleHoveredOutEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void OnRoleSelected(RoleData role)
		{
			if (role != null)
			{
				ViewRole = SingletonBase<PlayerRole>.Instance.GetRole(role.uid);
			}
		}

		private void OnChangeRoleClicked()
		{
		}

		private void OnManualClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ExitManual, _manualTween);
		}

		private void OnEquipQuartzClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ExitQuartz);
		}

		private void OnUpgradeQuartzClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ExitUpdateQuartz);
			UpdateQuartzUpgrades();
		}

		public void OnEquipMasterQuartzClicked()
		{
			_state.SwitchingSlot = null;
			BR.GPanelMgr.PushReturnEvent(ExitMasterQuartz);
		}

		public void OnUpgradeMasterQuartzClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ExitMasterQuartzUpdates);
		}

		private void OnSlotClicked(UISlotBase slot)
		{
			_state.SelectingSlot = slot;
			UpdateControlQuartzInfo();
		}

		private void OnQuartzInventorySlotClicked(UISlotBase slot)
		{
			_state.SwitchingSlot = slot;
			UpdateEquipmentQuartzInfo();
			RefreshMasterQuartzInfo(slot.Quartz.Quartz);
		}

		private void OnQuartzMenuItemClicked(UIMenuItem menuItem)
		{
			UpdateControlQuartzInfo();
			UpdateEquipmentQuartzInfo();
			switch ((OrbmentMenuItem)menuItem.Id)
			{
			case OrbmentMenuItem.RemoveQuartz:
				Timing.RunCoroutine(SendRemoveQuartzCmd());
				break;
			}
		}

		private void OnQuartzUpgradeButtonClicked()
		{
			Timing.RunCoroutine(SendUpgradeQuartzCmd());
		}

		private void OnMasterQuartzUpgradeButtonClicked()
		{
			Timing.RunCoroutine(SendUpgradeMasterQuartzCmd());
		}

		private void OnArtsButtonClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ArtListExit, _arts);
			_arts.Show();
		}

		private void OnEquipmentQuartzsButtonClicked()
		{
			BR.GPanelMgr.RemoveReturnEvent(ExitQuartz);
			DoEquipQuartz(QuartzType.Slot);
			_arts.Orbment = Orbment;
		}

		private void OnEquipmentMasterQuartzsButtonClicked()
		{
			DoEquipQuartz(QuartzType.Master);
			_arts.Orbment = Orbment;
		}

		private void OnOrbmentSynced(OrbmentEvent e)
		{
			_dashboard.Orbment = Orbment;
			_dashboard.Reset();
			ResetStateSelect();
		}

		private void OnRoleSync(RoleEvent evt)
		{
			SelectToCurrentTeamRole();
			UpdateQuartzInventoryDatas();
			RefreshMasterQuartzInfo((!Orbment.HasMasterQuartz()) ? null : Orbment.GetMasterQuartz());
			ResetStateSelect();
		}

		private void OnBackPackSync(BackpackEvent evt)
		{
			UpdateQuartzInventoryDatas();
			ResetStateSelect();
		}

		private void SelectToCurrentTeamRole()
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void RefreshPreviewRole(bool bCloneRole = false)
		{
			RoleData cTarget = _roleInfo.RoleToDiff;
			if (bCloneRole)
			{
				ViewRole.CloneToRole(ref cTarget);
			}
			if (_preview != null && cTarget != null)
			{
				cTarget.quartz = _preview.quartzs;
				cTarget.quartzLv = _preview.quartzsLv;
			}
			cTarget?.OnConstructRole();
			_roleInfo.RoleToDiff = cTarget;
		}

		private void UpdateOrbmentSlots()
		{
			UISlot[] slots = _dashboard.GetSlots();
			for (int i = 0; i < slots.Length; i++)
			{
				slots[i].Dimmed = ShouldSlotDimmed(slots[i].Slot);
				UIDashboardSlot uIDashboardSlot = slots[i] as UIDashboardSlot;
				if (uIDashboardSlot != null)
				{
					uIDashboardSlot.Desc = ((uIDashboardSlot.Quartz.Quartz != null) ? string.Empty : RTDesignUtil.TextForm.GetText(9044));
				}
			}
			UIDashboardMasterSlot uIDashboardMasterSlot = _dashboard.GetMasterSlot() as UIDashboardMasterSlot;
			if (uIDashboardMasterSlot != null)
			{
				uIDashboardMasterSlot.Desc = ((uIDashboardMasterSlot.Quartz.Quartz != null) ? string.Empty : RTDesignUtil.TextForm.GetText(9044));
			}
			slots = _dashboard.Enigma.GetSlots();
			for (int j = 0; j < slots.Length; j++)
			{
				slots[j].Dimmed = ShouldSlotDimmed(slots[j].Slot);
			}
		}

		private void UpdateOrbmentLinks()
		{
			if (_dashboard.Links == null || _preview == null)
			{
				return;
			}
			using (Dictionary<int, Dictionary<int, int>>.Enumerator enumerator = _preview.elements.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					if (key >= _dashboard.Links.Length)
					{
						break;
					}
					_dashboard.Links[key].SetValue(enumerator.Current.Value);
				}
			}
		}

		private void UpdateQuartzInventoryDatas()
		{
			List<Quartz> quartzsByType = OrbmentUtil.GetQuartzsByType(QuartzType.Master);
			_mbRoleQuartz = Orbment != null && Orbment.HasMasterQuartz();
			if (_mbRoleQuartz)
			{
				quartzsByType.Insert(0, Orbment.GetMasterQuartz());
			}
			_masterQuartzInventory.SetDatas(quartzsByType);
			_quartzInventory.SetDatas(OrbmentUtil.GetMergedQuartzsByType(QuartzType.Slot));
		}

		private void UpdateQuartzInventorySlots()
		{
			for (int i = 0; i < _masterQuartzInventory.views.Count; i++)
			{
				UIQuartzInventorySlot slot = ((UIQuartzInventoryItem)_masterQuartzInventory.views[i]).Slot;
				slot.Dimmed = false;
			}
			for (int j = 0; j < _quartzInventory.views.Count; j++)
			{
				UIQuartzInventorySlot slot2 = ((UIQuartzInventoryItem)_quartzInventory.views[j]).Slot;
				if (slot2.Quartz.Quartz == null || !_state.IsSlotSelecting)
				{
					slot2.Dimmed = true;
				}
				else
				{
					slot2.Dimmed = !IsInsertableQuartz(_state.SelectingSlot.Slot, slot2.Quartz.Quartz);
				}
			}
		}

		private void UpdateQuartzMenuItems()
		{
			if (!_state.IsSlotSelecting)
			{
				return;
			}
			UISlotBase selectingSlot = _state.SelectingSlot;
			using (IEnumerator<UIMenuItem> enumerator = _quartzMenu.IEnuItems())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Dimmed = selectingSlot.Slot == 0 || ShouldQuartzMenuItemDimmed(enumerator.Current, selectingSlot.Slot);
				}
			}
		}

		private void UpdateQuartzUpgrades()
		{
			if (_state.IsQuartzSelecting)
			{
				if (_state.SelectingQuartz.Quartz.Type == QuartzType.Master)
				{
					_masterQuartzUpgrade.SetUpgradeQuartz(_masterQuartzInfo.Quartz, bForceUpdate: true);
				}
				else
				{
					_quartzUpgrade.SetUpgradeQuartz(_state.SelectingQuartz.Quartz, bForceUpdate: true);
				}
			}
		}

		private void DoPreviewQuartzChange()
		{
			if (ShouldCreateInsertPreview())
			{
				CreateInsertPreview(_state.SelectingSlot.Slot, _state.SwitchingQuartz.Quartz);
			}
			else
			{
				SetPreviewWithNowRole();
			}
			RefreshPreviewRole();
		}

		private void UpdateControlQuartzInfo()
		{
			if (_state.IsQuartzSelecting)
			{
				_controlQuartzInfo.SetInfoQuartz(_state.SelectingQuartz.Quartz, bForceUpdate: true);
			}
			else
			{
				_controlQuartzInfo.SetInfoQuartz(null);
			}
		}

		private void UpdateEquipmentQuartzInfo()
		{
			if (_state.IsQuartzSwitching)
			{
				_equipmentQuartzInfo.SetInfoQuartz(_state.SwitchingQuartz.Quartz, bForceUpdate: true);
			}
			else
			{
				_equipmentQuartzInfo.SetInfoQuartz(null);
			}
		}

		private void RefreshMasterQuartzInfo(Quartz tarQaz, bool bAllowNull = false)
		{
			if (tarQaz != null && tarQaz.Type != QuartzType.Master)
			{
				return;
			}
			if (tarQaz == null && !bAllowNull)
			{
				tarQaz = _masterQuartzInfo.Quartz;
			}
			_masterQuartzInfo.SetInfoQuartz(tarQaz, bForceUpdate: true);
			using (IEnumerator<UIMenuItem> enumerator = _masterQuartzMenu.IEnuItems())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Dimmed = ShouldSelectedMasterQuartzMenuItemDimmed(enumerator.Current.Id, tarQaz);
				}
			}
			_masterQuartzUpgrade.SetUpgradeQuartz(tarQaz, bForceUpdate: true);
		}

		private void UpdateArtsInfo()
		{
			_artsInfo.Arts = ViewRole.arts;
			if (_preview != null)
			{
				_artsInfo.ArtsToDiff = _preview.arts;
			}
		}

		private void UpdateArtsUsableArts()
		{
			if (_preview != null)
			{
				_arts.UpdateUsableArts(_preview.arts);
			}
		}

		private void ResetStateSelect()
		{
			_state = new SubPanelOrbmentQuartzsState();
			if (!_state.OnSwitchSlotChanged.Exists(new Action(OnSwitchSlotChanged)))
			{
				SubPanelOrbmentQuartzsState state = _state;
				state.OnSwitchSlotChanged = (Action)Delegate.Combine(state.OnSwitchSlotChanged, new Action(OnSwitchSlotChanged));
			}
			if (!_state.OnSelectingSlotChanged.Exists(new Action(OnSelectingSlotChanged)))
			{
				SubPanelOrbmentQuartzsState state2 = _state;
				state2.OnSelectingSlotChanged = (Action)Delegate.Combine(state2.OnSelectingSlotChanged, new Action(OnSelectingSlotChanged));
			}
			_updateMasterQuartzTween.Play(forward: false);
			_quartzInventoryTween.Play(forward: true);
			_quartzSlotsTween.Play(forward: true);
			_controlTween.Play(forward: false);
			_equipmentTween.Play(forward: false);
			_updateQuartzTween.Play(forward: false);
			_masterReturnTween.Play(forward: true);
			_artListTween.Play(forward: true);
			_manualTween.Play(forward: true);
			BR.GPanelMgr.RemoveReturnEvent(ExitQuartz);
			BR.GPanelMgr.RemoveReturnEvent(ExitUpdateQuartz);
			BR.GPanelMgr.RemoveReturnEvent(ExitMasterQuartz);
			BR.GPanelMgr.RemoveReturnEvent(ExitMasterQuartzUpdates);
			BR.GPanelMgr.RemoveReturnEvent(ExitManual);
			BR.GPanelMgr.RemoveReturnEvent(ArtListExit);
		}

		private bool ShouldSlotDimmed(int slot)
		{
			return Orbment.IsLockedSlot(slot);
		}

		private bool ShouldQuartzMenuItemDimmed(UIMenuItem menuItem, int slot)
		{
			switch ((OrbmentMenuItem)menuItem.Id)
			{
			case OrbmentMenuItem.RemoveQuartz:
				return !IsRemovableQuartz(slot);
			case OrbmentMenuItem.UpgradeQuartz:
				return !IsUpgradableQuartz(slot, checkXp: false, checkCost: false);
			default:
				return true;
			}
		}

		private bool ShouldSelectedMasterQuartzMenuItemDimmed(int iMenuItemId, Quartz shownQaz)
		{
			if (shownQaz == null)
			{
				return true;
			}
			switch ((OrbmentMenuItem)iMenuItemId)
			{
			case OrbmentMenuItem.EquipQuartz:
				if (Orbment == null || !Orbment.HasMasterQuartz())
				{
					return false;
				}
				return Orbment.GetMasterQuartz().Item.UId == shownQaz.Item.UId;
			case OrbmentMenuItem.RemoveQuartz:
				if (Orbment == null || !Orbment.HasMasterQuartz())
				{
					return true;
				}
				return Orbment.GetMasterQuartz().Item.UId != shownQaz.Item.UId;
			case OrbmentMenuItem.UpgradeQuartz:
				return !shownQaz.IsUpgradable(checkXp: false, checkCost: false);
			default:
				return true;
			}
		}

		private bool ShouldCreateInsertPreview()
		{
			if (!_state.IsSlotSelecting)
			{
				return false;
			}
			if (!_state.IsQuartzSwitching)
			{
				return false;
			}
			if (_masterQuartzInventory.views.Exists((UIPageViewItemBase<Quartz> i) => (bool)((UIQuartzInventoryItem)i).Slot.Quartz == _state.IsSlotSwitching))
			{
				return true;
			}
			if (_quartzInventory.views.Exists((UIPageViewItemBase<Quartz> i) => (bool)((UIQuartzInventoryItem)i).Slot.Quartz == _state.IsSlotSwitching))
			{
				return true;
			}
			return false;
		}

		private void SetPreviewWithNowRole()
		{
			if (_preview == null)
			{
				_preview = new QuartzChangePreview();
			}
			_preview.quartzs = _mcViewRole.quartz.ToArray();
			_preview.quartzsLv = _mcViewRole.quartzLv.ToArray();
			_preview.elements = Orbment.GetElements();
			_preview.arts = Orbment.GetSkills();
		}

		private void CreateInsertPreview(int slot, Quartz quartz)
		{
			CreateInsertOrRemovePreview(slot, quartz);
		}

		private void CreateInsertOrRemovePreview(int slot, Quartz quartz)
		{
			bool flag = quartz != null;
			if (_preview == null)
			{
				SetPreviewWithNowRole();
			}
			_preview.quartzs[slot] = (flag ? quartz.Item.Id : 0);
			_preview.quartzsLv[slot] = (flag ? quartz.Lv : 0);
			if (slot == 0)
			{
				Quartz quartz2 = ((!Orbment.HasMasterQuartz()) ? null : Orbment.GetMasterQuartz());
				if (flag)
				{
					Orbment.InsertMasterQuartz(quartz);
				}
				else
				{
					Orbment.RemoveMasterQuartz();
				}
				_preview.elements = Orbment.GetElements();
				_preview.arts = Orbment.GetSkills();
				if (quartz2 != null)
				{
					Orbment.InsertMasterQuartz(quartz2);
				}
				else
				{
					Orbment.RemoveMasterQuartz();
				}
			}
			else
			{
				Quartz quartz3 = ((!Orbment.HasQuartz(slot)) ? null : Orbment.GetQuartz(slot));
				if (flag)
				{
					Orbment.InsertQuartz(slot, quartz);
				}
				else
				{
					Orbment.RemoveQuartz(slot);
				}
				_preview.elements = Orbment.GetElements();
				_preview.arts = Orbment.GetSkills();
				if (quartz3 != null)
				{
					Orbment.InsertQuartz(slot, quartz3);
				}
				else
				{
					Orbment.RemoveQuartz(slot);
				}
			}
		}

		private bool IsInsertableQuartz(int slot, Quartz quartz)
		{
			return (slot != 0) ? Orbment.IsInsertableQuartz(slot, quartz) : Orbment.IsInsertableMasterQuartz(quartz);
		}

		private bool IsRemovableQuartz(int slot)
		{
			return (slot != 0) ? Orbment.IsRemovableQuartz(slot) : Orbment.IsRemovableMasterQuartz();
		}

		private bool IsUpgradableQuartz(int slot, bool checkXp, bool checkCost)
		{
			return (slot == 0) ? (Orbment.HasMasterQuartz() && Orbment.GetMasterQuartz().IsUpgradable(checkXp, checkCost)) : (Orbment.HasQuartz(slot) && Orbment.GetQuartz(slot).IsUpgradable(checkXp, checkCost));
		}

		private void DoEquipQuartz(QuartzType eType)
		{
			if (_state.IsSlotSelecting)
			{
				Quartz quartz = null;
				quartz = ((eType != QuartzType.Master) ? ((!(_state.SwitchingQuartz != null)) ? null : _state.SwitchingQuartz.Quartz) : _masterQuartzInfo.Quartz);
				if (quartz != null && IsInsertableQuartz(_state.SelectingSlot.Slot, quartz))
				{
					Timing.RunCoroutine(SendInsertQuartzCmd(quartz));
					_quartzInventory.InitDataList();
				}
			}
		}

		private IEnumerator<float> SendInsertQuartzCmd(Quartz quartz)
		{
			if (!_state.IsWaitingForReply && _state.IsSlotSelecting)
			{
				int slot = _state.SelectingSlot.Slot;
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendInsertQuartzCmd(ViewRole.uid, slot, quartz, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				HandleInsertQuartzCmdReply(op, quartz);
			}
		}

		private IEnumerator<float> SendRemoveQuartzCmd()
		{
			if (!_state.IsWaitingForReply && _state.IsSlotSelecting)
			{
				int slot = _state.SelectingSlot.Slot;
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendRemoveQuartzCmd(ViewRole.uid, slot, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				_state.SwitchingSlot = null;
				HandleRemoveQuartzCmdReply(op);
			}
		}

		private IEnumerator<float> SendUpgradeQuartzCmd(Quartz tarMasterQaz = null)
		{
			if (tarMasterQaz != null || (!_state.IsWaitingForReply && _state.IsSlotSelecting && _state.IsQuartzSelecting))
			{
				int slot = _state.SelectingSlot.Slot;
				Quartz quartz = _state.SelectingQuartz.Quartz;
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendUpgradeQuartzCmd(ViewRole.uid, slot, quartz, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				HandleUpgradeQuartzCmdReply(op, slot, quartz);
			}
		}

		private IEnumerator<float> SendUpgradeMasterQuartzCmd()
		{
			if (_state.IsWaitingForReply)
			{
				yield break;
			}
			Quartz tarQaz = _masterQuartzInfo.Quartz;
			if (tarQaz != null)
			{
				string strUId = ((ViewRole == null) ? null : ViewRole.uid);
				if (Orbment == null || !Orbment.HasMasterQuartz())
				{
					strUId = null;
				}
				else if (tarQaz.Item.UId != Orbment.GetMasterQuartz().Item.UId)
				{
					strUId = null;
				}
				EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendUpgradeQuartzCmd(strUId, 0, tarQaz, 0f);
				IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
				while (enu2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				HandleUpgradeQuartzCmdReply(op, 0, tarQaz);
			}
		}

		private void HandleInsertQuartzCmdReply(EventWaiter<OrbmentEvent> op, Quartz tarQaz)
		{
			if (op.Error == null)
			{
				_state.SwitchingSlot = null;
				OrbmentEvent @event = op.GetEvent(4);
				OrbmentQuartzInsertedEventArgs orbmentQuartzInsertedEventArgs = (OrbmentQuartzInsertedEventArgs)@event.EventArgs;
				UpdateQuartzInventoryDatas();
				RefreshMasterQuartzInfo(orbmentQuartzInsertedEventArgs.Quartz);
			}
		}

		private void HandleRemoveQuartzCmdReply(EventWaiter<OrbmentEvent> op)
		{
			if (op.Error != null)
			{
				return;
			}
			OrbmentEvent @event = op.GetEvent(5);
			OrbmentQuartzRemovedEventArgs orbmentQuartzRemovedEventArgs = (OrbmentQuartzRemovedEventArgs)@event.EventArgs;
			UpdateQuartzInventoryDatas();
			Quartz tarQaz = null;
			for (int i = 0; i < _masterQuartzInventory.datas.Count; i++)
			{
				if (orbmentQuartzRemovedEventArgs.RemovedQuartz.Item.UId == _masterQuartzInventory.datas[i].Item.UId)
				{
					tarQaz = _masterQuartzInventory.datas[i];
				}
			}
			RefreshMasterQuartzInfo(tarQaz);
		}

		private void HandleUpgradeQuartzCmdReply(EventWaiter<OrbmentEvent> op, int slot, Quartz quartz)
		{
			if (op.Error == null)
			{
				OrbmentEvent @event = op.GetEvent(7);
				OrbmentQuartzUpgradedEventArgs orbmentQuartzUpgradedEventArgs = (OrbmentQuartzUpgradedEventArgs)@event.EventArgs;
				ShowUpgradeQuartzCmdReplyMsg(slot, quartz, orbmentQuartzUpgradedEventArgs.Quartz);
				UpdateQuartzInventoryDatas();
				RefreshMasterQuartzInfo(orbmentQuartzUpgradedEventArgs.Quartz);
				UpdateQuartzUpgrades();
			}
		}

		private void ShowUpgradeQuartzCmdReplyMsg(int slot, Quartz oldQuartz, Quartz newQuartz)
		{
			int contentID;
			UnitSettingOption unitSettingOption;
			if (slot == 0)
			{
				contentID = 9073;
				unitSettingOption = UnitSettingOption.TextFormatParam(oldQuartz.Name, oldQuartz.Rank.ToString(), newQuartz.Name, newQuartz.Rank.ToString());
			}
			else
			{
				if (Orbment.HasQuartz(slot))
				{
					contentID = 9072;
				}
				else
				{
					contentID = 9071;
					_quartzUpgrade.SetUpgradeQuartz(null);
				}
				unitSettingOption = UnitSettingOption.TextFormatParam(oldQuartz.Name, newQuartz.Name);
			}
			BR.GSceneMgr.ShowConfirmMsg(contentID, null, unitSettingOption);
		}
	}
}
