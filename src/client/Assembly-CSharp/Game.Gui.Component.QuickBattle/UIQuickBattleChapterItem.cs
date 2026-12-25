using System;
using Game.Design;
using Game.Player.TrainingEvent;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleChapterItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbTitle;

		private int _miTeRowID;

		private int _miTeRowBook;

		private int _miTeRowChapter;

		private string _mstrTeRowChapterStr;

		private Action<UIQuickBattleChapterItem> _onClickAction;

		public int ChapterIndex => _miTeRowChapter;

		private void OnDestroy()
		{
			_onClickAction = null;
		}

		public void SetRowInfo(R_DesignTrainingEventRow teRow)
		{
			_miTeRowID = teRow.Id;
			_miTeRowBook = teRow.Book;
			_miTeRowChapter = teRow.Chapter;
			_mstrTeRowChapterStr = teRow.ChapterStr;
			RefreshInfo();
		}

		public void SetOnClickAction(Action<UIQuickBattleChapterItem> action)
		{
			_onClickAction = action;
		}

		public UILabel GetTitleLabel()
		{
			return _lbTitle;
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
			if (_miTeRowID > 0)
			{
				_lbTitle.text = _mstrTeRowChapterStr;
				bool bActive = TrainingEventUtil.IsChapterHasBrowsable(_miTeRowBook, _miTeRowChapter);
				base.gameObject.SetGoActive(bActive);
			}
		}
	}
}
