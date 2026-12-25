using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Login;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBulletinLogin : PanelBase
	{
		[SerializeField]
		private UIBulletinLoginList _uiBulletinLoginList;

		[SerializeField]
		private UIButton _close;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayExit = 99;

		private Dictionary<int, UIPlayTween> _uiTweens;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
			EventDelegate.Add(_close.onClick, ClickClose);
		}

		protected override void OnPanelDisable()
		{
			EventDelegate.Remove(_close.onClick, ClickClose);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[tweenPlayExit].onFinished, ClosePanel, oneShot: false);
		}

		private void ClickClose()
		{
			if (_uiTweens.ContainsKey(tweenPlayExit))
			{
				_uiTweens[tweenPlayExit].Play(forward: true);
			}
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_bulletin_login");
		}
	}
}
