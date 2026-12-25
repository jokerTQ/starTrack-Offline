using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class SubPanelStarPlateSocket : MonoBehaviour
	{
		[SerializeField]
		private UIStarPlateSocketList _socketListPlate;

		[SerializeField]
		private UIStarPlateConnect _uIStarPlateConnect;

		private StarPlateData _nowStarPlateData;

		private int _preveiwSlotSkillGroupID;

		public bool canChangeSocket;

		public void ShowData(StarPlateData starPlateData)
		{
			_nowStarPlateData = starPlateData;
			_socketListPlate.ShowSlotData(this);
			ShowConnect(_nowStarPlateData.chooseSlotSkillGroupID);
			canChangeSocket = true;
		}

		public void ShowData(RoleData roleData)
		{
			_nowStarPlateData = SingletonBase<PlayerStarPlate>.Instance.SafeGetStarPlateData(roleData);
			_socketListPlate.ShowSlotData(this);
			ShowConnect(_nowStarPlateData.chooseSlotSkillGroupID);
			canChangeSocket = false;
		}

		public void ShowConnect(int slotSkillGroup)
		{
			_uIStarPlateConnect.ShowConnect(_nowStarPlateData, slotSkillGroup);
		}

		public StarPlateData GetNowStarPlateData()
		{
			return _nowStarPlateData;
		}

		public RoleGroupStarPlateData GetNowRoleGroupStarPlateData()
		{
			return RTDesignUtil.StarPlateForm.GetRoleGroupStarPlateData(GetNowStarPlateData().roleGroupID);
		}

		public void ShowSocketSelectEffect(int selectSocketNum)
		{
			GameObject slotObj = _socketListPlate.GetSlotObj(selectSocketNum - 1);
			slotObj.GetComponent<UIStarPlateSocketSlot>().ShowSelectEffect();
		}
	}
}
