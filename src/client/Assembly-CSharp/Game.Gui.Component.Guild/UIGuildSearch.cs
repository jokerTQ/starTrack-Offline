using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Player.Guild;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildSearch : MonoBehaviour
	{
		[SerializeField]
		private UIAreaMenu _areaMenu;

		[SerializeField]
		private BRInput m_InputSearch;

		[SerializeField]
		private UIButton m_BtnSearch;

		[SerializeField]
		private UIGuildInformation m_UIGuildInfo;

		[SerializeField]
		private UIGuildSearchItem[] m_SearchItems;

		[SerializeField]
		private UIGuildPageSwitch m_PageSwitch;

		private void Awake()
		{
			EventDelegate.Add(m_InputSearch.onSubmit, onSubmit_Search);
			EventDelegate.Add(m_BtnSearch.onClick, onClick_Search);
			m_PageSwitch.CB_PageRefresh = Refresh;
			for (int i = 0; i < m_SearchItems.Length; i++)
			{
				UIEventListener.Get(m_SearchItems[i].gameObject).onClick = onClick_LookInfo;
			}
		}

		public void Init()
		{
			m_InputSearch.label.text = "-";
			m_InputSearch.value = string.Empty;
			m_InputSearch.SaveValue();
			_areaMenu.AreaID = 0;
			SingletonBase<PlayerGuild>.Instance.RequestSearch(string.Empty, 0u);
		}

		public void Refresh()
		{
			int num = m_SearchItems.Length;
			int num2 = m_PageSwitch.CurrPage * num;
			int count = SingletonBase<PlayerGuild>.Instance.SearchGuilds.Count;
			int num3 = 0;
			m_PageSwitch.Setting(num, count);
			for (int i = 0; i < m_SearchItems.Length; i++)
			{
				num3 = num2 + i;
				if (num3 >= count)
				{
					m_SearchItems[i].SetActive(active: false);
					continue;
				}
				m_SearchItems[i].Init(SingletonBase<PlayerGuild>.Instance.ApplyGuildUID, SingletonBase<PlayerGuild>.Instance.SearchGuilds[num3]);
				m_SearchItems[i].SetActive(active: true);
			}
			if (count > 1 || m_InputSearch.value.Equals(string.Empty))
			{
				return;
			}
			if (count == 1)
			{
				if (SingletonBase<PlayerGuild>.Instance.gStatus != GuildStatus.apply)
				{
					return;
				}
				string text = m_InputSearch.value.ToUpper();
				if (text.Equals(SingletonBase<PlayerGuild>.Instance.SearchGuilds[0].Name))
				{
					return;
				}
			}
			BR.GSceneMgr.ShowConfirmMsg(2001227, null, UnitSettingOption.TextFormatParam(m_InputSearch.value));
		}

		public void CB_Search()
		{
			m_PageSwitch.SetPage(0);
		}

		private void onSubmit_Search()
		{
			if (m_InputSearch.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(m_InputSearch.ErrorCode, null, UnitSettingOption.TextFormatParam(m_InputSearch.mResidue));
			}
			else
			{
				string text = m_InputSearch.value.Replace(" ", string.Empty);
				m_InputSearch.label.text = text;
				m_InputSearch.value = text;
				m_InputSearch.SaveValue();
				SingletonBase<PlayerGuild>.Instance.RequestSearch(m_InputSearch.value, (uint)_areaMenu.AreaID);
			}
		}

		private void onClick_Search()
		{
			m_InputSearch.Submit();
		}

		private void onClick_LookInfo(GameObject go)
		{
			UIGuildSearchItem component = go.GetComponent<UIGuildSearchItem>();
			if (component == null)
			{
				m_UIGuildInfo.InfoError();
				return;
			}
			int num = m_PageSwitch.CurrPage * m_SearchItems.Length;
			int index = Array.IndexOf(m_SearchItems, component) + num;
			m_UIGuildInfo.Init(SingletonBase<PlayerGuild>.Instance.SearchGuilds[index]);
		}
	}
}
