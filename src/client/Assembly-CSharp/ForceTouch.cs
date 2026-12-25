#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Core.Common;
using TitanUtil;
using UnityEngine;

public class ForceTouch : SingletonBase<ForceTouch>
{
	private const float _DEFAULT_FORCE = 1f;

	private const float _HEAVY_FORCE_THRESHOLD = 1.2f;

	private const float _TOUCH_POS_DELTA = 10f;

	private const int _DEFAULT_TOUCH_ID = -999;

	[SerializeField]
	private bool _isHeavyPressTouch;

	private Dictionary<int, float> _touches;

	private List<int> _deleteList;

	private void Awake()
	{
		_touches = new Dictionary<int, float>();
		_deleteList = new List<int>();
		if (IsForceTouchCapability())
		{
			RegisterTouchEventCallback(TouchEventHandle);
		}
	}

	private void LateUpdate()
	{
		for (int i = 0; i < _deleteList.Count; i++)
		{
			int key = _deleteList[i];
			if (_touches.ContainsKey(key))
			{
				_touches.Remove(key);
			}
		}
		_deleteList.Clear();
	}

	public float GetCurrentForce(int touchID = -999)
	{
		if (touchID == -999)
		{
			touchID = UICamera.currentTouchID;
		}
		if (_touches.ContainsKey(touchID))
		{
			if (BR.GDeveLog)
			{
				Log.Debug("Touch: {0} - {1}", touchID, _touches[touchID]);
			}
			return _touches[touchID];
		}
		return 1f;
	}

	public bool IsCurrentHeavyTouch()
	{
		return GetCurrentForce() > 1.2f || _isHeavyPressTouch;
	}

	private void TouchEventHandle(float force, float maximumPossibleforce, float x, float y)
	{
		if (_touches == null)
		{
			return;
		}
		Vector2 b = new Vector2(x, y);
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (!(Vector2.Distance(touch.position, b) < 10f))
			{
				continue;
			}
			if (_touches.ContainsKey(touch.fingerId))
			{
				if (force > _touches[touch.fingerId])
				{
					_touches[touch.fingerId] = force;
				}
			}
			else
			{
				_touches.Add(touch.fingerId, force);
			}
			if (force <= float.Epsilon)
			{
				_deleteList.Add(touch.fingerId);
			}
			break;
		}
	}

	private static void RegisterTouchEventCallback(Action<float, float, float, float> func)
	{
	}

	private static bool IsForceTouchCapability()
	{
		return false;
	}
}
