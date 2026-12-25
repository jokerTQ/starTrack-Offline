using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Panel.Orbment.State;
using Game.Player.Backpack;
using Game.Player.Orbment;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public class PanelSubOrbmentInventory : PanelBase
	{
		[SerializeField]
		private UIQuartzInventory _masterQuartzInventory;

		[SerializeField]
		private UIQuartzUpgrade _masterQuartzUpgrade;

		[SerializeField]
		private UIQuartzInfo _masterQuartzInfo;

		[SerializeField]
		private UIQuartzInventory _quartzInventory;

		[SerializeField]
		private UIQuartzUpgrade _quartzUpgrade;

		[SerializeField]
		private UIPlayTween _upgradeMasterTween;

		[SerializeField]
		private UIButton _upgradeMasterBtn;

		private SubPanelInventoryQuartzsState _state;

		private List<RoleData> _teamRole;

		private Game.Player.Orbment.Orbment _orbment;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ExitSubOrbmentInventoryEvent);
			SetTeamRole();
			_state = new SubPanelInventoryQuartzsState();
			UIQuartzInventory masterQuartzInventory = _masterQuartzInventory;
			masterQuartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(masterQuartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			_masterQuartzInventory.ResetToggleState();
			UIQuartzUpgrade masterQuartzUpgrade = _masterQuartzUpgrade;
			masterQuartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Combine(masterQuartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
			_masterQuartzUpgrade.SetUpgradeQuartz(null);
			UIQuartzInventory quartzInventory = _quartzInventory;
			quartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Combine(quartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
			_quartzInventory.ResetToggleState();
			UIQuartzUpgrade quartzUpgrade = _quartzUpgrade;
			quartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Combine(quartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
			_quartzUpgrade.SetUpgradeQuartz(null);
			EventDelegate.Add(_upgradeMasterBtn.onClick, OnUpgradeMasterClicked);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(13, OnBackPackSync);
			UpdateQuartzInventoryDatas();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				UIQuartzInventory masterQuartzInventory = _masterQuartzInventory;
				masterQuartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(masterQuartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
				UIQuartzUpgrade masterQuartzUpgrade = _masterQuartzUpgrade;
				masterQuartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Remove(masterQuartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
				UIQuartzInventory quartzInventory = _quartzInventory;
				quartzInventory.OnSlotClicked = (Action<UISlotBase>)Delegate.Remove(quartzInventory.OnSlotClicked, new Action<UISlotBase>(OnQuartzInventorySlotClicked));
				UIQuartzUpgrade quartzUpgrade = _quartzUpgrade;
				quartzUpgrade.OnUpgradeButtonClicked = (Action)Delegate.Remove(quartzUpgrade.OnUpgradeButtonClicked, new Action(OnQuartzUpgradeButtonClicked));
				EventDelegate.Remove(_upgradeMasterBtn.onClick, OnUpgradeMasterClicked);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(13, OnBackPackSync);
				CleanTeamRole();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void Update()
		{
			if (!_state.IsWaitingForReply)
			{
				UpdateQuartzInventorySlots();
				UpdateQuartzUpgrades();
				UpdateMasterQuartzInfo();
			}
		}

		private void ExitSubOrbmentInventoryEvent()
		{
			BR.GCorePanelMgr.GetPanel<PanelOrbment>().CloseSubPanels();
			BR.GCorePanelMgr.GetPanel<PanelOrbment>()._enterOrbmentTween.Play(forward: true);
		}

		private void ExitUpgradeMasterEvent()
		{
			_quartzInventory.InitDataList();
			_upgradeMasterTween.Play(forward: true);
		}

		private void OnQuartzInventorySlotClicked(UISlotBase slot)
		{
			if (slot.Quartz.Quartz != null)
			{
				_state.SelectingSlot = slot;
			}
		}

		private void OnUpgradeMasterClicked()
		{
			BR.GPanelMgr.PushReturnEvent(ExitUpgradeMasterEvent);
		}

		private void OnQuartzUpgradeButtonClicked()
		{
			Timing.RunCoroutine(SendUpgradeQuartzCmd());
		}

		private void SetTeamRole()
		{
			_teamRole = new List<RoleData>();
			using (Dictionary<int, RoleData>.Enumerator enumerator = SingletonBase<PlayerRole>.Instance.RolePool.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_teamRole.Add(enumerator.Current.Value);
				}
			}
		}

		private void CleanTeamRole()
		{
			_teamRole = null;
		}

		private void UpdateQuartzInventoryDatas()
		{
			List<Quartz> quartzsByType = OrbmentUtil.GetQuartzsByType(QuartzType.Master);
			for (int i = 0; i < _teamRole.Count; i++)
			{
				_orbment = SingletonBase<PlayerOrbment>.Instance.GetOrbment(_teamRole[i].uid);
				if (_orbment.HasMasterQuartz())
				{
					quartzsByType.Insert(0, _orbment.GetMasterQuartz());
				}
			}
			_masterQuartzInventory.SetDatas(quartzsByType);
			_quartzInventory.SetDatas(OrbmentUtil.GetMergedQuartzsByType(QuartzType.Slot));
		}

		private void UpdateQuartzInventorySlots()
		{
			for (int i = 0; i < _masterQuartzInventory.views.Count; i++)
			{
				UIQuartzInventorySlot slot = ((UIQuartzInventoryItem)_masterQuartzInventory.views[i]).Slot;
				slot.Dimmed = slot.Quartz.Quartz == null || !slot.Quartz.Quartz.IsUpgradable(checkXp: false, checkCost: false);
			}
			for (int j = 0; j < _quartzInventory.views.Count; j++)
			{
				UIQuartzInventorySlot slot2 = ((UIQuartzInventoryItem)_quartzInventory.views[j]).Slot;
				slot2.Dimmed = slot2.Quartz.Quartz == null || !slot2.Quartz.Quartz.IsUpgradable(checkXp: false, checkCost: false);
			}
		}

		private void UpdateQuartzUpgrades()
		{
			Quartz quartz = null;
			if (_state.IsQuartzSelecting)
			{
				quartz = _state.SelectingQuartz.Quartz;
			}
			else if (_state.IsQuartzSelecting)
			{
				quartz = _state.SelectingQuartz.Quartz;
			}
			_masterQuartzUpgrade.SetUpgradeQuartz((quartz == null || quartz.Type != QuartzType.Master) ? null : quartz);
			_quartzUpgrade.SetUpgradeQuartz((quartz == null || quartz.Type == QuartzType.Master) ? null : quartz);
		}

		private void UpdateMasterQuartzInfo()
		{
			Quartz quartz = null;
			if (_state.IsQuartzSelecting)
			{
				quartz = _state.SelectingQuartz.Quartz;
			}
			_masterQuartzInfo.SetInfoQuartz((quartz == null || quartz.Type != QuartzType.Master) ? null : quartz);
		}

		private IEnumerator<float> SendUpgradeQuartzCmd()
		{
			if (_state.IsWaitingForReply || !_state.IsSlotSelecting || !_state.IsQuartzSelecting)
			{
				yield break;
			}
			Quartz quartz = _state.SelectingQuartz.Quartz;
			string uid = null;
			for (int i = 0; i < _teamRole.Count; i++)
			{
				_orbment = SingletonBase<PlayerOrbment>.Instance.GetOrbment(_teamRole[i].uid);
				if (_orbment.HasMasterQuartz() && quartz.Item.UId == _orbment.GetMasterQuartz().Item.UId)
				{
					uid = _teamRole[i].uid;
				}
			}
			EventWaiter<OrbmentEvent> op = SingletonBase<PlayerOrbment>.Instance.SendUpgradeQuartzCmd(uid, 0, quartz, 0f);
			IEnumerator<float> enu2 = PanelOrbmentUtil.WaitForReply(op, _state);
			while (enu2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			HandleUpgradeQuartzCmdReply(op, quartz);
		}

		private void HandleUpgradeQuartzCmdReply(EventWaiter<OrbmentEvent> op, Quartz quartz)
		{
			if (op.Error == null)
			{
				UpdateQuartzInventoryDatas();
				OrbmentEvent @event = op.GetEvent(7);
				OrbmentQuartzUpgradedEventArgs orbmentQuartzUpgradedEventArgs = (OrbmentQuartzUpgradedEventArgs)@event.EventArgs;
				ShowUpgradeQuartzCmdReplyMsg(quartz, orbmentQuartzUpgradedEventArgs.Quartz);
			}
		}

		private void ShowUpgradeQuartzCmdReplyMsg(Quartz oldQuartz, Quartz newQuartz)
		{
			int contentID;
			UnitSettingOption unitSettingOption;
			if (oldQuartz.Type == QuartzType.Master)
			{
				contentID = 9073;
				unitSettingOption = UnitSettingOption.TextFormatParam(oldQuartz.Name, oldQuartz.Rank.ToString(), newQuartz.Name, newQuartz.Rank.ToString());
			}
			else
			{
				contentID = 9072;
				unitSettingOption = UnitSettingOption.TextFormatParam(oldQuartz.Name, newQuartz.Name);
			}
			BR.GSceneMgr.ShowConfirmMsg(contentID, null, unitSettingOption);
		}

		private void OnBackPackSync(BackpackEvent evt)
		{
			_state = new SubPanelInventoryQuartzsState();
			_masterQuartzUpgrade.SetUpgradeQuartz(null);
			_quartzUpgrade.SetUpgradeQuartz(null);
			UpdateQuartzInventoryDatas();
		}
	}
}
