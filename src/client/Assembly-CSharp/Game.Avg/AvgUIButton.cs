using System;
using System.Collections.Generic;
using Game.Avg.Event;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Player.General;
using UnityEngine;

namespace Game.Avg
{
	public sealed class AvgUIButton : MonoBehaviour
	{
		private class UIButtonColorStateComparer : IEqualityComparer<UIButtonColor.State>
		{
			private static UIButtonColorStateComparer _inst;

			public static UIButtonColorStateComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new UIButtonColorStateComparer();
					}
					return _inst;
				}
			}

			public bool Equals(UIButtonColor.State x, UIButtonColor.State y)
			{
				return x == y;
			}

			public int GetHashCode(UIButtonColor.State x)
			{
				return (int)x;
			}
		}

		private const string c_skip_remind_save_prefs_key = "Avg_Skipped_";

		[SerializeField]
		private UISprite uiSprite;

		[SerializeField]
		private UILabel uiLabel;

		[SerializeField]
		private bool _isAutoPlay;

		private EventDispatcher<AvgUIButtonEvent> _event;

		private UIButton _btn;

		private Dictionary<UIButtonColor.State, Color> _btnColors;

		private Dictionary<UIButtonColor.State, string> _btnSprites;

		private bool _initDone;

		public EventDispatcher<AvgUIButtonEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<AvgUIButtonEvent>();
				}
				return _event;
			}
			private set
			{
				_event = value;
			}
		}

		public bool Active
		{
			get
			{
				return base.gameObject.activeInHierarchy;
			}
			set
			{
				if (Active != value)
				{
					base.gameObject.SetGoActive(value);
				}
			}
		}

		public int Depth
		{
			set
			{
				if (uiSprite != null)
				{
					uiSprite.depth = value;
				}
				if (uiLabel != null)
				{
					uiLabel.depth = value + 1;
				}
			}
		}

		private string FPlayerSaveKey
		{
			get
			{
				if (!SingletonBase<PlayerGeneral>.FInstanced)
				{
					return null;
				}
				return "Avg_Skipped_" + SingletonBase<PlayerGeneral>.FInstanced.Uid;
			}
		}

		private bool IsAvgSkipConfirmed
		{
			get
			{
				if (string.IsNullOrEmpty(FPlayerSaveKey))
				{
					return false;
				}
				if (!PlayerPrefs.HasKey(FPlayerSaveKey))
				{
					return false;
				}
				int @int = PlayerPrefs.GetInt("Avg_Skipped_" + SingletonBase<PlayerGeneral>.FInstanced.Uid);
				return Convert.ToBoolean(@int);
			}
			set
			{
				if (!string.IsNullOrEmpty(FPlayerSaveKey))
				{
					PlayerPrefs.SetInt(FPlayerSaveKey, Convert.ToInt32(value));
					PlayerPrefs.Save();
				}
			}
		}

		private void OnDragOver()
		{
			Event.Dispatch(3, new AvgUIButtonEvent(base.gameObject));
		}

		private void OnDragout()
		{
			Event.Dispatch(4, new AvgUIButtonEvent(base.gameObject));
		}

		private void OnClick()
		{
			if (_isAutoPlay)
			{
				DoAvgPass();
			}
			else if (IsAvgSkipConfirmed)
			{
				DoAvgPass();
			}
			else if (BR.IsInGame && (bool)BR.GSceneMgr)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(35, DoAvgPass, null);
			}
		}

		private void DoAvgPass(UnitSettingOption[] unitSettingOption = null)
		{
			if ((bool)this && Event != null && (bool)base.gameObject)
			{
				IsAvgSkipConfirmed = true;
				Event.Dispatch(1, new AvgUIButtonEvent(base.gameObject));
			}
		}

		private void OnDestroy()
		{
			UnInit();
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				_btn = GetComponent<UIButton>();
				_btnColors = new Dictionary<UIButtonColor.State, Color>(4, UIButtonColorStateComparer.CommInst);
				_btnSprites = new Dictionary<UIButtonColor.State, string>(4, UIButtonColorStateComparer.CommInst);
				if (_btn != null)
				{
					_btnColors.Add(UIButtonColor.State.Normal, _btn.defaultColor);
					_btnColors.Add(UIButtonColor.State.Hover, _btn.hover);
					_btnColors.Add(UIButtonColor.State.Pressed, _btn.pressed);
					_btnColors.Add(UIButtonColor.State.Disabled, _btn.disabledColor);
					_btnSprites.Add(UIButtonColor.State.Normal, _btn.normalSprite);
					_btnSprites.Add(UIButtonColor.State.Hover, _btn.hoverSprite);
					_btnSprites.Add(UIButtonColor.State.Pressed, _btn.pressedSprite);
					_btnSprites.Add(UIButtonColor.State.Disabled, _btn.disabledSprite);
				}
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_btn = null;
				_btnColors.Clear();
				_btnColors = null;
				_btnSprites.Clear();
				_btnSprites = null;
			}
		}

		public void ReplaceState(UIButtonColor.State state)
		{
			Init();
			if (!_btn)
			{
				_btn.defaultColor = _btnColors[state];
				_btn.normalSprite = _btnSprites[state];
				_btn.SetState(state, immediate: true);
			}
		}
	}
}
