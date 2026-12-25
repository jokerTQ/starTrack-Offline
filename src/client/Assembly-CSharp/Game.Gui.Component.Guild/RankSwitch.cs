using System;
using Game.Common;
using Game.Core.Common;
using Game.Player.General;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	[Serializable]
	internal class RankSwitch
	{
		private const string LOADING_LOCK_KEY = "UIGuildMemberMgr";

		[SerializeField]
		private GameObject m_UIPanel;

		[SerializeField]
		private GameObject[] m_BtnRank;

		[SerializeField]
		private UILabel[] _titlelabel;

		[SerializeField]
		private UIGrid m_UIgrid;

		private string currUID;

		public void Init()
		{
			for (int i = 0; i < m_BtnRank.Length; i++)
			{
				UIEventListener.Get(m_BtnRank[i]).onClick = onClick_Rank;
				if (i < m_BtnRank.Length - 1)
				{
					_titlelabel[i].text = SingletonBase<PlayerGuild>.Instance.GetMemberRankLabel(i + 1);
				}
			}
		}

		public void SetMemberData(string uid)
		{
			if (!SingletonBase<PlayerGuild>.Instance.MyGuild.Members.ContainsKey(uid))
			{
				SetActive(active: false);
				return;
			}
			currUID = uid;
			if (check_ActiveItems())
			{
				m_UIgrid.Reposition();
				SetActive(active: true);
			}
			else
			{
				SetActive(active: false);
			}
		}

		public void SetActive(bool active)
		{
			m_UIPanel.SetGoActive(active);
		}

		private bool check_ActiveItems()
		{
			int num = m_BtnRank.Length;
			string uid = SingletonBase<PlayerGeneral>.Instance.Uid;
			bool[] array = new bool[num];
			switch (SingletonBase<PlayerGuild>.Instance.MyGuild.Members[uid].Rank)
			{
			case GuildRank.President:
			{
				for (int i = 0; i < num; i++)
				{
					array[i] = true;
				}
				break;
			}
			case GuildRank.VicePresident:
				array[num - 1] = true;
				break;
			default:
				return false;
			}
			for (int j = 0; j < num; j++)
			{
				m_BtnRank[j].SetGoActive(array[j]);
			}
			return true;
		}

		private void setBtnHover(GuildRank rank)
		{
			int num = 0;
			switch (rank)
			{
			case GuildRank.President:
				num = 0;
				break;
			case GuildRank.VicePresident:
				num = 1;
				break;
			case GuildRank.Elder:
				num = 2;
				break;
			case GuildRank.Officer:
				num = 3;
				break;
			case GuildRank.Elite:
				num = 4;
				break;
			case GuildRank.Ordinary:
				num = 5;
				break;
			}
			m_BtnRank[num].GetComponent<UIButton>().SetState(UIButtonColor.State.Hover, immediate: true);
		}

		private void kickSomeOne(UnitSettingOption[] option)
		{
			SingletonBase<PlayerGuild>.Instance.RequestKick(currUID);
			BR.GPanelMgr.RegPureNeedShow("UIGuildMemberMgr");
		}

		private void setNewRank(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "int_param") as ParamUnitSettingOption<int>;
			GuildRank rank;
			switch (paramUnitSettingOption.paramLists[0])
			{
			default:
				return;
			case 0:
				rank = GuildRank.President;
				break;
			case 1:
				rank = GuildRank.VicePresident;
				break;
			case 2:
				rank = GuildRank.Elder;
				break;
			case 3:
				rank = GuildRank.Officer;
				break;
			case 4:
				rank = GuildRank.Elite;
				break;
			case 5:
				rank = GuildRank.Ordinary;
				break;
			}
			SingletonBase<PlayerGuild>.Instance.RequestServerSetRank((uint)rank, currUID);
			BR.GPanelMgr.RegPureNeedShow("UIGuildMemberMgr");
		}

		private void onClick_Rank(GameObject go)
		{
			int num = Array.IndexOf(m_BtnRank, go);
			int num2 = m_BtnRank.Length - 1;
			UnitSettingOption unitSettingOption = null;
			GuildMember guildMember = SingletonBase<PlayerGuild>.Instance.MyGuild.Members[currUID];
			if (SingletonBase<PlayerGeneral>.Instance.Uid == currUID)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001257, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (SingletonBase<PlayerGuild>.Instance.SelfGuildRank <= guildMember.Rank)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001263, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (num == num2)
			{
				unitSettingOption = UnitSettingOption.TextFormatParam(guildMember.Name);
				BR.GSceneMgr.ShowConfirmCacelMsg(2001259, kickSomeOne, null, unitSettingOption);
			}
			else
			{
				string memberRankLabel = SingletonBase<PlayerGuild>.Instance.GetMemberRankLabel(num + 1);
				unitSettingOption = UnitSettingOption.TextFormatParam(guildMember.Name, memberRankLabel);
				UnitSettingOption unitSettingOption2 = UnitSettingOption.ParamInt(num);
				BR.GSceneMgr.ShowConfirmCacelMsg(2001258, setNewRank, null, unitSettingOption, unitSettingOption2);
			}
			SetActive(active: false);
		}
	}
}
