using System.Collections.Generic;
using Game.Common.Effect.ImageEffects;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Tutorial;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelUtilityTutorial : PanelBase
	{
		public const int CHANNEL_MODIFY = 1;

		public const int CHANNEL_UPDATE = 2;

		[SerializeField]
		public UIBookTutorial _BookTutorial;

		[SerializeField]
		private UIInterActTutorial _InterActTutorial;

		[SerializeField]
		private IFXNGUIBlurEffect _blurEffect;

		public static EventDispatcher<PanelUtilityTutorialEvent> _event;

		private Dictionary<int, List<UIPlayTween>> _uiTweens;

		public static R_DesignTutorialRow tutRow;

		public static EventDispatcher<PanelUtilityTutorialEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelUtilityTutorialEvent>();
				}
				return _event;
			}
		}

		protected override bool NeedShrinkSizeOnScreenSet => true;

		public static void ClearStaticRef()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Event.Dispatch(1, new PanelUtilityTutorialEvent());
		}

		protected override void OnPanelDisable()
		{
			Event.Dispatch(2, new PanelUtilityTutorialEvent());
		}

		protected override void OnPanelDestroy()
		{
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
		}
	}
}
