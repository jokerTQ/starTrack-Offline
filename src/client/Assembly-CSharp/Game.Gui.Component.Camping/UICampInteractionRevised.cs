using System;
using Game.Core.Extension;
using Game.Gui.Component.BgmGallery;
using Game.Gui.Component.Giving;
using UnityEngine;

namespace Game.Gui.Component.Camping
{
	public class UICampInteractionRevised : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptLeave;

		[SerializeField]
		private UIGivingMenu _givingMenu;

		[SerializeField]
		private UIBgmGalleryMenu _bgmMenu;

		[SerializeField]
		private UIButton _btnCancle;

		private bool _isTweenPlaying;

		private Action _uiClosedAction;

		private void Awake()
		{
			_btnCancle.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonCancleOnClick;
		}

		public void SetUIClosedAction(Action action)
		{
			_uiClosedAction = action;
		}

		public void ShowGivingContent()
		{
			_givingMenu.gameObject.SetGoActive(bActive: true);
			_bgmMenu.gameObject.SetGoActive(bActive: false);
			PlayEnter();
		}

		public void ShowBGMGalleryContent()
		{
			_givingMenu.gameObject.SetGoActive(bActive: false);
			_bgmMenu.gameObject.SetGoActive(bActive: true);
			PlayEnter();
		}

		public void ShowRelationShip(string roleUID, int oriRelationValue)
		{
			_givingMenu.gameObject.SetGoActive(bActive: true);
			_bgmMenu.gameObject.SetGoActive(bActive: false);
			_givingMenu.ShowRelationResult(roleUID, oriRelationValue);
		}

		private void ButtonCancleOnClick(GameObject go)
		{
			PlayLeave();
		}

		private void PlayTweenEnterOnFinished()
		{
			_isTweenPlaying = false;
		}

		private void PlayTweenLeaveOnFinished()
		{
			_isTweenPlaying = false;
			if (_uiClosedAction != null)
			{
				_uiClosedAction();
			}
		}

		private void PlayEnter()
		{
			if (!_isTweenPlaying)
			{
				_isTweenPlaying = true;
				EventDelegate.Add(_ptEnter.onFinished, PlayTweenEnterOnFinished, oneShot: true);
				_ptEnter.Play(forward: true);
			}
		}

		private void PlayLeave()
		{
			if (!_isTweenPlaying)
			{
				_isTweenPlaying = true;
				EventDelegate.Add(_ptLeave.onFinished, PlayTweenLeaveOnFinished, oneShot: true);
				_ptLeave.Play(forward: true);
			}
		}
	}
}
