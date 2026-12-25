using System;
using Game.Design;
using Game.Player.TrainingEvent;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleSectionItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbTitle;

		private int _selectingBookIndex;

		private int _selectingChapterIndex;

		private int _miTeRowId;

		private int _miTeRowBook;

		private int _miTeRowChapter;

		private int _miTeRowSection;

		private string _miTeRowSectionStr;

		private Action<UIQuickBattleSectionItem> _onClickAction;

		public int ChapterIndex => _miTeRowChapter;

		public int SectionIndex => _miTeRowSection;

		private void OnDestroy()
		{
			_onClickAction = null;
		}

		public void SetRowInfo(R_DesignTrainingEventRow teRow)
		{
			_miTeRowId = teRow.Id;
			_miTeRowBook = teRow.Book;
			_miTeRowChapter = teRow.Chapter;
			_miTeRowSection = teRow.Section;
			_miTeRowSectionStr = teRow.SectionStr;
			RefreshInfo();
		}

		public void SetOnClickAction(Action<UIQuickBattleSectionItem> action)
		{
			_onClickAction = action;
		}

		public void SetCurrentIndex(int bookIndex, int chapterIndex)
		{
			_selectingBookIndex = bookIndex;
			_selectingChapterIndex = chapterIndex;
			RefreshInfo();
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
			if (_miTeRowId > 0)
			{
				if (_miTeRowBook != _selectingBookIndex || _miTeRowChapter != _selectingChapterIndex)
				{
					base.gameObject.SetGoActive(bActive: false);
					return;
				}
				_lbTitle.text = _miTeRowSectionStr;
				bool bActive = TrainingEventUtil.IsSectionHasBrowsable(_miTeRowBook, _miTeRowChapter, _miTeRowSection);
				base.gameObject.SetGoActive(bActive);
			}
		}
	}
}
