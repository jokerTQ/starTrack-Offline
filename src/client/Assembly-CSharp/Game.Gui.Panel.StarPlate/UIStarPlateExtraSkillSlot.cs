using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateExtraSkillSlot : MonoBehaviour
	{
		[SerializeField]
		private UILabel _skillName;

		[SerializeField]
		private UISprite _skillIcon;

		private int ownIndx;

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onHover = OnButtonHover;
			UIEventListener.Get(base.gameObject).onClick = OnButtonClick;
		}

		public void ShowData(int idx)
		{
			ownIndx = idx;
			LevelSkillData ownLevelSkillData = GetOwnLevelSkillData();
			if (ownLevelSkillData == null)
			{
				_skillName.gameObject.SetActive(value: false);
				_skillIcon.gameObject.SetActive(value: false);
				return;
			}
			_skillName.gameObject.SetActive(value: true);
			_skillIcon.gameObject.SetActive(value: true);
			_skillName.text = ownLevelSkillData.GetSkillName();
			SetSkillIcon(ownLevelSkillData.skillGroup);
		}

		private LevelSkillData GetOwnLevelSkillData()
		{
			return PanelStarPlate.GetPanel().GetNowRoleHasMaxLvLevelSkillDataList()?[ownIndx];
		}

		private void SetSkillIcon(int skillGroup)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skillGroup);
			_skillIcon.spriteName = row.Icon;
		}

		private void OnButtonClick(GameObject go)
		{
			PanelStarPlate.GetPanel().ShowSkillNote(GetOwnLevelSkillData().GetSkillNote(), state: true);
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			PanelStarPlate.GetPanel().ShowSkillNote(GetOwnLevelSkillData().GetSkillNote(), state);
		}
	}
}
