using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Guild;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildFactorySkill : MonoBehaviour, GuildFactoryConsoleBase
	{
		[SerializeField]
		private UILabel m_TxtRatio;

		[SerializeField]
		private UILabel m_TxtName;

		[SerializeField]
		private UILabel m_TxtSkillCount;

		[SerializeField]
		private GameObject m_BtnTurnOn;

		[SerializeField]
		private GameObject m_BtnTurnOff;

		[SerializeField]
		private GameObject m_SpriteGrid;

		private UISprite[] _spriteIcons;

		private int buildKey;

		private int buildNameID;

		private int totalActiveSkill;

		public void Init()
		{
			base.gameObject.SetGoActive(bActive: true);
			Refresh();
		}

		public void Refresh()
		{
			int num = 0;
			foreach (KeyValuePair<int, GuildBuild> build in SingletonBase<PlayerGuild>.Instance.MyGuild.builds)
			{
				if (build.Value.active)
				{
					num++;
				}
			}
			int level = (int)SingletonBase<PlayerGuild>.Instance.MyGuild.builds[1].level;
			totalActiveSkill = num;
			m_TxtSkillCount.text = $"{totalActiveSkill}/{(RTDesignUtil.GuildForm.BuildMap.ContainsKey(1) ? RTDesignUtil.GuildForm.BuildMap[1][level].param : 0)}";
		}

		public void SettingInfo(int key, GuildBuild build, ref BuildInfo info)
		{
			Dictionary<int, R_DesignGuildRow> dictionary = RTDesignUtil.GuildForm.BuildMap[key];
			R_DesignGuildRow r_DesignGuildRow = ((!dictionary.ContainsKey((int)build.level)) ? dictionary[1] : dictionary[(int)build.level]);
			buildKey = key;
			buildNameID = r_DesignGuildRow.nameID;
			info.nameID = r_DesignGuildRow.nameID;
			info.group = (uint)r_DesignGuildRow.group;
			info.lockLV = r_DesignGuildRow.lockLV;
			info.nowXP = (int)build.xp;
			info.needXP = r_DesignGuildRow.needXP;
			info.itemToXP = r_DesignGuildRow.CurrencyToXP;
			string skillNote = RTDesignUtil.SkillForm.GetSkillNote1(r_DesignGuildRow.skillID);
			if (string.IsNullOrEmpty(skillNote))
			{
				info.description = "NONE";
			}
			else
			{
				string skillNote2 = RTDesignUtil.SkillForm.GetSkillNote2(r_DesignGuildRow.skillID, bAllowZero: false);
				info.description = $"{skillNote}\n{skillNote2}";
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			using (Dictionary<int, int[]>.Enumerator enumerator = r_DesignGuildRow.CurrencyToXP.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					stringBuilder.Append(CommonUtil.GetCurrencyTextString((CurrencyType)enumerator.Current.Key)).AppendLine();
					stringBuilder2.AppendFormat(CommonUtil.GetText(2001211), enumerator.Current.Value[1]).AppendLine();
					if (num < _spriteIcons.Length)
					{
						AtlasUtil.LoadAtlas(ItemIcon.GetIconID(enumerator.Current.Key), _spriteIcons[num]);
					}
					num++;
				}
			}
			m_TxtRatio.text = stringBuilder2.ToString();
			m_TxtName.text = stringBuilder.ToString();
			for (int i = 0; i < _spriteIcons.Length; i++)
			{
				if (i < r_DesignGuildRow.CurrencyToXP.Count)
				{
					_spriteIcons[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_spriteIcons[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (SingletonBase<PlayerGuild>.Instance.MyGuild.Level >= r_DesignGuildRow.lockLV)
			{
				bool flag = build.active;
				m_BtnTurnOn.SetGoActive(!flag);
				m_BtnTurnOff.SetGoActive(flag);
			}
			else
			{
				m_BtnTurnOn.SetGoActive(bActive: false);
				m_BtnTurnOff.SetGoActive(bActive: false);
			}
			UIEventListener.Get(m_BtnTurnOn).onClick = onClick_SkillTurnOn;
			UIEventListener.Get(m_BtnTurnOff).onClick = onClick_SkillTurnOff;
		}

		public void SetDefaultValue()
		{
			m_TxtRatio.text = string.Empty;
			for (int i = 0; i < 7; i++)
			{
				m_TxtRatio.text += "0\n";
			}
			m_BtnTurnOn.SetGoActive(bActive: false);
			m_BtnTurnOff.SetGoActive(bActive: false);
		}

		private void settingSkill(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "int_param") as ParamUnitSettingOption<int>;
			int num = RTDesignUtil.GuildForm.BuildKeys.IndexOf(buildKey);
			if (num >= 0)
			{
				SingletonBase<PlayerGuild>.Instance.RequestServerBuildSet((uint)RTDesignUtil.GuildForm.BuildKeys[num], (uint)paramUnitSettingOption.paramLists[0]);
			}
		}

		private void onClick_SkillTurnOn(GameObject go)
		{
			int level = (int)SingletonBase<PlayerGuild>.Instance.MyGuild.builds[1].level;
			int param = RTDesignUtil.GuildForm.BuildMap[1][level].param;
			if (totalActiveSkill >= param)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001226, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(CommonUtil.GetText(buildNameID));
			UnitSettingOption unitSettingOption2 = UnitSettingOption.ParamInt(1);
			BR.GSceneMgr.ShowConfirmCacelMsg(2001224, settingSkill, null, unitSettingOption, unitSettingOption2);
		}

		private void onClick_SkillTurnOff(GameObject go)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(CommonUtil.GetText(buildNameID));
			UnitSettingOption unitSettingOption2 = UnitSettingOption.ParamInt(default(int));
			BR.GSceneMgr.ShowConfirmCacelMsg(2001225, settingSkill, null, unitSettingOption, unitSettingOption2);
		}

		private void Awake()
		{
			if (m_SpriteGrid != null)
			{
				_spriteIcons = m_SpriteGrid.GetComponentsInChildren<UISprite>();
			}
		}
	}
}
