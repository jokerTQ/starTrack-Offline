using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Gui.Event;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UIMemberSlotCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIMemberSlot[] memberSlots;

		[SerializeField]
		private UITable uiTable;

		private List<string> oriMemberUIDs = new List<string>();

		private List<string> tempMemberUIDs = new List<string>();

		private int oriMemberCount;

		private bool isHiding;

		private int maxSlotNum;

		public CabinDataInfo nowCabinDataInfo;

		public int MaxSlotNum => maxSlotNum;

		public bool HaveChangedMembers
		{
			get
			{
				if (oriMemberCount != GetMembersCount())
				{
					return true;
				}
				return CheckHaveChangedMember();
			}
		}

		private void OnDisable()
		{
			oriMemberUIDs.Clear();
		}

		public void RefreshSlot()
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (memberSlots[i].Role != null)
				{
					continue;
				}
				for (int j = i + 1; j < memberSlots.Length; j++)
				{
					if (memberSlots[j].Role != null)
					{
						memberSlots[i].SetContent(memberSlots[j].Role);
						memberSlots[j].SetContent(null);
						break;
					}
				}
			}
		}

		public void Init()
		{
			AddSetSlotContentCB(CbOnChangeMemberSlotContent);
		}

		public void SetMaxSlotNum(int maxSlotNum)
		{
			this.maxSlotNum = maxSlotNum;
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (i > maxSlotNum - 1)
				{
					memberSlots[i].Hide();
				}
				else
				{
					memberSlots[i].Show();
				}
			}
			if (isHiding)
			{
				base.transform.localScale = Vector3.one;
				isHiding = false;
			}
			if (uiTable != null)
			{
				uiTable.Reposition();
			}
		}

		public int GetMembersCount()
		{
			int num = 0;
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (memberSlots[i].Role != null)
				{
					num++;
				}
			}
			return num;
		}

		public UIMemberSlot GetFirstEmptyMemberSlot()
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (memberSlots[i].Role == null)
				{
					return memberSlots[i];
				}
			}
			return null;
		}

		public RoleData GetFirstMemberRoleData()
		{
			return memberSlots[0].Role;
		}

		public List<string> GetMemberUIDsInSlot(List<string> listWantToSet = null)
		{
			if (listWantToSet == null)
			{
				listWantToSet = tempMemberUIDs;
			}
			listWantToSet.Clear();
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (memberSlots[i].Role != null)
				{
					listWantToSet.Add(memberSlots[i].Role.uid);
				}
			}
			return listWantToSet;
		}

		public void SetContent(CabinDataInfo cabinDataInfo)
		{
			nowCabinDataInfo = cabinDataInfo;
			Dictionary<string, bool> crewList = cabinDataInfo.CrewList;
			oriMemberCount = crewList.Count;
			if (crewList.Count == 0)
			{
				for (int i = 0; i < memberSlots.Length; i++)
				{
					memberSlots[i].EnableSetContentCB = false;
					memberSlots[i].SetContent(null);
					memberSlots[i].EnableSetContentCB = true;
				}
				return;
			}
			string[] array = new string[crewList.Count];
			crewList.Keys.CopyTo(array, 0);
			List<RoleData> list = new List<RoleData>();
			for (int j = 0; j < array.Length; j++)
			{
				RoleData roleClone = SingletonBase<PlayerRole>.Instance.GetRoleClone(array[j]);
				if (roleClone != null)
				{
					list.Add(roleClone);
				}
			}
			SetContent(list);
		}

		public void SetContent(List<RoleData> roleDataList)
		{
			if (isHiding)
			{
				base.transform.localScale = Vector3.one;
				isHiding = false;
			}
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].EnableSetContentCB = false;
				if (i < roleDataList.Count)
				{
					memberSlots[i].SetContent(roleDataList[i]);
				}
				else
				{
					memberSlots[i].SetContent(null);
				}
				memberSlots[i].EnableSetContentCB = true;
			}
			GetMemberUIDsInSlot(oriMemberUIDs);
		}

		public void Hide()
		{
			if (!isHiding)
			{
				base.transform.localScale = Vector3.zero;
				isHiding = true;
			}
		}

		public void AddOnClickSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].AddOnClickSlotCB(callback);
			}
		}

		public void AddOnDoubleClickSlotCB(Action callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].AddOnDoubleClickSlotCB(callback);
			}
		}

		public void AddOnDropCB(Action<MoveItemEvent> callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].AddOnDropCB(callback);
			}
		}

		public void RemoveOnDropCB(Action<MoveItemEvent> callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].RemoveOnDropCB(callback);
			}
		}

		public void AddOnDragCB(Action callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].AddOnDragCB(callback);
			}
		}

		public void AddSetSlotContentCB(UIMemberSlot.CBSetContent callback)
		{
			for (int i = 0; i < memberSlots.Length; i++)
			{
				memberSlots[i].AddSetContentCB(callback);
			}
		}

		private void CbOnChangeMemberSlotContent(UIMemberSlot uiMemberSlot)
		{
			if (uiMemberSlot.Role == null)
			{
				return;
			}
			for (int i = 0; i < memberSlots.Length; i++)
			{
				if (memberSlots[i] != uiMemberSlot && memberSlots[i].Role != null && memberSlots[i].Role.RoleGroup == uiMemberSlot.Role.RoleGroup)
				{
					memberSlots[i].SetContent(null);
				}
			}
		}

		private bool CheckHaveChangedMember()
		{
			if (oriMemberUIDs == null)
			{
				if (GetMembersCount() > 0)
				{
					return true;
				}
				return false;
			}
			bool result = false;
			List<string> memberUIDsInSlot = GetMemberUIDsInSlot();
			if (oriMemberUIDs.Count != memberUIDsInSlot.Count)
			{
				result = true;
			}
			else
			{
				for (int i = 0; i < oriMemberUIDs.Count; i++)
				{
					if (memberUIDsInSlot[i] != oriMemberUIDs[i])
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}
	}
}
