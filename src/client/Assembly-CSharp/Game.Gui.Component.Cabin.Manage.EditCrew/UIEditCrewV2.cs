using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Component.Common;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Event;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Role;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.EditCrew
{
	public class UIEditCrewV2 : UIEditCrewBase
	{
		[SerializeField]
		private RoleJobChecker roleJobChecker;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		[SerializeField]
		private CrewPageContentV2 crewPageContent;

		[SerializeField]
		private UILabel noMemberLabel;

		[SerializeField]
		private List<int> crewToTeamTriggerIDs;

		private UIMemberSlotCtrl uiMemberSlotCtrl;

		private UIMemberSlot workingMemberSlot;

		private RoleData roleDataOriInMemeberSlot;

		private string[] curChangingRoleUIDs;

		private List<RoleData> curAllMembers = new List<RoleData>();

		public override void Init()
		{
			pageSwitcher.AddPageClickCallback(crewPageContent.CbForwardPage, crewPageContent.CbBackWardPage);
			crewPageContent.Init();
			crewPageContent.AddOnDropCB(CbOnDropToMemberSlot);
			crewPageContent.AddOnLongPressCB(CbOnLongPressMemberSlot);
			crewPageContent.SetOnClickCB(CbOnClickEditCrewMemberSlot);
			onClickMemberSlot = CbOnClickMemberSlot;
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			if (base.IsShowing && curAllMembers.Count == 0)
			{
				curAllMembers = SingletonBase<PlayerAirship>.Instance.GetCrewList();
				crewPageContent.SetContent(curAllMembers, cabinDataInfo);
				pageSwitcher.SetPageInfo(1, crewPageContent.MaxPages);
				noMemberLabel.enabled = curAllMembers.Count == 0;
			}
		}

		public override void Show()
		{
			base.Show();
			BR.GPanelMgr.PushReturnEvent(Hide, this);
		}

		public override void Hide()
		{
			base.Hide();
			BR.GPanelMgr.RemoveReturnEvent(Hide);
			if (!(uiMemberSlotCtrl == null))
			{
				if (uiMemberSlotCtrl.HaveChangedMembers)
				{
					CbTellServerChangeMember();
				}
				curAllMembers.Clear();
				uiMemberSlotCtrl.RemoveOnDropCB(CbOnDropToUIEditCrew);
				uiMemberSlotCtrl = null;
			}
		}

		public override void LinkUIMemberSlotControl(UIMemberSlotCtrl slotControl)
		{
			if (uiMemberSlotCtrl != null)
			{
				uiMemberSlotCtrl.RemoveOnDropCB(CbOnDropToUIEditCrew);
			}
			uiMemberSlotCtrl = slotControl;
			uiMemberSlotCtrl.AddOnDropCB(CbOnDropToUIEditCrew);
			crewPageContent.EnableShowBonus = true;
		}

		public override void UpdateHoveringItem(GameObject hoveringObj)
		{
		}

		public override void Refresh()
		{
			if (cabinDataInfo != null && base.IsShowing)
			{
				curAllMembers.Clear();
				SetContent(cabinDataInfo);
			}
		}

		private void CbOnDropToMemberSlot(MoveItemEvent evt)
		{
			FormationRoleIcon component = evt.source.GetComponent<FormationRoleIcon>();
			if (component == null)
			{
				Log.Warn("itemFromUIEditCrew == null");
			}
			else if (component.Role == null)
			{
				Log.Warn("itemFromUIEditCrew.Role == null");
			}
			else
			{
				if (evt.dropSurface == null || evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
				{
					return;
				}
				if (component.Role != null)
				{
					bool flag = false;
					List<string> memberUIDsInSlot = uiMemberSlotCtrl.GetMemberUIDsInSlot();
					for (int i = 0; i < memberUIDsInSlot.Count; i++)
					{
						if (memberUIDsInSlot[i] == component.Role.uid)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						return;
					}
				}
				UIMemberSlot component2 = evt.dropSurface.GetComponent<UIMemberSlot>();
				TryMoveMemberToSlot(component, component2);
			}
		}

		private void TryMoveMemberToSlot(FormationRoleIcon itemFromUIEditCrew, UIMemberSlot memberSlot)
		{
			if (memberSlot == null)
			{
				return;
			}
			workingMemberSlot = memberSlot;
			roleDataOriInMemeberSlot = workingMemberSlot.Role;
			if (workingMemberSlot.Role != null)
			{
				if (workingMemberSlot.Role.RoleGroup == itemFromUIEditCrew.Role.RoleGroup)
				{
					curChangingRoleUIDs = new string[2]
					{
						workingMemberSlot.Role.uid,
						itemFromUIEditCrew.Role.uid
					};
				}
				else
				{
					curChangingRoleUIDs = new string[2]
					{
						workingMemberSlot.Role.uid,
						itemFromUIEditCrew.Role.uid
					};
				}
			}
			else
			{
				curChangingRoleUIDs = new string[1] { itemFromUIEditCrew.Role.uid };
			}
			roleJobChecker.StartCheck(curChangingRoleUIDs, CbTellServerChangeMember, CbBackToMemberSlot, uiMemberSlotCtrl);
			SendCrewToTeamTriggerIDs();
			crewPageContent.SetRoleBehaviourInMemberGroupDic(itemFromUIEditCrew.Role, RoleBehavior.IdleCabin);
			MoveRoleToMemberSlot(itemFromUIEditCrew.Role, workingMemberSlot, checkTrueRoleProperty: false);
		}

		private void CbOnClickMemberSlot(UIMemberSlot memberSlot)
		{
			if (!(uiMemberSlotCtrl == null))
			{
				workingMemberSlot = memberSlot;
				if (workingMemberSlot == null)
				{
					Log.Warn("itemFromSlot == null");
					return;
				}
				if (workingMemberSlot.Role == null)
				{
					Log.Warn("itemFromSlot.Role == null");
					return;
				}
				roleDataOriInMemeberSlot = workingMemberSlot.Role;
				curChangingRoleUIDs = new string[1] { roleDataOriInMemeberSlot.uid };
				roleJobChecker.StartCheck(curChangingRoleUIDs, CbTellServerChangeMember, CbBackToMemberSlot, uiMemberSlotCtrl);
				MoveRoleToUIEditCrew();
			}
		}

		private void CbOnClickEditCrewMemberSlot(GameObject obj)
		{
			FormationRoleIcon component = obj.GetComponent<FormationRoleIcon>();
			if (component == null)
			{
				Log.Warn("itemFromUIEditCrew == null");
				return;
			}
			if (component.Role == null)
			{
				Log.Warn("itemFromUIEditCrew.Role == null");
				return;
			}
			if (component.Role != null)
			{
				bool flag = false;
				List<string> memberUIDsInSlot = uiMemberSlotCtrl.GetMemberUIDsInSlot();
				for (int i = 0; i < memberUIDsInSlot.Count; i++)
				{
					if (memberUIDsInSlot[i] == component.Role.uid)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return;
				}
			}
			UIMemberSlot firstEmptyMemberSlot = uiMemberSlotCtrl.GetFirstEmptyMemberSlot();
			TryMoveMemberToSlot(component, firstEmptyMemberSlot);
		}

		private void CbOnDropToUIEditCrew(MoveItemEvent evt)
		{
			if (!(evt.dropSurface == null))
			{
				workingMemberSlot = evt.source.GetComponent<UIMemberSlot>();
				if (workingMemberSlot == null)
				{
					Log.Warn("itemFromSlot == null");
					return;
				}
				if (workingMemberSlot.Role == null)
				{
					Log.Warn("itemFromSlot.Role == null");
					return;
				}
				if (evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
				{
					UIMemberSlot component = evt.dropSurface.GetComponent<UIMemberSlot>();
					component.ProcessDropFromOtherUIMemberSlot(workingMemberSlot);
					return;
				}
				roleDataOriInMemeberSlot = workingMemberSlot.Role;
				curChangingRoleUIDs = new string[1] { roleDataOriInMemeberSlot.uid };
				roleJobChecker.StartCheck(curChangingRoleUIDs, CbTellServerChangeMember, CbBackToMemberSlot, uiMemberSlotCtrl);
				MoveRoleToUIEditCrew();
			}
		}

		private void CbOnLongPressMemberSlot(MoveItemEvent evt)
		{
			FormationRoleIcon itemFromUIEditCrew = evt.source.GetComponent<FormationRoleIcon>();
			if (itemFromUIEditCrew == null)
			{
				Log.Warn("itemFromUIEditCrew == null");
				return;
			}
			if (itemFromUIEditCrew.Role == null)
			{
				Log.Warn("itemFromUIEditCrew.Role == null");
				return;
			}
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRole(itemFromUIEditCrew.Role, DisplayType.Cabin);
			});
		}

		private void CbBackToMemberSlotFromMsgWin(UnitSettingOption[] obj)
		{
			CbBackToMemberSlot();
		}

		private void CbTellServerChangeMemberFromMsgWin(UnitSettingOption[] obj)
		{
			CbTellServerChangeMember();
		}

		private void CbBackToMemberSlot()
		{
			PanelUtil.CheckToLaunchPanel("panel_cabin_manage", PanelAnchor.Center, OnBackToMemberCabinLoaded, PanelControlOption.ActivePanel, -1);
		}

		private void OnBackToMemberCabinLoaded()
		{
			PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			panel.Refresh();
		}

		private void CbTellServerChangeMember()
		{
			if (onAssignMultiMemberCB != null)
			{
				List<string> memberUIDsInSlot = uiMemberSlotCtrl.GetMemberUIDsInSlot();
				onAssignMultiMemberCB(cabinDataInfo, memberUIDsInSlot);
			}
		}

		private void MoveRoleToMemberSlot(RoleData roleDataToSlot, UIMemberSlot memberSlot, bool checkTrueRoleProperty)
		{
			if (memberSlot.Role != null)
			{
				if (checkTrueRoleProperty)
				{
					CheckRoleBehaviourInUIEdirCrew(memberSlot.Role);
				}
				else
				{
					crewPageContent.SetRoleBehaviourInMemberGroupDic(memberSlot.Role, RoleBehavior.None);
				}
			}
			if (roleDataToSlot != null)
			{
				if (checkTrueRoleProperty)
				{
					CheckRoleBehaviourInUIEdirCrew(roleDataToSlot);
				}
				else
				{
					crewPageContent.SetRoleBehaviourInMemberGroupDic(roleDataToSlot, RoleBehavior.IdleCabin);
				}
			}
			memberSlot.SetContent(roleDataToSlot);
			uiMemberSlotCtrl.RefreshSlot();
		}

		private void CheckRoleBehaviourInUIEdirCrew(RoleData roleData)
		{
			RoleData roleData2 = crewPageContent.FindTrueWorkingRoleInGroup(roleData);
			int crewLocation = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(roleData2.uid);
			if (crewLocation == 0)
			{
				return;
			}
			if (!SingletonBase<PlayerAirship>.Instance.CabinList.ContainsKey(crewLocation))
			{
				Log.Warn("PlayerAirship.Instance.CabinList.ContainsKey = false. Key : " + crewLocation);
				return;
			}
			CabinDataInfo cabinInfo = SingletonBase<PlayerAirship>.Instance.CabinList[crewLocation];
			if (UICabinUtil.IsCabinProducting(cabinInfo) || UICabinUtil.IsCabinBacking(cabinInfo) || UICabinUtil.IsCabinProducting(cabinInfo))
			{
				crewPageContent.SetRoleBehaviourInMemberGroupDic(roleData2, RoleBehavior.Production);
			}
			else if (UICabinUtil.IsCabinExploring(cabinInfo))
			{
				crewPageContent.SetRoleBehaviourInMemberGroupDic(roleData2, RoleBehavior.Expedition);
			}
			else if (crewLocation != cabinDataInfo.SlotID)
			{
				crewPageContent.SetRoleBehaviourInMemberGroupDic(roleData2, RoleBehavior.IdleCabin);
			}
		}

		private void MoveRoleToUIEditCrew()
		{
			string uid = workingMemberSlot.Role.uid;
			workingMemberSlot.SetContent(null);
			if (uiMemberSlotCtrl != null)
			{
				uiMemberSlotCtrl.RefreshSlot();
			}
			UIMemberItem memberItemByUID = crewPageContent.GetMemberItemByUID(uid);
			if (!(memberItemByUID != null))
			{
				return;
			}
			if (memberItemByUID.CurRoleData == null)
			{
				Log.Warn("memberItemInUIEditCrew.CurRoleData == null");
				return;
			}
			if (UICabinUtil.IsCabinProducting(cabinDataInfo) || UICabinUtil.IsCabinBacking(cabinDataInfo))
			{
				crewPageContent.SetRoleBehaviourInMemberGroupDic(memberItemByUID.CurRoleData, RoleBehavior.Production);
			}
			else if (UICabinUtil.IsCabinExploring(cabinDataInfo))
			{
				crewPageContent.SetRoleBehaviourInMemberGroupDic(memberItemByUID.CurRoleData, RoleBehavior.Expedition);
			}
			else
			{
				int crewLocation = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(uid);
				if (crewLocation != 0 && crewLocation != cabinDataInfo.SlotID)
				{
					crewPageContent.SetRoleBehaviourInMemberGroupDic(memberItemByUID.CurRoleData, RoleBehavior.IdleCabin);
				}
				else
				{
					crewPageContent.SetRoleBehaviourInMemberGroupDic(memberItemByUID.CurRoleData, RoleBehavior.None);
				}
			}
			memberItemByUID.ResetRoleData();
		}

		private void SendCrewToTeamTriggerIDs()
		{
			for (int i = 0; i < crewToTeamTriggerIDs.Count; i++)
			{
				if (TriggerUtil.IsTriggerable(crewToTeamTriggerIDs[i]))
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(crewToTeamTriggerIDs[i], bCheckTriggerable: false);
				}
			}
		}
	}
}
