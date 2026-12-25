using System;
using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIMenu : MonoBehaviour
	{
		[SerializeField]
		private UIMenuItem[] _items;

		private Dictionary<int, UIMenuItem> _itemLookup;

		private Dictionary<int, UIMenuItem> ItemLookup
		{
			get
			{
				if (_itemLookup == null)
				{
					_itemLookup = new Dictionary<int, UIMenuItem>();
					for (int i = 0; i < _items.Length; i++)
					{
						UIMenuItem uIMenuItem = _items[i];
						_itemLookup[uIMenuItem.Id] = uIMenuItem;
					}
				}
				return _itemLookup;
			}
		}

		public Action<UIMenuItem> OnItemClicked { get; set; }

		public Action<UIMenuItem, bool> OnItemHovered { get; set; }

		public UIMenuItem this[int id] => ItemLookup[id];

		public IEnumerator<UIMenuItem> IEnuItems()
		{
			return ItemLookup.Values.GetEnumerator();
		}

		private void Awake()
		{
			using (Dictionary<int, UIMenuItem>.Enumerator enumerator = ItemLookup.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UIMenuItem value = enumerator.Current.Value;
					value.OnClicked = (Action<UIMenuItem>)Delegate.Combine(value.OnClicked, new Action<UIMenuItem>(OnMenuItemClickDo));
					UIMenuItem value2 = enumerator.Current.Value;
					value2.OnHovered = (Action<UIMenuItem, bool>)Delegate.Combine(value2.OnHovered, new Action<UIMenuItem, bool>(OnMenuItemHoveredDo));
				}
			}
		}

		private void OnMenuItemClickDo(UIMenuItem item)
		{
			OnItemClicked.SafeInvoke(item);
		}

		private void OnMenuItemHoveredDo(UIMenuItem item, bool isOver)
		{
			OnItemHovered.SafeInvoke(item, isOver);
		}
	}
}
