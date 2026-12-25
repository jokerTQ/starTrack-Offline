using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu.Item
{
	public class UIItemMenu : UISelectMenuBase
	{
		[SerializeField]
		private UISelectMenuCtrl _menuCtrl;

		[SerializeField]
		private UITargetCheck _uiTargetCheck;

		private UISelectButton _lockTargetBtn;

		public Action<ItemStruct> OnClickCB { get; set; }

		public Action<ItemStruct, bool> OnHoverCB { get; set; }

		public Action OnCancel { get; set; }

		protected override void OnShow(object obj)
		{
			_menuCtrl.OnClickCB = OnCancel;
			_menuCtrl.PlayIn();
			UpDateMenu(SingletonBase<PlayerBackpack>.Instance.BattleBackpackItemList);
		}

		protected override void OnHide()
		{
			_menuCtrl.OnClickCB = null;
			_menuCtrl.PlayOut();
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnClick(UISelectButton btn)
		{
			if (_lockTargetBtn == null)
			{
				ShowInfo(btn);
			}
			if (btn != _lockTargetBtn)
			{
				UIItemButton uIItemButton = (UIItemButton)_lockTargetBtn;
				OnHoverCB(uIItemButton.ItemStruct, arg2: false);
				uIItemButton.SetHightLight(isShow: false);
				ShowInfo(btn);
			}
			if (!_lockTargetBtn.IsActive)
			{
				_uiTargetCheck.OnHide();
				return;
			}
			_uiTargetCheck.OnShow();
			_uiTargetCheck.AddClick(CheckBtnType.confirm, ConfirmSelect);
			_uiTargetCheck.AddClick(CheckBtnType.cancel, CancelSelect);
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
		}

		private void UpDateMenu(List<ItemStruct> items)
		{
			ClearSelectBtn();
			for (int i = 0; i < items.Count; i++)
			{
				UISelectButton uISelectButton = CreateBtn(base.StartPos - i * _space);
				UIItemButton uIItemButton = (UIItemButton)uISelectButton;
				uIItemButton.SetItemInfo(items[i]);
			}
			UIItemButton btn = null;
			if (_selectBtns.Count > 0)
			{
				btn = (UIItemButton)_selectBtns[0];
			}
			OnHover(btn, isOver: false);
		}

		private void ShowInfo(UISelectButton btn)
		{
			UIItemButton uIItemButton = (UIItemButton)btn;
			if (uIItemButton == null)
			{
				_msg.text = string.Empty;
				return;
			}
			_msg.text = $"{uIItemButton.ItemStruct.Note1}\n{uIItemButton.ItemStruct.Note2}";
			if (uIItemButton.ItemStruct != null && OnHoverCB != null)
			{
				_lockTargetBtn = btn;
				OnHoverCB(uIItemButton.ItemStruct, arg2: true);
				uIItemButton.SetHightLight(isShow: true);
			}
		}

		private void RevertInfo()
		{
			_msg.text = string.Empty;
		}

		private void ConfirmSelect()
		{
			_uiTargetCheck.OnHide();
			UIItemButton uIItemButton = (UIItemButton)_lockTargetBtn;
			if (_lockTargetBtn != null)
			{
				uIItemButton.SetHightLight(isShow: false);
			}
			if (OnClickCB != null)
			{
				OnClickCB(uIItemButton.ItemStruct);
				uIItemButton.SetHightLight(isShow: false);
			}
		}

		private void CancelSelect()
		{
			_uiTargetCheck.OnHide();
			UIItemButton uIItemButton = (UIItemButton)_lockTargetBtn;
			if (_lockTargetBtn != null)
			{
				uIItemButton.SetHightLight(isShow: false);
				_lockTargetBtn = null;
				RevertInfo();
			}
		}
	}
}
