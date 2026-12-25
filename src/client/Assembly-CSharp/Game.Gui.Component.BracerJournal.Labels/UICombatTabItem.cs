using System;
using Game.Design;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.Labels
{
	public class UICombatTabItem : MonoBehaviour
	{
		private const string _MAIN_TAB_SPRITE = "btn_MainItem";

		private const string _SUB_TAB_SPRITE = "btn_SubItem";

		private const string _SUB_TAB_SPRITE2 = "btn_SubItem2";

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UILabel _label;

		private int _tabID;

		private int _itemID;

		private int _titleLv;

		private Action<int, int, int> _tabOnClickAction;

		public int TabID => _tabID;

		private void Awake()
		{
			GetComponent<UIClickDelegate>().DoLeftClick = TabButtonOnClick;
		}

		private void OnEnable()
		{
			Init();
		}

		private void OnDestroy()
		{
			CleanCache();
		}

		public void SetInfo(int tabID, int itemID, int descTextID, int titleLv)
		{
			_tabID = tabID;
			_itemID = itemID;
			_titleLv = titleLv;
			SetLabel(descTextID);
			SetBackground();
		}

		public void SetLabel(string text)
		{
			_label.text = text;
		}

		public void SetTabOnClickAction(Action<int, int, int> action)
		{
			_tabOnClickAction = action;
		}

		public void TabButtonOnClick()
		{
			if (_tabOnClickAction != null)
			{
				_tabOnClickAction(_tabID, _itemID, _titleLv);
			}
		}

		private void Init()
		{
		}

		private void CleanCache()
		{
			_tabOnClickAction = null;
		}

		private void SetLabel(int textID)
		{
			_label.text = RTDesignUtil.TextForm.GetText(textID);
		}

		private void SetBackground()
		{
			switch (_titleLv)
			{
			case 1:
				_background.spriteName = "btn_MainItem";
				break;
			case 2:
				_background.spriteName = "btn_SubItem";
				break;
			case 3:
				_background.spriteName = "btn_SubItem2";
				break;
			default:
				_background.spriteName = "btn_MainItem";
				break;
			}
		}
	}
}
