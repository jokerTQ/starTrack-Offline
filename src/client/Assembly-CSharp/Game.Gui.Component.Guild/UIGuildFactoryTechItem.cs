using Game.Common;
using Game.Core.Common;
using Game.Player.Guild;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildFactoryTechItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite m_SkillIcon;

		[SerializeField]
		private UILabel m_SkillLevel;

		[SerializeField]
		private UILabel m_SkillName;

		[SerializeField]
		private UILabel m_TxtTurnOn;

		[SerializeField]
		private UILabel m_TxtDev;

		[SerializeField]
		private UILabel m_TxtDevRule;

		private int mKey;

		private GuildBuild mBuild;

		public int Key => mKey;

		public GuildBuild Build => mBuild;

		public void Init(bool isSkill, TechItemInfo info, GuildBuild build)
		{
			mKey = info.key;
			mBuild = build;
			AtlasUtil.LoadAtlas(int.Parse(info.icon), m_SkillIcon);
			m_SkillName.text = CommonUtil.GetText(info.nameID);
			if (mBuild.level == 0)
			{
				m_SkillLevel.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				m_SkillLevel.text = string.Format(CommonUtil.GetText(2001203), mBuild.level);
				m_SkillLevel.gameObject.SetGoActive(bActive: true);
			}
			bool flag = SingletonBase<PlayerGuild>.Instance.MyGuild.Level >= info.lockLV;
			if (!flag)
			{
				m_TxtDevRule.text = string.Format(CommonUtil.GetText(2001208), info.lockLV);
				m_TxtDev.gameObject.SetGoActive(flag);
				m_TxtDevRule.gameObject.SetGoActive(!flag);
			}
			else
			{
				m_TxtDev.gameObject.SetGoActive(bActive: false);
				m_TxtDevRule.gameObject.SetGoActive(bActive: false);
				m_TxtTurnOn.gameObject.SetGoActive(mBuild.active);
			}
			if (isSkill)
			{
				m_TxtTurnOn.gameObject.SetGoActive(flag & mBuild.active);
			}
			else
			{
				m_TxtTurnOn.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}
	}
}
