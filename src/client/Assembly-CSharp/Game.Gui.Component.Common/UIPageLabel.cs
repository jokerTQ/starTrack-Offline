using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPageLabel : MonoBehaviour
	{
		[SerializeField]
		private bool _loop;

		[SerializeField]
		private UILabel _label;

		public int Page { get; private set; }

		public int MaxPage { get; private set; }

		public Action OnPageChange { get; set; }

		public void Init(int maxPage, int startPage = 1)
		{
			MaxPage = ((maxPage <= 0) ? 1 : maxPage);
			Page = GetLegalPage(startPage);
			UpdateText(Page, MaxPage);
		}

		public void Next()
		{
			ToPage(Page + 1);
		}

		public void Previous()
		{
			ToPage(Page - 1);
		}

		public void ToFirstPage()
		{
			ToPage(1);
		}

		public void ToLastPage()
		{
			ToPage(MaxPage);
		}

		public void ToPage(int value)
		{
			Page = ((!_loop) ? GetLegalPage(value) : GetLoopPage(value));
			UpdateText(Page, MaxPage);
			OnPageChange.SafeInvoke();
		}

		private void UpdateText(int current, int max)
		{
			if ((bool)_label)
			{
				_label.text = $"{current} / {max}";
			}
		}

		private int GetLegalPage(int value)
		{
			if (value <= 0)
			{
				return 1;
			}
			if (value > MaxPage)
			{
				return MaxPage;
			}
			return value;
		}

		private int GetLoopPage(int value)
		{
			if (value <= 0)
			{
				return MaxPage;
			}
			if (value > MaxPage)
			{
				return 1;
			}
			return value;
		}
	}
}
