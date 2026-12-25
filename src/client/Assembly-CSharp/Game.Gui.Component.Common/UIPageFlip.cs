using System;
using System.Collections.Generic;
using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPageFlip : MonoBehaviour
	{
		[SerializeField]
		private List<string> _pageTexts;

		[SerializeField]
		private UILabel _pageLabel;

		[SerializeField]
		private List<GameObject> _activateObject;

		[SerializeField]
		private bool _active;

		[SerializeField]
		private bool _loop = true;

		private List<Action> _onCB = new List<Action>();

		private string PageText
		{
			get
			{
				if ((bool)_pageLabel)
				{
					return _pageLabel.text;
				}
				return string.Empty;
			}
			set
			{
				if ((bool)_pageLabel)
				{
					_pageLabel.text = value;
				}
			}
		}

		public bool Loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public int Page { get; private set; }

		public int MaxPage => _pageTexts.Count - 1;

		public int PageCount => _pageTexts.Count;

		public bool Active
		{
			get
			{
				return _active;
			}
			set
			{
				_active = value;
				for (int i = 0; i < _activateObject.Count; i++)
				{
					_activateObject[i].SetGoActive(value);
				}
			}
		}

		public bool IsFirstPage => Page == 0;

		public bool IsLastPage => Page == MaxPage;

		public void ResetPageTexts(List<string> texts)
		{
			_pageTexts = texts;
		}

		public void AddCallBack(Action cb)
		{
			if (!_onCB.Contains(cb))
			{
				_onCB.Add(cb);
			}
		}

		public void RemoveCallBack(Action cb)
		{
			if (_onCB.Contains(cb))
			{
				_onCB.Remove(cb);
			}
		}

		public void Next()
		{
			Page++;
			if (Page > MaxPage)
			{
				if (Loop)
				{
					Page = 0;
				}
				else
				{
					Page = MaxPage;
				}
			}
			ChagePage();
		}

		public void Previous()
		{
			Page--;
			if (Page < 0)
			{
				if (Loop)
				{
					Page = MaxPage;
				}
				else
				{
					Page = 0;
				}
			}
			ChagePage();
		}

		public void ToPage(int page)
		{
			if (page < 0)
			{
				page = 0;
			}
			else if (page > MaxPage)
			{
				page = MaxPage;
			}
			Page = page;
			ChagePage();
		}

		public void ToFirstPage()
		{
			Page = 0;
			ChagePage();
		}

		public void ToLastPage()
		{
			Page = MaxPage;
			ChagePage();
		}

		private void Awake()
		{
			Active = _active;
		}

		private void ChagePage()
		{
			if (Page < _pageTexts.Count)
			{
				string text = _pageTexts[Page];
				int result = 0;
				if (int.TryParse(text, out result))
				{
					PageText = CommonUtil.GetText(result);
				}
				else
				{
					PageText = text;
				}
			}
			for (int i = 0; i < _onCB.Count; i++)
			{
				if (_onCB[i] != null)
				{
					_onCB[i]();
				}
			}
		}
	}
}
