using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Common.Dropdown
{
	public class UIDropdown : MonoBehaviour
	{
		public enum DropDownGroup
		{
			None,
			Char,
			CharConquering
		}

		private const string PREFSKEY = "UIDropdown";

		[SerializeField]
		private UIDropdownBtnBase _mainDropBtn;

		[SerializeField]
		private UIPanel _downMenu;

		private List<UIDropdownBtnBase> _btns;

		[SerializeField]
		private DropDownGroup _group;

		private int _id = -1;

		public Action<int> OnSelectCb;

		private List<UIDropdownBtnBase> Btns
		{
			get
			{
				if (_btns == null)
				{
					_btns = new List<UIDropdownBtnBase>(_downMenu.GetComponentsInChildren<UIDropdownBtnBase>());
				}
				return _btns;
			}
		}

		public int ID
		{
			get
			{
				if (_group != 0)
				{
					_id = PlayerPrefs.GetInt(GetPrefsKey());
				}
				return _id;
			}
			set
			{
				if (_group != 0)
				{
					PlayerPrefs.SetInt(GetPrefsKey(), value);
					PlayerPrefs.Save();
				}
				_id = value;
				SetMainBtnText();
			}
		}

		private string GetPrefsKey()
		{
			return string.Format("{0}_{1}_{2}", SingletonBase<PlayerGeneral>.Instance.Uid, "UIDropdown", _group.ToString());
		}

		public void ShowMenu()
		{
			_downMenu.alpha = 1f;
		}

		public void HideMenu()
		{
			_downMenu.alpha = 0f;
		}

		private void Awake()
		{
			HideMenu();
			if (_id == -1)
			{
				_id = _mainDropBtn.ID;
			}
			for (int i = 0; i < Btns.Count; i++)
			{
				Btns[i].OnClickCb = OnBtnClick;
			}
		}

		private void OnEnable()
		{
			SetMainBtnText();
		}

		private void SetMainBtnText()
		{
			for (int i = 0; i < Btns.Count; i++)
			{
				if (Btns[i].ID == ID && !Btns[i].IsCancel)
				{
					Btns[i].HandleSetLabelText();
					_mainDropBtn.Text = Btns[i].Text;
					break;
				}
			}
		}

		private void OnBtnClick(UIDropdownBtnBase btn)
		{
			if (!btn.IsCancel)
			{
				_mainDropBtn.Text = btn.Text;
				ID = btn.ID;
				OnSelectCb.SafeInvoke(btn.ID);
			}
			HideMenu();
		}
	}
}
