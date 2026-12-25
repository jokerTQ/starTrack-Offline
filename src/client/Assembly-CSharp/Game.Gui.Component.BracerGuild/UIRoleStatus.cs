using System;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIRoleStatus : MonoBehaviour
	{
		[Serializable]
		public class ExploratorySkillInfo
		{
			public UISprite Icon;

			public UILabel Name;

			public UILabel Level;
		}

		private const int _ES_EMPTY_DESC = 1080;

		[SerializeField]
		private UILabel _lbCharName;

		[SerializeField]
		private UIAttributeBar _bcLvNumber;

		[SerializeField]
		private UIAttributeBar _bcHpNumber;

		[SerializeField]
		private UIAttributeBar _bcEpNumber;

		[SerializeField]
		private UIAttributeBar _bcCpNumber;

		[SerializeField]
		private UIExpBar _expBar;

		[SerializeField]
		private UILabel _lbLuck;

		[SerializeField]
		private UISprite _spRarity;

		[SerializeField]
		private ExploratorySkillInfo[] _esSkill = new ExploratorySkillInfo[5];

		private RoleData _role;

		public void SetRole(RoleData role)
		{
			if (_role == role)
			{
				return;
			}
			_role = role;
			if (_role == null)
			{
				ClearAttribute();
				ClearAllESkill();
				return;
			}
			RoleData role2 = SingletonBase<PlayerRole>.Instance.GetRole(_role.uid);
			if (role2 == null)
			{
				Log.Warn("Invalid role data with uid {0}", _role.uid);
				ClearAttribute();
				ClearAllESkill();
			}
			else
			{
				UpdateAttribute();
				UpdateSkill();
			}
		}

		private void UpdateAttribute()
		{
			_lbCharName.text = _role.Name;
			Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(_role.uid);
			_bcLvNumber.UpdateSetValue(_role.level, level.LvMax);
			_bcHpNumber.UpdateSetValue(_role.Hp, _role.MaxHp);
			_bcEpNumber.UpdateSetValue(_role.Ep, _role.MaxEp);
			_bcCpNumber.UpdateSetValue(_role.Cp, _role.MaxCp);
			_expBar.SetBaseLevel(level);
			_lbLuck.text = Convert.ToString(_role.luck);
			_spRarity.gameObject.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(60 + _role.Rarity, _spRarity);
		}

		private void UpdateSkill()
		{
			for (int i = 0; i < _esSkill.Length; i++)
			{
				if (i < _role.sskill.Length)
				{
					int num = _role.sskill[i][0];
					if (RTDesignUtil.ExploratorySkillForm.HasRow(num))
					{
						R_DesignExploratorySkillRow row = RTDesignUtil.ExploratorySkillForm.GetRow(num);
						if (row.Icon != 0)
						{
							AtlasUtil.LoadAtlas(row.Icon, _esSkill[i].Icon);
						}
						else
						{
							_esSkill[i].Icon.spriteName = string.Empty;
						}
						_esSkill[i].Name.text = RTDesignUtil.TextForm.GetText(row.Name);
						_esSkill[i].Level.text = $"{_role.sskill[i][1]}/{row.MaxChance}";
					}
					else if (num == 0)
					{
						_esSkill[i].Icon.spriteName = string.Empty;
						_esSkill[i].Name.text = RTDesignUtil.TextForm.GetText(1080);
						_esSkill[i].Level.text = string.Empty;
					}
					else
					{
						Log.Warn("Unknown Exploratory Skill ID {0}", num);
					}
				}
				else
				{
					ClearESkill(_esSkill[i]);
				}
			}
		}

		private void ClearAttribute()
		{
			_lbCharName.text = "---";
			_bcLvNumber.UpdateSetValue(0, 1);
			_bcHpNumber.UpdateSetValue(0, 1);
			_bcEpNumber.UpdateSetValue(0, 1);
			_bcCpNumber.UpdateSetValue(0, 1);
			_expBar.SetBaseLevel(null);
			_lbLuck.text = "-";
			_spRarity.gameObject.SetGoActive(bActive: false);
		}

		private void ClearAllESkill()
		{
			for (int i = 0; i < _esSkill.Length; i++)
			{
				ClearESkill(_esSkill[i]);
			}
		}

		private void ClearESkill(ExploratorySkillInfo eSkill)
		{
			eSkill.Icon.spriteName = string.Empty;
			eSkill.Name.text = string.Empty;
			eSkill.Level.text = string.Empty;
		}
	}
}
