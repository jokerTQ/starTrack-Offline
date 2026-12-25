using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaSackCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIGachaLetterCtrl _uiGachaLetterCtrl;

		[SerializeField]
		private TweenPosition _tpIncludeBookPos;

		[SerializeField]
		private TweenRotation _trSackSendRot;

		[SerializeField]
		private TweenPosition _tpSackSendPos;

		[SerializeField]
		private Animator _animatorSackHigh;

		[SerializeField]
		private Animator _animatorSack;

		private UISupportBookCtrl.BookType _bookType;

		public void SelectSack(UISupportBookCtrl.BookType bookType)
		{
			_bookType = bookType;
			switch (_bookType)
			{
			case UISupportBookCtrl.BookType.Tale:
			case UISupportBookCtrl.BookType.Gem:
			case UISupportBookCtrl.BookType.Tutorial:
				_animatorSackHigh.gameObject.SetGoActive(bActive: true);
				_animatorSack.gameObject.SetGoActive(bActive: false);
				break;
			case UISupportBookCtrl.BookType.Friendly:
				_animatorSackHigh.gameObject.SetGoActive(bActive: false);
				_animatorSack.gameObject.SetGoActive(bActive: true);
				break;
			}
		}

		public void PlaySend()
		{
			_tpIncludeBookPos.ResetToBeginning();
			_tpIncludeBookPos.Play(forward: true);
			AnimatorOpen();
			Timing.RunCoroutine(PlaySendGo(), GetInstanceID());
		}

		private IEnumerator<float> PlaySendGo()
		{
			while (_tpIncludeBookPos.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			_trSackSendRot.ResetToBeginning();
			_trSackSendRot.Play(forward: true);
			_tpSackSendPos.ResetToBeginning();
			_tpSackSendPos.Play(forward: true);
			AnimatorClose();
			Timing.RunCoroutine(PlaySendGoEnd(), GetInstanceID());
		}

		private IEnumerator<float> PlaySendGoEnd()
		{
			while (_trSackSendRot.enabled)
			{
				yield return Timing.WaitForOneFrame;
			}
			_uiGachaLetterCtrl.PlayLettersShow();
		}

		public void SkipPlaySendSack()
		{
			Timing.KillCoroutines(GetInstanceID());
			_tpIncludeBookPos.Stop();
			_trSackSendRot.Stop();
			_tpSackSendPos.Stop();
			_tpIncludeBookPos.ResetToBeginning();
			_uiGachaLetterCtrl.SkipPlayLettetsShow();
		}

		public void AnimatorClose()
		{
			switch (_bookType)
			{
			case UISupportBookCtrl.BookType.Tale:
			case UISupportBookCtrl.BookType.Gem:
			case UISupportBookCtrl.BookType.Tutorial:
				_animatorSackHigh.SetBool("PlayAnime", value: true);
				_animatorSackHigh.SetBool("Status", value: false);
				break;
			case UISupportBookCtrl.BookType.Friendly:
				_animatorSack.SetBool("PlayAnime", value: true);
				_animatorSack.SetBool("Status", value: false);
				break;
			}
		}

		public void AnimatorOpen()
		{
			switch (_bookType)
			{
			case UISupportBookCtrl.BookType.Tale:
			case UISupportBookCtrl.BookType.Gem:
			case UISupportBookCtrl.BookType.Tutorial:
				_animatorSackHigh.SetBool("Status", value: true);
				break;
			case UISupportBookCtrl.BookType.Friendly:
				_animatorSack.SetBool("Status", value: true);
				break;
			}
		}
	}
}
