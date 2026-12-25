using System;
using Game.Design;
using Game.Player.TrainingEvent;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleDifficultyItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UISprite _spLock;

		[SerializeField]
		private UISprite _spFrame;

		[SerializeField]
		private UILabel _lbDifficulty;

		[SerializeField]
		private GameObject _buttonSort;

		private int _baseDifficulty;

		private int _selectingBook = -1;

		private int _selectingChapter = -1;

		private int _selectingSection = -1;

		private int _selectingDifficulty = -1;

		private Action<UIQuickBattleDifficultyItem> _onClickAction;

		public int BaseDifficulty => _baseDifficulty;

		public string DifficultyText
		{
			get
			{
				if (_lbDifficulty == null)
				{
					return string.Empty;
				}
				return _lbDifficulty.text;
			}
		}

		private void OnDestroy()
		{
			_onClickAction = null;
		}

		public void SetBaseDifficulty(int baseDifficulty)
		{
			_baseDifficulty = baseDifficulty;
		}

		public void SetSelectingBook(int book)
		{
			_selectingBook = book;
		}

		public void SetSelectingChapter(int chapter)
		{
			_selectingChapter = chapter;
		}

		public void SetSelectingSection(int section)
		{
			_selectingSection = section;
		}

		public void SetSelectingDifficulty(int difficulty)
		{
			_selectingDifficulty = difficulty;
		}

		public void SetButtonOnClickAction(Action<UIQuickBattleDifficultyItem> action)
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
			if (!RTDesignUtil.TrainingEventForm.EventTable.ContainsKey(_selectingBook))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[_selectingBook].ContainsKey(_selectingChapter))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[_selectingBook][_selectingChapter].ContainsKey(_selectingSection))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (RTDesignUtil.TrainingEventForm.EventTable[_selectingBook][_selectingChapter][_selectingSection].Keys.Count <= 1)
			{
				base.gameObject.SetGoActive(bActive: false);
				if ((bool)_buttonSort)
				{
					_buttonSort.SetGoActive(bActive: false);
				}
				return;
			}
			if (!RTDesignUtil.TrainingEventForm.EventTable[_selectingBook][_selectingChapter][_selectingSection].ContainsKey(_baseDifficulty))
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			if ((bool)_buttonSort)
			{
				_buttonSort.SetGoActive(bActive: true);
			}
			bool flag = TrainingEventUtil.IsDifficultyHasBrowsable(_selectingBook, _selectingChapter, _selectingSection, _baseDifficulty);
			_btn.isEnabled = flag;
			if (_spLock != null)
			{
				_spLock.gameObject.SetGoActive(!flag);
			}
			_spFrame.gameObject.SetGoActive(_baseDifficulty == _selectingDifficulty);
		}
	}
}
