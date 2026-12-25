using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UISlotSkillGroupPanel : MonoBehaviour
	{
		[SerializeField]
		private UISlotSkillGroupList _uISlotSkillGroupList;

		[SerializeField]
		private UIStarPlateSumElementList _uIStarPlateSumElementList;

		[SerializeField]
		private SubPanelStarPlateSocket _subPanelStarPlateSocket;

		[SerializeField]
		private UIPlayTween _closePanelTween;

		private RoleData _nowRoleData;

		private bool _canChangeSlotSkillGroup;

		private void Awake()
		{
		}

		private void OnEnable()
		{
			_closePanelTween.gameObject.SetGoActive(bActive: false);
			PlayerStarPlate instance = SingletonBase<PlayerStarPlate>.Instance;
			instance.updatePanel = (Action)Delegate.Combine(instance.updatePanel, new Action(ShowData));
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				PlayerStarPlate instance = SingletonBase<PlayerStarPlate>.Instance;
				instance.updatePanel = (Action)Delegate.Remove(instance.updatePanel, new Action(ShowData));
			}
		}

		public void OpenPanel(RoleData roleData, bool canChangeSlotSkillGroup = true)
		{
			_nowRoleData = roleData;
			_canChangeSlotSkillGroup = canChangeSlotSkillGroup;
			base.gameObject.SetActive(value: true);
			ShowData();
		}

		public void ClosePanel()
		{
			BR.GPanelMgr.RemoveReturnEvent(ClosePanel);
			base.gameObject.SetActive(value: false);
			if ((bool)_closePanelTween)
			{
				_closePanelTween.Play(forward: true);
			}
			if (_nowRoleData != null)
			{
				_subPanelStarPlateSocket.ShowConnect(GetNowStarPlateData().chooseSlotSkillGroupID);
			}
		}

		public void ShowData()
		{
			_uISlotSkillGroupList.Init(this, _canChangeSlotSkillGroup);
			int count = GetNowRoleGroupStarPlateData().GetSlotSkillGroupDataList().Count;
			_uISlotSkillGroupList.ShowData(count, 10);
			ShowElementEnough(null, GetNowStarPlateData().chooseSlotSkillGroupID);
		}

		public void ShowElementEnough(List<int> elementNeedList, int previewSlotSkillGroupID)
		{
			_uIStarPlateSumElementList.ShowElementEnough(elementNeedList, previewSlotSkillGroupID, GetNowStarPlateData());
		}

		public StarPlateData GetNowStarPlateData()
		{
			return SingletonBase<PlayerStarPlate>.Instance.SafeGetStarPlateData(GetCurrentRole());
		}

		public RoleData GetCurrentRole()
		{
			return _nowRoleData;
		}

		public RoleGroupStarPlateData GetNowRoleGroupStarPlateData()
		{
			return RTDesignUtil.StarPlateForm.GetRoleGroupStarPlateData(GetNowStarPlateData().roleGroupID);
		}

		public void ShowStarPlateConnect(int slotSkillGroupID)
		{
			_subPanelStarPlateSocket.ShowConnect(slotSkillGroupID);
		}
	}
}
