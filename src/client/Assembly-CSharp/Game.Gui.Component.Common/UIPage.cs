using System;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPage : MonoBehaviour
	{
		[SerializeField]
		private GameObject _nextPageButton;

		[SerializeField]
		private GameObject _previousPageButton;

		[SerializeField]
		private UILabel _pageMsgLabel;

		private int _onePageShowListCount;

		private int _nowPageNum = 1;

		private int _maxPageNum = 1;

		private Action _onChangePageNumAction;

		private void Awake()
		{
			UIEventListener.Get(_nextPageButton).onClick = OnNextPageClick;
			UIEventListener.Get(_previousPageButton).onClick = OnPreviousPageClick;
		}

		public void Init(int onePageShowListCount, int totalListCount, Action onChangePageCallBack, int nowPageNum = 1)
		{
			_onePageShowListCount = onePageShowListCount;
			_onChangePageNumAction = onChangePageCallBack;
			if (totalListCount % onePageShowListCount == 0)
			{
				_maxPageNum = totalListCount / onePageShowListCount;
			}
			else
			{
				_maxPageNum = totalListCount / onePageShowListCount + 1;
			}
			_nowPageNum = nowPageNum;
			if (_maxPageNum < 1)
			{
				_maxPageNum = 1;
			}
			if (_nowPageNum > _maxPageNum)
			{
				_nowPageNum = _maxPageNum;
			}
			SetPageLabelMsg();
			if (_onChangePageNumAction != null)
			{
				_onChangePageNumAction();
			}
		}

		public int GetRealDataIndex(int slotIndex)
		{
			return (_nowPageNum - 1) * _onePageShowListCount + slotIndex;
		}

		public int GetNowPageNum()
		{
			return _nowPageNum;
		}

		private void OnNextPageClick(GameObject go)
		{
			ChangePageNum(1);
		}

		private void OnPreviousPageClick(GameObject go)
		{
			ChangePageNum(-1);
		}

		private void ChangePageNum(int changeValue)
		{
			_nowPageNum += changeValue;
			if (_nowPageNum < 1)
			{
				_nowPageNum = 1;
			}
			if (_nowPageNum > _maxPageNum)
			{
				_nowPageNum = _maxPageNum;
			}
			SetPageLabelMsg();
			if (_onChangePageNumAction != null)
			{
				_onChangePageNumAction();
			}
		}

		private void SetPageLabelMsg()
		{
			_pageMsgLabel.text = $"{_nowPageNum}/{_maxPageNum}";
		}
	}
}
