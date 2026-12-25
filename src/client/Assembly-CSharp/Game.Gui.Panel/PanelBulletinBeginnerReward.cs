using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BeginnerReward;
using Game.Player.LoginBonus;
using TitanUtil;

namespace Game.Gui.Panel
{
	public class PanelBulletinBeginnerReward : PanelBase
	{
		private enum TweenGroup
		{
			GoIn = 1,
			GoOut = 999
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

		public UIBeginnerReward _beginnerReward;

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
			SendBeginnerRewardCheckedRPC();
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

		private void BeginnerRewardCloseOnClick()
		{
			if (_btnClickable)
			{
				PlayGoOut();
			}
		}

		private void SendBeginnerRewardCheckedRPC()
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.BeginnerRewardChecked)
			{
				SingletonBase<PlayerLoginBonus>.Instance.SendBeginnerBonusCheckedReq(0f);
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
			_beginnerReward.SetCloseOnClickAction(BeginnerRewardCloseOnClick);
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

		public void OpenBeginnerRewardPage()
		{
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_login_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_login_reward");
			}
			_beginnerReward.ShowContent();
			PlayGoIn();
		}

		private void OnPlayGoInTweenFinish()
		{
			_btnClickable = true;
		}

		public void PlayGoIn()
		{
			_btnClickable = false;
			PlayTweenGroup(TweenGroup.GoIn, forward: true, OnPlayGoInTweenFinish);
		}

		public void PlayGoOut(bool closePanel = true)
		{
			PanelBulletin bulletin = BR.GCorePanelMgr.GetPanel<PanelBulletin>();
			bulletin.PlayGoOut();
			_btnClickable = false;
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
				bulletin.Event.Dispatch(3, new PanelBulletinEvent());
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_beginner_reward");
			};
			PlayTweenGroup(TweenGroup.GoOut, forward: true, cb);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_bulletin_beginner_reward");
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
