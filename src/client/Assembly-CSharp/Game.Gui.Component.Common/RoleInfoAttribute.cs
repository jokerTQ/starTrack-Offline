using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.Remote;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RoleInfoAttribute : MonoBehaviour
	{
		private const string _plus_string = "+";

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbLv;

		[SerializeField]
		private UILabel _lbClass;

		[SerializeField]
		private UILabel _lbLuck;

		[SerializeField]
		private UILabel _lbAttrBonus;

		[SerializeField]
		private UILabel _lbCombatScore;

		[SerializeField]
		private UILabel _lbHpNumber;

		[SerializeField]
		private UILabel _lbEpNumber;

		[SerializeField]
		private UILabel _lbStrNumber;

		[SerializeField]
		private UILabel _lbDefNumber;

		[SerializeField]
		private UILabel _lbAtsNumber;

		[SerializeField]
		private UILabel _lbAdfNumber;

		[SerializeField]
		private UILabel _lbSpdNumber;

		[SerializeField]
		private UILabel _lbDexNumber;

		[SerializeField]
		private UILabel _lbAglNumber;

		[SerializeField]
		private UILabel _lbMovNumber;

		[SerializeField]
		private UILabel _lbRngNumber;

		[SerializeField]
		private UILabel _lbSupAddScoreNumber;

		[SerializeField]
		private UILabel _lbSupAddHpNumber;

		[SerializeField]
		private UILabel _lbSupAddEpNumber;

		[SerializeField]
		private UILabel _lbSupAddStrNumber;

		[SerializeField]
		private UILabel _lbSupAddDefNumber;

		[SerializeField]
		private UILabel _lbSupAddAtsNumber;

		[SerializeField]
		private UILabel _lbSupAddAdfNumber;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderCombat;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderHp;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderEp;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderStr;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderDef;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderAts;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderAdf;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderSpd;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderDex;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderAgl;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderMov;

		[SerializeField]
		private List<UICharSliderAttribute> _sliderRng;

		[SerializeField]
		private CraftInfo _craftSkill;

		[SerializeField]
		private UITable _craftSkillTable;

		[SerializeField]
		private RoleInfoAttributePreviewMenu _previewMenu;

		[SerializeField]
		private RoleInfoAttributeBonus _attrBonus;

		[SerializeField]
		private UIRemoteCtrl _remoteCtrl;

		private List<GameObject> _craftSkillObjects = new List<GameObject>();

		public RoleData Role { get; private set; }

		public bool IsPreviewing => _previewMenu.IsPreviewing;

		private void OnEnable()
		{
			UpdateAttribute();
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateAttribute();
			ResetCraftSkill();
			UpdateCraftSkill();
			UpdatePreviewMenu();
			UpdateAttributeBonus();
		}

		public void ResetCraftSkill()
		{
			for (int i = 0; i < _craftSkillObjects.Count; i++)
			{
				CraftInfo component = _craftSkillObjects[i].GetComponent<CraftInfo>();
				component.ToggleReset();
			}
		}

		public void OpenPreviewing()
		{
			_previewMenu.OpenPreviewing();
		}

		public void ClosePreviewing()
		{
			_previewMenu.ClosePreviewing();
		}

		private void UpdateAttribute()
		{
			if (Role != null)
			{
				UpdateBasicInfo();
				UpdateAttrValue();
				UpdateSlider();
			}
		}

		private void UpdateBasicInfo()
		{
			_lbName.text = Role.Name;
			_lbLv.text = Role.level.ToString();
			_lbClass.text = CommonUtil.GetRoleClassTextString(Role.Class);
			_lbLuck.text = Role.luck.ToString();
			_lbAttrBonus.text = Role.GetAttrBonusText();
		}

		private void UpdateAttrValue()
		{
			_lbCombatScore.text = Role.GetRoleScore().ToString();
			_lbHpNumber.text = Role.Hp.ToString();
			_lbEpNumber.text = Role.Ep.ToString();
			_lbStrNumber.text = Role.Str.ToString();
			_lbDefNumber.text = Role.Def.ToString();
			_lbAtsNumber.text = Role.Ats.ToString();
			_lbAdfNumber.text = Role.Adf.ToString();
			_lbSpdNumber.text = Role.Spd.ToString();
			_lbDexNumber.text = Role.Dex.ToString();
			_lbAglNumber.text = Role.Agl.ToString();
			_lbMovNumber.text = Role.Mov.ToString();
			_lbRngNumber.text = Role.Rng.ToString();
			bool charInfoShowSupAddValue = SingletonBase<PlayerRole>.Instance.CharInfoShowSupAddValue;
			_lbSupAddScoreNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + (Role.GetDummyRoleScroe() - Role.GetRoleScore())) : string.Empty);
			_lbSupAddHpNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddHp) : string.Empty);
			_lbSupAddEpNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddEp) : string.Empty);
			_lbSupAddStrNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddStr) : string.Empty);
			_lbSupAddDefNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddDef) : string.Empty);
			_lbSupAddAtsNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddAts) : string.Empty);
			_lbSupAddAdfNumber.text = ((!(Role.DummySupAddHp == 0 || !charInfoShowSupAddValue)) ? ("+" + Role.DummySupAddAdf) : string.Empty);
		}

		private void UpdateCraftSkill()
		{
			if (Role == null)
			{
				return;
			}
			if (!_craftSkill.isActiveAndEnabled)
			{
				_craftSkill.gameObject.SetGoActive(bActive: false);
			}
			List<int> crafts = Role.crafts;
			List<int> list = new List<int>();
			for (int i = 0; i < crafts.Count; i++)
			{
				int iRowId = crafts[i];
				list.Add(RTDesignUtil.SkillForm.GetRow(iRowId).SkillGroup);
			}
			List<R_DesignFriendshipUnlockRow> list2 = ((!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(Role.RoleGroup)) ? new List<R_DesignFriendshipUnlockRow>() : RTDesignUtil.FriendshipUnlockForm.UnlockLookUp[Role.RoleGroup]);
			List<R_DesignCraftLearningRow> allPossibleCrafts = Role.GetAllPossibleCrafts();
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
				bool learned = num != 0;
				num = ((num == 0) ? allPossibleCrafts[j].Skill : num);
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(num);
				if (_craftSkillObjects.Count == j)
				{
					GameObject gameObject = _craftSkillTable.gameObject.AddChild(_craftSkill.gameObject);
					gameObject.SetGoActive(bActive: true);
					_craftSkillObjects.Add(gameObject);
				}
				CraftInfo component = _craftSkillObjects[j].GetComponent<CraftInfo>();
				component.SetSkill(row, learned, allPossibleCrafts[j], Role);
			}
			_craftSkillTable.repositionNow = true;
		}

		private void UpdateSlider()
		{
			int maxRankId = RTDesignUtil.RoleForm.GetMaxRankId(Role.id);
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(maxRankId);
			R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(row.Id, row2.LvMax);
			roleData.Avatar = new Dictionary<int, int> { 
			{
				Role.AvatarId,
				Role.GetAvatarLevel(Role.AvatarId)
			} };
			roleData.OnConstructRole();
			CalculateSliderValue(_sliderCombat, Role.GetRoleScore(), roleData.GetRoleScore());
			CalculateSliderValue(_sliderHp, Role.Hp, roleData.Hp);
			CalculateSliderValue(_sliderEp, Role.Ep, Role.PotentailMaxEp);
			CalculateSliderValue(_sliderStr, Role.Str, roleData.Str);
			CalculateSliderValue(_sliderDef, Role.Def, roleData.Def);
			CalculateSliderValue(_sliderAts, Role.Ats, roleData.Ats);
			CalculateSliderValue(_sliderAdf, Role.Adf, roleData.Adf);
			CalculateSliderValue(_sliderSpd, Role.Spd, roleData.Spd);
			CalculateSliderValue(_sliderDex, Role.Dex, roleData.Dex);
			CalculateSliderValue(_sliderAgl, Role.Agl, roleData.Agl);
			CalculateSliderValue(_sliderMov, Role.Mov, roleData.Mov);
			CalculateSliderValue(_sliderRng, Role.Rng, roleData.Rng);
		}

		private void CalculateSliderValue(List<UICharSliderAttribute> slider, float nowAttribute, float maxAttribute)
		{
			if (slider == null || slider.Count != 2)
			{
				Log.Warn("Unexpected attribute slider setting detected");
				return;
			}
			slider[0].value = nowAttribute / (float)slider[0].BaseNum;
			slider[1].value = maxAttribute / (float)slider[1].BaseNum;
		}

		private void UpdatePreviewMenu()
		{
			if (_previewMenu != null)
			{
				_previewMenu.SetRole(Role);
			}
		}

		private void UpdateAttributeBonus()
		{
			if (_attrBonus != null)
			{
				_attrBonus.SetRole(Role);
			}
		}
	}
}
