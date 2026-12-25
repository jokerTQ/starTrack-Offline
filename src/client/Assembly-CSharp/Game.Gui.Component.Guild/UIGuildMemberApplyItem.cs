using Game.Common;
using Game.Core.Common;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildMemberApplyItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_PlayerName;

		[SerializeField]
		private UILabel m_PSNID;

		[SerializeField]
		private UILabel m_PlayerLV;

		[SerializeField]
		private GameObject m_BtnApply;

		[SerializeField]
		private GameObject m_BtnRefuse;

		private GuildMember mPersonalData;

		public void Init(GuildMember data, bool LOA)
		{
			if (data == null)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			mPersonalData = data;
			m_PlayerName.text = data.Name;
			m_PSNID.text = CommonUtil.PName((int)data.PType, data.PID);
			m_PlayerLV.text = data.ALV.ToString();
			m_BtnApply.SetGoActive(LOA);
			m_BtnRefuse.SetGoActive(LOA);
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}

		private void onClick_Apply(GameObject go)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(mPersonalData.Name);
			UnitSettingOption unitSettingOption2 = UnitSettingOption.ParamInt(1);
			BR.GSceneMgr.ShowConfirmCacelMsg(2001260, determined_check, null, unitSettingOption, unitSettingOption2);
		}

		private void onClick_Refuse(GameObject go)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(mPersonalData.Name);
			UnitSettingOption unitSettingOption2 = UnitSettingOption.ParamInt(default(int));
			BR.GSceneMgr.ShowConfirmCacelMsg(2001261, determined_check, null, unitSettingOption, unitSettingOption2);
		}

		private void determined_check(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "int_param") as ParamUnitSettingOption<int>;
			int agree = paramUnitSettingOption.paramLists[0];
			SingletonBase<PlayerGuild>.Instance.RequestServerCheck((uint)agree, mPersonalData.UID);
		}

		private void Awake()
		{
			UIEventListener.Get(m_BtnApply).onClick = onClick_Apply;
			UIEventListener.Get(m_BtnRefuse).onClick = onClick_Refuse;
		}
	}
}
