using System;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleBookItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbTitle;

		[SerializeField]
		private GameObject _goOpen;

		[SerializeField]
		private GameObject _goLock;

		private int _bookID;

		private Action<UIQuickBattleBookItem> _onClickAction;

		public int BookID => _bookID;

		public bool IsEnable
		{
			get
			{
				return _btn.isEnabled;
			}
			set
			{
				_btn.isEnabled = value;
				_goLock.gameObject.SetGoActive(!value);
			}
		}

		private void OnDestroy()
		{
			_onClickAction = null;
		}

		public void SetBookID(int bookID)
		{
			_bookID = bookID;
		}

		public void SetOnClickAction(Action<UIQuickBattleBookItem> action)
		{
			_onClickAction = action;
		}

		public void Refresh()
		{
			RefreshInfo();
		}

		public void ButtonOnClick()
		{
			if (_onClickAction != null)
			{
				_onClickAction(this);
			}
		}

		private void RefreshInfo()
		{
			R_DesignTrainingEventRow firstEventInBook = RTDesignUtil.TrainingEventForm.GetFirstEventInBook(_bookID);
			if (!firstEventInBook.IsAvailable())
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				SetTitleLabel(firstEventInBook.BookStr);
			}
		}

		private void SetTitleLabel(string title)
		{
			_lbTitle.text = title;
		}
	}
}
