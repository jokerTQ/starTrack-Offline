using System;
using Game.Core.Common;
using Game.Core.Gui;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildFactoryTechList : MonoBehaviour
	{
		[SerializeField]
		private UIGuildPageSwitch m_PageSwitch;

		[SerializeField]
		private UIGuildFactoryTechItem[] m_TechItems;

		private int totalCount;

		private int currItemIndex;

		private Action refreshTechInfo;

		public Func<int, UIGuildFactoryTechItem, bool> SettingTechItem;

		public int CurrDataIndex => currItemIndex + m_PageSwitch.CurrPage * m_TechItems.Length;

		public Action OnSwitchPage
		{
			set
			{
				m_PageSwitch.CB_PageRefresh = value;
			}
		}

		public void Init(int dataCount, Action onClickItem)
		{
			totalCount = dataCount;
			refreshTechInfo = onClickItem;
			currItemIndex = 0;
			UIToggle component = m_TechItems[currItemIndex].gameObject.GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: true);
			}
			m_PageSwitch.Setting(m_TechItems.Length, totalCount);
			m_PageSwitch.SetPage(0);
		}

		public void Refresh()
		{
			int num = m_PageSwitch.CurrPage * m_TechItems.Length;
			for (int i = 0; i < m_TechItems.Length; i++)
			{
				if (num < totalCount)
				{
					if (SettingTechItem(num, m_TechItems[i]))
					{
						m_TechItems[i].SetActive(active: true);
					}
					else
					{
						i--;
					}
				}
				else
				{
					m_TechItems[i].SetActive(active: false);
				}
				num++;
			}
		}

		private void onClick_TechItem(GameObject go)
		{
			UIGuildFactoryTechItem component = go.GetComponent<UIGuildFactoryTechItem>();
			currItemIndex = Array.IndexOf(m_TechItems, component);
			refreshTechInfo();
		}

		private void Awake()
		{
			for (int i = 0; i < m_TechItems.Length; i++)
			{
				UIEventListener.Get(m_TechItems[i].gameObject).onClick = onClick_TechItem;
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Down, m_PageSwitch.DoBackwardPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Up, m_PageSwitch.DoForwardPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}
	}
}
