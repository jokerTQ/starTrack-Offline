using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Core.Util;
using Game.Gui.Event;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleIcon : MonoBehaviour
	{
		private UIMoveItem _moveItem;

		private List<UIRoleBase> _uiRoleParts = new List<UIRoleBase>();

		private UIButton _btn;

		private UIMoveItem MoveItem
		{
			get
			{
				if (!_moveItem)
				{
					_moveItem = GetComponent<UIMoveItem>();
				}
				return _moveItem;
			}
		}

		private List<UIRoleBase> UIRoles
		{
			get
			{
				InitUIRoles();
				return _uiRoleParts;
			}
		}

		private UIButton Button
		{
			get
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				return _btn;
			}
		}

		public Action<UIRoleIcon> OnClickCb { get; set; }

		public Action<UIRoleIcon, bool> OnHoverCb { get; set; }

		public Action<UIRoleIcon, GameObject> OnDropCb { get; set; }

		public Action<UIRoleIcon, GameObject> OnLongPress { get; set; }

		public UIRoleData UIRole { get; private set; }

		public void SetData(UIRoleData data)
		{
			UIRole = data;
			Refresh();
		}

		public void Refresh()
		{
			if (UIRole != null)
			{
				bool isEnabled = UIRole.Type != 0 && !BitwiseFlagHelper.HasFlag((int)UIRole.Type, 65536);
				Button.isEnabled = isEnabled;
				for (int i = 0; i < UIRoles.Count; i++)
				{
					UIRoles[i].SetData(UIRole);
					UIRoles[i].Enable = BitwiseFlagHelper.HasFlag((int)UIRole.Type, UIRoles[i].Flag);
				}
				if (UIRole != null && MoveItem != null)
				{
					MoveItem.enabled = !BitwiseFlagHelper.HasFlag((int)UIRole.Type, 256);
				}
			}
		}

		private void Start()
		{
			InitUIRoles();
			if ((bool)MoveItem)
			{
				MoveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DRAG, OnItemDragStart);
				MoveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, OnItemDrop);
				MoveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_LONG_PRESS, OnItemLongPress);
			}
		}

		private void OnDestroy()
		{
			if ((bool)MoveItem)
			{
				MoveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DRAG, OnItemDragStart);
				MoveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, OnItemDrop);
				MoveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_LONG_PRESS, OnItemLongPress);
			}
			_moveItem = null;
			_uiRoleParts = null;
			_btn = null;
			OnClickCb = null;
			OnHoverCb = null;
			OnDropCb = null;
			UIRole = null;
		}

		private void OnClick()
		{
			OnClickCb.SafeInvoke(this);
		}

		private void OnHover(bool hoverState)
		{
			OnHoverCb.SafeInvoke(this, hoverState);
		}

		private void OnItemLongPress(MoveItemEvent e)
		{
			OnLongPress.SafeInvoke(this, e.dropSurface);
		}

		private void OnItemDragStart(MoveItemEvent e)
		{
			UIWidget[] componentsInChildren = e.clone.GetComponentsInChildren<UIWidget>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].depth += 500;
			}
		}

		private void OnItemDrop(MoveItemEvent e)
		{
			OnDropCb.SafeInvoke(this, e.dropSurface);
		}

		private void InitUIRoles()
		{
			if (_uiRoleParts.Count == 0)
			{
				GetUIRole(base.transform);
			}
		}

		private void GetUIRole(Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				UIRoleBase component = child.GetComponent<UIRoleBase>();
				if ((bool)component)
				{
					_uiRoleParts.Add(component);
				}
				GetUIRole(child);
			}
		}
	}
}
