using System;
using System.Collections.Generic;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UILevelSkillSlot : MonoBehaviour
	{
		[SerializeField]
		private UISkillNeedElementList _uiSkillNeedElementList;

		[SerializeField]
		private UILabel _skillName;

		[SerializeField]
		private UILabel _skillNote;

		[SerializeField]
		private UISprite _skillIcon;

		private UILevelSkilList _uILevelSkilList;

		private int _ownIndex;

		private void OnEnable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onHover = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener.onHover, new UIEventListener.BoolDelegate(OnOwnButtonHover));
			UIEventListener uIEventListener2 = UIEventListener.Get(base.gameObject);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(ShowSkillNote));
		}

		private void OnDisable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onHover = (UIEventListener.BoolDelegate)Delegate.Remove(uIEventListener.onHover, new UIEventListener.BoolDelegate(OnOwnButtonHover));
			UIEventListener uIEventListener2 = UIEventListener.Get(base.gameObject);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uIEventListener2.onClick, new UIEventListener.VoidDelegate(ShowSkillNote));
		}

		public void ShowData(int idx, UILevelSkilList uILevelSkilList)
		{
			_ownIndex = idx;
			_uILevelSkilList = uILevelSkilList;
			ClearSkillNote();
			LevelSkillData ownLevelSkillData = GetOwnLevelSkillData();
			_skillName.text = ownLevelSkillData.GetSkillName();
			SetSkillIcon(ownLevelSkillData.skillGroup);
			_uiSkillNeedElementList.Init(this, IsSumElementEnough());
			_uiSkillNeedElementList.ShowData(7);
			if (IsSumElementEnough())
			{
				_skillName.color = Color.white;
			}
			else
			{
				_skillName.color = Color.gray;
			}
		}

		public LevelSkillData GetOwnLevelSkillData()
		{
			List<LevelSkillData> nowSelectLevelSkillDataList = _uILevelSkilList._uISlotSkillGroupList.GetNowSelectLevelSkillDataList();
			return nowSelectLevelSkillDataList[_ownIndex];
		}

		public UISlotSkillGroupPanel GetUISlotSkillGroupPanel()
		{
			return _uILevelSkilList.GetUISlotSkillGroupPanel();
		}

		public List<int> GetOwnElementNeed()
		{
			LevelSkillData ownLevelSkillData = GetOwnLevelSkillData();
			return ownLevelSkillData.elementNeed;
		}

		private void OnOwnButtonHover(GameObject go, bool state)
		{
			if (!(_uILevelSkilList == null))
			{
				if (state)
				{
					ShowSkillNote(null);
				}
				else
				{
					ClearSkillNote();
				}
			}
		}

		private void ShowSkillNote(GameObject go)
		{
			GetUISlotSkillGroupPanel().ShowElementEnough(GetOwnElementNeed(), _uILevelSkilList._uISlotSkillGroupList.GetPreviewSlotSkillGroupID());
			_skillNote.text = GetOwnLevelSkillData().GetSkillNote();
		}

		private void ClearSkillNote()
		{
			GetUISlotSkillGroupPanel().ShowElementEnough(null, GetPreviewSlotSkillGroupID());
			_skillNote.text = string.Empty;
		}

		private bool IsSumElementEnough()
		{
			LevelSkillData ownLevelSkillData = GetOwnLevelSkillData();
			return ownLevelSkillData.IsElementEnough(GetUISlotSkillGroupPanel().GetNowStarPlateData().GetSumElement(GetPreviewSlotSkillGroupID()));
		}

		private int GetPreviewSlotSkillGroupID()
		{
			return _uILevelSkilList._uISlotSkillGroupList.GetPreviewSlotSkillGroupID();
		}

		private void SetSkillIcon(int skillGroup)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skillGroup);
			_skillIcon.spriteName = row.Icon;
		}
	}
}
