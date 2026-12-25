using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class UIPageContentBase : MonoBehaviour
	{
		private int maxPages;

		protected int curPageIndex = -1;

		public int MaxPages => maxPages;

		public int CurPageIndex => curPageIndex;

		protected void SetPage(int pageIndex)
		{
			pageIndex = Mathf.Clamp(pageIndex, 1, maxPages);
			curPageIndex = pageIndex;
			V_SetPage(pageIndex);
		}

		protected abstract void V_SetPage(int pageIndex);

		protected void SetMaxPage(int dataCount, int perPageCount)
		{
			maxPages = Mathf.Max(Mathf.CeilToInt((float)dataCount / (float)perPageCount), 1);
		}

		public void CbForwardPage()
		{
			SetPage(curPageIndex + 1);
		}

		public void CbBackWardPage()
		{
			SetPage(curPageIndex - 1);
		}
	}
}
