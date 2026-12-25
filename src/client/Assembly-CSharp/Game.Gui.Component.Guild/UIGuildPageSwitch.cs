using System;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildPageSwitch : MonoBehaviour
	{
		[SerializeField]
		private bool CycleStyle;

		[SerializeField]
		private UILabel m_TxtPage;

		[SerializeField]
		private GameObject m_BtnForward;

		[SerializeField]
		private GameObject m_BtnBackward;

		private int pageCurr;

		private int pageTotal;

		private Action funcRefresh;

		public int CurrPage
		{
			get
			{
				if (pageCurr >= pageTotal)
				{
					pageCurr = 0;
				}
				return pageCurr;
			}
			set
			{
				pageCurr = value;
			}
		}

		public int TotalPage => pageTotal;

		public Action CB_PageRefresh
		{
			set
			{
				funcRefresh = value;
			}
		}

		public void Setting(int items, int total)
		{
			int num = total + (items - 1);
			num = Math.Max(num / items, 1);
			pageTotal = num;
		}

		public void SetPage(int now)
		{
			pageCurr = now;
			Refresh_Page();
		}

		public void Refresh_Page()
		{
			if (funcRefresh != null)
			{
				if (pageCurr >= pageTotal)
				{
					pageCurr = Math.Max(pageTotal - 1, 0);
				}
				funcRefresh();
				m_TxtPage.text = $"{pageCurr + 1}/{pageTotal}";
			}
		}

		public void DoForwardPage()
		{
			onClick_Forward(null);
		}

		public void DoBackwardPage()
		{
			onClick_Backward(null);
		}

		private void onClick_Forward(GameObject go)
		{
			if (pageTotal > 1)
			{
				if (CycleStyle)
				{
					pageCurr = (pageCurr + 1) % pageTotal;
				}
				else
				{
					pageCurr = Math.Min(++pageCurr, pageTotal);
				}
				Refresh_Page();
			}
		}

		private void onClick_Backward(GameObject go)
		{
			if (pageTotal > 1)
			{
				if (CycleStyle)
				{
					pageCurr = (pageTotal + pageCurr - 1) % pageTotal;
				}
				else
				{
					pageCurr = Math.Max(--pageCurr, 0);
				}
				Refresh_Page();
			}
		}

		private void Awake()
		{
			if (m_BtnForward != null)
			{
				UIEventListener.Get(m_BtnForward).onClick = onClick_Forward;
			}
			if (m_BtnBackward != null)
			{
				UIEventListener.Get(m_BtnBackward).onClick = onClick_Backward;
			}
		}
	}
}
