using System.Collections.Generic;
using Game.Core.Util;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSlot : MonoBehaviour
	{
		public delegate void VoidDelegate(UIRoleSlot roleSlot);

		public delegate void BoolDelegate(UIRoleSlot roleSlot, bool state);

		public delegate void FloatDelegate(UIRoleSlot roleSlot, float delta);

		public delegate void VectorDelegate(UIRoleSlot roleSlot, Vector2 delta);

		public delegate void SlotDelegate(UIRoleSlot roleSlot, UIRoleSlot slot);

		public int slotIndex;

		public List<BoolDelegate> onHover;

		public List<VoidDelegate> onClick;

		public List<BoolDelegate> onSelect;

		public List<BoolDelegate> onPress;

		public List<VoidDelegate> onLongPress;

		public List<VoidDelegate> onDragStart;

		public List<VoidDelegate> onLongPressDragStart;

		public List<VectorDelegate> onDrag;

		public List<VectorDelegate> onLongPressDrag;

		public List<VoidDelegate> onDragEnd;

		public List<VoidDelegate> onLongPressDragEnd;

		public List<SlotDelegate> onDrop;

		public List<FloatDelegate> onScroll;

		public UIRoleSlotEvnetHandler slotEvnetHandler;

		private UIButton _btn;

		private List<UIRoleBase> _uiRoleParts = new List<UIRoleBase>();

		private float _pressTime;

		private float _longPressSec = 0.5f;

		private bool _isDecision;

		private bool _isDragging;

		private bool _isLongPress;

		private UICustomScrollViewItem _customScrollViewItem;

		public UIRoleData UIRole { get; private set; }

		private UIButton Button
		{
			get
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				return _btn;
			}
		}

		private List<UIRoleBase> UIRoles
		{
			get
			{
				InitUIRoles();
				return _uiRoleParts;
			}
		}

		public UIRoleSlotEvnetHandler SlotEvnetHandler
		{
			get
			{
				return slotEvnetHandler;
			}
			set
			{
				slotEvnetHandler = value;
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
			if (_customScrollViewItem == null)
			{
				_customScrollViewItem = GetComponent<UICustomScrollViewItem>();
			}
			InitUIRoles();
		}

		private void FixedUpdate()
		{
			if (!_isDecision || !(RealTime.time >= _pressTime + _longPressSec))
			{
				return;
			}
			_isLongPress = true;
			if (_customScrollViewItem != null)
			{
				_customScrollViewItem.enabled = false;
			}
			if (onLongPress != null && onLongPress.Count > 0)
			{
				for (int i = 0; i < onLongPress.Count; i++)
				{
					onLongPress[i](this);
				}
				_isDragging = false;
			}
			_isDecision = false;
		}

		private void Disable()
		{
			LongPressDecision(execute: false);
			_isDragging = false;
		}

		private void OnDestroy()
		{
			UIRole = null;
			_uiRoleParts = null;
			_btn = null;
			onHover = null;
			onClick = null;
			onSelect = null;
			onPress = null;
			onLongPress = null;
			onDragStart = null;
			onLongPressDragStart = null;
			onDrag = null;
			onLongPressDrag = null;
			onDragEnd = null;
			onLongPressDragEnd = null;
			onDrop = null;
			onScroll = null;
		}

		public void SetData(UIRoleData data, int slotIndex = -1)
		{
			if (slotIndex != -1)
			{
				this.slotIndex = slotIndex;
			}
			UIRole = data;
			Refresh();
		}

		public void ResetTeamRole()
		{
			if (UIRole != null)
			{
				for (int i = 0; i < UIRoles.Count; i++)
				{
					UIRoles[i].ResetTeamRole();
				}
			}
		}

		public void Refresh()
		{
			if (UIRole != null)
			{
				if (Button != null)
				{
					Button.isEnabled = UIRole.Type != 0 && !BitwiseFlagHelper.HasFlag((int)UIRole.Type, 65536);
				}
				for (int i = 0; i < UIRoles.Count; i++)
				{
					UIRoles[i].SetData(UIRole);
					UIRoles[i].Enable = BitwiseFlagHelper.HasFlag((int)UIRole.Type, UIRoles[i].Flag);
				}
			}
		}

		private void InitUIRoles()
		{
			if (_uiRoleParts.Count == 0)
			{
				GetUIRole(base.transform);
			}
		}

		private void GetUIRole(Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				UIRoleBase component = child.GetComponent<UIRoleBase>();
				if ((bool)component)
				{
					_uiRoleParts.Add(component);
				}
				GetUIRole(child);
			}
		}

		private void LongPressDecision(bool execute)
		{
			if (execute)
			{
				_isDecision = true;
				_pressTime = RealTime.time;
				_isLongPress = false;
			}
			else
			{
				_isDecision = false;
				_pressTime = 0f;
			}
		}

		private void OnHover(bool hoverState)
		{
			if (onHover != null && onHover.Count > 0)
			{
				for (int i = 0; i < onHover.Count; i++)
				{
					onHover[i](this, hoverState);
				}
			}
		}

		private void OnClick()
		{
			if (onClick != null && onClick.Count > 0)
			{
				for (int i = 0; i < onClick.Count; i++)
				{
					onClick[i](this);
				}
			}
		}

		private void OnPress(bool pressed)
		{
			if (pressed)
			{
				LongPressDecision(execute: true);
				if (onPress != null && onPress.Count > 0)
				{
					for (int i = 0; i < onPress.Count; i++)
					{
						onPress[i](this, pressed);
					}
				}
				return;
			}
			if (!_isLongPress && !_isDragging)
			{
				if (onPress != null && onPress.Count > 0)
				{
					for (int j = 0; j < onPress.Count; j++)
					{
						onPress[j](this, pressed);
					}
				}
				else if (onLongPress != null && onLongPress.Count > 0)
				{
					for (int k = 0; k < onLongPress.Count; k++)
					{
						onLongPress[k](this);
					}
				}
			}
			LongPressDecision(execute: false);
			_isDragging = false;
		}

		private void OnSelect(bool selected)
		{
			if (onSelect != null && onSelect.Count > 0)
			{
				for (int i = 0; i < onSelect.Count; i++)
				{
					onSelect[i](this, selected);
				}
			}
		}

		private void OnDragStart()
		{
			LongPressDecision(execute: false);
			_isDragging = true;
			if (_isLongPress)
			{
				if (_customScrollViewItem != null)
				{
					_customScrollViewItem.enabled = false;
				}
				if (onLongPressDragStart != null && onLongPressDragStart.Count > 0)
				{
					for (int i = 0; i < onLongPressDragStart.Count; i++)
					{
						onLongPressDragStart[i](this);
					}
				}
				return;
			}
			if (onDragStart != null && onDragStart.Count > 0)
			{
				for (int j = 0; j < onDragStart.Count; j++)
				{
					onDragStart[j](this);
				}
			}
			if (slotEvnetHandler.isSlotDraggable && ((onDragEnd != null && onDragEnd.Count > 0 && !_isLongPress) || ((onDragEnd == null || onDragEnd.Count == 0) && _isLongPress)))
			{
				slotEvnetHandler.ShowDragTip(this);
			}
			else
			{
				slotEvnetHandler.isDragToDrop = false;
			}
		}

		private void OnDrag(Vector2 delta)
		{
			if (_isDragging)
			{
				if (_isLongPress)
				{
					if (onLongPressDrag != null && onLongPressDrag.Count > 0)
					{
						for (int i = 0; i < onLongPressDrag.Count; i++)
						{
							onLongPressDrag[i](this, delta);
						}
					}
					else if (onDrag != null && onDrag.Count > 0)
					{
						for (int j = 0; j < onDrag.Count; j++)
						{
							onDrag[j](this, delta);
						}
					}
				}
				else if (onDrag != null && onDrag.Count > 0)
				{
					for (int k = 0; k < onDrag.Count; k++)
					{
						onDrag[k](this, delta);
					}
				}
				if (slotEvnetHandler.isSlotDraggable)
				{
					slotEvnetHandler.UpdateDragSlotPosition();
				}
				if (!slotEvnetHandler.isScrollable && _customScrollViewItem != null)
				{
					_customScrollViewItem.enabled = false;
				}
			}
			else
			{
				slotEvnetHandler.ShowDragTip();
				if (_customScrollViewItem != null)
				{
					_customScrollViewItem.enabled = true;
				}
			}
		}

		private void OnDragEnd()
		{
			if (_isDragging)
			{
				if (_isLongPress)
				{
					if (onLongPressDragEnd != null && onLongPressDragEnd.Count > 0)
					{
						for (int i = 0; i < onLongPressDragEnd.Count; i++)
						{
							onLongPressDragEnd[i](this);
						}
					}
					_isLongPress = false;
				}
				else if (onDragEnd != null && onDragEnd.Count > 0)
				{
					for (int j = 0; j < onDragEnd.Count; j++)
					{
						onDragEnd[j](this);
					}
				}
			}
			slotEvnetHandler.ShowDragTip();
			if (slotEvnetHandler != null)
			{
				slotEvnetHandler.isScrollable = true;
			}
			if (_customScrollViewItem != null)
			{
				_customScrollViewItem.enabled = true;
			}
		}

		private void OnDrop(GameObject formObj)
		{
			UIRoleSlot component = formObj.GetComponent<UIRoleSlot>();
			if (!(component != null) || !(component != this) || !component.slotEvnetHandler.isDragToDrop)
			{
				return;
			}
			if (onDrop != null && onDrop.Count > 0)
			{
				for (int i = 0; i < onDrop.Count; i++)
				{
					onDrop[i](this, component);
				}
			}
			component.slotEvnetHandler.isDragToDrop = false;
		}

		private void OnScroll(float delta)
		{
			if (slotEvnetHandler.isScrollable && onScroll != null && onScroll.Count > 0)
			{
				LongPressDecision(execute: false);
				for (int i = 0; i < onScroll.Count; i++)
				{
					onScroll[i](this, delta);
				}
			}
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			LongPressDecision(execute: false);
			_isDragging = false;
		}
	}
}
