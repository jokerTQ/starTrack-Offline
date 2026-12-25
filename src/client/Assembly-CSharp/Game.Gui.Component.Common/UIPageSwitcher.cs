using System;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPageSwitcher : MonoBehaviour
	{
		public delegate void OnForwardClick();

		public delegate void OnBackwardClick();

		private OnForwardClick onForwardClick;

		private OnBackwardClick onBackwardClick;

		[SerializeField]
		private UIButton forwardBtn;

		[SerializeField]
		private UIButton backwardBtn;

		[SerializeField]
		private UILabel pageLabel;

		private int curPage;

		private int totalPage;

		private void Awake()
		{
			EventDelegate.Add(forwardBtn.onClick, CbForwardPage);
			EventDelegate.Add(backwardBtn.onClick, CbBackWardPage);
		}

		public void AddPageClickCallback(OnForwardClick onForwardClick, OnBackwardClick onBackwardClick)
		{
			this.onForwardClick = (OnForwardClick)Delegate.Combine(this.onForwardClick, onForwardClick);
			this.onBackwardClick = (OnBackwardClick)Delegate.Combine(this.onBackwardClick, onBackwardClick);
		}

		public void ClearPageClickCallback()
		{
			onForwardClick = null;
			onBackwardClick = null;
		}

		public void SetPageInfo(int curPage, int totalPage)
		{
			curPage = Mathf.Clamp(curPage, 1, totalPage);
			this.curPage = curPage;
			this.totalPage = totalPage;
			pageLabel.text = $"{curPage.ToString()}/{totalPage.ToString()}";
		}

		public void DoForwardPage()
		{
			CbForwardPage();
		}

		public void DoBackwardPage()
		{
			CbBackWardPage();
		}

		private void CbForwardPage()
		{
			int num = curPage + 1;
			if (num <= totalPage)
			{
				if (onForwardClick != null)
				{
					onForwardClick();
				}
				curPage = num;
				pageLabel.text = $"{curPage.ToString()}/{totalPage.ToString()}";
			}
		}

		private void CbBackWardPage()
		{
			int num = curPage - 1;
			if (num >= 1)
			{
				if (onBackwardClick != null)
				{
					onBackwardClick();
				}
				curPage = num;
				pageLabel.text = $"{curPage.ToString()}/{totalPage.ToString()}";
			}
		}
	}
}
