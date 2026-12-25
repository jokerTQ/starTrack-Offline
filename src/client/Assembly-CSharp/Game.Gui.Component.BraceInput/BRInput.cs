using System;
using Game.Common;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.BraceInput
{
	[RequireComponent(typeof(BadWordFilter))]
	public class BRInput : UIInput
	{
		[NonSerialized]
		public bool hasResidue;

		[NonSerialized]
		public string mResidue = string.Empty;

		[SerializeField]
		private int _defaultTextID;

		private static bool mWaitForKeyboard;

		private BadWordFilter wordFilter;

		private int errorCode;

		private static int mIgnoreKey;

		public int DefaultTextID
		{
			get
			{
				return _defaultTextID;
			}
			set
			{
				if (_defaultTextID != value)
				{
					_defaultTextID = value;
					RefreshDefaultText();
				}
			}
		}

		public int ErrorCode => errorCode;

		public new void Submit()
		{
			if (wordFilter != null)
			{
				hasResidue = wordFilter.DirtyFilter(base.value);
				if (hasResidue)
				{
					errorCode = wordFilter.GetErroCode();
					mResidue = wordFilter.GetResdiue();
				}
			}
			base.Submit();
		}

		protected override void Update()
		{
			if (!base.isSelected || mSelectTime == Time.frameCount)
			{
				return;
			}
			if (mDoInit)
			{
				Init();
			}
			if (mWaitForKeyboard)
			{
				if (UIInput.mKeyboard != null && !UIInput.mKeyboard.active)
				{
					return;
				}
				mWaitForKeyboard = false;
			}
			if (mSelectMe != -1 && mSelectMe != Time.frameCount)
			{
				mSelectMe = -1;
				mSelectionEnd = ((!string.IsNullOrEmpty(mValue)) ? mValue.Length : 0);
				UIInput.mDrawStart = 0;
				mSelectionStart = ((!selectAllTextOnFocus) ? mSelectionEnd : 0);
				label.color = activeTextColor;
				RuntimePlatform platform = Application.platform;
				if (platform == RuntimePlatform.IPhonePlayer || platform == RuntimePlatform.Android || platform == RuntimePlatform.WP8Player || platform == RuntimePlatform.BB10Player || platform == RuntimePlatform.MetroPlayerARM || platform == RuntimePlatform.MetroPlayerX64 || platform == RuntimePlatform.MetroPlayerX86)
				{
					TouchScreenKeyboardType touchScreenKeyboardType;
					string text;
					if (base.inputShouldBeHidden)
					{
						TouchScreenKeyboard.hideInput = true;
						touchScreenKeyboardType = (TouchScreenKeyboardType)keyboardType;
						text = "|";
					}
					else if (inputType == InputType.Password)
					{
						TouchScreenKeyboard.hideInput = false;
						touchScreenKeyboardType = TouchScreenKeyboardType.Default;
						text = mValue;
						mSelectionStart = mSelectionEnd;
					}
					else
					{
						TouchScreenKeyboard.hideInput = false;
						touchScreenKeyboardType = (TouchScreenKeyboardType)keyboardType;
						text = mValue;
						mSelectionStart = mSelectionEnd;
					}
					mWaitForKeyboard = true;
					UIInput.mKeyboard = ((inputType != InputType.Password) ? TouchScreenKeyboard.Open(text, touchScreenKeyboardType, !base.inputShouldBeHidden && inputType == InputType.AutoCorrect, label.multiLine && !hideInput, secure: false, alert: false, base.defaultText) : TouchScreenKeyboard.Open(text, touchScreenKeyboardType, autocorrection: false, multiline: false, secure: true));
				}
				else
				{
					Vector2 compositionCursorPos = ((!(UICamera.current != null) || !(UICamera.current.cachedCamera != null)) ? label.worldCorners[0] : UICamera.current.cachedCamera.WorldToScreenPoint(label.worldCorners[0]));
					compositionCursorPos.y = (float)Screen.height - compositionCursorPos.y;
					Input.imeCompositionMode = IMECompositionMode.On;
					Input.compositionCursorPos = compositionCursorPos;
				}
				UpdateLabel();
				if (string.IsNullOrEmpty(Input.inputString))
				{
					return;
				}
			}
			if (UIInput.mKeyboard != null)
			{
				string text2 = ((!UIInput.mKeyboard.done && UIInput.mKeyboard.active) ? UIInput.mKeyboard.text : mCached);
				if (base.inputShouldBeHidden)
				{
					if (text2 != "|")
					{
						if (!string.IsNullOrEmpty(text2))
						{
							Insert(text2.Substring(1));
						}
						else
						{
							DoBackspace();
						}
						UIInput.mKeyboard.text = "|";
					}
				}
				else if (mCached != text2)
				{
					mCached = text2;
					if (!UIInput.mKeyboard.done && UIInput.mKeyboard.active)
					{
						base.value = text2;
					}
				}
				if (UIInput.mKeyboard.done || !UIInput.mKeyboard.active)
				{
					if (!UIInput.mKeyboard.wasCanceled)
					{
						Submit();
					}
					UIInput.mKeyboard = null;
					base.isSelected = false;
					mCached = string.Empty;
				}
			}
			else
			{
				string compositionString = Input.compositionString;
				if (string.IsNullOrEmpty(compositionString) && !string.IsNullOrEmpty(Input.inputString))
				{
					string inputString = Input.inputString;
					if (UIInput.mLastIME != compositionString)
					{
						mSelectionEnd = mSelectionStart;
					}
					for (int i = 0; i < inputString.Length; i++)
					{
						char c = inputString[i];
						if (c >= ' ' && c != '\uf700' && c != '\uf701' && c != '\uf702' && c != '\uf703')
						{
							Insert(c.ToString());
						}
					}
				}
				if (UIInput.mLastIME != compositionString)
				{
					if (string.IsNullOrEmpty(UIInput.mLastIME) && mSelectionEnd != mSelectionStart)
					{
						Insert(string.Empty);
					}
					mSelectionEnd = ((!string.IsNullOrEmpty(compositionString)) ? (mSelectionStart + compositionString.Length) : mSelectionStart);
					UIInput.mLastIME = compositionString;
					UpdateLabel();
					ExecuteOnChange();
				}
			}
			if (mCaret != null && mNextBlink < RealTime.time)
			{
				mNextBlink = RealTime.time + 0.5f;
				mCaret.enabled = !mCaret.enabled;
			}
			if (base.isSelected && mLastAlpha != label.finalAlpha)
			{
				UpdateLabel();
			}
			if (base.Cam == null)
			{
				base.Cam = UICamera.FindCameraForLayer(base.gameObject.layer);
			}
			if (!(base.Cam != null))
			{
				return;
			}
			if (UICamera.GetKeyDown(base.Cam.submitKey0))
			{
				if (onReturnKey == OnReturnKey.NewLine || (onReturnKey == OnReturnKey.Default && label.multiLine && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl) && label.overflowMethod != UILabel.Overflow.ClampContent && validation == Validation.None))
				{
					int num = label.text.Split('\n').Length;
					if (num < label.maxLineCount)
					{
						Insert("\n");
					}
				}
				else
				{
					if (UICamera.controller.current != null)
					{
						UICamera.controller.clickNotification = UICamera.ClickNotification.None;
					}
					UICamera.currentKey = base.Cam.submitKey0;
					Submit();
				}
			}
			if (UICamera.GetKeyDown(base.Cam.submitKey1))
			{
				if (onReturnKey == OnReturnKey.NewLine || (onReturnKey == OnReturnKey.Default && label.multiLine && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl) && label.overflowMethod != UILabel.Overflow.ClampContent && validation == Validation.None))
				{
					int num2 = label.text.Split('\n').Length;
					if (num2 < label.maxLineCount)
					{
						Insert("\n");
					}
				}
				else
				{
					if (UICamera.controller.current != null)
					{
						UICamera.controller.clickNotification = UICamera.ClickNotification.None;
					}
					UICamera.currentKey = base.Cam.submitKey1;
					Submit();
				}
			}
			if (!base.Cam.useKeyboard && UICamera.GetKeyUp(KeyCode.Tab))
			{
				OnKey(KeyCode.Tab);
			}
		}

		protected override void OnSelect(bool isSelected)
		{
			base.OnSelect(isSelected);
		}

		private void OnKey(KeyCode key)
		{
			int frameCount = Time.frameCount;
			if (mIgnoreKey == frameCount)
			{
				return;
			}
			if (key == base.Cam.cancelKey0 || key == base.Cam.cancelKey1)
			{
				mIgnoreKey = frameCount;
				base.isSelected = false;
			}
			else if (key == KeyCode.Tab)
			{
				mIgnoreKey = frameCount;
				base.isSelected = false;
				UIKeyNavigation component = GetComponent<UIKeyNavigation>();
				if (component != null)
				{
					component.OnKey(KeyCode.Tab);
				}
			}
		}

		private void Awake()
		{
			wordFilter = base.gameObject.GetComponent<BadWordFilter>();
			RefreshDefaultText();
		}

		private void RefreshDefaultText()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (label != null)
			{
				BRLabel component = label.GetComponent<BRLabel>();
				if (component != null)
				{
					if (_defaultTextID == 0)
					{
						_defaultTextID = component.textID;
					}
					component.enabled = false;
				}
			}
			if (_defaultTextID != 0)
			{
				base.defaultText = CommonUtil.GetText(_defaultTextID);
			}
		}
	}
}
