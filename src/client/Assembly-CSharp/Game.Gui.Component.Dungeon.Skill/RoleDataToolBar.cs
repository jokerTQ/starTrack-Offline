using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Skill
{
	public class RoleDataToolBar : MonoBehaviour
	{
		public RoleDataToolBarItem[] _items;

		public Action<RoleData> OnClick { get; set; }

		private void Awake()
		{
			SetData();
			_items.Map(delegate(RoleDataToolBarItem item)
			{
				item.OnItemClick = OnClick;
				item.gameObject.GetOrAddComponent<UIEventListener>().onClick = item.OnBtnClick;
			});
		}

		private void SetData()
		{
			if (_items == null || _items.Length <= 0)
			{
				_items = GetComponentsInChildren<RoleDataToolBarItem>();
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
			OnClick = null;
		}

		public void UpdateToolBar(List<RoleData> roleDatas)
		{
			SetData();
			for (int i = 0; i < _items.Length; i++)
			{
				RoleDataToolBarItem roleDataToolBarItem = _items[i];
				if (i < roleDatas.Count)
				{
					roleDataToolBarItem.UpdateItem(roleDatas[i]);
				}
				else
				{
					roleDataToolBarItem.UpdateItem(null);
				}
			}
		}

		public void Clear()
		{
			if (_items != null)
			{
				_items.Map(delegate(RoleDataToolBarItem item)
				{
					item.Clear();
				});
			}
		}
	}
}
