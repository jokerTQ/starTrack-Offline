using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Panel;
using Game.Gui.Panel.Production;
using Game.Player.Airship;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RoleJobChecker : MonoBehaviour
	{
		private Action forceDisabelJobCB;

		private Action keepJobCB;

		private List<int> cabinSlotIDs = new List<int>();

		private bool isExpeditionCheckDone;

		private string[] roleUIDs;

		private bool isProductionCheckDone;

		private bool haveDoneFirstCheck;

		private UIMemberSlotCtrl _uiMemberSlotCtrl;

		public void StartCheck(string[] roleUIDs, Action forceDisabelJobCB, Action keepJobCB, UIMemberSlotCtrl uiMemberSlotCtrl)
		{
			_uiMemberSlotCtrl = uiMemberSlotCtrl;
			SetCheckInfo(roleUIDs, forceDisabelJobCB, keepJobCB);
			Timing.RunCoroutine(CheckJobDoneTwice(), GetInstanceID(), "CheckJobDoneTwice_1");
		}

		public void StartCheckAfterConfirm(string[] roleUIDs, Action forceDisabelJobCB, Action keepJobCB)
		{
			SetCheckInfo(roleUIDs, forceDisabelJobCB, keepJobCB);
			CheckJobDoing(OnCheckJobDoneAfterConfirm, askOutCabin: true);
		}

		private void SetCheckInfo(string[] _roleUIDs, Action forceDisabelJobCB, Action keepJobCB)
		{
			this.forceDisabelJobCB = forceDisabelJobCB;
			this.keepJobCB = keepJobCB;
			roleUIDs = _roleUIDs.Clone() as string[];
			haveDoneFirstCheck = false;
			isProductionCheckDone = false;
			isExpeditionCheckDone = false;
			cabinSlotIDs.Clear();
			for (int i = 0; i < roleUIDs.Length; i++)
			{
				CabinDataInfo cabinDataInfoByRoleUID = UICabinUtil.GetCabinDataInfoByRoleUID(roleUIDs[i]);
				if (cabinDataInfoByRoleUID == null)
				{
					RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUIDs[i]);
					int num = 0;
					foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
					{
						if (value.RoleGroup == role.RoleGroup && value.uid != roleUIDs[i])
						{
							num = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(value.uid);
							if (num != 0)
							{
								roleUIDs[i] = value.uid;
								cabinDataInfoByRoleUID = SingletonBase<PlayerAirship>.Instance.CabinList[num];
								cabinSlotIDs.Add(num);
								break;
							}
						}
					}
					if (num != 0)
					{
					}
				}
				else
				{
					cabinSlotIDs.Add(cabinDataInfoByRoleUID.SlotID);
				}
			}
			if (_uiMemberSlotCtrl != null && _uiMemberSlotCtrl.nowCabinDataInfo != null && !cabinSlotIDs.Contains(_uiMemberSlotCtrl.nowCabinDataInfo.SlotID))
			{
				cabinSlotIDs.Add(_uiMemberSlotCtrl.nowCabinDataInfo.SlotID);
			}
		}

		private IEnumerator<float> CheckJobDoneAfterConfirem()
		{
			CheckProduction(roleUIDs);
			while (!isProductionCheckDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			for (int i = 0; i < cabinSlotIDs.Count; i++)
			{
				isExpeditionCheckDone = false;
				CheckExpedition((uint)cabinSlotIDs[i]);
				while (!isExpeditionCheckDone)
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			if (forceDisabelJobCB != null)
			{
				forceDisabelJobCB();
				forceDisabelJobCB = null;
				keepJobCB = null;
			}
		}

		private IEnumerator<float> CheckJobDoneTwice()
		{
			CheckProduction(roleUIDs);
			while (!isProductionCheckDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			for (int i = 0; i < cabinSlotIDs.Count; i++)
			{
				isExpeditionCheckDone = false;
				CheckExpedition((uint)cabinSlotIDs[i]);
				while (!isExpeditionCheckDone)
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			if (!haveDoneFirstCheck)
			{
				CheckJobDoing(CbOnClickConfirm, askOutCabin: false);
			}
			else if (forceDisabelJobCB != null)
			{
				forceDisabelJobCB();
				forceDisabelJobCB = null;
				keepJobCB = null;
			}
		}

		private void CheckJobDoing(Action<UnitSettingOption[]> onClickConfirm, bool askOutCabin)
		{
			CabinDataInfo cabinDataInfo = null;
			for (int i = 0; i < cabinSlotIDs.Count; i++)
			{
				cabinDataInfo = SingletonBase<PlayerAirship>.Instance.CabinList[cabinSlotIDs[i]];
				if (UICabinUtil.IsCabinProducting(cabinDataInfo) || UICabinUtil.IsCabinBacking(cabinDataInfo) || UICabinUtil.IsCabinExploring(cabinDataInfo) || UICabinUtil.IsWaitingHarvest(cabinDataInfo))
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(800040, onClickConfirm, (Action<UnitSettingOption[]>)CbOnClickCancel, (UnitSettingOption[])null);
					break;
				}
				if (askOutCabin)
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(800039, onClickConfirm, (Action<UnitSettingOption[]>)CbOnClickCancel, (UnitSettingOption[])null);
					break;
				}
			}
		}

		private void DoSecondCheck()
		{
			haveDoneFirstCheck = true;
			isProductionCheckDone = false;
			isExpeditionCheckDone = false;
			Timing.RunCoroutine(CheckJobDoneTwice(), GetInstanceID(), "CheckJobDoneTwice_2");
		}

		private void OnCheckJobDoneAfterConfirm(UnitSettingOption[] obj)
		{
			Timing.RunCoroutine(CheckJobDoneAfterConfirem(), GetInstanceID());
		}

		private void CbOnClickConfirm(UnitSettingOption[] obj)
		{
			DoSecondCheck();
		}

		private void CbOnClickCancel(UnitSettingOption[] obj)
		{
			Timing.KillCoroutines(GetInstanceID());
			if (keepJobCB != null)
			{
				keepJobCB();
				forceDisabelJobCB = null;
				keepJobCB = null;
			}
		}

		private void CbOnProductionCheckDone()
		{
			isProductionCheckDone = true;
		}

		private void CbOnExpeditionCheckDone()
		{
			isExpeditionCheckDone = true;
		}

		private void CheckProduction(string[] roleUIDs)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_production_result", PanelAnchor.Center, delegate
			{
				PanelProductionResult panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProductionResult>();
				panel.AddOnClickConfirmBtn(CbOnProductionCheckDone);
				panel.CheckRoleHarvestInCabin(roleUIDs);
			}, PanelControlOption.ActivePanel);
		}

		private void CheckExpedition(uint cabinSlotID)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_explore_report", PanelAnchor.Center, delegate
			{
				PanelExpeditionReport panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelExpeditionReport>();
				panel.Hide();
				panel.CheckExpeditionReport(cabinSlotID, CbOnExpeditionCheckDone);
			}, PanelControlOption.ActivePanel);
		}
	}
}
