using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UINewCharInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel _roleName;

		[SerializeField]
		private List<UICharSliderAttribute> _hpSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _strSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _defSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _atsSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _adfSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _spdSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _dexSlider;

		[SerializeField]
		private List<UICharSliderAttribute> _aglSlider;

		[SerializeField]
		private List<UILabel> _searchSkill;

		[SerializeField]
		private UISprite _bg;

		[SerializeField]
		private UISprite _bgStat;

		[SerializeField]
		private UISprite _bgSkill;

		[SerializeField]
		private List<string> _bgs;

		[SerializeField]
		private List<UISprite> _bgStats;

		public void UpdateStatus(RoleData role)
		{
			int maxRankId = RTDesignUtil.RoleForm.GetMaxRankId(role.id);
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(maxRankId);
			R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(row.Id, row2.LvMax);
			_roleName.text = role.Name;
			CalculateSliderValue(_hpSlider, role.Hp, roleData.Hp);
			CalculateSliderValue(_strSlider, role.Str, roleData.Str);
			CalculateSliderValue(_defSlider, role.Def, roleData.Def);
			CalculateSliderValue(_atsSlider, role.Ats, roleData.Ats);
			CalculateSliderValue(_adfSlider, role.Adf, roleData.Adf);
			CalculateSliderValue(_spdSlider, role.Spd, roleData.Spd);
			CalculateSliderValue(_dexSlider, role.Dex, roleData.Dex);
			CalculateSliderValue(_aglSlider, role.Agl, roleData.Agl);
			for (int i = 0; i < _searchSkill.Count; i++)
			{
				if (i < role.sskill.Length)
				{
					int iRowId = role.sskill[i][0];
					R_DesignExploratorySkillRow row3 = RTDesignUtil.ExploratorySkillForm.GetRow(iRowId);
					_searchSkill[i].gameObject.SetGoActive(bActive: true);
					_searchSkill[i].text = RTDesignUtil.TextForm.GetText(row3.Name);
				}
				else
				{
					_searchSkill[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		public void SetBg(int idx)
		{
			if (_bgs[idx] != null)
			{
				_bg.spriteName = _bgs[idx];
			}
			if (_bgStats[idx] != null)
			{
				_bgStat.spriteName = _bgStats[idx].spriteName;
				_bgStat.color = _bgStats[idx].color;
				_bgSkill.spriteName = _bgStats[idx].spriteName;
				_bgSkill.color = _bgStats[idx].color;
			}
		}

		private void CalculateSliderValue(List<UICharSliderAttribute> slider, float nowAttribute, float maxAttribute)
		{
			slider[0].value = nowAttribute / (float)slider[0].BaseNum;
			slider[1].value = maxAttribute / (float)slider[1].BaseNum;
		}
	}
}
