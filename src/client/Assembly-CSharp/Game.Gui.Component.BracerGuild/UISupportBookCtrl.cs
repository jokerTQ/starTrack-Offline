using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Panel;
using Game.Player.Gacha;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISupportBookCtrl : MonoBehaviour
	{
		public enum BookType
		{
			Tale = 1,
			Gem,
			Friendly,
			Tutorial
		}

		public PanelGacha gachaPanel;

		public float bookEnteringSpacing = 230f;

		public float bookEnteringDelay = 0.3f;

		[SerializeField]
		private UIGachaSackCtrl _uSackCtrl;

		[SerializeField]
		private UISupportBook _friendlyBook;

		[SerializeField]
		private UISupportBook _gemBook;

		[SerializeField]
		private UISupportBook _taleBook;

		[SerializeField]
		private UISupportBook _tutorialBook;

		[SerializeField]
		private TweenAlpha _taBookIntro;

		[SerializeField]
		private TweenPosition _tpBookSendPos;

		[SerializeField]
		private TweenRotation _trBookSendRot;

		[SerializeField]
		private TweenScale _tsBookSendScale;

		[SerializeField]
		private TweenPosition _tpBookReturn;

		[SerializeField]
		private UIPlayTween _ptCredit;

		[SerializeField]
		private UIPlayTween _ptOther;

		[SerializeField]
		private GameObject _objIdle;

		private readonly int audio130 = 130;

		private List<UISupportBook> _books;

		private int _openBookId;

		private int _booksCountOff;

		private BookType _openBookType = BookType.Gem;

		private bool _openBookFl;

		public UIGachaSackCtrl UISackCtrl => _uSackCtrl;

		public void BookGoIn()
		{
			_booksCountOff = 0;
			PlayBooksEntering(booksCountOff);
			lockBookClick(lockbook: false);
			Timing.RunCoroutine(BookGoInEnd());
		}

		public IEnumerator<float> BookGoInEnd()
		{
			while (_booksCountOff < _books.Count)
			{
				yield return Timing.WaitForOneFrame;
			}
			BR.GCorePanelMgr.GetPanel<PanelGacha>().UnLockButton();
			if (_openBookFl)
			{
				OpenBook();
				_openBookFl = false;
			}
		}

		public void InitBooks(List<BookType> bookType)
		{
			HideBook();
			_books = new List<UISupportBook>();
			float num = 0.5f * bookEnteringSpacing * 2f;
			for (int i = 0; i < bookType.Count; i++)
			{
				_books.Add(GetBookObject(bookType[i]));
				_books[i].gameObject.SetGoActive(bActive: true);
				_books[i].SlotID = i;
				_books[i].BookType = bookType[i];
				_books[i].OnBookClick = OnClickBook;
				_books[i].OnBookSelect = SetBooksHoverMove;
				_books[i].SetCanGachaEffect(active: false);
				float offset = ((i != 3) ? (0f - num + bookEnteringSpacing * (float)i) : (0f - num + bookEnteringSpacing * (float)(i - 3)));
				_books[i].SetGoInMove(offset, bookEnteringDelay * (float)i);
			}
		}

		public void SetOpenBook(BookType bookType)
		{
			_openBookType = bookType;
			_openBookFl = true;
		}

		private void OpenBook()
		{
			HoverBook(hover: false);
			UISupportBook bookObject = GetBookObject(_openBookType);
			if (bookObject != null)
			{
				bookObject.OpenBook();
			}
		}

		public void HoverBook(bool hover)
		{
			if (_books != null)
			{
				for (int i = 0; i < _books.Count; i++)
				{
					_books[i].OnHover(hover);
				}
			}
		}

		public void lockBookClick(bool lockbook)
		{
			for (int i = 0; i < _books.Count; i++)
			{
				_books[i].lockClick = lockbook;
			}
		}

		public void PlayShowBookIntro(bool forward)
		{
			_taBookIntro.Play(forward);
		}

		public void PlayShowGachaButton(bool forward)
		{
			_ptCredit.Play(forward);
			_ptOther.Play(forward);
			_objIdle.SetGoActive(forward);
		}

		public UISupportBook GetLastUISupportBook()
		{
			return _books[_openBookId];
		}

		private void OnClickBook(int bookID, BookType bookType)
		{
			BooksClickForward(bookID);
			_uSackCtrl.SelectSack(bookType);
		}

		private void BooksClickForward(int bookID)
		{
			SetlockPreviousButton(lockButton: true);
			for (int i = 0; i < _books.Count; i++)
			{
				if (i == bookID)
				{
					_openBookId = bookID;
				}
				else if (i < bookID)
				{
					_books[i].PlayOtherBookForward(BookLeft: true);
				}
				else if (i > bookID)
				{
					_books[i].PlayOtherBookForward(BookLeft: false);
				}
			}
			gachaPanel.SetStep(PanelGacha.GachaShowStatus.Book);
			lockBookClick(lockbook: true);
		}

		private void SetBooksHoverMove(int bookID, bool forward)
		{
			int num = 0;
			for (int i = 0; i < _books.Count; i++)
			{
				num = ((i != 3) ? i : (i - 2));
				if (num < bookID)
				{
					_books[i].PlayHoverMove(forward, -1);
				}
				else if (i > bookID)
				{
					_books[i].PlayHoverMove(forward, 1);
				}
			}
		}

		public void CloseBook()
		{
			PlayShowBookIntro(forward: false);
			PlayShowGachaButton(forward: false);
			Timing.RunCoroutine(CloseBookEnd());
		}

		private IEnumerator<float> CloseBookEnd()
		{
			while (_taBookIntro.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			BooksClickReverse();
		}

		private void BooksClickReverse()
		{
			SetlockPreviousButton(lockButton: true);
			bool flag = false;
			for (int i = 0; i < _books.Count; i++)
			{
				if (i != _openBookId)
				{
					_books[i].PlayOtherBookReverse();
				}
				else
				{
					_books[i].PlayCloseBook();
				}
				flag = CanGacha(_books[i].BookType);
				_books[i].SetCanGachaEffect(flag);
			}
		}

		public void SendBook()
		{
			PlayShowBookIntro(forward: false);
			Timing.RunCoroutine(PlaySendBook(), GetInstanceID());
		}

		private IEnumerator<float> PlaySendBook()
		{
			while (_taBookIntro.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			_tsBookSendScale.Play(forward: true);
			_trBookSendRot.ResetToBeginning();
			_trBookSendRot.Play(forward: true);
			_tpBookSendPos.ResetToBeginning();
			_tpBookSendPos.Play(forward: true);
			_uSackCtrl.PlaySend();
			_books[_openBookId].AnimatorCloseBook();
			PlayShowGachaButton(forward: false);
			gachaPanel.PlayAudio(audio130);
			Timing.RunCoroutine(PlaySendBookEnd(), GetInstanceID());
		}

		private IEnumerator<float> PlaySendBookEnd()
		{
			while (_tpBookSendPos.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			_books[_openBookId].gameObject.SetGoActive(bActive: false);
		}

		public void SkipPlaySendBook()
		{
			Timing.KillCoroutines(GetInstanceID());
			_trBookSendRot.Stop();
			_tpBookSendPos.Stop();
			PlayShowGachaButton(forward: false);
			gachaPanel.StopAudio(audio130);
			_books[_openBookId].gameObject.SetGoActive(bActive: false);
			_uSackCtrl.SkipPlaySendSack();
		}

		public void SendBookReturn()
		{
			_books[_openBookId].gameObject.SetGoActive(bActive: true);
			_tsBookSendScale.Play(forward: false);
			_tpBookReturn.ResetToBeginning();
			_tpBookReturn.Play(forward: true);
			_books[_openBookId].AnimatorOpenBook();
			Timing.RunCoroutine(ReturEnd());
		}

		private IEnumerator<float> ReturEnd()
		{
			while (_tpBookReturn.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			PlayShowBookIntro(forward: true);
			PlayShowGachaButton(forward: true);
			SetlockPreviousButton(lockButton: false);
			while (_taBookIntro.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			gachaPanel.AutoExitBook();
		}

		public UISupportBook GetBookObject(BookType type)
		{
			switch (type)
			{
			case BookType.Friendly:
				return _friendlyBook;
			case BookType.Gem:
				return _gemBook;
			case BookType.Tale:
				return _taleBook;
			case BookType.Tutorial:
				return _tutorialBook;
			default:
				Log.Error("Gacha initialization, Without this book");
				return null;
			}
		}

		private void HideBook()
		{
			_friendlyBook.gameObject.SetGoActive(bActive: false);
			_gemBook.gameObject.SetGoActive(bActive: false);
			_taleBook.gameObject.SetGoActive(bActive: false);
			_tutorialBook.gameObject.SetGoActive(bActive: false);
			_objIdle.SetGoActive(bActive: false);
		}

		private bool CanGacha(BookType bookType)
		{
			List<int> validBoxIds = gachaPanel.GetValidBoxIds(bookType);
			for (int i = 0; i < validBoxIds.Count; i++)
			{
				if (SingletonBase<PlayerGacha>.Instance.CanGacha(validBoxIds[i]))
				{
					return true;
				}
			}
			return false;
		}

		private void PlayBooksEntering(Action onBooksPlayEnd = null)
		{
			bool flag = false;
			for (int i = 0; i < _books.Count; i++)
			{
				_books[i].PlayGoInMove(onBooksPlayEnd);
				flag = CanGacha(_books[i].BookType);
				_books[i].SetCanGachaEffect(flag);
			}
		}

		private void booksCountOff()
		{
			_booksCountOff++;
		}

		private void SetlockPreviousButton(bool lockButton)
		{
			if (lockButton)
			{
				gachaPanel.LockButton();
			}
			else
			{
				gachaPanel.UnLockButton();
			}
		}

		private void Awake()
		{
			HideBook();
			_ptCredit.resetOnPlay = false;
			_ptCredit.resetIfDisabled = false;
			_ptOther.resetOnPlay = false;
			_ptOther.resetIfDisabled = false;
		}

		private void Start()
		{
			_taBookIntro.GetComponent<UIWidget>().alpha = 0f;
		}
	}
}
