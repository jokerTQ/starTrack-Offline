using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common.Remote;
using UnityEngine;

namespace Game.Gui.Component.Common.Disc
{
	public abstract class UIDiscBase<T, U> : MonoBehaviour where U : UIDiscBtnBase<T>
	{
		[SerializeField]
		private GameObject _circle;

		[SerializeField]
		private List<U> _circleBtns = new List<U>();

		[SerializeField]
		private float _rotateSpeed = 5f;

		[SerializeField]
		private AudioClip _rotateAudioClip;

		[SerializeField]
		[Range(0f, 1f)]
		private float _volume = 1f;

		[Range(0f, 2f)]
		[SerializeField]
		private float _pitch = 1f;

		[SerializeField]
		private GameObject _mouseSelectAnchor;

		[SerializeField]
		private UIRemoteCtrl _groupCheacker;

		private List<U> _allBtns;

		private int _wheel;

		private float _currentAngle;

		private float _endAngle;

		private int _index;

		private bool _alreadySetMouse;

		protected Dictionary<int, UIPlayTween> TweenDic { get; private set; }

		private float RotateAngle
		{
			get
			{
				int num = _index + _wheel;
				if (num < 0)
				{
					num = _circleBtns.Count - 1;
				}
				else if (num > _circleBtns.Count - 1)
				{
					num = 0;
				}
				U val = _circleBtns[num];
				Vector3 localPosition = val.transform.localPosition;
				U val2 = _circleBtns[_index];
				Vector3 localPosition2 = val2.transform.localPosition;
				float num2 = Angle360(localPosition, localPosition2, _wheel);
				_index = num;
				return num2 * (float)_wheel;
			}
		}

		protected T CurrentSelect
		{
			get
			{
				U val = _circleBtns[_index];
				return val.EnButton;
			}
		}

		private bool Enable
		{
			get
			{
				if (_circleBtns.Count == 0)
				{
					return false;
				}
				for (int i = 0; i < _circleBtns.Count; i++)
				{
					U val = _circleBtns[i];
					if (val.enabled)
					{
						U val2 = _circleBtns[i];
						if (!val2.IsVisible)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		public Action OnPlayEnd { get; set; }

		protected bool IsRotate { get; set; }

		protected List<U> Buttons => _allBtns;

		public void Play()
		{
			OnPlay();
		}

		public void Hide()
		{
			IsRotate = false;
			OnReset();
		}

		public void Lock(T type)
		{
			for (int i = 0; i < Buttons.Count; i++)
			{
				U val = Buttons[i];
				if (val.EnButton.Equals(type))
				{
					U val2 = Buttons[i];
					val2.BtnEnabled = false;
				}
			}
		}

		public void UnLock(T type)
		{
			for (int i = 0; i < Buttons.Count; i++)
			{
				U val = Buttons[i];
				if (val.EnButton.Equals(type))
				{
					U val2 = Buttons[i];
					val2.BtnEnabled = true;
				}
			}
		}

		public void UnLockAll()
		{
			for (int i = 0; i < Buttons.Count; i++)
			{
				U val = Buttons[i];
				val.BtnEnabled = true;
			}
		}

		public void PlayEndCB()
		{
			IsRotate = true;
			OnPlayEnd.SafeInvoke();
		}

		public void ResetEndCB()
		{
			IsRotate = false;
		}

		protected void Up()
		{
			_wheel = 1;
		}

		protected void Down()
		{
			_wheel = -1;
		}

		private void Awake()
		{
			_allBtns = new List<U>(GetComponentsInChildren<U>());
			TweenDic = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = GetComponentsInChildren<UIPlayTween>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!TweenDic.ContainsKey(componentsInChildren[i].tweenGroup))
				{
					TweenDic.Add(componentsInChildren[i].tweenGroup, componentsInChildren[i]);
				}
			}
			for (int j = 0; j < _allBtns.Count; j++)
			{
				U val = _allBtns[j];
				val.OnClickCB = ButtonClick;
			}
			On_UIDisc_Awake();
		}

		protected virtual void OnDestroy()
		{
			if (TweenDic != null && TweenDic.Count > 0)
			{
				TweenDic.Clear();
			}
			TweenDic = null;
			if (_allBtns != null && _allBtns.Count > 0)
			{
				_allBtns.Clear();
			}
			_allBtns = null;
		}

		protected abstract void On_UIDisc_Awake();

		protected abstract void OnPlay();

		protected abstract void OnReset();

		protected abstract void OnButtonClick(T enBtn, bool isHeavy);

		protected virtual void OnRotateDisc()
		{
			if (ClientPrefs.REMOTE_SETTING.Remote && _groupCheacker != null && !_groupCheacker.enabled && PlatformDefine.Type != 0)
			{
				_alreadySetMouse = false;
				return;
			}
			if (!_alreadySetMouse)
			{
				_alreadySetMouse = true;
			}
			if (RemoteInput.GetKeyDown(RemoteKey.Down))
			{
				Down();
			}
			if (RemoteInput.GetKeyDown(RemoteKey.Up))
			{
				Up();
			}
		}

		protected virtual void OnDiscSelect()
		{
			if ((!ClientPrefs.REMOTE_SETTING.Remote || !(_groupCheacker != null) || _groupCheacker.enabled || PlatformDefine.Type == PlatformsType.Web) && RemoteInput.GetKeyUp(RemoteKey.Key1))
			{
				ButtonClick(CurrentSelect, isHeavy: false);
			}
		}

		private void RotateDisc()
		{
			if (IsRotate)
			{
				_wheel = 0;
				if (Input.GetAxis("Mouse ScrollWheel") > 0f)
				{
					Down();
				}
				else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
				{
					Up();
				}
				OnRotateDisc();
				if (_wheel != 0)
				{
					_endAngle += RotateAngle;
					DiscRotate();
				}
				_currentAngle = EaseIn(_currentAngle, _endAngle, _rotateSpeed);
				_circle.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, _currentAngle));
				if (_currentAngle == _endAngle)
				{
					_endAngle %= 360f;
					_currentAngle = _endAngle;
				}
				for (int i = 0; i < _circleBtns.Count; i++)
				{
					U val = _circleBtns[i];
					val.transform.rotation = Quaternion.Euler(Vector3.zero);
				}
				OnDiscSelect();
			}
		}

		private void DiscRotate()
		{
			if ((bool)_rotateAudioClip)
			{
				NGUITools.PlaySound(_rotateAudioClip, _volume, _pitch);
			}
		}

		protected void ButtonClick(T enBtn, bool isHeavy)
		{
			if (!IsRotate)
			{
				return;
			}
			for (int i = 0; i < Buttons.Count; i++)
			{
				U val = Buttons[i];
				if (val.EnButton.Equals(enBtn))
				{
					U val2 = Buttons[i];
					if (!val2.BtnEnabled)
					{
						return;
					}
				}
			}
			OnButtonClick(enBtn, isHeavy);
			IsRotate = false;
			OnReset();
		}

		private float EaseIn(float start, float end, float speed)
		{
			float num = end - start;
			float num2 = num * Time.deltaTime * speed;
			if (num > 0f)
			{
				if (end <= start + num2 + 0.5f)
				{
					return end;
				}
			}
			else if (end >= start + num2 - 0.5f)
			{
				return end;
			}
			return start + num2;
		}

		private float Angle360(Vector3 from, Vector3 to, float direction)
		{
			direction = Mathf.Sign(direction);
			float num = Vector3.Angle(from, to);
			Vector3 vector = Vector3.Cross(from, to);
			if (vector.z < 0f && direction > 0f)
			{
				num = 360f - num;
			}
			if (vector.z > 0f && direction < 0f)
			{
				num = 360f - num;
			}
			return num;
		}
	}
}
