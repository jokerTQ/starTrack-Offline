using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.SelectMenu;
using Game.Player.Role;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu.Skill
{
	public class UISkillButton : UISelectButton
	{
		private const int Migic = 200003809;

		[SerializeField]
		private UILabel _expend;

		[SerializeField]
		private UISprite _hightLight;

		public SkillInfo SkillInfo { get; private set; }

		public BattleUnit Unit { get; private set; }

		public void SetSkillInfo(SkillInfo info)
		{
			SkillInfo = info;
			if (Unit != null)
			{
				RoleData data = Unit.Property.Data;
				StarPlateData starPlateData = SingletonBase<PlayerStarPlate>.Instance.SafeGetStarPlateData(data);
				List<LevelSkillData> maxLvLevelSkillDataList = starPlateData.GetMaxLvLevelSkillDataList(data);
				_isStarPlateBuff = false;
				for (int i = 0; i < maxLvLevelSkillDataList.Count; i++)
				{
					LevelSkillData levelSkillData = maxLvLevelSkillDataList[i];
					if (levelSkillData.skillGroup == SkillInfo.SkillGroup)
					{
						_isStarPlateBuff = true;
						SkillInfo.SetStarPlateBuff(levelSkillData);
						break;
					}
				}
			}
			_icon.spriteName = SkillInfo.Icon;
			_name.text = SkillInfo.Name;
			_expend.text = GetExpendToString(SkillInfo);
			_num.text = GetCostToString(SkillInfo);
		}

		public void SetBattleUnit(BattleUnit unit)
		{
			Unit = unit;
		}

		public void SetHightLight(bool isShow)
		{
			if ((bool)_hightLight)
			{
				_hightLight.enabled = isShow;
			}
		}

		protected override void OnActivate(bool bAct)
		{
			if (bAct)
			{
				_expend.color = base.Color;
			}
		}

		protected override void OnDestroy()
		{
			SkillInfo = null;
			Unit = null;
			base.OnDestroy();
		}

		private string GetExpendToString(SkillInfo info)
		{
			if (info.Expend == EnExpend.None || info.Expend == EnExpend.HP)
			{
				return string.Empty;
			}
			if (info.Expend == EnExpend.EP)
			{
				return CommonUtil.GetText(200003809);
			}
			return info.Expend.ToString();
		}

		private string GetCostToString(SkillInfo info)
		{
			if (info.Expend == EnExpend.None || info.Expend == EnExpend.HP)
			{
				return string.Empty;
			}
			if (info.SubType != EnSubType.SCraft)
			{
				return info.Cost.ToString();
			}
			return (!(Unit.Property.Cp < 100f)) ? Unit.Property.Cp.ToString() : "100";
		}
	}
}
