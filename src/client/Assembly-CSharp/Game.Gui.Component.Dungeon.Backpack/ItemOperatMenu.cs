using System;
using System.Collections.Generic;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class ItemOperatMenu : UIWindowBase
	{
		[SerializeField]
		private UIClick _cancelButton;

		[SerializeField]
		private ItemOperatBackGround _backGround;

		[SerializeField]
		private ItemOperatButton _buttonPrefab;

		[SerializeField]
		protected float _space;

		private List<ItemOperatButton> _buttonList;

		public ItemOperatBackGround BackGround => _backGround;

		protected Vector3 StartPos => _buttonPrefab.transform.localPosition;

		public Action CacelCb { get; set; }

		private void Awake()
		{
			_buttonPrefab.gameObject.SetActive(value: false);
			_buttonList = new List<ItemOperatButton>();
			_cancelButton.Event.AddListener(1, OnClickCancel);
			Resize();
			Hide();
		}

		private void OnDestroy()
		{
			_cancelButton.Event.RemoveListener(1, OnClickCancel);
		}

		protected override void OnShow(object obj)
		{
		}

		protected override void OnHide(object obj)
		{
			RemoveAllButton();
		}

		public void SetPosition(Vector3 v3)
		{
			base.transform.position = v3;
		}

		public ItemOperatButton AddButton(string buttonText)
		{
			Vector3 buttonPosition = GetButtonPosition(_buttonList.Count);
			ItemOperatButton itemOperatButton = CreateButton(buttonPosition);
			itemOperatButton.Label.text = buttonText;
			return itemOperatButton;
		}

		public void RemoveButton(ItemOperatButton itemBtn)
		{
			if (_buttonList.Contains(itemBtn))
			{
				UnityEngine.Object.Destroy(itemBtn.gameObject);
				_buttonList.Remove(itemBtn);
				UpdateItemPosition();
			}
		}

		private void UpdateItemPosition()
		{
			for (int i = 0; i < _buttonList.Count; i++)
			{
				_buttonList[i].transform.localPosition = GetButtonPosition(i);
			}
		}

		private Vector3 GetButtonPosition(int index)
		{
			return new Vector3(StartPos.x, StartPos.y - (float)index * (_space + _buttonPrefab.Height), StartPos.z);
		}

		private void Resize()
		{
			_backGround.Height = Convert.ToInt32((float)(_buttonList.Count - 1) * _space + (float)_buttonList.Count * _buttonPrefab.Height);
		}

		private ItemOperatButton CreateButton(Vector3 pos)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_buttonPrefab.gameObject);
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			gameObject.transform.localPosition = pos;
			gameObject.SetActive(value: true);
			ItemOperatButton component = gameObject.GetComponent<ItemOperatButton>();
			_buttonList.Add(component);
			Resize();
			return component;
		}

		private void RemoveAllButton()
		{
			if (_buttonList != null)
			{
				for (int i = 0; i < _buttonList.Count; i++)
				{
					UnityEngine.Object.Destroy(_buttonList[i].gameObject);
				}
				_buttonList.Clear();
				Resize();
			}
		}

		private void OnClickCancel(UIClickEvent obj)
		{
			Hide();
			if (CacelCb != null)
			{
				CacelCb();
			}
		}
	}
}
