using System;
using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerGuild.Transmute;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelTransmute : PanelBase
	{
		[SerializeField]
		private UITransmute _uiTransmute;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private readonly int BG_ENTER = 1;

		private readonly int UPGRADE_ENTER = 11;

		private readonly int UPGRADE_EXIT = 12;

		private readonly int RECREATE_ENTER = 21;

		private readonly int RECREATE_EXIT = 22;

		private readonly int ENCHANT_ENTER = 31;

		private readonly int ENCHANT_EXIT = 32;

		private bool _isEnter;

		private Action _cbBack;

		private EventDispatcher<PanelTransmuteEvent> _event;

		public EventDispatcher<PanelTransmuteEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelTransmuteEvent>();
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
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (BR.GPanelMgr != null)
			{
				BR.GPanelMgr.PushReturnEvent(Exit);
			}
			Reset();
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
			_cbBack = null;
		}

		private void Reset()
		{
		}

		private void Close()
		{
			BR.GCorePanelMgr.ClosePanel("panel_transmute");
			if (_cbBack != null)
			{
				_cbBack();
			}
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
				uIPlayTween.resetIfDisabled = true;
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[UPGRADE_EXIT].onFinished, Close, oneShot: false);
			EventDelegate.Add(_uiTweens[RECREATE_EXIT].onFinished, Close, oneShot: false);
			EventDelegate.Add(_uiTweens[ENCHANT_EXIT].onFinished, Close, oneShot: false);
		}

		public void EnterUpgrade(TransmuteType transmuteType, Action back = null)
		{
			if (!_isEnter)
			{
				_cbBack = back;
				_isEnter = true;
				if (_uiTweens.ContainsKey(UPGRADE_ENTER))
				{
					_uiTweens[UPGRADE_ENTER].Play(forward: true);
				}
				if (_uiTweens.ContainsKey(BG_ENTER))
				{
					_uiTweens[BG_ENTER].Play(forward: true);
				}
				_uiTransmute.TransmuteType = transmuteType;
				_uiTransmute.GoUpgrade();
			}
		}

		public void EnterEnchant(TransmuteType transmuteType, Action back = null)
		{
			if (!_isEnter)
			{
				_cbBack = back;
				_isEnter = true;
				if (_uiTweens.ContainsKey(ENCHANT_ENTER))
				{
					_uiTweens[ENCHANT_ENTER].Play(forward: true);
				}
				if (_uiTweens.ContainsKey(BG_ENTER))
				{
					_uiTweens[BG_ENTER].Play(forward: true);
				}
				_uiTransmute.TransmuteType = transmuteType;
				_uiTransmute.GoEnchant();
			}
		}

		public void EnterRecreate(TransmuteType transmuteType)
		{
			if (!_isEnter)
			{
				_isEnter = true;
				if (_uiTweens.ContainsKey(RECREATE_ENTER))
				{
					_uiTweens[RECREATE_ENTER].Play(forward: true);
				}
				if (_uiTweens.ContainsKey(BG_ENTER))
				{
					_uiTweens[BG_ENTER].Play(forward: true);
				}
				_uiTransmute.TransmuteType = transmuteType;
				_uiTransmute.GoRecreate();
			}
		}

		public void Exit()
		{
			if (_isEnter)
			{
				_isEnter = false;
				Close();
			}
		}
	}
}
