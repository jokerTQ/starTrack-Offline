using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Rank;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRanking : PanelBase
	{
		[SerializeField]
		private UIPlayTween _FadeIn;

		[SerializeField]
		private UIPlayTween _FadeOut;

		[SerializeField]
		private UILabel _topHighScore;

		[SerializeField]
		private UILabel _playerScore;

		[SerializeField]
		private UILabel _playerRank;

		[SerializeField]
		private UIRanking uiRanking;

		private EventDispatcher<PanelRankingEvent> _event;

		private readonly int TWEEN_ENTER_CHALLENGE = 1;

		private Dictionary<int, List<UIPlayTween>> _uiTweens;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		public EventDispatcher<PanelRankingEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelRankingEvent>();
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
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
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
			_uiTweens = new Dictionary<int, List<UIPlayTween>>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup].Add(uIPlayTween);
					continue;
				}
				_uiTweens.Add(uIPlayTween.tweenGroup, new List<UIPlayTween> { uIPlayTween });
			}
			AddEventDelegate(TWEEN_ENTER_CHALLENGE, ClosePanel);
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			for (int i = 0; i < _uiTweens[id].Count; i++)
			{
				EventDelegate.Add(_uiTweens[id][i].onFinished, callback);
			}
		}

		public void OpenPanel()
		{
			uiRanking.Init();
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_ranking");
		}
	}
}
