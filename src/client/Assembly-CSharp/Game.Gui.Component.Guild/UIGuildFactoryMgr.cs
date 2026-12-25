using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildFactoryMgr : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_TxtSkillName;

		[SerializeField]
		private UILabel m_TxtSkillDescription;

		[SerializeField]
		private GameObject m_BtnDevelop;

		[SerializeField]
		private UIGuildLevelUpgrade m_SkillUpgrade;

		[SerializeField]
		private UIGuildInvestmentMgr m_InvestMgr;

		[SerializeField]
		private UIGuildFactoryTechList m_TechList;

		[SerializeField]
		private UIGuildFactorySkill m_SkillFactory;

		[SerializeField]
		private UIGuildFactoryEquip m_EquipFactory;

		private BuildType currBuildType;

		private List<int> keyResource;

		private InvestType currInvestType;

		private Dictionary<int, GuildBuild> dicTechResource;

		private GuildFactoryConsoleBase m_FactoryConsole;

		private TechItemInfo techInfo;

		private BuildInfo buildInfo;

		public void Init(InvestType type, BuildType buildType = BuildType.Skill)
		{
			currInvestType = type;
			currBuildType = buildType;
			dicTechResource = SingletonBase<PlayerGuild>.Instance.GetBuildsByType(currBuildType);
			if (currInvestType == InvestType.Sepith)
			{
				init_FACTORY_SKILL();
			}
			else
			{
				init_FACTORY_EQUAL();
			}
		}

		public void Refresh()
		{
			m_TechList.Refresh();
			m_FactoryConsole.Refresh();
			RefreshSkill();
			m_InvestMgr.Refresh(buildInfo.nowXP, buildInfo.needXP);
		}

		private void Reset()
		{
			m_SkillFactory.gameObject.SetGoActive(bActive: false);
			m_EquipFactory.gameObject.SetGoActive(bActive: false);
		}

		private void init_FACTORY_SKILL()
		{
			keyResource = RTDesignUtil.GuildForm.BuildKeys;
			m_FactoryConsole = m_SkillFactory;
			m_FactoryConsole.Init();
			m_TechList.OnSwitchPage = OnSwitchPage;
			m_TechList.SettingTechItem = SettingSkillData;
			m_TechList.Init(keyResource.Count, RefreshSkill);
			m_SkillUpgrade.Init(SetSepithRate);
		}

		private void init_FACTORY_EQUAL()
		{
			if (currBuildType == BuildType.Weapon)
			{
				keyResource = RTDesignUtil.GuildBuildEquipForm.BuildWeaponKeys;
			}
			else if (currBuildType == BuildType.Armor)
			{
				keyResource = RTDesignUtil.GuildBuildEquipForm.BuildArmorKeys;
			}
			else
			{
				if (currBuildType != BuildType.Quartz)
				{
					return;
				}
				keyResource = RTDesignUtil.GuildBuildEquipForm.BuildQuartzKeys;
			}
			m_FactoryConsole = m_EquipFactory;
			m_FactoryConsole.Init();
			m_TechList.OnSwitchPage = OnSwitchPage;
			m_TechList.SettingTechItem = SettingEqualData;
			m_TechList.Init(keyResource.Count, RefreshSkill);
			m_SkillUpgrade.Init(SetSepithRate);
		}

		private void SetSepithRate()
		{
			string title = string.Format(CommonUtil.GetText(2001223), CommonUtil.GetText(buildInfo.nameID));
			m_InvestMgr.Init(buildInfo.nowXP, buildInfo.needXP, title, BuildUpgradeCB);
			m_InvestMgr.SetItem(currInvestType, buildInfo.itemToXP);
		}

		private void BuildUpgradeCB(List<uint> donate)
		{
			donate.Insert(0, buildInfo.group);
			donate.Insert(0, (uint)currBuildType);
			SingletonBase<PlayerGuild>.Instance.RequestServerDonate(donate);
		}

		private void OnSwitchPage()
		{
			m_TechList.Refresh();
			RefreshSkill();
		}

		private void RefreshSkill()
		{
			if (m_TechList.CurrDataIndex >= keyResource.Count)
			{
				SetDefaultValue();
				return;
			}
			int key = keyResource[m_TechList.CurrDataIndex];
			if (!dicTechResource.ContainsKey(key))
			{
				SetDefaultValue();
				return;
			}
			GuildBuild guildBuild = dicTechResource[key];
			m_FactoryConsole.SettingInfo(key, guildBuild, ref buildInfo);
			m_TxtSkillName.text = CommonUtil.GetText(buildInfo.nameID);
			m_TxtSkillDescription.text = buildInfo.description;
			m_SkillUpgrade.Update((int)guildBuild.level, (int)guildBuild.xp, buildInfo.needXP);
			if (SingletonBase<PlayerGuild>.Instance.MyGuild.Level >= buildInfo.lockLV)
			{
				m_BtnDevelop.SetGoActive(bActive: true);
			}
			else
			{
				m_BtnDevelop.SetGoActive(bActive: false);
			}
		}

		private void SetDefaultValue()
		{
			m_TxtSkillName.text = "-";
			m_TxtSkillDescription.text = string.Empty;
			m_BtnDevelop.SetGoActive(bActive: false);
			m_FactoryConsole.SetDefaultValue();
		}

		private bool SettingSkillData(int index, UIGuildFactoryTechItem item)
		{
			int key = keyResource[index];
			bool flag = dicTechResource.ContainsKey(key);
			if (flag)
			{
				Dictionary<int, R_DesignGuildRow> dictionary = RTDesignUtil.GuildForm.BuildMap[key];
				int level = (int)dicTechResource[key].level;
				R_DesignGuildRow r_DesignGuildRow = ((!dictionary.ContainsKey(level)) ? dictionary[1] : dictionary[level]);
				techInfo.key = key;
				techInfo.icon = r_DesignGuildRow.icon;
				techInfo.nameID = r_DesignGuildRow.nameID;
				techInfo.lockLV = r_DesignGuildRow.lockLV;
				item.Init(isSkill: true, techInfo, dicTechResource[key]);
			}
			return flag;
		}

		private bool SettingEqualData(int index, UIGuildFactoryTechItem item)
		{
			int key = keyResource[index];
			bool flag = dicTechResource.ContainsKey(key);
			if (flag)
			{
				Dictionary<int, R_DesignGuildBuildEquipRow> dictionary = RTDesignUtil.GuildBuildEquipForm.BuildEquipMap[key];
				int level = (int)dicTechResource[key].level;
				R_DesignGuildBuildEquipRow r_DesignGuildBuildEquipRow = ((!dictionary.ContainsKey(level)) ? dictionary[1] : dictionary[level]);
				techInfo.key = key;
				techInfo.icon = r_DesignGuildBuildEquipRow.icon;
				techInfo.nameID = r_DesignGuildBuildEquipRow.nameID;
				techInfo.lockLV = r_DesignGuildBuildEquipRow.lockLV;
				item.Init(isSkill: false, techInfo, dicTechResource[key]);
			}
			return flag;
		}
	}
}
