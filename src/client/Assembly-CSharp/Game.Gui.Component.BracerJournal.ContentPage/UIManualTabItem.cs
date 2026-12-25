using System;
using Game.Design;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIManualTabItem : MonoBehaviour
	{
		private const string _MAIN_TAB_SPRITE = "btn_MainItem";

		private const string _SUB_TAB_SPRITE = "btn_SubItem";

		[SerializeField]
		private UISprite _backgroundSp;

		[SerializeField]
		private UILabel _categoryLb;

		[SerializeField]
		private UIButton _btn;

		private int _tabID;

		private Action<int> _tabOnClickAction;

		public int TabID => _tabID;

		private void Awake()
		{
			GetComponent<UIClickDelegate>().DoLeftClick = DoLeftClick;
		}

		private void OnEnable()
		{
			Init();
		}

		private void OnDestroy()
		{
			CleanCache();
		}

		public void SetInfo(int tabID, int descTextID, bool isParent)
		{
			_tabID = tabID;
			if (isParent)
			{
				_categoryLb.text = RTDesignUtil.TextForm.GetText(descTextID);
			}
			else
			{
				_categoryLb.text = "???";
			}
			_backgroundSp.spriteName = "btn_MainItem";
			GetComponent<UIPlayTween>().enabled = isParent;
		}

		public void SetTabOnClickAction(Action<int> action)
		{
			_tabOnClickAction = action;
		}

		public void TabButtonOnClick()
		{
			if (_tabOnClickAction != null)
			{
				_tabOnClickAction(_tabID);
			}
		}

		private void Init()
		{
		}

		private void DoLeftClick()
		{
			if (_tabOnClickAction != null)
			{
				_tabOnClickAction(_tabID);
			}
		}

		private void CleanCache()
		{
			_tabOnClickAction = null;
		}
	}
}
