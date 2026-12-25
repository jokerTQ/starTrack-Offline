using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSlotEvnetHandler : MonoBehaviour
	{
		private const int _PLUS_DEPTH_NUM = 10000;

		public bool isSlotDraggable;

		public bool isScrollable = true;

		public bool isDragToDrop;

		public UIRoleSlot dragSlotTip;

		public List<GameObject> scrollRestrictedAreas;

		private List<UIRoleSlot> _slots;

		private Camera uiCamera;

		private int mTouchID = int.MinValue;

		private int defaultDepth;

		public List<UIRoleSlot> RoleSlots
		{
			get
			{
				if (_slots == null)
				{
					_slots = new List<UIRoleSlot>();
					UIRoleSlot[] componentsInChildren = GetComponentsInChildren<UIRoleSlot>(includeInactive: true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						_slots.Add(componentsInChildren[i]);
					}
				}
				return _slots;
			}
		}

		private void Awake()
		{
			for (int i = 0; i < scrollRestrictedAreas.Count; i++)
			{
				if (scrollRestrictedAreas[i] != null)
				{
					UIEventListener.Get(scrollRestrictedAreas[i]).onDragOut = OnRestrictedAreaDragOut;
					UIEventListener.Get(scrollRestrictedAreas[i]).onDragOver = OnRestrictedAreaDragOver;
				}
			}
			if (dragSlotTip != null)
			{
				UIPanel component = dragSlotTip.gameObject.GetComponent<UIPanel>();
				if (component != null)
				{
					defaultDepth = component.depth;
				}
			}
		}

		private void Start()
		{
			if (uiCamera == null)
			{
				uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			}
		}

		private void OnDisable()
		{
		}

		private void Destory()
		{
		}

		public void AddEventListener(EventType eventType, UIRoleSlot.BoolDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Press:
					if (_slots[i].onPress == null)
					{
						_slots[i].onPress = new List<UIRoleSlot.BoolDelegate>();
					}
					if (!_slots[i].onPress.Contains(action))
					{
						_slots[i].onPress.Add(action);
					}
					break;
				case EventType.Select:
					if (_slots[i].onSelect == null)
					{
						_slots[i].onSelect = new List<UIRoleSlot.BoolDelegate>();
					}
					if (!_slots[i].onSelect.Contains(action))
					{
						_slots[i].onSelect.Add(action);
					}
					break;
				}
			}
		}

		public void AddEventListener(EventType eventType, UIRoleSlot.FloatDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				if (_slots[i].onScroll == null)
				{
					_slots[i].onScroll = new List<UIRoleSlot.FloatDelegate>();
				}
				if (!_slots[i].onScroll.Contains(action))
				{
					_slots[i].onScroll.Add(action);
				}
			}
		}

		public void AddEventListener(EventType eventType, UIRoleSlot.VoidDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Click:
					if (_slots[i].onClick == null)
					{
						_slots[i].onClick = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onClick.Contains(action))
					{
						_slots[i].onClick.Add(action);
					}
					break;
				case EventType.LongPress:
					if (_slots[i].onLongPress == null)
					{
						_slots[i].onLongPress = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onLongPress.Contains(action))
					{
						_slots[i].onLongPress.Add(action);
					}
					break;
				case EventType.DragStart:
					if (_slots[i].onDragStart == null)
					{
						_slots[i].onDragStart = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onDragStart.Contains(action))
					{
						_slots[i].onDragStart.Add(action);
					}
					break;
				case EventType.LongPressDragStart:
					if (_slots[i].onLongPressDragStart == null)
					{
						_slots[i].onLongPressDragStart = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onLongPressDragStart.Contains(action))
					{
						_slots[i].onLongPressDragStart.Add(action);
					}
					break;
				case EventType.DragEnd:
					if (_slots[i].onDragEnd == null)
					{
						_slots[i].onDragEnd = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onDragEnd.Contains(action))
					{
						_slots[i].onDragEnd.Add(action);
					}
					break;
				case EventType.LongPressDragEnd:
					if (_slots[i].onLongPressDragEnd == null)
					{
						_slots[i].onLongPressDragEnd = new List<UIRoleSlot.VoidDelegate>();
					}
					if (!_slots[i].onLongPressDragEnd.Contains(action))
					{
						_slots[i].onLongPressDragEnd.Add(action);
					}
					break;
				}
			}
		}

		public void AddEventListener(EventType eventType, UIRoleSlot.VectorDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Drag:
					if (_slots[i].onDrag == null)
					{
						_slots[i].onDrag = new List<UIRoleSlot.VectorDelegate>();
					}
					if (!_slots[i].onDrag.Contains(action))
					{
						_slots[i].onDrag.Add(action);
					}
					break;
				case EventType.LongPressDrag:
					if (_slots[i].onLongPressDrag == null)
					{
						_slots[i].onDrag = new List<UIRoleSlot.VectorDelegate>();
					}
					if (!_slots[i].onLongPressDrag.Contains(action))
					{
						_slots[i].onLongPressDrag.Add(action);
					}
					break;
				}
			}
		}

		public void AddEventListener(EventType eventType, UIRoleSlot.SlotDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				if (_slots[i].SlotEvnetHandler == null)
				{
					_slots[i].SlotEvnetHandler = this;
				}
				if (_slots[i].onDrop == null)
				{
					_slots[i].onDrop = new List<UIRoleSlot.SlotDelegate>();
				}
				if (!_slots[i].onDrop.Contains(action))
				{
					_slots[i].onDrop.Add(action);
				}
			}
		}

		public void RemoveEventListener(EventType eventType, UIRoleSlot.BoolDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Press:
					if (_slots[i].onPress != null && _slots[i].onPress.Contains(action))
					{
						_slots[i].onPress.Remove(action);
					}
					break;
				case EventType.Select:
					if (_slots[i].onSelect != null && _slots[i].onSelect.Contains(action))
					{
						_slots[i].onSelect.Remove(action);
					}
					break;
				}
			}
		}

		public void RemoveEventListener(EventType eventType, UIRoleSlot.FloatDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				if (_slots[i].onScroll != null && _slots[i].onScroll.Contains(action))
				{
					_slots[i].onScroll.Remove(action);
				}
			}
		}

		public void RemoveEventListener(EventType eventType, UIRoleSlot.VoidDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Click:
					if (_slots[i].onClick != null && _slots[i].onClick.Contains(action))
					{
						_slots[i].onClick.Remove(action);
					}
					break;
				case EventType.LongPress:
					if (_slots[i].onLongPress != null && _slots[i].onLongPress.Contains(action))
					{
						_slots[i].onLongPress.Remove(action);
					}
					break;
				case EventType.DragStart:
					if (_slots[i].onDragStart != null && _slots[i].onDragStart.Contains(action))
					{
						_slots[i].onDragStart.Remove(action);
					}
					break;
				case EventType.LongPressDragStart:
					if (_slots[i].onLongPressDragStart != null && _slots[i].onLongPressDragStart.Contains(action))
					{
						_slots[i].onLongPressDragStart.Remove(action);
					}
					break;
				case EventType.DragEnd:
					if (_slots[i].onDragEnd != null && _slots[i].onDragEnd.Contains(action))
					{
						_slots[i].onDragEnd.Remove(action);
					}
					break;
				case EventType.LongPressDragEnd:
					if (_slots[i].onLongPressDragEnd != null && _slots[i].onLongPressDragEnd.Contains(action))
					{
						_slots[i].onLongPressDragEnd.Remove(action);
					}
					break;
				}
			}
		}

		public void RemoveEventListener(EventType eventType, UIRoleSlot.VectorDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				switch (eventType)
				{
				case EventType.Drag:
					if (_slots[i].onDrag != null && _slots[i].onDrag.Contains(action))
					{
						_slots[i].onDrag.Remove(action);
					}
					break;
				case EventType.LongPressDrag:
					if (_slots[i].onLongPressDrag != null && _slots[i].onLongPressDrag.Contains(action))
					{
						_slots[i].onLongPressDrag.Remove(action);
					}
					break;
				}
			}
		}

		public void RemoveEventListener(EventType eventType, UIRoleSlot.SlotDelegate action)
		{
			for (int i = 0; i < RoleSlots.Count; i++)
			{
				if (_slots[i].onDrop != null && _slots[i].onDrop.Contains(action))
				{
					_slots[i].onDrop.Remove(action);
				}
			}
		}

		public void UpdateDragSlotPosition()
		{
			if (dragSlotTip != null && isSlotDraggable)
			{
				Vector3 mousePosition = Input.mousePosition;
				if (uiCamera != null)
				{
					mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
					mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
					dragSlotTip.transform.position = uiCamera.ViewportToWorldPoint(mousePosition);
				}
				else
				{
					mousePosition.x -= (float)Screen.width * 0.5f;
					mousePosition.y -= (float)Screen.height * 0.5f;
					mousePosition.x = Mathf.Round(mousePosition.x);
					mousePosition.y = Mathf.Round(mousePosition.y);
					dragSlotTip.transform.localPosition = mousePosition;
				}
			}
		}

		public void ShowDragTip(UIRoleSlot uiRoleSlot = null)
		{
			if (!(dragSlotTip != null))
			{
				return;
			}
			if (uiRoleSlot == null)
			{
				dragSlotTip.gameObject.SetGoActive(bActive: false);
				UIPanel component = dragSlotTip.gameObject.GetComponent<UIPanel>();
				if (component != null)
				{
					component.depth = defaultDepth;
				}
			}
			else if (uiRoleSlot != null && uiRoleSlot.UIRole != UIRoleData.Empty)
			{
				UIPanel component2 = dragSlotTip.gameObject.GetComponent<UIPanel>();
				if (component2 != null)
				{
					component2.depth = defaultDepth + 10000;
				}
				dragSlotTip.SetData(uiRoleSlot.UIRole, uiRoleSlot.slotIndex);
				dragSlotTip.gameObject.SetGoActive(bActive: true);
				isDragToDrop = true;
			}
		}

		private void RemoveAllEvent(UIRoleSlot slot)
		{
			slot.onClick = null;
			slot.onPress = null;
			slot.onLongPress = null;
			slot.onSelect = null;
			slot.onDragStart = null;
			slot.onLongPressDragStart = null;
			slot.onDrag = null;
			slot.onLongPressDrag = null;
			slot.onDragEnd = null;
			slot.onLongPressDragEnd = null;
			slot.onDrop = null;
			slot.onScroll = null;
		}

		private void OnRestrictedAreaDragOut(GameObject go)
		{
			isScrollable = false;
		}

		private void OnRestrictedAreaDragOver(GameObject go)
		{
			isScrollable = false;
		}
	}
}
