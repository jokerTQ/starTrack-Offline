using System;
using Game.Core.Util;
using UnityEngine;

namespace Game.Gui.Component.CharExchang
{
	public class UICharExChangeCount : MonoBehaviour
	{
		private const int DEFAULT_INVITE_COUNT = 1;

		[SerializeField]
		private UIInput _uiInput;

		[SerializeField]
		private GameObject _exChangeBtn;

		[SerializeField]
		private GameObject _addBtn;

		[SerializeField]
		private GameObject _ReduceBtn;

		private Action _exChangeCallBack;

		private int _inviteMax;

		private int _nowCharExChangeCount = 1;

		private double _isPress;

		private bool _isAdd;

		private double _speed;

		private double _limit = 0.25;

		private void Awake()
		{
			UIEventListener.Get(_exChangeBtn).onClick = OnExChangeBtnClick;
			UIEventListener.Get(_addBtn).onClick = AddCount;
			UIEventListener.Get(_addBtn).onPress = AddPress;
			UIEventListener.Get(_ReduceBtn).onClick = ReduceCount;
			UIEventListener.Get(_ReduceBtn).onPress = ReducePress;
		}

		private void Update()
		{
			_speed = EpochTime.Current - _isPress;
			if (_isPress >= 0.1 && _speed >= _limit)
			{
				if (_isAdd)
				{
					ChangeCount((int)Math.Ceiling(_speed));
				}
				else
				{
					ChangeCount((int)(0.0 - Math.Ceiling(_speed)));
				}
			}
		}

		public void Open(Action callBack, int inviteMax)
		{
			_uiInput.onChange.Clear();
			EventDelegate.Add(_uiInput.onChange, OnInputChange);
			_inviteMax = inviteMax;
			_uiInput.value = 1.ToString();
			_nowCharExChangeCount = 1;
			base.gameObject.SetActive(value: true);
			_exChangeCallBack = callBack;
		}

		public void Close()
		{
			base.gameObject.SetActive(value: false);
		}

		private void OnExChangeBtnClick(GameObject go)
		{
			_exChangeCallBack();
			Close();
		}

		private void OnInputChange()
		{
			if (int.TryParse(_uiInput.value, out _nowCharExChangeCount))
			{
				if (_nowCharExChangeCount > _inviteMax)
				{
					_nowCharExChangeCount = _inviteMax;
				}
				_uiInput.value = _nowCharExChangeCount.ToString();
			}
		}

		private void AddCount(GameObject go)
		{
			ChangeCount(1);
		}

		private void ReduceCount(GameObject go)
		{
			ChangeCount(-1);
		}

		private void AddPress(GameObject go, bool state)
		{
			if (state)
			{
				_isPress = EpochTime.Current;
				_isAdd = true;
			}
			else
			{
				_isPress = 0.0;
			}
		}

		private void ReducePress(GameObject go, bool state)
		{
			if (state)
			{
				_isPress = EpochTime.Current;
				_isAdd = false;
			}
			else
			{
				_isPress = 0.0;
			}
		}

		private void ChangeCount(int changeValue)
		{
			_nowCharExChangeCount += changeValue;
			if (_nowCharExChangeCount < 1)
			{
				_nowCharExChangeCount = 1;
			}
			if (_nowCharExChangeCount > _inviteMax)
			{
				_nowCharExChangeCount = _inviteMax;
			}
			_uiInput.value = _nowCharExChangeCount.ToString();
		}

		public int GetCharExChangeCount()
		{
			int result = 0;
			if (int.TryParse(_uiInput.value, out result))
			{
				return result;
			}
			_uiInput.value = 1.ToString();
			return 1;
		}
	}
}
