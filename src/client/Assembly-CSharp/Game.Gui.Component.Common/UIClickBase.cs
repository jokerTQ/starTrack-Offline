using System;
using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class UIClickBase : MonoBehaviour
	{
		[SerializeField]
		private bool _isDoubleClick;

		[Range(0f, float.MaxValue)]
		[SerializeField]
		private float _cooldownTime;

		private bool _clickFlag;

		private float _doubleClickTime;

		private bool _isCD;

		private float _cdCountTime;

		private Dictionary<int, Action<bool>> _clickDic = new Dictionary<int, Action<bool>>();

		private bool _heavyTouch;

		private int MouseKey { get; set; }

		private float Delay => (!IsDoubleClick) ? 0f : 0.2f;

		public bool IsDoubleClick
		{
			get
			{
				return _isDoubleClick;
			}
			set
			{
				_isDoubleClick = value;
			}
		}

		public bool IsCooldown => _isCD;

		public float CooldownTime
		{
			get
			{
				return _cooldownTime;
			}
			set
			{
				_cooldownTime = ((!(value >= 0f)) ? 0f : value);
			}
		}

		protected virtual void Awake()
		{
			_clickDic.Add(0, OnLeftClick);
			_clickDic.Add(1, OnRightClick);
			_clickDic.Add(2, OnMiddleClick);
			_clickDic.Add(10, OnDoubleLeftClick);
			_clickDic.Add(11, OnDoubleRightClick);
			_clickDic.Add(12, OnDoubleMiddleClick);
		}

		protected virtual void Update()
		{
			if (_clickFlag && Time.realtimeSinceStartup - _doubleClickTime >= Delay)
			{
				ClickUp(MouseKey, _heavyTouch);
				_clickFlag = false;
				_doubleClickTime = 0f;
			}
			if (_isCD)
			{
				_cdCountTime += Time.deltaTime;
				if (_cdCountTime >= CooldownTime)
				{
					_isCD = false;
					_cdCountTime = 0f;
				}
			}
		}

		private void OnDisable()
		{
			_isCD = false;
			_cdCountTime = 0f;
			OnClickDisable();
		}

		protected void OnClick()
		{
			int mouseKey = GetMouseKey();
			if (mouseKey < 0)
			{
				return;
			}
			if (_clickFlag)
			{
				if (MouseKey == mouseKey)
				{
					DoubleClickUp(MouseKey, _heavyTouch);
				}
				else
				{
					ClickUp(MouseKey, _heavyTouch);
					ClickUp(mouseKey, SingletonBase<ForceTouch>.Instance.IsCurrentHeavyTouch());
				}
				_doubleClickTime = 0f;
			}
			else
			{
				_doubleClickTime = Time.realtimeSinceStartup;
				MouseKey = mouseKey;
				_heavyTouch = SingletonBase<ForceTouch>.Instance.IsCurrentHeavyTouch();
			}
			_clickFlag = !_clickFlag;
		}

		protected void OnMouseDown()
		{
			OnPress(isPressDown: true);
		}

		protected void OnMouseUp()
		{
			OnPress(isPressDown: false);
		}

		protected virtual void OnDestroy()
		{
			if (_clickDic != null && _clickDic.Count > 0)
			{
				_clickDic.Clear();
			}
			_clickDic = null;
		}

		protected virtual void OnClickDisable()
		{
		}

		protected virtual void OnLeftClick(bool isHeavy)
		{
		}

		protected virtual void OnRightClick(bool isHeavy)
		{
		}

		protected virtual void OnMiddleClick(bool isHeavy)
		{
		}

		protected virtual void OnDoubleLeftClick(bool isHeavy)
		{
		}

		protected virtual void OnDoubleRightClick(bool isHeavy)
		{
		}

		protected virtual void OnDoubleMiddleClick(bool isHeavy)
		{
		}

		protected virtual void OnPress(bool isPressDown)
		{
		}

		private void ClickUp(int mouseKey, bool isHeavy)
		{
			if (!_isCD)
			{
				_isCD = CooldownTime > 0f;
				_clickDic[mouseKey](isHeavy);
			}
		}

		private void DoubleClickUp(int mouseKey, bool isHeavy)
		{
			if (!_isCD)
			{
				_isCD = CooldownTime > 0f;
				_clickDic[mouseKey + 10](isHeavy);
			}
		}

		private int GetMouseKey()
		{
			int num = 0;
			if (Input.GetMouseButtonUp(0))
			{
				num += 2;
			}
			if (Input.GetMouseButtonUp(1))
			{
				num += 4;
			}
			if (Input.GetMouseButtonUp(2))
			{
				num += 8;
			}
			switch (num)
			{
			case 0:
				return 0;
			case 2:
				return 0;
			case 4:
				return 1;
			case 8:
				return 2;
			default:
				return -1;
			}
		}
	}
}
