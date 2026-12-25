using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RoleInfoAttributeBonus : MonoBehaviour
	{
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

		public RoleData Role { get; private set; }

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateAttributeBonus();
		}

		private void UpdateAttributeBonus()
		{
			if (Role != null)
			{
				UpdateAttrValue();
				UpdateSlider();
			}
		}

		private void UpdateAttrValue()
		{
			_lbCombatScore.text = Role.GetRoleScore().ToString();
			_lbHpNumber.text = GetAttributeBonusString(2);
			_lbEpNumber.text = GetAttributeBonusString(4);
			_lbStrNumber.text = GetAttributeBonusString(6);
			_lbDefNumber.text = GetAttributeBonusString(7);
			_lbAtsNumber.text = GetAttributeBonusString(8);
			_lbAdfNumber.text = GetAttributeBonusString(9);
			_lbSpdNumber.text = GetAttributeBonusString(10);
			_lbDexNumber.text = GetAttributeBonusString(12);
			_lbAglNumber.text = GetAttributeBonusString(13);
			_lbMovNumber.text = GetAttributeBonusString(11);
			_lbRngNumber.text = GetAttributeBonusString(14);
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
			R_DesignRoleAttributeBonusRuleForm roleAttributeBonusRuleForm = RTDesignUtil.RoleAttributeBonusRuleForm;
			CalculateSliderValue(_sliderCombat, Role.GetRoleScore(), roleData.GetRoleScore());
			CalculateSliderValue(_sliderHp, Role.GetAttrBonusPoint(RoleAttribute.MaxHp), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.MaxHp));
			CalculateSliderValue(_sliderEp, Role.GetAttrBonusPoint(RoleAttribute.MaxEp), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.MaxEp));
			CalculateSliderValue(_sliderStr, Role.GetAttrBonusPoint(RoleAttribute.Str), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Str));
			CalculateSliderValue(_sliderDef, Role.GetAttrBonusPoint(RoleAttribute.Def), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Def));
			CalculateSliderValue(_sliderAts, Role.GetAttrBonusPoint(RoleAttribute.Ats), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Ats));
			CalculateSliderValue(_sliderAdf, Role.GetAttrBonusPoint(RoleAttribute.Adf), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Adf));
			CalculateSliderValue(_sliderSpd, Role.GetAttrBonusPoint(RoleAttribute.Spd), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Spd));
			CalculateSliderValue(_sliderDex, Role.GetAttrBonusPoint(RoleAttribute.Dex), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Dex));
			CalculateSliderValue(_sliderAgl, Role.GetAttrBonusPoint(RoleAttribute.Agl), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Agl));
			CalculateSliderValue(_sliderMov, Role.GetAttrBonusPoint(RoleAttribute.Mov), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Mov));
			CalculateSliderValue(_sliderRng, Role.GetAttrBonusPoint(RoleAttribute.Rng), roleAttributeBonusRuleForm.GetMaxPoint(RoleAttribute.Rng));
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

		private string GetAttributeBonusString(int attrID)
		{
			int attrBonusPoint = Role.GetAttrBonusPoint(attrID);
			int indicateValue = RTDesignUtil.RoleAttributeBonusRuleForm.GetIndicateValue(attrID);
			return $"{attrBonusPoint * indicateValue}(+{attrBonusPoint})";
		}
	}
}
