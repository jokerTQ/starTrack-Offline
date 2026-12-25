using System.Collections.Generic;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.Dungeon.Backpack;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.ToolMenu
{
	public class ToolMenu : MonoBehaviour
	{
		[SerializeField]
		private List<ToolMenuBtn> _buttonList;

		[SerializeField]
		private UIWindowBase _menuSpread;

		[SerializeField]
		private BackpackQuantityPanel _backpackQuantityPanel;

		[SerializeField]
		private List<UIRemoteSlider> _sliderCtrlList;

		private void Awake()
		{
			_menuSpread.Hide();
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void LockBtn(bool isLock, ToolMenuButtonType type)
		{
			ToolMenuBtn btn = GetBtn(type);
			if (!(btn == null))
			{
				btn.SetLock(isLock);
			}
		}

		public void ShowSubMenu(bool show)
		{
			if (show)
			{
				_menuSpread.Show();
				SetRemoteSlider(value: false);
			}
			else
			{
				_menuSpread.Hide();
				SetRemoteSlider(value: true);
			}
		}

		public void OnUpdateQuantity(BackpackEvent obj)
		{
			if (_backpackQuantityPanel != null)
			{
				_backpackQuantityPanel.UpdateQuantityPanel();
			}
		}

		public void AddButtonEvent(ToolMenuButtonType buttonType, UIEventListener.VoidDelegate act)
		{
			for (int i = 0; i < _buttonList.Count; i++)
			{
				if (_buttonList[i].BtnType == buttonType)
				{
					_buttonList[i].gameObject.GetOrAddComponent<UIEventListener>().onClick = act;
				}
			}
		}

		public bool IsButtonEnable(ToolMenuButtonType type)
		{
			ToolMenuBtn btn = GetBtn(type);
			if (btn == null)
			{
				return false;
			}
			UIButton component = btn.gameObject.GetComponent<UIButton>();
			return component.isEnabled;
		}

		private ToolMenuBtn GetBtn(ToolMenuButtonType type)
		{
			for (int i = 0; i < _buttonList.Count; i++)
			{
				if (_buttonList[i].BtnType == type)
				{
					return _buttonList[i];
				}
			}
			return null;
		}

		private void SetRemoteSlider(bool value)
		{
			if (_sliderCtrlList == null)
			{
				return;
			}
			for (int i = 0; i < _sliderCtrlList.Count; i++)
			{
				if (_sliderCtrlList[i] != null)
				{
					_sliderCtrlList[i].enabled = value;
				}
			}
		}
	}
}
