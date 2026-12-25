using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Gui.UIBasse;
using Game.Player.Currency;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIAutoTrainingList : UIAutoCreateListBase
	{
		[SerializeField]
		private UILabel _resultLv;

		[SerializeField]
		private UILabel _battleSkill;

		[SerializeField]
		private GameObject _confirmBtn;

		[SerializeField]
		private GameObject _cancelBtn;

		[SerializeField]
		private UILabel _lbMira;

		public List<RoleData> roleList = new List<RoleData>();

		public UITraining uiTraining;

		private RoleData _baseRole;

		private int _needSkillUpMixiCount;

		private void Awake()
		{
			UIEventListener.Get(_confirmBtn).onClick = OnConfirmBtnClick;
			UIEventListener.Get(_cancelBtn).onClick = Close;
		}

		public void OpenPanel(UITraining uiTraining)
		{
			base.gameObject.SetActive(value: true);
			this.uiTraining = uiTraining;
			_baseRole = this.uiTraining.GetBaseRole();
			UpdateUI();
		}

		public new virtual void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
			_needSkillUpMixiCount = 0;
			if ((bool)uiTraining)
			{
				uiTraining.GetUITrainingTutorSelection().ClearAutoSelectionRole();
			}
		}

		public void RemoveRole(RoleData role)
		{
			uiTraining.GetUITrainingTutorSelection().RemoveAutoSelectionRole(role);
			UpdateUI();
		}

		public int GetSkillUpMixiCount()
		{
			return _needSkillUpMixiCount;
		}

		private void UpdateUI()
		{
			roleList = uiTraining.GetUITrainingTutorSelection().GetSelectedRoles();
			RoleTrainingResult roleTrainingResult = uiTraining.CalcTrainingResult();
			_resultLv.text = string.Format(CommonUtil.GetText(200003342), roleTrainingResult.lv);
			int num = (roleTrainingResult.currencies.ContainsKey(CurrencyType.Mira) ? roleTrainingResult.currencies[CurrencyType.Mira] : 0);
			_lbMira.text = string.Format(CommonUtil.GetText(200003343), num);
			_confirmBtn.SetGoActive(roleList.Count != 0);
			ShowData(roleList.Count);
		}

		public bool NeedLearnAuraSkill(UITraining uiTraining)
		{
			_needSkillUpMixiCount = 0;
			_battleSkill.text = CommonUtil.GetText(200003345);
			this.uiTraining = uiTraining;
			_baseRole = this.uiTraining.GetBaseRole();
			List<int> crafts = _baseRole.crafts;
			List<int> list = new List<int>();
			for (int i = 0; i < crafts.Count; i++)
			{
				int iRowId = crafts[i];
				list.Add(RTDesignUtil.SkillForm.GetRow(iRowId).SkillGroup);
			}
			List<R_DesignFriendshipUnlockRow> list2 = ((!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(_baseRole.RoleGroup)) ? new List<R_DesignFriendshipUnlockRow>() : RTDesignUtil.FriendshipUnlockForm.UnlockLookUp[_baseRole.RoleGroup]);
			bool result = false;
			List<R_DesignCraftLearningRow> allPossibleCrafts = _baseRole.GetAllPossibleCrafts();
			for (int j = 0; j < allPossibleCrafts.Count; j++)
			{
				int skill = allPossibleCrafts[j].Skill;
				int num = 0;
				if (list.Contains(skill))
				{
					int index = list.IndexOf(skill);
					num = crafts[index];
				}
				else
				{
					for (int k = 0; k < list2.Count; k++)
					{
						int replaceCraftGroup = list2[k].ReplaceCraftGroup;
						int bonus = list2[k].Bonus;
						if (skill == replaceCraftGroup && list.Contains(bonus))
						{
							int index2 = list.IndexOf(bonus);
							num = crafts[index2];
							break;
						}
					}
				}
				bool flag = num != 0;
				num = ((num == 0) ? allPossibleCrafts[j].Skill : num);
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(num);
				R_DesignCraftLearningRow r_DesignCraftLearningRow = allPossibleCrafts[j];
				bool flag2 = false;
				string arg = string.Empty;
				for (int l = 0; l < r_DesignCraftLearningRow.Condition.Length; l++)
				{
					arg = $"{arg},{(int)r_DesignCraftLearningRow.Condition[l]}";
					if (r_DesignCraftLearningRow.Condition[l] == CraftLearningCond.Aura)
					{
						flag2 = true;
					}
				}
				if (flag2 && flag)
				{
					_battleSkill.text = CommonUtil.GetText(200003344);
				}
				bool flag3 = false;
				R_DesignSkillRow row2 = RTDesignUtil.SkillForm.GetRow(num);
				int skillLV = row2.SkillLV;
				int num2 = skillLV;
				while (!flag3)
				{
					int nextLevel = row2.NextLevel;
					if (nextLevel == 0)
					{
						flag3 = true;
						num2 = row2.SkillLV;
					}
					else
					{
						row2 = RTDesignUtil.SkillForm.GetRow(nextLevel);
					}
				}
				_needSkillUpMixiCount += num2 - skillLV;
				if (flag2 && !flag && this.uiTraining.CanLearnAura())
				{
					result = true;
				}
			}
			return result;
		}

		private void OnConfirmBtnClick(GameObject go)
		{
			uiTraining.CheckRolesAreLegal();
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
