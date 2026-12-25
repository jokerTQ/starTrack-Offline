using System;
using System.Collections.Generic;
using Game.Gui.Panel;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISupportBook : MonoBehaviour
	{
		public int SlotID;

		public UISupportBookCtrl.BookType BookType;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private TweenPosition _tpGoNot;

		[SerializeField]
		private TweenPosition _tpGoIn;

		[SerializeField]
		private TweenScale _tsOnClick;

		[SerializeField]
		private TweenRotation _trOnClick;

		[SerializeField]
		private TweenPosition _tpHover;

		[SerializeField]
		private TweenPosition _tpOpenBook;

		[SerializeField]
		private TweenScale _tsOpenBook;

		[SerializeField]
		private TweenPosition _tpOtherBook;

		[SerializeField]
		private MeshRenderer _canGachaEffect;

		[SerializeField]
		private GameObject _paperClip;

		[SerializeField]
		private UIPlayTween _tipTween;

		private float _offsetPos = 50f;

		public bool lockClick;

		public Action<int, UISupportBookCtrl.BookType> OnBookClick { get; set; }

		public Action<int, bool> OnBookSelect { get; set; }

		public Action OnPlayEnd { get; set; }

		public int BoxID { get; set; }

		public void PlayGoInMove(Action onPlayEnd = null)
		{
			base.gameObject.SetGoActive(bActive: true);
			_tpGoIn.ResetToBeginning();
			OnPlayEnd = onPlayEnd;
			EventDelegate.Add(_tpGoIn.onFinished, RunOnPlayEnd, oneShot: true);
			_tpGoIn.Play(forward: true);
		}

		public void RunOnPlayEnd()
		{
			if (OnPlayEnd != null)
			{
				OnPlayEnd();
			}
		}

		public void SetGoInMove(float Offset, float delay)
		{
			_tpGoIn.from.x = Offset;
			_tpGoIn.to.x = Offset;
			_tpGoIn.delay = delay;
			_tpGoNot.from.x = Offset;
			_tpGoNot.to.x = Offset;
			_tpGoNot.delay = delay * 0.3f;
			_tpHover.from.x = Offset;
			_tpHover.to.x = Offset;
		}

		public void OpenBook()
		{
			OnHover(hover: true);
			OnClick();
		}

		public void PlayHoverMove(bool forward = true, int LeftOrRight = 0)
		{
			if (forward)
			{
				SetHoverMove(LeftOrRight);
				_tpHover.from.x = base.transform.localPosition.x;
				_tpHover.PlayForward();
				_tpHover.ResetToBeginning();
			}
			else
			{
				_tpHover.from.x = _tpGoIn.to.x;
				_tpHover.to.x = base.transform.localPosition.x;
			}
			_tpHover.Play(forward);
		}

		private void SetHoverMove(int LeftOrRight = 0)
		{
			if (LeftOrRight > 0)
			{
				_tpHover.to.x = _tpGoIn.to.x + _offsetPos;
			}
			else if (LeftOrRight == 0)
			{
				_tpHover.to.x = _tpGoIn.to.x;
			}
			else if (LeftOrRight < 0)
			{
				_tpHover.to.x = _tpGoIn.to.x - _offsetPos;
			}
		}

		private void PlaySelectClick(bool forward)
		{
			_tsOnClick.Play(forward);
			_trOnClick.Play(forward);
		}

		public void PlayOpenBook()
		{
			_tpOpenBook.from = base.transform.localPosition;
			_tsOpenBook.from = base.transform.localScale;
			_tpOpenBook.Play(forward: true);
			_tsOpenBook.Play(forward: true);
			lockClick = true;
			Timing.RunCoroutine(OpenBook(forward: true));
			AnimatorOpenBook();
		}

		public void PlayCloseBook()
		{
			_tpOpenBook.from = _tpGoIn.to;
			_tsOpenBook.from = new Vector3(70f, 70f, 70f);
			_tpOpenBook.Play(forward: false);
			_tsOpenBook.Play(forward: false);
			lockClick = true;
			Timing.RunCoroutine(OpenBook(forward: false));
			AnimatorCloseBook();
			_trOnClick.Play(forward: false);
		}

		private IEnumerator<float> OpenBook(bool forward)
		{
			while (_tpOpenBook.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (forward)
			{
				Timing.RunCoroutine(AnimatorOpenCensor());
				InvokeRepeating("PlayBookInfo", 0f, 0.35f);
			}
			else
			{
				Timing.RunCoroutine(CloseCensor());
				_tsOnClick.ResetToBeginning();
			}
		}

		private void PlayBookInfo()
		{
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			panel.uiSupportBookCtrl.PlayShowBookIntro(forward: true);
			panel.uiSupportBookCtrl.PlayShowGachaButton(forward: true);
			CancelInvoke("PlayBookInfo");
		}

		private IEnumerator<float> AnimatorOpenCensor()
		{
			while (InAnimatorOpenCensor())
			{
				yield return Timing.WaitForOneFrame;
			}
			PanelGacha gachaPanel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			gachaPanel.UnLockButton();
		}

		private bool InAnimatorOpenCensor()
		{
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			bool result = true;
			if (currentAnimatorStateInfo.IsName("open_idle") && currentAnimatorStateInfo.normalizedTime > 1f)
			{
				result = false;
			}
			return result;
		}

		private IEnumerator<float> CloseCensor()
		{
			while (_tpOpenBook.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			PanelGacha gachaPanel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			gachaPanel.UnLockButton();
			gachaPanel.uiSupportBookCtrl.lockBookClick(lockbook: false);
			gachaPanel.AutoExitBook();
		}

		public void PlayOtherBookForward(bool BookLeft)
		{
			if (!lockClick)
			{
				_tpOtherBook.from = base.transform.localPosition;
				if (BookLeft)
				{
					_tpOtherBook.to.x = -1000f;
				}
				else
				{
					_tpOtherBook.to.x = 1000f;
				}
				_tpOtherBook.PlayForward();
				Timing.RunCoroutine(OtherBook());
			}
		}

		public void PlayOtherBookReverse()
		{
			Show();
			_tpOtherBook.from = _tpGoIn.to;
			_tpOtherBook.PlayReverse();
		}

		public IEnumerator<float> OtherBook()
		{
			while (_tpOtherBook.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			Hide();
		}

		public void AnimatorOpenBook()
		{
			_animator.SetBool("Status", value: true);
			_animator.SetBool("PlayAnime", value: true);
		}

		public void AnimatorCloseBook()
		{
			_animator.SetBool("PlayAnime", value: true);
			_animator.SetBool("Status", value: false);
		}

		public void SetCanGachaEffect(bool active)
		{
			if ((bool)_canGachaEffect)
			{
				_canGachaEffect.enabled = active;
			}
		}

		public void SetPaperClip(bool active)
		{
			if ((bool)_paperClip)
			{
				if (active)
				{
					_paperClip.transform.localScale = Vector3.one;
				}
				else
				{
					_paperClip.transform.localScale = Vector3.zero;
				}
			}
		}

		private void OnClick()
		{
			if (lockClick)
			{
				return;
			}
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			List<int> validBoxIds = panel.GetValidBoxIds(BookType);
			if (validBoxIds.Count == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(174, null);
				return;
			}
			_tipTween.Play(forward: true);
			PlaySelectClick(forward: true);
			if (OnBookSelect != null)
			{
				OnBookSelect(SlotID, arg2: true);
			}
			BR.GCorePanelMgr.GetPanel<PanelGacha>().SetBookIntroData(BookType);
			PlayOpenBook();
			if (OnBookClick != null)
			{
				OnBookClick(SlotID, BookType);
			}
		}

		public void OnHover(bool hover)
		{
			if (!lockClick)
			{
			}
		}

		public void Show()
		{
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
