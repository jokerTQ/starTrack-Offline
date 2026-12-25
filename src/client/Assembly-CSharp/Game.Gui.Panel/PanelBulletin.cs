using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Bulletin;
using Game.Player.LoginBonus;
using Game.Player.Trigger;
using Game.Scene;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelBulletin : PanelBase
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

		[SerializeField]
		private UIBulletin _bulletin;

		private bool _initDone;

		private bool _btnClickable;

		public bool _isBulletinAuto;

		public bool _isLoginBonusAuto;

		private Dictionary<TweenGroup, UIPlayTween> _uiPlayTweens;

		private Action _closePanelAction;

		private bool _mbGoOutClose;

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

		public UIBulletin Uibulletin => _bulletin;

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

		public void OpenBulletin(bool isAuto)
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.Active)
			{
				ClosePanel();
				return;
			}
			_isBulletinAuto = isAuto;
			OpenBulletinPage();
		}

		public void OpenLoginBonus(bool isAuto)
		{
			PanelUtil.CheckToLaunchPanel("panel_bulletin_login_reward", PanelAnchor.Center, delegate
			{
				if (!SingletonBase<PlayerLoginBonus>.Instance.Active)
				{
					BR.GCorePanelMgr.GetPanel<PanelBulletinLoginReward>().ClosePanel();
					ClosePanel();
				}
				else
				{
					_isLoginBonusAuto = isAuto;
					_bulletin.gameObject.SetGoActive(bActive: false);
					BR.GCorePanelMgr.GetPanel<PanelBulletinLoginReward>().OpenLoginBonusPage();
					PlayGoIn();
				}
			}, PanelControlOption.ActivePanel, -1);
		}

		public void OpenBeginnerReward()
		{
			PanelUtil.CheckToLaunchPanel("panel_bulletin_beginner_reward", PanelAnchor.Center, OnOpenBeginnerLaunchPanelBeginnerRewardDo, PanelControlOption.ActivePanel, -1);
		}

		private void BulletinTriggerOnClick(int triggerID)
		{
			if (!_btnClickable)
			{
				return;
			}
			if (!TriggerUtil.CheckAllConditions(triggerID))
			{
				BR.GSceneMgr.ShowConfirmMsg(1046, null);
			}
			else if (IsTriggerOpenUrl(triggerID))
			{
				SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(triggerID);
			}
			else if (IsTriggerShowPanel(triggerID))
			{
				_closePanelAction = delegate
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(triggerID);
				};
				PlayGoOut();
			}
		}

		private void BulletinCloseOnClick()
		{
			if (_btnClickable)
			{
				_closePanelAction = OnClickClosePanelDo;
				PlayGoOut();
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
			_bulletin.SetTriggerButtonOnClickAction(BulletinTriggerOnClick);
			_bulletin.SetCloseOnClickAction(BulletinCloseOnClick);
			_bulletin.gameObject.SetGoActive(bActive: false);
			_initDone = true;
			if (!SingletonBase<PlayerLoginBonus>.Instance.AllLoginBonusGroupChecked)
			{
				Event.AddNotExistListener(3, OnAllRewardsChecked);
			}
		}

		private void CleanCache()
		{
			if (_uiPlayTweens != null)
			{
				_uiPlayTweens.Clear();
				_uiPlayTweens = null;
			}
			_closePanelAction = null;
		}

		private void OpenBulletinPage()
		{
			_bulletin.gameObject.SetGoActive(bActive: true);
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_login_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_login_reward");
			}
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_beginner_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_beginner_reward");
			}
			_bulletin.ShowContent();
			PlayGoIn();
		}

		private void OnPlayGoInFinishDo()
		{
			_btnClickable = true;
		}

		public void PlayGoIn()
		{
			_btnClickable = false;
			PlayTweenGroup(TweenGroup.GoIn, forward: true, OnPlayGoInFinishDo);
		}

		private void OnPlayGoOutFinshDo()
		{
			_btnClickable = true;
			if (_mbGoOutClose)
			{
				_mbGoOutClose = false;
				ClosePanel();
			}
			if (_closePanelAction != null)
			{
				_closePanelAction();
				_closePanelAction = null;
			}
		}

		public void PlayGoOut(bool closePanel = true)
		{
			_btnClickable = false;
			_mbGoOutClose = closePanel;
			PlayTweenGroup(TweenGroup.GoOut, forward: true, OnPlayGoOutFinshDo);
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_bulletin");
			if (BR.GCorePanelMgr.HasPanel("panel_bulletin_login_reward"))
			{
				BR.GCorePanelMgr.ClosePanel("panel_bulletin_login_reward");
			}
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

		private bool IsTriggerShowPanel(int triggerID)
		{
			return RTDesignUtil.TriggerForm.HasAction(triggerID, 61441);
		}

		private bool IsTriggerOpenUrl(int triggerID)
		{
			return RTDesignUtil.TriggerForm.HasAction(triggerID, 8368);
		}

		private void OnOpenBeginnerLaunchPanelBeginnerRewardDo()
		{
			if (BR.GCorePanelMgr.GetPanel<PanelBulletinBeginnerReward>()._beginnerReward.IsAllCharReceived)
			{
				BR.GCorePanelMgr.GetPanel<PanelBulletinBeginnerReward>().ClosePanel();
				ClosePanel();
				Event.Dispatch(3, new PanelBulletinEvent());
			}
			else
			{
				_bulletin.gameObject.SetGoActive(bActive: false);
				BR.GCorePanelMgr.GetPanel<PanelBulletinBeginnerReward>().OpenBeginnerRewardPage();
				PlayGoIn();
			}
		}

		private void OnClickClosePanelDo()
		{
			if (!SingletonBase<PlayerLoginBonus>.Instance.AllLoginBonusGroupChecked)
			{
				Event.Dispatch(1, new PanelBulletinEvent());
			}
			else if (_isBulletinAuto)
			{
				Event.Dispatch(2, new PanelBulletinEvent());
			}
		}

		private void OnAllRewardsChecked(PanelBulletinEvent e)
		{
			Event.RemoveExistListener(3, OnAllRewardsChecked);
			SceneExploration.Instance.GetSubScene<SubSceneDistrict>().ShowNotRecharge();
		}
	}
}
