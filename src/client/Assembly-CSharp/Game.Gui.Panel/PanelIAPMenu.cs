using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.IAPMenu;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelIAPMenu : PanelBase
	{
		[SerializeField]
		private UIIAPMenu _uiIAPMenu;

		private readonly int tweenPlayEnter = 1;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private EventDispatcher<PanelIAPMenuEvent> _event;

		public EventDispatcher<PanelIAPMenuEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelIAPMenuEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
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
		}

		public void OpenPanel(List<R_DesignGachaBoxRow> gachaRows)
		{
			_uiIAPMenu.InitGachaBanner();
			_uiIAPMenu.SetGachaBanner(gachaRows);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_iapmenu");
		}
	}
}
