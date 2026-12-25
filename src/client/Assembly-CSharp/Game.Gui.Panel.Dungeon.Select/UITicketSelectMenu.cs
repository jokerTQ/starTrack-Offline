using System;
using System.Collections.Generic;
using Game.Gui.Component.Battle.SelectMenu;
using Game.Gui.Component.Common.SelectMenu;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class UITicketSelectMenu : UISelectMenuBase
	{
		[SerializeField]
		private UISelectMenuCtrl _menuCtrl;

		public Action<ItemStruct> OnClickCB { get; set; }

		public Action<ItemStruct, bool> OnHoverCB { get; set; }

		public Action OnCancel { get; set; }

		protected override void OnShow(object obj)
		{
			if ((bool)_menuCtrl)
			{
				_menuCtrl.OnClickCB = OnCancel;
				_menuCtrl.PlayIn();
			}
			UpDateMenu((List<ItemStruct>)obj);
		}

		protected override void OnHide()
		{
			if ((bool)_menuCtrl)
			{
				_menuCtrl.OnClickCB = null;
				_menuCtrl.PlayOut();
			}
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
			UITicketButton uITicketButton = (UITicketButton)btn;
			if (uITicketButton.ItemStruct != null && OnClickCB != null)
			{
				OnClickCB(uITicketButton.ItemStruct);
			}
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
			if (!_msg)
			{
				return;
			}
			UITicketButton uITicketButton = (UITicketButton)btn;
			if (uITicketButton == null)
			{
				_msg.text = string.Empty;
				return;
			}
			_msg.text = $"{uITicketButton.ItemStruct.Note1}\n{uITicketButton.ItemStruct.Note2}";
			if (uITicketButton.ItemStruct != null && OnHoverCB != null)
			{
				OnHoverCB(uITicketButton.ItemStruct, isOver);
			}
		}

		private void UpDateMenu(List<ItemStruct> items)
		{
			ClearSelectBtn();
			for (int i = 0; i < items.Count; i++)
			{
				UITicketButton uITicketButton = (UITicketButton)CreateBtn(base.StartPos - i * _space);
				uITicketButton.SetItemInfo(items[i]);
				uITicketButton.IsActive = items[i].Amount > 0;
			}
			UITicketButton btn = null;
			if (_selectBtns.Count > 0)
			{
				btn = (UITicketButton)_selectBtns[0];
			}
			OnHover(btn, isOver: false);
		}
	}
}
