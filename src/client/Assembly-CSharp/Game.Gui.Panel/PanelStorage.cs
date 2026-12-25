using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Storage;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelStorage : PanelBase
	{
		[SerializeField]
		private UIStorage _uiStorage;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayExit = 99;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private EventDispatcher<PanelStorageEvent> _event;

		public EventDispatcher<PanelStorageEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelStorageEvent>();
				}
				return _event;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
			_uiStorage.Reset();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			if (_uiTweens != null && _uiTweens.Count > 0)
			{
				_uiTweens.Clear();
			}
			_uiTweens = null;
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

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_storage");
		}

		public void DoOpenToPowderChange()
		{
			if ((bool)_uiStorage)
			{
				_uiStorage.ToggleTab(StorageTab.Quartz);
			}
		}
	}
}
