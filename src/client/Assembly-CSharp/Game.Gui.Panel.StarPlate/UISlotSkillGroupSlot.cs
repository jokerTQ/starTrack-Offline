using System;
using Game.Design;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UISlotSkillGroupSlot : MonoBehaviour
	{
		[SerializeField]
		private GameObject _chooseEffect;

		[SerializeField]
		private UISelectEffect _selectEffect;

		[SerializeField]
		private UILabel _slotName;

		private UISlotSkillGroupList _uiSlotSkillGroupList;

		private int _ownSlotSkillGroupID;

		private void OnEnable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnButtonClick));
		}

		private void OnDisable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnButtonClick));
		}

		public void ShowData(UISlotSkillGroupList slotSkillGroupList, int slotSkillGroupID)
		{
			_uiSlotSkillGroupList = slotSkillGroupList;
			_ownSlotSkillGroupID = slotSkillGroupID;
			base.gameObject.SetActive(value: true);
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetUISlotSkillGroupPanel().GetNowRoleGroupStarPlateData();
			_slotName.text = nowRoleGroupStarPlateData.GetSlotSkillGroupData(_ownSlotSkillGroupID).GetSlotName();
			if (_ownSlotSkillGroupID == _uiSlotSkillGroupList.GetPreviewSlotSkillGroupID())
			{
				ShowOwnSelected();
				_chooseEffect.SetActive(value: true);
			}
			else
			{
				_selectEffect.TurnEffect(isOn: false);
				_chooseEffect.SetActive(value: false);
			}
			if (CheckOwnSlotSkillGroupOpen())
			{
				_slotName.color = Color.white;
			}
			else
			{
				_slotName.color = Color.gray;
			}
		}

		public UISlotSkillGroupPanel GetUISlotSkillGroupPanel()
		{
			return _uiSlotSkillGroupList.GetUISlotSkillGroupPanel();
		}

		private void OnButtonClick(GameObject go)
		{
			ShowOwnSelected();
		}

		private void ShowOwnSelected()
		{
			_selectEffect.TurnEffect(isOn: true);
			_uiSlotSkillGroupList.SetPreviewSlotSkillGroupID(_ownSlotSkillGroupID);
		}

		private bool CheckOwnSlotSkillGroupOpen()
		{
			return GetUISlotSkillGroupPanel().GetNowStarPlateData().CheckSlotSkillGroupOpen(_ownSlotSkillGroupID);
		}
	}
}
