using System;
using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.LoginBonus;
using TitanUtil;

namespace Game.Gui.Panel
{
	public class PanelBulletinLoginReward : PanelBase
	{
		private enum TweenGroup
		{
			GoIn = 1,
			GoOut = 99
		}

		private class TweenGroupComparer : IEqualityComparer<TweenGroup>
		{
			public bool Equals(TweenGroup x, TweenGroup y)
			{
				return x == y;
			}

			public int GetHashCode(TweenGroup x)
			{
				return (int)x;
			}
		}

		public UILoginBonus _loginBonus;

		private bool _initDone;

		private bool _btnClickable;

		private Dictionary<TweenGroup, UIPlayTween> _uiPlayTweens;

		private Action _closePanelAction;

		private EventDispatcher<PanelBulletinEvent> _evt;

		public EventDispatcher<PanelBulletinEvent> Event
		{
			get
			{
				if (_evt == null)
				{
					_evt = new EventDispatcher<PanelBulletinEvent>();
				}
				return _evt;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			CleanCache();
			if (_evt != null)
			{
				_evt.Dispose();
			}
			_evt = null;
		}

		private void LoginBonusCloseOnClick()
		{
			if (!_btnClickable)
			{
				return;
			}
			PanelBulletin bulletin = BR.GCorePanelMgr.GetPanel<PanelBulletin>();
			if (_loginBonus.HasNextMethod())
			{
				_closePanelAction = delegate
				{
					OpenNextLoginBonusPage();
					bulletin.PlayGoIn();
				};
				PlayGoOut(closePanel: false);
				bulletin.PlayGoOut(closePanel: false);
			}
			else if (bulletin._isLoginBonusAuto)
			{
				_closePanelAction = bulletin.OpenBeginnerReward;
				PlayGoOut(closePanel: false);
			}
			else
			{
				PlayGoOut();
				bulletin.Event.Dispatch(3, new PanelBulletinEvent());
			}
		}

		private void Init()
		{
			if (_initDone)
			{
				return;
			}
			_uiPlayTweens = new Dictionary<TweenGroup, UIPlayTween>(new TweenGroupComparer());
			Array values = Enum.GetValues(typeof(TweenGroup));
			for (int i = 0; i < values.Length; i++)
			{
				TweenGroup key = (TweenGroup)(int)values.GetValue(i);
				_uiPlayTweens.Add(key, base.gameObject.AddComponent<UIPlayTween>());
			}
			foreach (TweenGroup key2 in _uiPlayTweens.Keys)
			{
				UIPlayTween uIPlayTween = _uiPlayTweens[key2];
				uIPlayTween.includeChildren = true;
				uIPlayTween.tweenGroup = (int)key2;
				uIPlayTween.resetOnPlay = true;
			}
			_loginBonus.SetCloseOnClickAction(LoginBonusCloseOnClick);
			_initDone = true;
		}

		private void CleanCache()
		{
			if (_uiPlayTweens != null)
			{
				_uiPlayTweens.Clear();
				_uiPlayTweens = null;
			}
			_closePanelAction = null;
			BR.GResMgr.UnloadUnusedResources();
		}

		public void OpenLoginBonusPage()
		{
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_beginner_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_beginner_reward");
			}
			_loginBonus.ShowRewardUIFromFirstMethod();
			PlayGoIn();
		}

		public void OpenNextLoginBonusPage()
		{
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_beginner_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_beginner_reward");
			}
			_loginBonus.ShowNextMethod();
			PlayGoIn();
		}

		private void OnPlayGoInTweenFinishDo()
		{
			_btnClickable = true;
		}

		private void PlayGoIn()
		{
			_btnClickable = false;
			PlayTweenGroup(TweenGroup.GoIn, forward: true, OnPlayGoInTweenFinishDo);
		}

		private void PlayGoOut(bool closePanel = true)
		{
			_btnClickable = false;
			BR.GCorePanelMgr.GetPanel<PanelBulletin>().PlayGoOut(closePanel: false);
			Action cb = delegate
			{
				_btnClickable = true;
				if (closePanel)
				{
					ClosePanel();
				}
				if (_closePanelAction != null)
				{
					_closePanelAction();
					_closePanelAction = null;
				}
			};
			PlayTweenGroup(TweenGroup.GoOut, forward: true, cb);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_bulletin_login_reward");
		}

		private void PlayTweenGroup(TweenGroup group, bool forward, Action cb)
		{
			if (!_uiPlayTweens.ContainsKey(group))
			{
				Log.Warn("Unknown tween group to play {0}", group);
				return;
			}
			UIPlayTween uIPlayTween = _uiPlayTweens[group];
			if (cb != null)
			{
				EventDelegate.Add(uIPlayTween.onFinished, cb.Invoke, oneShot: true);
			}
			uIPlayTween.Play(forward);
		}
	}
}
