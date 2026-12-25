using System;
using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Gui
{
	public class SwipeGuestureManger : SingletonBase<SwipeGuestureManger>
	{
		private class SwipedObject
		{
			private GameObject _target;

			private bool _includeChild;

			private Action[] _onDragMethod;

			public GameObject Target => _target;

			public bool IncludeChild => _includeChild;

			public SwipedObject(GameObject target, bool includeChild = false)
			{
				_target = target;
				_includeChild = includeChild;
				_onDragMethod = new Action[5];
			}

			public void SetDragAction(DragGuesture guesture, Action callBack = null)
			{
				if (guesture != 0)
				{
					_onDragMethod[(int)guesture] = callBack;
				}
			}

			public void Execute(DragGuesture guesture)
			{
				if (_onDragMethod[(int)guesture] != null)
				{
					_onDragMethod[(int)guesture]();
				}
			}
		}

		private struct DraggedObject
		{
			public GameObject target;

			public Vector3 startPosition;

			public DraggedObject(GameObject target, Vector3 startPosition)
			{
				this.target = target;
				this.startPosition = startPosition;
			}
		}

		private const float _MIN_MOVE_THRESHOLD = 50f;

		private const float _MAX_DRAGGED_POS_DELTA = 30f;

		private const int comm_game_mapping_len = 5;

		private const int comm_game_listing_len = 10;

		private Dictionary<int, SwipedObject> _registeredObjects;

		private Dictionary<int, DraggedObject> _currentDragged;

		private List<Action<DragGuesture>> _events;

		private void Awake()
		{
			_registeredObjects = new Dictionary<int, SwipedObject>(5);
			_currentDragged = new Dictionary<int, DraggedObject>(5);
			_events = new List<Action<DragGuesture>>(10);
			UICamera.onDragStart = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onDragStart, new UICamera.VoidDelegate(OnDragStart));
			UICamera.onDragEnd = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onDragEnd, new UICamera.VoidDelegate(OnDragEnd));
		}

		private void OnDestroy()
		{
			UICamera.onDragStart = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onDragStart, new UICamera.VoidDelegate(OnDragStart));
			UICamera.onDragEnd = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onDragEnd, new UICamera.VoidDelegate(OnDragEnd));
		}

		public void RegisterSwipeObject(GameObject go, bool collideWithChild = false)
		{
			if (!(go == null))
			{
				int instanceID = go.GetInstanceID();
				if (_registeredObjects.ContainsKey(instanceID))
				{
					_registeredObjects[instanceID] = new SwipedObject(go, collideWithChild);
				}
				else
				{
					_registeredObjects.Add(instanceID, new SwipedObject(go, collideWithChild));
				}
			}
		}

		public void SetSwipeEvent(GameObject go, DragGuesture guesture, Action callBack)
		{
			if (!(go == null))
			{
				int instanceID = go.GetInstanceID();
				SwipedObject value = null;
				if (_registeredObjects.TryGetValue(instanceID, out value))
				{
					value.SetDragAction(guesture, callBack);
				}
			}
		}

		public void UnRegisterSwipeObject(GameObject go)
		{
			if (!(go == null))
			{
				int instanceID = go.GetInstanceID();
				if (_registeredObjects.ContainsKey(instanceID))
				{
					_registeredObjects.Remove(instanceID);
				}
			}
		}

		private void OnDragStart(GameObject go)
		{
			int currentTouchID = UICamera.currentTouchID;
			if (_currentDragged.ContainsKey(currentTouchID))
			{
				_currentDragged[currentTouchID] = new DraggedObject(go, go.transform.position);
			}
			else
			{
				_currentDragged.Add(currentTouchID, new DraggedObject(go, go.transform.position));
			}
		}

		private void OnDragEnd(GameObject go)
		{
			int currentTouchID = UICamera.currentTouchID;
			if (!_currentDragged.ContainsKey(currentTouchID))
			{
				return;
			}
			DraggedObject draggedObject = _currentDragged[currentTouchID];
			if (go != draggedObject.target || Vector3.Distance(go.transform.position, draggedObject.startPosition) > 30f)
			{
				_currentDragged.Remove(currentTouchID);
				return;
			}
			foreach (KeyValuePair<int, SwipedObject> registeredObject in _registeredObjects)
			{
				SwipedObject value = registeredObject.Value;
				if ((value.IncludeChild && draggedObject.target.transform.IsChildOf(value.Target.transform)) || draggedObject.target == value.Target)
				{
					_events.Add(value.Execute);
				}
			}
			for (int i = 0; i < _events.Count; i++)
			{
				_events[i](DetectGuesture(UICamera.currentTouch.totalDelta));
			}
			_events.Clear();
			_currentDragged.Remove(currentTouchID);
		}

		private DragGuesture DetectGuesture(Vector2 totalDelta)
		{
			float num = Mathf.Abs(totalDelta.x);
			float num2 = Mathf.Abs(totalDelta.y);
			if (num < 50f && num2 < 50f)
			{
				return DragGuesture.None;
			}
			if (num > num2)
			{
				return (!(totalDelta.x > 0f)) ? DragGuesture.Left : DragGuesture.Right;
			}
			return (totalDelta.y > 0f) ? DragGuesture.Up : DragGuesture.Down;
		}
	}
}
